using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using UnityEngine;

namespace WinterMod;

internal static class Roads
{
	private static readonly Dictionary<Material, Material[]> variants = new Dictionary<Material, Material[]>();

	private static readonly List<(Renderer r, Material[] mats)> swapped = new List<(Renderer, Material[])>();

	private static readonly List<UnityEngine.Object> made = new List<UnityEngine.Object>();

	internal static void Restore()
	{
		foreach (var (val, sharedMaterials) in swapped)
		{
			if (val != null)
			{
				val.sharedMaterials = sharedMaterials;
				val.SetPropertyBlock(null);
			}
		}
		swapped.Clear();
		variants.Clear();
		foreach (UnityEngine.Object item in made)
		{
			if (item != null)
			{
				UnityEngine.Object.Destroy(item);
			}
		}
		made.Clear();
	}

	private static float Hash(int x, int y, int s)
	{
		int num = x * 374761393 + y * 668265263 + s * 1442695041;
		int num2 = (num ^ (num >>> 13)) * 1274126177;
		return (float)(uint)((num2 ^ (num2 >>> 16)) & 0xFFFFFF) / 16777215f;
	}

	private static float Noise1(float y, int period, int seed)
	{
		int num = Mathf.FloorToInt(y);
		float num2 = y - num;
		num2 = num2 * num2 * (3f - 2f * num2);
		int x = (num % period + period) % period;
		int x2 = ((num + 1) % period + period) % period;
		return Mathf.Lerp(Hash(x, 0, seed), Hash(x2, 0, seed), num2);
	}

	private static float Noise2(float x, float y, int px, int py, int seed)
	{
		int num = Mathf.FloorToInt(x);
		int num2 = Mathf.FloorToInt(y);
		float num3 = x - num;
		float num4 = y - num2;
		num3 = num3 * num3 * (3f - 2f * num3);
		num4 = num4 * num4 * (3f - 2f * num4);
		int X(int v) => (v % px + px) % px;
		int Y(int v) => (v % py + py) % py;
		return Mathf.Lerp(
			Mathf.Lerp(Hash(X(num), Y(num2), seed), Hash(X(num + 1), Y(num2), seed), num3),
			Mathf.Lerp(Hash(X(num), Y(num2 + 1), seed), Hash(X(num + 1), Y(num2 + 1), seed), num3),
			num4);
	}

	private static float SmoothStep(float a, float b, float x)
	{
		float num = Mathf.Clamp01((x - a) / (b - a));
		return num * num * (3f - 2f * num);
	}

	internal static void Apply()
	{
		int matCount = 0;
		int rndCount = 0;
		var mats = Resources.FindObjectsOfTypeAll<Material>()
			.Where(m => m != null && m.name.StartsWith("road_", StringComparison.OrdinalIgnoreCase) && !m.name.Contains("_winter"))
			.ToList();

		foreach (Material item in mats)
		{
			if (!variants.ContainsKey(item))
			{
				try
				{
					variants[item] = Build(item);
					matCount++;
				}
				catch (Exception ex)
				{
					WinterPlugin.R("!! road " + item.name + ": " + ex.Message);
				}
			}
		}
		if (variants.Count == 0)
		{
			return;
		}

		Renderer[] array = UnityEngine.Object.FindObjectsByType<Renderer>(FindObjectsSortMode.None);
		foreach (Renderer val in array)
		{
			if (val == null)
			{
				continue;
			}
			Material[] sharedMaterials = val.sharedMaterials;
			bool flag = false;
			Material[] array2 = (Material[])sharedMaterials.Clone();
			Vector3 center = val.bounds.center;
			int hash = Mathf.FloorToInt(center.x * 0.013f) * 7919 + Mathf.FloorToInt(center.z * 0.013f) * 104729 + val.GetInstanceID();
			for (int i = 0; i < sharedMaterials.Length; i++)
			{
				if (sharedMaterials[i] != null && variants.TryGetValue(sharedMaterials[i], out var value))
				{
					array2[i] = value[Mathf.Abs(hash) % value.Length];
					flag = true;
				}
			}
			if (flag)
			{
				swapped.Add((val, sharedMaterials));
				val.sharedMaterials = array2;
				rndCount++;
			}
		}
		WinterPlugin.R($"roads (1:1 UV safe): {matCount} materials x 3 variants, {rndCount} road renderers");
	}

