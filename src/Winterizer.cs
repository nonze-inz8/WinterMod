using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Threading.Tasks;
using BepInEx;
using UnityEngine;

namespace WinterMod;

internal static class Winterizer
{
	private class Recipe
	{
		public string name;

		public int maxSize;

		public Func<Color32[], int, int, Color32[]> fn;

		public bool keepLinear;

		public IEnumerator RunCo(Texture src, Action<Texture> done)
		{
			int w = Mathf.Min(src.width, maxSize);
			int h = Mathf.Max(1, src.height * w / Mathf.Max(1, src.width));
			return CachedCo($"T|{name}|{((Object)src).name}|{src.width}x{src.height}|{w}x{h}|{TexCache.TerrainSettings}", ((Object)src).name + "_winter", src, keepLinear, () => (px: Read(src, w, h, keepLinear), w: w, h: h), (Color32[] px) => fn(px, w, h), done);
		}
	}

	private static float due = -1f;

	private static readonly Dictionary<int, Texture> done = new Dictionary<int, Texture>();

	private static readonly HashSet<int> processedMats = new HashSet<int>();

	private static readonly HashSet<int> winterTex = new HashSet<int>();

	private static readonly Dictionary<Material, Dictionary<string, Texture>> originals = new Dictionary<Material, Dictionary<string, Texture>>();

	private static readonly Dictionary<Material, Dictionary<string, object>> origValues = new Dictionary<Material, Dictionary<string, object>>();

	private static readonly List<Texture2D> made = new List<Texture2D>();

	internal static bool Busy;

	internal static float CoverOffset;

	private static readonly Dictionary<Material, int> growMats = new Dictionary<Material, int>();

	internal static string Status = "";

	private static float nextGrass;

	private static readonly List<MonoBehaviour> hiddenGrass = new List<MonoBehaviour>();

	private static Type grassType;

	internal static bool Regrow(float offset)
	{
		if (Busy)
		{
			return false;
		}
		CoverOffset = offset;
		foreach (KeyValuePair<Material, int> growMat in growMats)
		{
			Material key = growMat.Key;
			if ((Object)(object)key == (Object)null)
			{
				continue;
			}
			processedMats.Remove(((Object)key).GetInstanceID());
			if (!originals.TryGetValue(key, out var value))
			{
				continue;
			}
			foreach (Texture value2 in value.Values)
			{
				if ((Object)(object)value2 != (Object)null)
				{
					done.Remove(((Object)value2).GetInstanceID());
				}
			}
		}
		Schedule(0.1f);
		return true;
	}

	internal static void Restore()
	{
		//IL_00e3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f8: Unknown result type (might be due to invalid IL or missing references)
		//IL_0147: Unknown result type (might be due to invalid IL or missing references)
		//IL_014c: Unknown result type (might be due to invalid IL or missing references)
		//IL_015c: Unknown result type (might be due to invalid IL or missing references)
		foreach (KeyValuePair<Material, Dictionary<string, Texture>> original in originals)
		{
			if ((Object)(object)original.Key == (Object)null)
			{
				continue;
			}
			foreach (KeyValuePair<string, Texture> item in original.Value)
			{
				original.Key.SetTexture(item.Key, item.Value);
			}
		}
		foreach (KeyValuePair<Material, Dictionary<string, object>> origValue in origValues)
		{
			if ((Object)(object)origValue.Key == (Object)null)
			{
				continue;
			}
			foreach (KeyValuePair<string, object> item2 in origValue.Value)
			{
				if (item2.Value is Color val)
				{
					origValue.Key.SetColor(item2.Key, val);
				}
				else if (item2.Value is float num)
				{
					origValue.Key.SetFloat(item2.Key, num);
				}
				else if (item2.Value is Vector4 val2)
				{
					origValue.Key.SetVector(item2.Key, val2);
				}
			}
		}
		foreach (Texture2D item3 in made)
		{
			if ((Object)(object)item3 != (Object)null)
			{
				Object.Destroy((Object)(object)item3);
			}
		}
		made.Clear();
		done.Clear();
		processedMats.Clear();
		winterTex.Clear();
		growMats.Clear();
		Water.Restore();
		WinterMap.Restore();
		Roads.Restore();
		ObjectWinter.Restore();
		ShowGrass();
		Status = "restored";
	}

	private static void SaveVal(Material m, string p)
	{
		//IL_003a: Unknown result type (might be due to invalid IL or missing references)
		if (!m.HasProperty(p))
		{
			return;
		}
		if (!origValues.TryGetValue(m, out var value))
		{
			value = (origValues[m] = new Dictionary<string, object>());
		}
		if (value.ContainsKey(p))
		{
			return;
		}
		try
		{
			value[p] = m.GetColor(p);
		}
		catch
		{
			try
			{
				value[p] = m.GetFloat(p);
			}
			catch
			{
			}
		}
	}

	private static void SetC(Material m, string p, Color c)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		if (m.HasProperty(p))
		{
			SaveVal(m, p);
			m.SetColor(p, c);
		}
	}

	private static void SetF(Material m, string p, float f)
	{
		if (m.HasProperty(p))
		{
			if (!origValues.TryGetValue(m, out var value))
			{
				value = (origValues[m] = new Dictionary<string, object>());
			}
			if (!value.ContainsKey(p))
			{
				value[p] = m.GetFloat(p);
			}
			m.SetFloat(p, f);
		}
	}

	internal static void Schedule(float delay)
	{
		due = Time.realtimeSinceStartup + delay;
	}

	internal static void Tick()
	{
		if (!(due < 0f) && !(Time.realtimeSinceStartup < due) && !Busy)
		{
			due = -1f;
			Busy = true;
			((MonoBehaviour)WinterPlugin.I).StartCoroutine(Pipeline());
		}
	}

	private static IEnumerator Pipeline()
	{
		float t0 = Time.realtimeSinceStartup;
		yield return Safe(ApplyCo(), "apply");
		if ((Object)(object)ObjectWinter.Enc == (Object)null)
		{
			ObjectWinter.Enc = Resources.FindObjectsOfTypeAll<Encyclopedia>().FirstOrDefault();
		}
		try
		{
			Roads.Apply();
		}
		catch (Exception ex)
		{
			WinterPlugin.R("!! roads: " + ex);
		}
		yield return null;
		yield return Safe(ObjectWinter.ApplyPrefabsCo(), "prefabs");
		yield return Safe(ObjectWinter.ApplySceneCo(), "objects");
		yield return Safe(WinterMap.ApplyCo(), "map");
		try
		{
			SnowDust.Apply();
		}
		catch (Exception ex3)
		{
			WinterPlugin.R("!! dust: " + ex3);
		}
		WinterPlugin.R($"cache: {TexCache.Hits} hits, {TexCache.Misses} misses, total {Time.realtimeSinceStartup - t0:F1} s");
		Busy = false;
		WinterPlugin.Flush();
	}

	internal static IEnumerator Safe(IEnumerator it, string what)
	{
		Stack<IEnumerator> stack = new Stack<IEnumerator>();
		stack.Push(it);
		while (stack.Count > 0)
		{
			IEnumerator enumerator = stack.Peek();
			bool flag;
			try
			{
				flag = enumerator.MoveNext();
			}
			catch (Exception ex)
			{
				WinterPlugin.R("!! " + what + ": " + ex.Message);
				WinterPlugin.Log.LogError((object)(what + ": " + ex));
				stack.Pop();
				continue;
			}
			if (!flag)
			{
				stack.Pop();
			}
			else if (enumerator.Current is IEnumerator enumerator2)
			{
				stack.Push(enumerator2);
			}
			else
			{
				yield return enumerator.Current;
			}
		}
	}

	internal static Color32[] Read(Texture src, int w, int h, bool linear = false)
	{
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		//IL_003d: Unknown result type (might be due to invalid IL or missing references)
		//IL_004a: Unknown result type (might be due to invalid IL or missing references)
		//IL_005d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0069: Expected Obj, but got Unknown
		RenderTexture temporary = RenderTexture.GetTemporary(w, h, 0, (RenderTextureFormat)0, (RenderTextureReadWrite)(linear ? 1 : 2));
		RenderTexture active = RenderTexture.active;
		Graphics.Blit(src, temporary);
		RenderTexture.active = temporary;
		Texture2D val = new Texture2D(w, h, (TextureFormat)4, false, linear);
		val.ReadPixels(new Rect(0f, 0f, (float)w, (float)h), 0, 0, false);
		val.Apply(false);
		RenderTexture.active = active;
		RenderTexture.ReleaseTemporary(temporary);
		Color32[] pixels = val.GetPixels32();
		Object.Destroy((Object)val);
		return pixels;
	}

	internal static Texture2D Make(string name, Color32[] px, int w, int h, Texture like, bool linear = false, string cacheKey = null)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0013: Expected Obj, but got Unknown
		//IL_003e: Unknown result type (might be due to invalid IL or missing references)
		Texture2D val = new Texture2D(w, h, (TextureFormat)4, true, linear)
		{
			name = name
		};
		val.SetPixels32(px);
		val.Apply(true, false);
		try
		{
			val.Compress(true);
		}
		catch
		{
		}
		((Texture)val).wrapMode = (TextureWrapMode)(((Object)(object)like != (Object)null) ? ((int)like.wrapMode) : 0);
		((Texture)val).filterMode = (FilterMode)2;
		((Texture)val).anisoLevel = (((Object)(object)like != (Object)null) ? Mathf.Max(like.anisoLevel, 4) : 4);
		if (cacheKey != null)
		{
			TexCache.Save(cacheKey, val);
		}
		val.Apply(false, true);
		winterTex.Add(((Object)val).GetInstanceID());
		made.Add(val);
		return val;
	}

	internal static Texture2D Cached(string id, string name, Texture like, bool linear, Func<(Color32[] px, int w, int h)> build)
	{
		string text = TexCache.Key(id);
		Texture2D val = TexCache.Load(text, name, linear, like);
		if ((Object)(object)val != (Object)null)
		{
			winterTex.Add(((Object)val).GetInstanceID());
			made.Add(val);
			return val;
		}
		(Color32[], int, int) tuple = build();
		return Make(name, tuple.Item1, tuple.Item2, tuple.Item3, like, linear, text);
	}

	internal static IEnumerator CachedCo(string id, string name, Texture like, bool linear, Func<(Color32[] px, int w, int h)> mainPart, Func<Color32[], Color32[]> cpuPart, Action<Texture> done)
	{
		string key = TexCache.Key(id);
		Texture2D val = TexCache.Load(key, name, linear, like);
		if ((Object)(object)val != (Object)null)
		{
			winterTex.Add(((Object)val).GetInstanceID());
			made.Add(val);
			done((Texture)(object)val);
			yield break;
		}
		(Color32[] px, int w, int h) src = mainPart();
		Task<Color32[]> task = Task.Run(() => cpuPart(src.px));
		while (!task.IsCompleted)
		{
			yield return null;
		}
		if (task.Exception != null)
		{
			WinterPlugin.R("!! " + name + ": " + task.Exception.InnerException?.Message);
			done(null);
		}
		else
		{
			done((Texture)(object)Make(name, task.Result, src.w, src.h, like, linear, key));
			yield return null;
		}
	}

	private static void DumpTex(Texture src, string name)
	{
		//IL_007a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0081: Expected Obj, but got Unknown
		if (!WinterPlugin.Dump.Value)
		{
			return;
		}
		try
		{
			string text = Path.Combine(Paths.BepInExRootPath, "winter_dump");
			Directory.CreateDirectory(text);
			string path = Path.Combine(text, name + ".png");
			if (!File.Exists(path))
			{
				int num = Mathf.Min(512, src.width);
				int num2 = Mathf.Max(1, src.height * num / Mathf.Max(1, src.width));
				Color32[] pixels = Read(src, num, num2);
				Texture2D val = new Texture2D(num, num2, (TextureFormat)4, false);
				val.SetPixels32(pixels);
				val.Apply();
				File.WriteAllBytes(path, ImageConversion.EncodeToPNG(val));
				Object.Destroy((Object)(object)val);
			}
		}
		catch
		{
		}
	}

	private static IEnumerator ApplyCo()
	{
		Stopwatch sw = Stopwatch.StartNew();
		int mats = 0;
		int texs = 0;
		Material[] array = Resources.FindObjectsOfTypeAll<Material>();
		foreach (Material val in array)
		{
			if ((Object)(object)val == (Object)null || (Object)(object)val.shader == (Object)null)
			{
				continue;
			}
			string text = ((Object)val.shader).name ?? "";
			string text2 = ((Object)val).name ?? "";
			int num = 0;
			if (text.Contains("TerrainShader"))
			{
				num = 1;
			}
			else if (text.Contains("Airfield"))
			{
				num = 2;
			}
			else if (text.Contains("TreeShader"))
			{
				num = 4;
			}
			else if (text.Contains("GrassInstanced"))
			{
				num = 5;
			}
			else if (text2 == "Grass")
			{
				num = 6;
			}
			else if (text2 == "field" || text2.StartsWith("field_") || text2.StartsWith("fields"))
			{
				num = 7;
			}
			else if (text2.StartsWith("hedgerow"))
			{
				num = 8;
			}
			else
			{
				if (!WinterPlugin.RunwaySnow.Value)
				{
					goto IL_019f;
				}
				switch (text2)
				{
				case "runway1":
				case "asphalt":
				case "asphalt_dirtedge":
					break;
				default:
					goto IL_019f;
				}
				num = ((text2 == "asphalt_dirtedge") ? 12 : 11);
			}
			goto IL_01d7;
			IL_019f:
			if ((text2.StartsWith("EarthCover") || text2 == "Dirt" || text2.StartsWith("Dirt ")) && !text.Contains("Particle"))
			{
				num = 9;
			}
			goto IL_01d7;
			IL_01d7:
			if (num != 0 && processedMats.Add(((Object)val).GetInstanceID()))
			{
				if (num == 1 || num == 2 || num == 6 || num == 7)
				{
					growMats[val] = num;
				}
				mats++;
				int got = 0;
				yield return Safe(ProcessCo(val, num, (int c) =>
				{
					got = c;
				}), "material " + text2);
				texs += got;
			}
		}
		Status = $"done: {mats} materials, {texs} textures, {(float)sw.ElapsedMilliseconds / 1000f:F1} s";
		WinterPlugin.R($"winter applied: {mats} materials, {texs} textures in {sw.ElapsedMilliseconds} ms");
		WinterPlugin.Log.LogInfo((object)$"Winter: {mats} materials, {texs} textures in {sw.ElapsedMilliseconds} ms");
	}

	internal static bool Ground(Material m)
	{
		if ((Object)(object)m == (Object)null || !processedMats.Add(((Object)m).GetInstanceID()))
		{
			return false;
		}
		try
		{
			Process(m, 10);
			string[] array = new string[5]
			{
				"  ground mesh material: ",
				((Object)m).name,
				" (",
				null,
				null
			};
			Shader shader = m.shader;
			array[3] = ((shader != null) ? ((Object)shader).name : null);
			array[4] = ")";
			WinterPlugin.R(string.Concat(array));
			return true;
		}
		catch (Exception ex)
		{
			WinterPlugin.R("!! ground " + ((Object)m).name + ": " + ex.Message);
			return false;
		}
	}

	internal static bool IsDone(Material m)
	{
		if ((Object)(object)m != (Object)null)
		{
			return processedMats.Contains(((Object)m).GetInstanceID());
		}
		return false;
	}

	private static int Process(Material m, int kind)
	{
		int n = 0;
		Drain(ProcessCo(m, kind, (int c) =>
		{
			n = c;
		}));
		return n;
	}

	internal static void Drain(IEnumerator it)
	{
		Stack<IEnumerator> val = new Stack<IEnumerator>();
		val.Push(it);
		while (val.Count > 0)
		{
			IEnumerator enumerator = val.Peek();
			if (!enumerator.MoveNext())
			{
				val.Pop();
			}
			else if (enumerator.Current is IEnumerator enumerator2)
			{
				val.Push(enumerator2);
			}
			else if (enumerator.Current is Task task)
			{
				task.Wait();
			}
		}
	}

	private static IEnumerator ProcessCo(Material m, int kind, Action<int> result)
	{
		int n = 0;
		string[] texturePropertyNames = m.GetTexturePropertyNames();
		if (kind == 4)
		{
			float value = WinterPlugin.TreeFrost.Value;
			Color c = Color.Lerp(new Color(0.8f, 0.85f, 0.8f), new Color(0.97f, 0.97f, 0.98f), value);
			SetC(m, "_BaseColor", c);
			SetC(m, "_ColorLush", c);
			SetC(m, "_ColorAltitude", c);
			SetC(m, "_HueVariation", new Color(0f, 0f, 0f, 0f));
			SetF(m, "_LushIntensity", 0f);
			SetF(m, "_AltitudeIntensity", 0f);
			SetF(m, "_AltIntensity", 0f);
		}
		switch (kind)
		{
		case 5:
			result(0);
			yield break;
		case 7:
		case 9:
		case 10:
			SetC(m, "_BaseColor", new Color(0.97f, 0.97f, 0.98f));
			SetC(m, "_Color", new Color(0.97f, 0.97f, 0.98f));
			break;
		}
		if (kind == 7 || kind == 10)
		{
			SetF(m, "_VertexColorize", 0f);
			m.DisableKeyword("_VERTEXCOLORIZE_ON");
			m.DisableKeyword("_VERTEXCOLORIZE");
			SetC(m, "_ColorFactor", Color.white);
		}
		if (kind == 9 || kind == 10)
		{
			SetF(m, "_DetailAlbedoMapScale", 0f);
			SetF(m, "_Metallic", 0f);
			SetF(m, "_Smoothness", 0.25f);
		}
		string[] array = texturePropertyNames;
		foreach (string p in array)
		{
			Texture t = m.GetTexture(p);
			if (originals.TryGetValue(m, out var value2) && value2.TryGetValue(p, out var value3))
			{
				t = value3;
			}
			if ((Object)(object)t == (Object)null || winterTex.Contains(((Object)t).GetInstanceID()))
			{
				continue;
			}
			string tn = (((Object)t).name ?? "").ToLowerInvariant();
			string pl = p.ToLowerInvariant();
			Texture val;
			if (done.TryGetValue(((Object)t).GetInstanceID(), out var value4))
			{
				val = value4;
			}
			else
			{
				Recipe r = Pick(kind, pl, tn);
				if (r == null)
				{
					continue;
				}
				DumpTex(t, kind switch
				{
					2 => "airfield_", 
					3 => "road_", 
					_ => "terrain_", 
				} + ((Object)t).name);
				Texture made = null;
				yield return r.RunCo(t, (Texture x) =>
				{
					made = x;
				});
				val = made;
				if ((Object)(object)val == (Object)null)
				{
					continue;
				}
				done[((Object)t).GetInstanceID()] = val;
				WinterPlugin.R($"  {((Object)m).name}.{p}: {((Object)t).name} {t.width}x{t.height} -> {r.name} {val.width}x{val.height}");
			}
			if (!originals.TryGetValue(m, out var value5))
			{
				value5 = (originals[m] = new Dictionary<string, Texture>());
			}
			if (!value5.ContainsKey(p))
			{
				value5[p] = t;
			}
			m.SetTexture(p, val);
			n++;
		}
		if (kind == 3 && m.HasProperty("_Smoothness"))
		{
			SetF(m, "_Smoothness", Mathf.Max(m.GetFloat("_Smoothness"), 0.55f));
		}
		result(n);
	}

	private static void Tint(Material m, string p, Color c)
	{
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (m.HasProperty(p))
		{
			m.SetColor(p, c);
		}
	}

	private static bool IsNormal(string pl, string tn)
	{
		if (!tn.EndsWith("_n") && !tn.Contains("normal") && !pl.Contains("normal"))
		{
			return pl.Contains("bump");
		}
		return true;
	}

	private static Recipe Pick(int kind, string pl, string tn)
	{
		if (kind == 4)
		{
			if (!pl.Contains("bump") && !pl.Contains("normal"))
			{
				return new Recipe
				{
					name = "tree",
					maxSize = 1024,
					fn = Tree
				};
			}
			return null;
		}
		if (IsNormal(pl, tn) || tn.Contains("splat") || tn.EndsWith("_m") || tn.EndsWith("_ao") || tn.Contains("angle") || pl.Contains("splat") || pl.Contains("depth"))
		{
			return null;
		}
		float num = WinterPlugin.SnowAmount.Value + CoverOffset;
		switch (kind)
		{
		case 1:
			if (pl.Contains("macro") || tn.Contains("basecolor"))
			{
				return new Recipe
				{
					name = "macro",
					maxSize = (int)WinterPlugin.MacroScale.Value,
					fn = Macro
				};
			}
			if (tn.StartsWith("fields"))
			{
				return Detail("fields", num * 0.85f, 2048);
			}
			if (tn.StartsWith("grassy"))
			{
				return Detail("grass", num * 1f, 2048);
			}
			if (tn.StartsWith("lush"))
			{
				return Detail("forest", num * 0.9f, 2048);
			}
			if (tn.StartsWith("rocky"))
			{
				return Detail("rock", num * 0.55f, 2048);
			}
			if (tn.StartsWith("sandy") || tn.StartsWith("dunes"))
			{
				return Detail("drift", num * 1.15f, 2048);
			}
			return Detail("generic", num, 2048);
		case 2:
			if (pl.Contains("grass") || pl.Contains("dirt"))
			{
				return Detail(pl.Contains("dirt") ? "drift" : "grass", num * 1.05f, 2048);
			}
			if (pl == "_basecolor")
			{
				return new Recipe
				{
					name = "airfield",
					maxSize = 4096,
					fn = Airfield
				};
			}
			return null;
		case 3:
			return new Recipe
			{
				name = "road",
				maxSize = 2048,
				fn = RoadV1
			};
		case 6:
			return Detail("grass", num, 2048);
		case 7:
			if (!pl.Contains("mask") && !tn.EndsWith("_c"))
			{
				return Detail("fields", num * 0.95f, 2048);
			}
			return null;
		case 8:
			return Detail("forest", num * 0.8f, 2048);
		case 11:
			switch (pl)
			{
			default:
				return null;
			case "_basecolor":
			case "_basemap":
			case "_maintex":
				return new Recipe
				{
					name = "runway",
					maxSize = 512,
					fn = Runway
				};
			}
		case 12:
			if (!(pl == "_basemap") && !(pl == "_maintex"))
			{
				return null;
			}
			return Detail("drift", num * 1.1f, 512);
		case 9:
			if (!(pl == "_basemap") && !(pl == "_maintex"))
			{
				return null;
			}
			return Detail("drift", num * 1.2f, 1024);
		case 10:
			switch (pl)
			{
			default:
				return null;
			case "_basemap":
			case "_maintex":
			case "_basecolormap":
			case "_albedo":
				return Detail("fields", num * 0.95f, 2048);
			}
		default:
			return null;
		}
	}

	private static float Hash(int x, int y, int s)
	{
		int num = x * 374761393 + y * 668265263 + s * 1442695041;
		int num2 = (num ^ (num >>> 13)) * 1274126177;
		return (float)(uint)((num2 ^ (num2 >>> 16)) & 0xFFFFFF) / 16777215f;
	}

	private static float Noise(float x, float y, int period, int seed)
	{
		int num = Mathf.FloorToInt(x);
		int num2 = Mathf.FloorToInt(y);
		float num3 = x - (float)num;
		float num4 = y - (float)num2;
		num3 = num3 * num3 * (3f - 2f * num3);
		num4 = num4 * num4 * (3f - 2f * num4);
		int v = num + 1;
		int v2 = num2 + 1;
		float num5 = Hash(Px(num), Px(num2), seed);
		float num6 = Hash(Px(v), Px(num2), seed);
		float num7 = Hash(Px(num), Px(v2), seed);
		float num8 = Hash(Px(v), Px(v2), seed);
		return Mathf.Lerp(Mathf.Lerp(num5, num6, num3), Mathf.Lerp(num7, num8, num3), num4);
		int Px(int num9)
		{
			return (num9 % period + period) % period;
		}
	}

	private static float Fbm(int px, int py, int w, int h, int baseCells, int seed)
	{
		float num = 0f;
		float num2 = 0.5f;
		float num3 = 0f;
		int num4 = baseCells;
		for (int i = 0; i < 4; i++)
		{
			num += num2 * Noise((float)px * (float)num4 / (float)w, (float)py * (float)num4 / (float)h, num4, seed + i);
			num3 += num2;
			num2 *= 0.5f;
			num4 *= 2;
		}
		return num / num3;
	}

	private static float Lum(Color32 c)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		return (0.3f * (float)(int)c.r + 0.59f * (float)(int)c.g + 0.11f * (float)(int)c.b) / 255f;
	}

	private static float SmoothStep(float a, float b, float x)
	{
		float num = Mathf.Clamp01((x - a) / (b - a));
		return num * num * (3f - 2f * num);
	}

	private static Recipe Detail(string type, float cover, int max)
	{
		return new Recipe
		{
			name = "snow_" + type,
			maxSize = max,
			fn = (Color32[] px, int w, int h) => SnowDetail(px, w, h, type, cover)
		};
	}

	private static Color32[] SnowDetail(Color32[] px, int w, int h, string type, float cover)
	{
		//IL_004b: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bf: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ca: Unknown result type (might be due to invalid IL or missing references)
		//IL_00df: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ea: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ff: Unknown result type (might be due to invalid IL or missing references)
		//IL_0113: Unknown result type (might be due to invalid IL or missing references)
		//IL_0119: Unknown result type (might be due to invalid IL or missing references)
		//IL_011e: Unknown result type (might be due to invalid IL or missing references)
		double mean = 0.0;
		for (int i = 0; i < px.Length; i += 7)
		{
			mean += Lum(px[i]);
		}
		mean = Math.Max(0.02, mean / ((double)px.Length / 7.0));
		float value = WinterPlugin.SnowBrightness.Value;
		float value2 = WinterPlugin.MudAmount.Value;
		Color snowCol = new Color(0.93f, 0.95f, 0.98f) * value;
		Color shadow = new Color(0.72f, 0.78f, 0.88f) * value;
		Color mudCol = Color.Lerp(new Color(0.36f, 0.31f, 0.25f), new Color(0.16f, 0.13f, 0.1f), value2);
		int cells = ((type == "rock") ? 6 : 8);
		Color32[] o = new Color32[px.Length];
		Parallel.For(0, h, (int y) =>
		{
			//IL_0019: Unknown result type (might be due to invalid IL or missing references)
			//IL_001e: Unknown result type (might be due to invalid IL or missing references)
			//IL_001f: Unknown result type (might be due to invalid IL or missing references)
			//IL_01bb: Unknown result type (might be due to invalid IL or missing references)
			//IL_01c1: Unknown result type (might be due to invalid IL or missing references)
			//IL_01d7: Unknown result type (might be due to invalid IL or missing references)
			//IL_01de: Unknown result type (might be due to invalid IL or missing references)
			//IL_01e9: Unknown result type (might be due to invalid IL or missing references)
			//IL_01ee: Unknown result type (might be due to invalid IL or missing references)
			//IL_01f3: Unknown result type (might be due to invalid IL or missing references)
			//IL_01f7: Unknown result type (might be due to invalid IL or missing references)
			//IL_0204: Unknown result type (might be due to invalid IL or missing references)
			//IL_0211: Unknown result type (might be due to invalid IL or missing references)
			//IL_021e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0223: Unknown result type (might be due to invalid IL or missing references)
			//IL_022c: Unknown result type (might be due to invalid IL or missing references)
			//IL_023f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0244: Unknown result type (might be due to invalid IL or missing references)
			//IL_024b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0255: Unknown result type (might be due to invalid IL or missing references)
			//IL_025a: Unknown result type (might be due to invalid IL or missing references)
			//IL_0291: Unknown result type (might be due to invalid IL or missing references)
			//IL_0293: Unknown result type (might be due to invalid IL or missing references)
			//IL_0297: Unknown result type (might be due to invalid IL or missing references)
			//IL_029c: Unknown result type (might be due to invalid IL or missing references)
			//IL_02a5: Unknown result type (might be due to invalid IL or missing references)
			//IL_02b8: Unknown result type (might be due to invalid IL or missing references)
			//IL_02cb: Unknown result type (might be due to invalid IL or missing references)
			//IL_02de: Unknown result type (might be due to invalid IL or missing references)
			//IL_02e4: Unknown result type (might be due to invalid IL or missing references)
			//IL_02e9: Unknown result type (might be due to invalid IL or missing references)
			//IL_0274: Unknown result type (might be due to invalid IL or missing references)
			//IL_027e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0283: Unknown result type (might be due to invalid IL or missing references)
			//IL_028a: Unknown result type (might be due to invalid IL or missing references)
			//IL_028f: Unknown result type (might be due to invalid IL or missing references)
			for (int j = 0; j < w; j++)
			{
				int num = y * w + j;
				Color32 val = px[num];
				float num2 = Lum(val) / (float)mean;
				float num3 = Fbm(j, y, w, h, cells, 11);
				float num4 = ((Hash(j, y, 7) > 0.996f) ? 0.06f : 0f);
				float num5 = type switch
				{
					"fields" => SmoothStep(0.55f, 1.05f, num2 * 0.75f + num3 * 0.5f + (cover - 0.75f)), 
					"rock" => SmoothStep(0.85f, 1.35f, num2 * 0.8f + num3 * 0.6f + (cover - 0.5f)), 
					"forest" => SmoothStep(0.45f, 0.95f, num2 * 0.55f + num3 * 0.55f + (cover - 0.75f)), 
					"drift" => SmoothStep(0.15f, 0.55f, num3 * 0.9f + (cover - 0.8f)), 
					_ => SmoothStep(0.35f, 0.85f, num2 * 0.45f + num3 * 0.6f + (cover - 0.8f)), 
				};
				float num6 = Mathf.Clamp(0.82f + 0.18f * num2, 0.7f, 1.05f);
				Color val2 = Color.Lerp(shadow, snowCol, SmoothStep(0.2f, 0.8f, num3)) * num6 + new Color(num4, num4, num4);
				Color val3 = new Color((float)(int)val.r / 255f, (float)(int)val.g / 255f, (float)(int)val.b / 255f);
				float num7 = Lum(val);
				Color val4 = Color.Lerp(mudCol * (0.6f + 0.8f * num7), val3 * 0.55f, 0.25f);
				if (type == "rock")
				{
					val4 = Color.Lerp(new Color(num7, num7, num7) * 0.75f, val3, 0.35f);
				}
				Color val5 = Color.Lerp(val4, val2, num5);
				o[num] = new Color32((byte)(Mathf.Clamp01(val5.r) * 255f), (byte)(Mathf.Clamp01(val5.g) * 255f), (byte)(Mathf.Clamp01(val5.b) * 255f), val.a);
			}
		});
		return o;
	}

	private static Color32[] Macro(Color32[] px, int w, int h)
	{
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		//IL_003c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		//IL_0056: Unknown result type (might be due to invalid IL or missing references)
		//IL_005b: Unknown result type (might be due to invalid IL or missing references)
		float value = WinterPlugin.SnowBrightness.Value;
		Color snow = new Color(0.9f, 0.92f, 0.95f) * value;
		Color forest = new Color(0.3f, 0.33f, 0.31f);
		Color32[] o = new Color32[px.Length];
		Parallel.For(0, h, (int y) =>
		{
			//IL_0019: Unknown result type (might be due to invalid IL or missing references)
			//IL_001e: Unknown result type (might be due to invalid IL or missing references)
			//IL_001f: Unknown result type (might be due to invalid IL or missing references)
			//IL_002d: Unknown result type (might be due to invalid IL or missing references)
			//IL_003c: Unknown result type (might be due to invalid IL or missing references)
			//IL_00da: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ed: Unknown result type (might be due to invalid IL or missing references)
			//IL_0100: Unknown result type (might be due to invalid IL or missing references)
			//IL_0106: Unknown result type (might be due to invalid IL or missing references)
			//IL_0119: Unknown result type (might be due to invalid IL or missing references)
			//IL_0126: Unknown result type (might be due to invalid IL or missing references)
			//IL_012b: Unknown result type (might be due to invalid IL or missing references)
			//IL_012d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0135: Unknown result type (might be due to invalid IL or missing references)
			//IL_013f: Unknown result type (might be due to invalid IL or missing references)
			//IL_014c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0151: Unknown result type (might be due to invalid IL or missing references)
			//IL_0153: Unknown result type (might be due to invalid IL or missing references)
			//IL_015a: Unknown result type (might be due to invalid IL or missing references)
			//IL_0161: Unknown result type (might be due to invalid IL or missing references)
			//IL_0166: Unknown result type (might be due to invalid IL or missing references)
			//IL_016f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0182: Unknown result type (might be due to invalid IL or missing references)
			//IL_0195: Unknown result type (might be due to invalid IL or missing references)
			//IL_01a8: Unknown result type (might be due to invalid IL or missing references)
			//IL_01ae: Unknown result type (might be due to invalid IL or missing references)
			//IL_01b3: Unknown result type (might be due to invalid IL or missing references)
			for (int i = 0; i < w; i++)
			{
				int num = y * w + i;
				Color32 val = px[num];
				float num2 = (float)(int)val.r / 255f;
				float num3 = (float)(int)val.g / 255f;
				float num4 = (float)(int)val.b / 255f;
				float num5 = 0.3f * num2 + 0.59f * num3 + 0.11f * num4;
				float num6 = Mathf.Clamp01((num4 - Mathf.Max(num2, num3)) * 6f);
				float num7 = Mathf.Clamp01((num3 - (num2 + num4) * 0.5f) * 5f) * Mathf.Clamp01((0.45f - num5) * 4f);
				float num8 = Mathf.Clamp01((0.22f - num5) * 4f);
				float num9 = Fbm(i, y, w, h, 64, 3);
				Color val2 = Color.Lerp(snow * (0.9f + 0.1f * num9) * (0.92f + 0.16f * num5), forest * (0.8f + 0.5f * num5), num7 * 0.75f);
				val2 = Color.Lerp(val2, new Color(num5, num5, num5) * 0.9f, num8 * 0.5f);
				val2 = Color.Lerp(val2, new Color(num2, num3, num4), num6);
				o[num] = new Color32((byte)(Mathf.Clamp01(val2.r) * 255f), (byte)(Mathf.Clamp01(val2.g) * 255f), (byte)(Mathf.Clamp01(val2.b) * 255f), val.a);
			}
		});
		return o;
	}

	private static Color32[] Road(Color32[] px, int w, int h, int type)
	{
		//IL_0052: Unknown result type (might be due to invalid IL or missing references)
		//IL_005d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0062: Unknown result type (might be due to invalid IL or missing references)
		float bright = WinterPlugin.SnowBrightness.Value;
		float snowy = WinterPlugin.SnowAmount.Value;
		Color snow = new Color(0.9f, 0.92f, 0.95f) * bright;
		Color32[] o = new Color32[px.Length];
		Parallel.For(0, h, (int y) =>
		{
			//IL_0048: Unknown result type (might be due to invalid IL or missing references)
			//IL_004d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0060: Unknown result type (might be due to invalid IL or missing references)
			//IL_006a: Unknown result type (might be due to invalid IL or missing references)
			//IL_0077: Unknown result type (might be due to invalid IL or missing references)
			//IL_0084: Unknown result type (might be due to invalid IL or missing references)
			//IL_0091: Unknown result type (might be due to invalid IL or missing references)
			//IL_019b: Unknown result type (might be due to invalid IL or missing references)
			//IL_01a0: Unknown result type (might be due to invalid IL or missing references)
			//IL_01a7: Unknown result type (might be due to invalid IL or missing references)
			//IL_01b1: Unknown result type (might be due to invalid IL or missing references)
			//IL_01b6: Unknown result type (might be due to invalid IL or missing references)
			//IL_01c7: Unknown result type (might be due to invalid IL or missing references)
			//IL_01cd: Unknown result type (might be due to invalid IL or missing references)
			//IL_01d4: Unknown result type (might be due to invalid IL or missing references)
			//IL_01e7: Unknown result type (might be due to invalid IL or missing references)
			//IL_01ec: Unknown result type (might be due to invalid IL or missing references)
			//IL_01ff: Unknown result type (might be due to invalid IL or missing references)
			//IL_0204: Unknown result type (might be due to invalid IL or missing references)
			//IL_0206: Unknown result type (might be due to invalid IL or missing references)
			//IL_0209: Unknown result type (might be due to invalid IL or missing references)
			//IL_0210: Unknown result type (might be due to invalid IL or missing references)
			//IL_0215: Unknown result type (might be due to invalid IL or missing references)
			//IL_0480: Unknown result type (might be due to invalid IL or missing references)
			//IL_0493: Unknown result type (might be due to invalid IL or missing references)
			//IL_04a6: Unknown result type (might be due to invalid IL or missing references)
			//IL_04b9: Unknown result type (might be due to invalid IL or missing references)
			//IL_04bf: Unknown result type (might be due to invalid IL or missing references)
			//IL_04c4: Unknown result type (might be due to invalid IL or missing references)
			//IL_0283: Unknown result type (might be due to invalid IL or missing references)
			//IL_029a: Unknown result type (might be due to invalid IL or missing references)
			//IL_02e5: Unknown result type (might be due to invalid IL or missing references)
			//IL_02f9: Unknown result type (might be due to invalid IL or missing references)
			//IL_0300: Unknown result type (might be due to invalid IL or missing references)
			//IL_030b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0310: Unknown result type (might be due to invalid IL or missing references)
			//IL_0321: Unknown result type (might be due to invalid IL or missing references)
			//IL_0327: Unknown result type (might be due to invalid IL or missing references)
			//IL_032e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0333: Unknown result type (might be due to invalid IL or missing references)
			//IL_0398: Unknown result type (might be due to invalid IL or missing references)
			//IL_039c: Unknown result type (might be due to invalid IL or missing references)
			//IL_03a1: Unknown result type (might be due to invalid IL or missing references)
			//IL_03a3: Unknown result type (might be due to invalid IL or missing references)
			//IL_03a5: Unknown result type (might be due to invalid IL or missing references)
			//IL_03a9: Unknown result type (might be due to invalid IL or missing references)
			//IL_03ae: Unknown result type (might be due to invalid IL or missing references)
			//IL_03f0: Unknown result type (might be due to invalid IL or missing references)
			//IL_0401: Unknown result type (might be due to invalid IL or missing references)
			//IL_0408: Unknown result type (might be due to invalid IL or missing references)
			//IL_040d: Unknown result type (might be due to invalid IL or missing references)
			//IL_044a: Unknown result type (might be due to invalid IL or missing references)
			//IL_044d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0460: Unknown result type (might be due to invalid IL or missing references)
			//IL_0472: Unknown result type (might be due to invalid IL or missing references)
			//IL_0477: Unknown result type (might be due to invalid IL or missing references)
			//IL_0418: Unknown result type (might be due to invalid IL or missing references)
			//IL_041a: Unknown result type (might be due to invalid IL or missing references)
			//IL_0421: Unknown result type (might be due to invalid IL or missing references)
			//IL_0443: Unknown result type (might be due to invalid IL or missing references)
			//IL_0448: Unknown result type (might be due to invalid IL or missing references)
			float num = Fbm(0, y, w, h, 3, 31);
			Fbm(0, y, w, h, 9, 32);
			for (int i = 0; i < w; i++)
			{
				int num2 = y * w + i;
				Color32 val = px[num2];
				float num3 = ((float)i + 0.5f) / (float)w;
				float num4 = Lum(val);
				Color val2 = new Color((float)(int)val.r / 255f, (float)(int)val.g / 255f, (float)(int)val.b / 255f);
				float num5 = Fbm(i, y, w, h, 6, 21);
				float num6 = Fbm(i, y, w, h, 24, 22);
				float num7 = Mathf.Max(SmoothStep(0.11f, 0f, num3), SmoothStep(0.89f, 1f, num3));
				num7 = Mathf.Clamp01(num7 + (num5 - 0.5f) * 0.6f * num7);
				Color val4;
				if (type == 2)
				{
					float num8 = num3;
					float num9 = Mathf.Max(Mathf.Exp(0f - Mathf.Pow((num8 - 0.33f) / 0.06f, 2f)), Mathf.Exp(0f - Mathf.Pow((num8 - 0.67f) / 0.06f, 2f)));
					float num10 = SmoothStep(0.25f, 0.7f, num5 * 0.7f + num * 0.6f + (snowy - 0.6f));
					Color val3 = Color.Lerp(new Color(0.28f, 0.22f, 0.17f), val2 * 0.6f, 0.4f);
					val4 = Color.Lerp(Color.Lerp(new Color(0.75f, 0.74f, 0.72f), snow, num6) * (0.9f + 0.1f * num5), val3, num9 * (1f - num10 * 0.6f));
					val4 = Color.Lerp(val4, snow, num7);
				}
				else
				{
					float num11 = Mathf.Repeat(num3 * ((type == 1) ? 3f : 2f), 1f);
					float num12 = Mathf.Max(Mathf.Exp(0f - Mathf.Pow((num11 - 0.3f) / 0.08f, 2f)), Mathf.Exp(0f - Mathf.Pow((num11 - 0.7f) / 0.08f, 2f)));
					Color val5 = val2 * ((type == 1) ? 0.78f : 0.7f);
					float num13 = Mathf.Clamp01(num * 1.4f - 0.2f + (snowy - 0.85f) + ((type == 1) ? (-0.35f) : 0f));
					Color val6 = Color.Lerp(new Color(0.52f, 0.52f, 0.54f), new Color(0.76f, 0.78f, 0.8f), num6) * bright;
					Color val7 = Color.Lerp(new Color(0.8f, 0.8f, 0.82f), snow, num6);
					float num14 = Mathf.Clamp01((1f - num12) * SmoothStep(0.3f, 0.7f, num5 + num13 * 0.5f) * (0.4f + num13));
					float num15 = Mathf.Clamp01(SmoothStep(0.65f, 0.95f, num13 + num5 * 0.3f) * (1f - num12 * 0.7f));
					val4 = Color.Lerp(val5, val6, num14);
					val4 = Color.Lerp(val4, val7, num15);
					if (type == 1)
					{
						float num16 = SmoothStep(0.55f, 0.85f, Fbm(i, y, w, h, 12, 33)) * (1f - num12) * 0.5f;
						val4 = Color.Lerp(val4, new Color(0.62f, 0.62f, 0.63f), num16);
					}
					if (num4 > 0.55f)
					{
						val4 = Color.Lerp(val4, val2 * 0.85f, 0.5f * (1f - num15) * (1f - num14 * 0.6f));
					}
					val4 = Color.Lerp(val4, snow * (0.92f + 0.08f * num6), Mathf.Clamp01(num7 * 1.3f));
				}
				o[num2] = new Color32((byte)(Mathf.Clamp01(val4.r) * 255f), (byte)(Mathf.Clamp01(val4.g) * 255f), (byte)(Mathf.Clamp01(val4.b) * 255f), val.a);
			}
		});
		return o;
	}

	private static Color32[] RoadV1(Color32[] px, int w, int h)
	{
		float bright = WinterPlugin.SnowBrightness.Value;
		Color32[] o = new Color32[px.Length];
		Parallel.For(0, h, (int y) =>
		{
			//IL_0019: Unknown result type (might be due to invalid IL or missing references)
			//IL_001e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0030: Unknown result type (might be due to invalid IL or missing references)
			//IL_0038: Unknown result type (might be due to invalid IL or missing references)
			//IL_0045: Unknown result type (might be due to invalid IL or missing references)
			//IL_0052: Unknown result type (might be due to invalid IL or missing references)
			//IL_005f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0112: Unknown result type (might be due to invalid IL or missing references)
			//IL_0119: Unknown result type (might be due to invalid IL or missing references)
			//IL_012d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0141: Unknown result type (might be due to invalid IL or missing references)
			//IL_0148: Unknown result type (might be due to invalid IL or missing references)
			//IL_0153: Unknown result type (might be due to invalid IL or missing references)
			//IL_0158: Unknown result type (might be due to invalid IL or missing references)
			//IL_0181: Unknown result type (might be due to invalid IL or missing references)
			//IL_0185: Unknown result type (might be due to invalid IL or missing references)
			//IL_018a: Unknown result type (might be due to invalid IL or missing references)
			//IL_018c: Unknown result type (might be due to invalid IL or missing references)
			//IL_019d: Unknown result type (might be due to invalid IL or missing references)
			//IL_01a8: Unknown result type (might be due to invalid IL or missing references)
			//IL_01bb: Unknown result type (might be due to invalid IL or missing references)
			//IL_01cd: Unknown result type (might be due to invalid IL or missing references)
			//IL_01d2: Unknown result type (might be due to invalid IL or missing references)
			//IL_0205: Unknown result type (might be due to invalid IL or missing references)
			//IL_0218: Unknown result type (might be due to invalid IL or missing references)
			//IL_022b: Unknown result type (might be due to invalid IL or missing references)
			//IL_023e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0244: Unknown result type (might be due to invalid IL or missing references)
			//IL_0249: Unknown result type (might be due to invalid IL or missing references)
			//IL_01db: Unknown result type (might be due to invalid IL or missing references)
			//IL_01dd: Unknown result type (might be due to invalid IL or missing references)
			//IL_01e4: Unknown result type (might be due to invalid IL or missing references)
			//IL_01f7: Unknown result type (might be due to invalid IL or missing references)
			//IL_01fc: Unknown result type (might be due to invalid IL or missing references)
			for (int i = 0; i < w; i++)
			{
				int num = y * w + i;
				Color32 val = px[num];
				float num2 = ((float)i + 0.5f) / (float)w;
				float num3 = Lum(val);
				Color val2 = new Color((float)(int)val.r / 255f, (float)(int)val.g / 255f, (float)(int)val.b / 255f);
				float x = Fbm(i, y, w, h, 4, 21);
				float num4 = Fbm(i, y, w, h, 16, 22);
				float num5 = Mathf.Max(SmoothStep(0.1f, 0f, num2), SmoothStep(0.9f, 1f, num2));
				float num6 = Mathf.Repeat(num2 * 2f, 1f);
				float num7 = Mathf.Max(Mathf.Exp(0f - Mathf.Pow((num6 - 0.3f) / 0.07f, 2f)), Mathf.Exp(0f - Mathf.Pow((num6 - 0.7f) / 0.07f, 2f)));
				Color val3 = val2 * 0.72f;
				Color val4 = Color.Lerp(new Color(0.55f, 0.55f, 0.57f), new Color(0.78f, 0.8f, 0.83f), num4) * bright;
				float num8 = Mathf.Clamp01((1f - num7) * SmoothStep(0.35f, 0.7f, x) * 0.8f);
				Color val5 = Color.Lerp(val3, val4, num8);
				val5 = Color.Lerp(val5, new Color(0.9f, 0.92f, 0.95f) * bright * (0.92f + 0.08f * num4), Mathf.Clamp01(num5 * 1.3f));
				if (num3 > 0.6f)
				{
					val5 = Color.Lerp(val5, val2 * 0.85f, 0.45f * (1f - num8));
				}
				o[num] = new Color32((byte)(Mathf.Clamp01(val5.r) * 255f), (byte)(Mathf.Clamp01(val5.g) * 255f), (byte)(Mathf.Clamp01(val5.b) * 255f), val.a);
			}
		});
		return o;
	}

	private static Color32[] RoadDetail(Color32[] px, int w, int h)
	{
		Color32[] o = new Color32[px.Length];
		Parallel.For(0, h, (int y) =>
		{
			//IL_0019: Unknown result type (might be due to invalid IL or missing references)
			//IL_001e: Unknown result type (might be due to invalid IL or missing references)
			//IL_001f: Unknown result type (might be due to invalid IL or missing references)
			//IL_002c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0039: Unknown result type (might be due to invalid IL or missing references)
			//IL_0046: Unknown result type (might be due to invalid IL or missing references)
			//IL_007c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0090: Unknown result type (might be due to invalid IL or missing references)
			//IL_0096: Unknown result type (might be due to invalid IL or missing references)
			//IL_009b: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a4: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b7: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ca: Unknown result type (might be due to invalid IL or missing references)
			//IL_00dd: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e3: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e8: Unknown result type (might be due to invalid IL or missing references)
			for (int i = 0; i < w; i++)
			{
				int num = y * w + i;
				Color32 val = px[num];
				Color val2 = new Color((float)(int)val.r / 255f, (float)(int)val.g / 255f, (float)(int)val.b / 255f);
				float num2 = SmoothStep(0.55f, 0.8f, Fbm(i, y, w, h, 8, 41)) * 0.35f;
				Color val3 = Color.Lerp(val2 * 0.85f, new Color(0.7f, 0.7f, 0.71f), num2);
				o[num] = new Color32((byte)(Mathf.Clamp01(val3.r) * 255f), (byte)(Mathf.Clamp01(val3.g) * 255f), (byte)(Mathf.Clamp01(val3.b) * 255f), val.a);
			}
		});
		return o;
	}

	private static Color32[] Tree(Color32[] px, int w, int h)
	{
		float frost = WinterPlugin.TreeFrost.Value;
		float bright = WinterPlugin.SnowBrightness.Value;
		Color32[] o = new Color32[px.Length];
		Parallel.For(0, h, (int y) =>
		{
			//IL_0024: Unknown result type (might be due to invalid IL or missing references)
			//IL_0029: Unknown result type (might be due to invalid IL or missing references)
			//IL_002a: Unknown result type (might be due to invalid IL or missing references)
			//IL_0039: Unknown result type (might be due to invalid IL or missing references)
			//IL_0048: Unknown result type (might be due to invalid IL or missing references)
			//IL_009c: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b5: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b6: Unknown result type (might be due to invalid IL or missing references)
			//IL_0142: Unknown result type (might be due to invalid IL or missing references)
			//IL_0155: Unknown result type (might be due to invalid IL or missing references)
			//IL_0169: Unknown result type (might be due to invalid IL or missing references)
			//IL_0174: Unknown result type (might be due to invalid IL or missing references)
			//IL_0187: Unknown result type (might be due to invalid IL or missing references)
			//IL_018c: Unknown result type (might be due to invalid IL or missing references)
			//IL_018e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0192: Unknown result type (might be due to invalid IL or missing references)
			//IL_0197: Unknown result type (might be due to invalid IL or missing references)
			//IL_019f: Unknown result type (might be due to invalid IL or missing references)
			//IL_01a4: Unknown result type (might be due to invalid IL or missing references)
			//IL_01a8: Unknown result type (might be due to invalid IL or missing references)
			//IL_01ad: Unknown result type (might be due to invalid IL or missing references)
			//IL_01af: Unknown result type (might be due to invalid IL or missing references)
			//IL_01d6: Unknown result type (might be due to invalid IL or missing references)
			//IL_01e9: Unknown result type (might be due to invalid IL or missing references)
			//IL_01fc: Unknown result type (might be due to invalid IL or missing references)
			//IL_0211: Unknown result type (might be due to invalid IL or missing references)
			//IL_0216: Unknown result type (might be due to invalid IL or missing references)
			float num = (float)y / (float)h;
			for (int i = 0; i < w; i++)
			{
				int num2 = y * w + i;
				Color32 val = px[num2];
				float num3 = (float)(int)val.r / 255f;
				float num4 = (float)(int)val.g / 255f;
				float num5 = (float)(int)val.b / 255f;
				float num6 = 0.3f * num3 + 0.59f * num4 + 0.11f * num5;
				float num7 = Mathf.Clamp01((num4 - num5) * 8f) * Mathf.Clamp01((num4 - num3 * 0.75f) * 10f);
				if (val.a < 8 || num7 < 0.05f)
				{
					o[num2] = val;
				}
				else
				{
					float num8 = Fbm(i, y, w, h, 24, 51);
					float num9 = SmoothStep(0.32f, 0.5f, num8 + num6 * 0.25f);
					float num10 = SmoothStep(0.35f, 0.65f, num6 * 1.4f + (Hash(i, y, 9) - 0.5f) * 0.3f + num * 0.15f) * frost;
					Color val2 = new Color(0.25f, 0.24f, 0.23f) * (0.7f + 0.8f * num6);
					Color val3 = new Color(0.93f, 0.95f, 0.98f) * bright * (0.85f + 0.2f * num6);
					Color val4 = Color.Lerp(val2, val3, num10);
					val4 = Color.Lerp(new Color(num3, num4, num5), val4, num7);
					byte b = (byte)((float)(int)val.a * Mathf.Lerp(1f, num9, num7 * frost));
					o[num2] = new Color32((byte)(Mathf.Clamp01(val4.r) * 255f), (byte)(Mathf.Clamp01(val4.g) * 255f), (byte)(Mathf.Clamp01(val4.b) * 255f), b);
				}
			}
		});
		return o;
	}

	private static Color32[] NormalBoost(Color32[] px, int w, int h)
	{
		float k = 1f + WinterPlugin.SnowVolume.Value * 0.8f;
		float drift = WinterPlugin.SnowVolume.Value * 0.35f;
		double num = 0.0;
		double num2 = 0.0;
		for (int i = 0; i < px.Length; i += 11)
		{
			num += (double)(int)px[i].r;
			num2 += (double)(int)px[i].b;
		}
		bool nm = num / ((double)px.Length / 11.0) > 230.0 && num2 / ((double)px.Length / 11.0) > 200.0;
		float[] hgt = new float[w * h];
		Parallel.For(0, h, (int y) =>
		{
			for (int j = 0; j < w; j++)
			{
				hgt[y * w + j] = Fbm(j, y, w, h, 5, 61) * 0.7f + Fbm(j, y, w, h, 13, 62) * 0.3f;
			}
		});
		Color32[] o = new Color32[px.Length];
		Parallel.For(0, h, (int y) =>
		{
			//IL_0019: Unknown result type (might be due to invalid IL or missing references)
			//IL_001e: Unknown result type (might be due to invalid IL or missing references)
			//IL_002f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0027: Unknown result type (might be due to invalid IL or missing references)
			//IL_0043: Unknown result type (might be due to invalid IL or missing references)
			//IL_01e7: Unknown result type (might be due to invalid IL or missing references)
			//IL_01d2: Unknown result type (might be due to invalid IL or missing references)
			//IL_01ec: Unknown result type (might be due to invalid IL or missing references)
			for (int j = 0; j < w; j++)
			{
				int num3 = y * w + j;
				Color32 val = px[num3];
				float num4 = (float)(int)(nm ? val.a : val.r) / 127.5f - 1f;
				float num5 = (float)(int)val.g / 127.5f - 1f;
				float num6 = hgt[y * w + (j + 1) % w] - hgt[y * w + (j - 1 + w) % w];
				float num7 = hgt[(y + 1) % h * w + j] - hgt[(y - 1 + h) % h * w + j];
				num4 = num4 * k - num6 * drift * (float)w / 64f;
				num5 = num5 * k - num7 * drift * (float)h / 64f;
				float num8 = num4 * num4 + num5 * num5;
				if (num8 > 0.95f)
				{
					float num9 = Mathf.Sqrt(0.95f / num8);
					num4 *= num9;
					num5 *= num9;
					num8 = 0.95f;
				}
				float num10 = Mathf.Sqrt(1f - num8);
				byte b = (byte)Mathf.Clamp((num4 + 1f) * 127.5f, 0f, 255f);
				byte b2 = (byte)Mathf.Clamp((num5 + 1f) * 127.5f, 0f, 255f);
				byte b3 = (byte)Mathf.Clamp((num10 + 1f) * 127.5f, 0f, 255f);
				o[num3] = (nm ? new Color32(byte.MaxValue, b2, byte.MaxValue, b) : new Color32(b, b2, b3, byte.MaxValue));
			}
		});
		return o;
	}

	private static Color32[] Runway(Color32[] px, int w, int h)
	{
		float bright = WinterPlugin.SnowBrightness.Value;
		Color32[] o = new Color32[px.Length];
		Parallel.For(0, h, (int y) =>
		{
			//IL_0024: Unknown result type (might be due to invalid IL or missing references)
			//IL_0029: Unknown result type (might be due to invalid IL or missing references)
			//IL_016c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0179: Unknown result type (might be due to invalid IL or missing references)
			//IL_0186: Unknown result type (might be due to invalid IL or missing references)
			//IL_0193: Unknown result type (might be due to invalid IL or missing references)
			//IL_019d: Unknown result type (might be due to invalid IL or missing references)
			//IL_01aa: Unknown result type (might be due to invalid IL or missing references)
			//IL_01b8: Unknown result type (might be due to invalid IL or missing references)
			//IL_01d4: Unknown result type (might be due to invalid IL or missing references)
			//IL_01e9: Unknown result type (might be due to invalid IL or missing references)
			//IL_01fd: Unknown result type (might be due to invalid IL or missing references)
			//IL_0211: Unknown result type (might be due to invalid IL or missing references)
			//IL_0218: Unknown result type (might be due to invalid IL or missing references)
			//IL_0223: Unknown result type (might be due to invalid IL or missing references)
			//IL_0236: Unknown result type (might be due to invalid IL or missing references)
			//IL_023b: Unknown result type (might be due to invalid IL or missing references)
			//IL_023d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0241: Unknown result type (might be due to invalid IL or missing references)
			//IL_0246: Unknown result type (might be due to invalid IL or missing references)
			//IL_024f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0262: Unknown result type (might be due to invalid IL or missing references)
			//IL_0275: Unknown result type (might be due to invalid IL or missing references)
			//IL_0288: Unknown result type (might be due to invalid IL or missing references)
			//IL_028e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0293: Unknown result type (might be due to invalid IL or missing references)
			float num = (float)y / (float)h;
			for (int i = 0; i < w; i++)
			{
				int num2 = y * w + i;
				Color32 val = px[num2];
				float num3 = ((float)i + 0.5f) / (float)w;
				float num4 = Mathf.Min(num3, 1f - num3);
				float num5 = Noise(num3 * 6f, num * 90f, 90, 21);
				float num6 = Noise(num3 * 14f + 3f, num * 220f + 7f, 220, 22);
				float num7 = SmoothStep(0.09f, 0.025f, num4 + (num6 - 0.5f) * 0.03f);
				float num8 = SmoothStep(0.24f, 0.08f, num4) * (0.35f + 0.5f * num5);
				float num9 = SmoothStep(0.62f, 0.86f, num5 * 0.7f + num6 * 0.45f) * 0.55f;
				float num10 = Mathf.Exp(0f - Mathf.Pow((num4 - 0.33f) / 0.05f, 2f)) + Mathf.Exp(0f - Mathf.Pow((num4 - 0.42f) / 0.04f, 2f));
				num9 *= 1f - Mathf.Clamp01(num10) * 0.8f;
				float num11 = Mathf.Clamp01(Mathf.Max(num7, Mathf.Max(num8, num9)));
				Color val2 = new Color((float)(int)val.r / 255f, (float)(int)val.g / 255f, (float)(int)val.b / 255f);
				if (0.3f * val2.r + 0.59f * val2.g + 0.11f * val2.b > 0.62f)
				{
					num11 *= 0.35f;
				}
				Color val3 = val2 * (0.82f - 0.1f * Mathf.Clamp01(num10));
				Color val4 = Color.Lerp(new Color(0.78f, 0.82f, 0.88f), new Color(0.94f, 0.96f, 0.99f), num7) * bright * (0.94f + 0.08f * num6);
				Color val5 = Color.Lerp(val3, val4, num11);
				o[num2] = new Color32((byte)(Mathf.Clamp01(val5.r) * 255f), (byte)(Mathf.Clamp01(val5.g) * 255f), (byte)(Mathf.Clamp01(val5.b) * 255f), val.a);
			}
		});
		return o;
	}

	private static Color32[] Airfield(Color32[] px, int w, int h)
	{
		float bright = WinterPlugin.SnowBrightness.Value;
		Color32[] o = new Color32[px.Length];
		Parallel.For(0, h, (int y) =>
		{
			//IL_0019: Unknown result type (might be due to invalid IL or missing references)
			//IL_001e: Unknown result type (might be due to invalid IL or missing references)
			//IL_001f: Unknown result type (might be due to invalid IL or missing references)
			//IL_002d: Unknown result type (might be due to invalid IL or missing references)
			//IL_003c: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e1: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ec: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ff: Unknown result type (might be due to invalid IL or missing references)
			//IL_0104: Unknown result type (might be due to invalid IL or missing references)
			//IL_010b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0115: Unknown result type (might be due to invalid IL or missing references)
			//IL_011a: Unknown result type (might be due to invalid IL or missing references)
			//IL_0139: Unknown result type (might be due to invalid IL or missing references)
			//IL_013e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0142: Unknown result type (might be due to invalid IL or missing references)
			//IL_0147: Unknown result type (might be due to invalid IL or missing references)
			//IL_0150: Unknown result type (might be due to invalid IL or missing references)
			//IL_0163: Unknown result type (might be due to invalid IL or missing references)
			//IL_0176: Unknown result type (might be due to invalid IL or missing references)
			//IL_0189: Unknown result type (might be due to invalid IL or missing references)
			//IL_018f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0194: Unknown result type (might be due to invalid IL or missing references)
			for (int i = 0; i < w; i++)
			{
				int num = y * w + i;
				Color32 val = px[num];
				float num2 = (float)(int)val.r / 255f;
				float num3 = (float)(int)val.g / 255f;
				float num4 = (float)(int)val.b / 255f;
				float x = Mathf.Max(num2, Mathf.Max(num3, num4)) - Mathf.Min(num2, Mathf.Min(num3, num4));
				float num5 = SmoothStep(0.045f, 0.12f, x);
				float num6 = Fbm(i, y, w, h, 32, 5);
				float num7 = SmoothStep(0.72f, 0.9f, Fbm(i, y, w, h, 12, 9)) * 0.35f;
				num5 *= 1f - num7;
				Color val2 = new Color(0.9f, 0.92f, 0.95f) * bright * (0.92f + 0.1f * num6);
				Color val3 = Color.Lerp(Color.Lerp(new Color(num2, num3, num4) * 0.85f, val2, 0.12f + 0.15f * SmoothStep(0.6f, 0.9f, num6)), val2, num5);
				o[num] = new Color32((byte)(Mathf.Clamp01(val3.r) * 255f), (byte)(Mathf.Clamp01(val3.g) * 255f), (byte)(Mathf.Clamp01(val3.b) * 255f), val.a);
			}
		});
		return o;
	}

	internal static void ShowGrass()
	{
		foreach (MonoBehaviour item in hiddenGrass)
		{
			if ((Object)(object)item != (Object)null)
			{
				((Behaviour)item).enabled = true;
			}
		}
		hiddenGrass.Clear();
	}

	private static void HideGrass()
	{
		if (grassType != null)
		{
			Object[] array = Object.FindObjectsOfType(grassType);
			foreach (Object obj in array)
			{
				MonoBehaviour val = (MonoBehaviour)(object)((obj is MonoBehaviour) ? obj : null);
				if ((Object)(object)val != (Object)null && ((Behaviour)val).enabled)
				{
					((Behaviour)val).enabled = false;
					hiddenGrass.Add(val);
				}
			}
			return;
		}
		int num = 0;
		Material[] array2 = Resources.FindObjectsOfTypeAll<Material>();
		foreach (Material val2 in array2)
		{
			if ((Object)(object)val2 == (Object)null || (Object)(object)val2.shader == (Object)null || !((Object)val2.shader).name.Contains("GrassInstanced"))
			{
				continue;
			}
			MonoBehaviour[] array3 = Object.FindObjectsByType<MonoBehaviour>(FindObjectsSortMode.None);
			foreach (MonoBehaviour val3 in array3)
			{
				if ((Object)(object)val3 == (Object)null || !((Behaviour)val3).enabled)
				{
					continue;
				}
				FieldInfo[] fields = ((object)val3).GetType().GetFields(BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic);
				foreach (FieldInfo fieldInfo in fields)
				{
					if (!(fieldInfo.FieldType != typeof(Material)))
					{
						object value = fieldInfo.GetValue(val3);
						if ((Object)((value is Material) ? value : null) == (Object)(object)val2)
						{
							((Behaviour)val3).enabled = false;
							hiddenGrass.Add(val3);
							grassType = ((object)val3).GetType();
							num++;
							WinterPlugin.R("grass renderer " + ((object)val3).GetType().Name + " on " + ((Object)val3).name + " disabled");
							break;
						}
					}
				}
			}
		}
		if (num == 0)
		{
			WinterPlugin.R("grass renderer not found");
		}
	}
}