	private static Material[] Build(Material m)
	{
		string mn = m.name.ToLowerInvariant();
		bool dirt = mn.Contains("dirt");
		bool isIntersection = mn.Contains("inter") || mn.Contains("cross") || mn.Contains("junc") || mn.Contains("round") || mn.Contains("square") || mn.Contains("plaza") || mn.Contains("lot") || mn.Contains("park");

		Material[] array = new Material[3];
		Texture baseTex = m.HasProperty("_BaseMap") ? m.GetTexture("_BaseMap") : null;
		if (baseTex == null && m.HasProperty("_MainTex"))
		{
			baseTex = m.GetTexture("_MainTex");
		}
		if (baseTex == null)
		{
			throw new Exception("no base texture");
		}

		// Keep exact native aspect ratio 1:1 — NEVER stretch or offset UV so intersections & markings stay intact!
		int w = Mathf.Min(baseTex.width, 1024);
		int h0 = Mathf.Max(1, baseTex.height * w / Mathf.Max(1, baseTex.width));
		h0 = Mathf.Min(h0, 2048);
		Color32[] srcPx = null;
		string terrainSettings = TexCache.TerrainSettings;

		for (int v = 0; v < 3; v++)
		{
			int vv = v;
			Texture2D val2 = Winterizer.Cached(
				$"Rb2|{baseTex.name}|{baseTex.width}x{baseTex.height}|{w}x{h0}|{v}|{dirt}|{isIntersection}|{terrainSettings}",
				baseTex.name + "_winter" + v,
				baseTex,
				linear: false,
				() => (px: Paint(srcPx ?? (srcPx = Winterizer.Read(baseTex, w, h0)), w, h0, vv, dirt, isIntersection), w: w, h: h0));
			made.Add(val2);

			Material val3 = new Material(m)
			{
				name = m.name + "_winter" + v
			};
			made.Add(val3);

			if (val3.HasProperty("_BaseMap")) val3.SetTexture("_BaseMap", val2);
			if (val3.HasProperty("_MainTex")) val3.SetTexture("_MainTex", val2);

			// Preserve native normal/occlusion/metallic maps and scales — only gentle matte-wet winter smoothness
			if (val3.HasProperty("_Smoothness"))
			{
				val3.SetFloat("_Smoothness", v == 2 ? 0.34f : 0.44f);
			}
			array[v] = val3;
		}
		return array;
	}

	private static Color32[] Paint(Color32[] src, int w, int h, int variant, bool dirt, bool isIntersection)
	{
		float bright = WinterPlugin.SnowBrightness.Value;
		Color snow = new Color(0.91f, 0.93f, 0.96f) * bright;
		Color32[] o = new Color32[w * h];
		int seed = 200 + variant * 19 + (dirt ? 7 : 0);

		Parallel.For(0, h, y =>
		{
			float v = (float)y / h;
			float nLong = Noise1(v * 6f, 6, seed) * 0.65f + Noise1(v * 14f, 14, seed + 1) * 0.35f;
			float shoulderW = isIntersection ? 0.0f : (0.06f + 0.04f * Noise1(v * 18f, 18, seed + 2));

			for (int x = 0; x < w; x++)
			{
				int idx = y * w + x;
				Color32 s = src[idx];
				float u = (x + 0.5f) / w;
				Color col = new Color(s.r / 255f, s.g / 255f, s.b / 255f);
				float lum = 0.30f * col.r + 0.59f * col.g + 0.11f * col.b;

				float nBroad = Noise2(u * 6f, v * 6f, 6, 6, seed + 3);
				float nFine = Noise2(u * 26f, v * 26f, 26, 26, seed + 4);

				// Keep lane markings / crosswalks crisp and bright
				bool isMarking = !dirt && lum > 0.56f;
				Color outCol;

				if (dirt)
				{
					float cover = Mathf.Clamp01(0.42f + variant * 0.18f + (nBroad - 0.5f) * 0.55f);
					Color frozenDirt = Color.Lerp(new Color(0.28f, 0.24f, 0.20f), col * 0.65f, 0.4f) * (0.88f + 0.22f * nFine);
					Color packedSnow = Color.Lerp(new Color(0.72f, 0.74f, 0.77f), snow * 0.96f, nFine);
					outCol = Color.Lerp(frozenDirt, packedSnow, cover);
				}
				else
				{
					// Subtle cold wet asphalt tone — preserves dark contrast so roads never disappear!
					Color coldAsphalt = Color.Lerp(col, new Color(lum, lum * 1.01f, lum * 1.04f), 0.35f) * 0.78f;
					// Gentle slush dusting between tire tracks (never wipes out the road or intersection)
					float slushAmt = isIntersection ? 0.16f : (0.12f + variant * 0.08f);
					float slush = Mathf.Clamp01(SmoothStep(0.35f, 0.85f, nBroad * 0.75f + nLong * 0.25f) * slushAmt);
					Color slushCol = Color.Lerp(new Color(0.56f, 0.59f, 0.63f), new Color(0.76f, 0.79f, 0.83f), nFine) * bright;
					outCol = Color.Lerp(coldAsphalt, slushCol, slush);

					// Soft snow along outer road shoulders only (skip on intersections so corners stay clean)
					if (!isIntersection)
					{
						float edge = Mathf.Max(
							SmoothStep(shoulderW + 0.035f, shoulderW - 0.025f, u),
							SmoothStep(1f - shoulderW - 0.035f, 1f - shoulderW + 0.025f, u));
						edge = Mathf.Clamp01(edge * (0.78f + 0.32f * nBroad));
						outCol = Color.Lerp(outCol, snow * (0.92f + 0.08f * nFine), edge * 0.88f);
					}

					if (isMarking)
					{
						outCol = Color.Lerp(outCol, col * 0.92f, 0.78f);
					}
				}

				o[idx] = new Color32(
					(byte)(Mathf.Clamp01(outCol.r) * 255f),
					(byte)(Mathf.Clamp01(outCol.g) * 255f),
					(byte)(Mathf.Clamp01(outCol.b) * 255f),
					s.a);
			}
		});
		return o;
	}
}
