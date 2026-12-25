using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using UnityEngine;

namespace WinterMod;

internal static class ObjectWinter
{
	private class Part
	{
		public MeshFilter mf;

		public int sub;

		public Matrix4x4 M;

		public Bounds b;

		public bool vehicle;

		public bool isWheel;

		public string key;
	}

	private class Job
	{
		public Texture tex;

		public int res;

		public float[] snow;

		public float[] mud;

		public List<(Material m, string p)> uses = new List<(Material, string)>();

		public List<Part> parts = new List<Part>();

		public bool vehicle;

		public bool wheel;

		public double area;

		public double tiledArea;

		public double tiledUp;
	}

	internal static Encyclopedia Enc;

	private static readonly Dictionary<Material, Dictionary<string, Texture>> originals = new Dictionary<Material, Dictionary<string, Texture>>();

	private static readonly HashSet<Material> doneMats = new HashSet<Material>();

	private static readonly List<Texture2D> made = new List<Texture2D>();

	private static bool prefabsDone;

	internal static bool PrefabsPending;

	private static readonly HashSet<string> reportedFlat = new HashSet<string>();

	internal static string Status = "";

	internal static string PrefabStatus = "";

	private static readonly string[] AlbedoProps = new string[6] { "_BaseMap", "_MainTex", "_Basecolor", "_BaseColorMap", "_Albedo", "_Base_Color" };

	private static HashSet<Texture> skipTex;

	internal static void Restore()
	{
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
		originals.Clear();
		doneMats.Clear();
		prefabsDone = false;
		foreach (Texture2D item2 in made)
		{
			if ((Object)(object)item2 != (Object)null)
			{
				Object.Destroy((Object)(object)item2);
			}
		}
		made.Clear();
	}

	private static float SmoothStep(float a, float b, float x)
	{
		float num = Mathf.Clamp01((x - a) / (b - a));
		return num * num * (3f - 2f * num);
	}

	private static HashSet<Texture> SkipSet()
	{
		if (skipTex != null)
		{
			return skipTex;
		}
		skipTex = new HashSet<Texture>();
		if ((Object)(object)Enc == (Object)null)
		{
			return skipTex;
		}
		try
		{
			foreach (AircraftDefinition item in Enc.aircraft)
			{
				Skip((UnitDefinition)(object)item);
			}
		}
		catch
		{
		}
		try
		{
			foreach (MissileDefinition missile in Enc.missiles)
			{
				Skip((UnitDefinition)(object)missile);
			}
		}
		catch
		{
		}
		try
		{
			foreach (ShipDefinition ship in Enc.ships)
			{
				Skip((UnitDefinition)(object)ship);
			}
		}
		catch
		{
		}
		return skipTex;
		static void Skip(UnitDefinition d)
		{
			if (!((Object)(object)d?.unitPrefab == (Object)null))
			{
				Renderer[] componentsInChildren = d.unitPrefab.GetComponentsInChildren<Renderer>(true);
				for (int i = 0; i < componentsInChildren.Length; i++)
				{
					Material[] sharedMaterials = componentsInChildren[i].sharedMaterials;
					foreach (Material val in sharedMaterials)
					{
						if ((Object)(object)val != (Object)null)
						{
							string[] texturePropertyNames = val.GetTexturePropertyNames();
							foreach (string text in texturePropertyNames)
							{
								Texture texture = val.GetTexture(text);
								if ((Object)(object)texture != (Object)null)
								{
									skipTex.Add(texture);
								}
							}
						}
					}
				}
			}
		}
	}

	internal static IEnumerator ApplyPrefabsCo()
	{
		if (prefabsDone || (Object)(object)Enc == (Object)null || !WinterPlugin.Enabled.Value || (!WinterPlugin.ObjectSnow.Value && !WinterPlugin.VehicleMud.Value))
		{
			yield break;
		}
		prefabsDone = true;
		Stopwatch sw = Stopwatch.StartNew();
		Dictionary<Texture, Job> jobs = new Dictionary<Texture, Job>();
		try
		{
			Prefabs(Enc.vehicles.Cast<UnitDefinition>(), vehicle: true);
		}
		catch (Exception ex)
		{
			WinterPlugin.R("vehicles: " + ex.Message);
		}
		try
		{
			if (WinterPlugin.ObjectSnow.Value)
			{
				Prefabs(Enc.buildings.Cast<UnitDefinition>(), vehicle: false);
			}
		}
		catch (Exception ex2)
		{
			WinterPlugin.R("buildings: " + ex2.Message);
		}
		try
		{
			if (WinterPlugin.ObjectSnow.Value)
			{
				Prefabs(Enc.scenery.Cast<UnitDefinition>(), vehicle: false);
			}
		}
		catch (Exception ex3)
		{
			WinterPlugin.R("scenery: " + ex3.Message);
		}
		int texs = 0;
		int parts = 0;
		int fail = 0;
		yield return RunCo(jobs, "P", (int a, int b, int c) =>
		{
			texs = a;
			parts = b;
			fail = c;
		});
		PrefabStatus = $"vehicles/buildings: {texs} textures, {parts} parts, {(float)sw.ElapsedMilliseconds / 1000f:F1} s";
		WinterPlugin.R(PrefabStatus + ((fail > 0) ? $", errors {fail}" : ""));
		void Prefabs(IEnumerable<UnitDefinition> defs, bool vehicle)
		{
			//IL_0050: Unknown result type (might be due to invalid IL or missing references)
			//IL_0131: Unknown result type (might be due to invalid IL or missing references)
			//IL_013d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0142: Unknown result type (might be due to invalid IL or missing references)
			//IL_0147: Unknown result type (might be due to invalid IL or missing references)
			//IL_008b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0097: Unknown result type (might be due to invalid IL or missing references)
			//IL_009c: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a1: Unknown result type (might be due to invalid IL or missing references)
			//IL_00aa: Unknown result type (might be due to invalid IL or missing references)
			//IL_00bf: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c4: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c8: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ca: Unknown result type (might be due to invalid IL or missing references)
			//IL_00cf: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ea: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d5: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d7: Unknown result type (might be due to invalid IL or missing references)
			//IL_00dc: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e1: Unknown result type (might be due to invalid IL or missing references)
			foreach (UnitDefinition def in defs)
			{
				if (!((Object)(object)def?.unitPrefab == (Object)null))
				{
					Transform transform = def.unitPrefab.transform;
					Renderer[] componentsInChildren = (Renderer[])(object)def.unitPrefab.GetComponentsInChildren<MeshRenderer>(true);
					Renderer[] array = componentsInChildren;
					if (array.Length != 0)
					{
						Bounds upBounds = default;
						bool flag = true;
						componentsInChildren = array;
						foreach (Renderer val in componentsInChildren)
						{
							MeshFilter component = ((Component)val).GetComponent<MeshFilter>();
							if (!((Object)(object)((component != null) ? component.sharedMesh : null) == (Object)null))
							{
								Matrix4x4 val2 = transform.worldToLocalMatrix * ((Component)val).transform.localToWorldMatrix;
								foreach (Vector3 item in Corners(component.sharedMesh.bounds))
								{
									Vector3 val3 = val2.MultiplyPoint3x4(item);
									if (flag)
									{
										upBounds = new Bounds(val3, Vector3.zero);
										flag = false;
									}
									else
									{
										upBounds.Encapsulate(val3);
									}
								}
							}
						}
						componentsInChildren = array;
						foreach (Renderer val4 in componentsInChildren)
						{
							Collect(jobs, val4, transform.worldToLocalMatrix * ((Component)val4).transform.localToWorldMatrix, upBounds, vehicle);
						}
					}
				}
			}
		}
	}

	internal static IEnumerator ApplySceneCo()
	{
		if (!WinterPlugin.ObjectSnow.Value || !WinterPlugin.Enabled.Value)
		{
			yield break;
		}
		Stopwatch sw = Stopwatch.StartNew();
		Dictionary<Texture, Job> dictionary = new Dictionary<Texture, Job>();
		MeshRenderer[] array = Object.FindObjectsByType<MeshRenderer>(FindObjectsSortMode.None);
		foreach (MeshRenderer val in array)
		{
			if ((Object)(object)val == (Object)null || !((Renderer)val).enabled)
			{
				continue;
			}
			Bounds bounds = ((Renderer)val).bounds;
			if (bounds.size.x > 3000f || bounds.size.z > 3000f)
			{
				continue;
			}
			float num = Mathf.Max(bounds.size.x, bounds.size.z);
			bool isSmallLawn = num > 6f && bounds.size.y < num * 0.25f;
			if ((num > 150f && bounds.size.y < num * 0.12f) || isSmallLawn)
			{
				bool handledLawn = false;
				Material[] sharedMaterials = ((Renderer)val).sharedMaterials;
				foreach (Material val2 in sharedMaterials)
				{
					if ((Object)(object)val2 == (Object)null || (Object)(object)val2.shader == (Object)null)
					{
						continue;
					}
					string name = ((Object)val2.shader).name;
					if (name.Contains("Terrain") || name.Contains("Water") || name.Contains("Airfield") || name.Contains("Tree") || name.Contains("Particle") || ((Object)val2).name.StartsWith("road_"))
					{
						continue;
					}
					if (!Regex.IsMatch(((Object)val2).name, "(?i)field|grass|lawn|meadow|crop|farm|park|turf|green|garden|yard|foliage"))
					{
						if (num > 150f && reportedFlat.Add(((Object)val2).name))
						{
							WinterPlugin.R("  flat mesh (left as is): " + ((Object)val2).name + " (" + name + ")");
						}
					}
					else if (Winterizer.Ground(val2))
					{
						doneMats.Add(val2);
						handledLawn = true;
					}
				}
				if (handledLawn || num > 150f)
				{
					continue;
				}
			}
			if (!((Object)(object)((Component)val).GetComponentInParent<Unit>() != (Object)null))
			{
				Collect(dictionary, (Renderer)(object)val, ((Component)val).transform.localToWorldMatrix, bounds, vehicle: false);
			}
		}
		if (dictionary.Count == 0)
		{
			Status = "scene objects: no changes";
			yield break;
		}
		int texs = 0;
		int parts = 0;
		int fail = 0;
		yield return RunCo(dictionary, "S", (int a, int b, int c) =>
		{
			texs = a;
			parts = b;
			fail = c;
		});
		Status = $"scene objects: {texs} textures, {parts} parts, {(float)sw.ElapsedMilliseconds / 1000f:F1} s";
		WinterPlugin.R(Status + ((fail > 0) ? $", errors {fail}" : ""));
	}

	private static void Collect(Dictionary<Texture, Job> jobs, Renderer r, Matrix4x4 toUp, Bounds upBounds, bool vehicle)
	{
		//IL_0055: Unknown result type (might be due to invalid IL or missing references)
		//IL_005c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0061: Unknown result type (might be due to invalid IL or missing references)
		//IL_0067: Unknown result type (might be due to invalid IL or missing references)
		//IL_006c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0071: Unknown result type (might be due to invalid IL or missing references)
		//IL_0309: Unknown result type (might be due to invalid IL or missing references)
		//IL_030e: Unknown result type (might be due to invalid IL or missing references)
		//IL_034d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0367: Unknown result type (might be due to invalid IL or missing references)
		//IL_0381: Unknown result type (might be due to invalid IL or missing references)
		//IL_03dd: Unknown result type (might be due to invalid IL or missing references)
		//IL_03de: Unknown result type (might be due to invalid IL or missing references)
		//IL_03e4: Unknown result type (might be due to invalid IL or missing references)
		//IL_03e5: Unknown result type (might be due to invalid IL or missing references)
		if ((Object)(object)r == (Object)null || !(r is MeshRenderer))
		{
			return;
		}
		MeshFilter component = ((Component)r).GetComponent<MeshFilter>();
		if ((Object)(object)component == (Object)null || (Object)(object)component.sharedMesh == (Object)null)
		{
			return;
		}
		Material[] sharedMaterials = r.sharedMaterials;
		Mesh sharedMesh = component.sharedMesh;
		HashSet<Texture> hashSet = SkipSet();
		int num = MeshData.SubOffset(r);
		if (r.isPartOfStaticBatch)
		{
			toUp = toUp * ((Component)r).transform.worldToLocalMatrix * MeshData.MeshToWorld(r);
		}
		for (int i = 0; i < sharedMaterials.Length && i + num < sharedMesh.subMeshCount; i++)
		{
			Material val = sharedMaterials[i];
			if ((Object)(object)val == (Object)null || (Object)(object)val.shader == (Object)null || doneMats.Contains(val) || Winterizer.IsDone(val) || ((Object)val).name.StartsWith("EarthCover") || ((Object)val).name == "runway1" || ((Object)val).name.StartsWith("asphalt") || ((Object)val).name == "Dirt" || ((Object)val).name.StartsWith("Dirt "))
			{
				continue;
			}
			string name = ((Object)val.shader).name;
			if (name.Contains("Terrain") || name.Contains("Water") || name.Contains("Tree") || name.Contains("Particle") || name.Contains("glass") || name.Contains("Airfield") || name.Contains("Cloud") || ((Object)val).name.StartsWith("road_"))
			{
				continue;
			}
			// Convert any city lawn/grass/park material directly to winter snow
			if (Regex.IsMatch(val.name, "(?i)grass|lawn|turf|meadow|park|garden"))
			{
				if (Winterizer.Ground(val))
				{
					doneMats.Add(val);
				}
				continue;
			}
			bool isWheelPart = vehicle && Regex.IsMatch(
				(r.name + " " + sharedMesh.name + " " + val.name),
				"(?i)wheel|tire|tyre|tread|track|bogie|roller");
			if (Regex.IsMatch(r.name + " " + sharedMesh.name + " " + val.name, "(?i)crew|soldier|pilot|trooper|human|person|infantry|gunner|operator|uniform|helmet"))
			{
				continue;
			}
			Texture val2 = null;
			string[] albedoProps = AlbedoProps;
			foreach (string text in albedoProps)
			{
				if (val.HasProperty(text))
				{
					Texture texture = val.GetTexture(text);
					if ((Object)(object)texture != (Object)null)
					{
						val2 = texture;
						break;
					}
				}
			}
			if ((Object)(object)val2 == (Object)null || hashSet.Contains(val2) || val2.width < 64)
			{
				continue;
			}
			if (!jobs.TryGetValue(val2, out var value))
			{
				int res = Mathf.Clamp(Mathf.Min(val2.width, val2.height), 64, 1024);
				Texture key = val2;
				Job job = new Job
				{
					tex = val2,
					res = res
				};
				value = job;
				jobs[key] = job;
			}
			value.vehicle |= vehicle;
			value.wheel |= isWheelPart;
			albedoProps = AlbedoProps;
			foreach (string text2 in albedoProps)
			{
				if (val.HasProperty(text2) && (Object)(object)val.GetTexture(text2) == (Object)(object)val2 && !value.uses.Contains((val, text2)))
				{
					value.uses.Add((val, text2));
				}
			}
			Vector4 row = toUp.GetRow(1);
			string key2 = $"{((Object)sharedMesh).name}|{sharedMesh.vertexCount}|{i + num}|{vehicle}|{Mathf.RoundToInt(row.x * 10f)}|{Mathf.RoundToInt(row.y * 10f)}|{Mathf.RoundToInt(row.z * 10f)}";
			if (!value.parts.Any((Part q) => q.key == key2))
			{
				value.parts.Add(new Part
				{
					mf = component,
					sub = i + num,
					M = toUp,
					b = upBounds,
					vehicle = vehicle,
					isWheel = isWheelPart,
					key = key2
				});
			}
		}
	}

	private static IEnumerator RunCo(Dictionary<Texture, Job> jobs, string pass, Action<int, int, int> result)
	{
		float snowAmt = WinterPlugin.SnowAmount.Value;
		float bright = WinterPlugin.SnowBrightness.Value;
		float mudAmt = WinterPlugin.MudAmount.Value;
		int texs = 0;
		int parts = 0;
		int fail = 0;
		Dictionary<Mesh, MeshData> meshCache = new Dictionary<Mesh, MeshData>();
		foreach (Job j in jobs.Values)
		{
			if (j.uses.Count == 0 || j.parts.Count == 0)
			{
				continue;
			}
			int w = Mathf.Min(j.tex.width, 2048);
			int h = Mathf.Max(1, j.tex.height * w / Mathf.Max(1, j.tex.width));
			string id = $"O|{pass}|{((Object)j.tex).name}|{j.tex.width}x{j.tex.height}|{TexCache.ObjectSettings}|" + string.Join(";", from q in j.parts
				select q.key into k
				orderby k
				select k);
			List<(MeshData md, Part q)> geo = new List<(MeshData, Part)>();
			Texture nt = null;
			yield return Winterizer.CachedCo(id, ((Object)j.tex).name + "_winter", j.tex, linear: false, () =>
			{
				foreach (Part part2 in j.parts)
				{
					Mesh val4 = (((Object)(object)part2.mf != (Object)null) ? part2.mf.sharedMesh : null);
					if (!((Object)(object)val4 == (Object)null))
					{
						if (!meshCache.TryGetValue(val4, out var value2))
						{
							value2 = (meshCache[val4] = MeshData.Get(val4));
						}
						if (value2.pos == null)
						{
							int num = fail;
							fail = num + 1;
						}
						else
						{
							geo.Add((value2, part2));
						}
					}
				}
				return (px: Winterizer.Read(j.tex, w, h), w: w, h: h);
			}, (Color32[] px) =>
			{
				//IL_0095: Unknown result type (might be due to invalid IL or missing references)
				//IL_009b: Unknown result type (might be due to invalid IL or missing references)
				j.snow = new float[j.res * j.res];
				j.mud = new float[j.res * j.res];
				foreach (var (meshData, part) in geo)
				{
					if (part.sub < meshData.sub.Length)
					{
						Raster(j, meshData, meshData.sub[part.sub], part.M, part.b, part.vehicle);
					}
					int num = parts;
					parts = num + 1;
				}
				// Uniform frost/snow across ALL wheels & treads so no wheel is left bare while another is snowy!
				if (j.wheel)
				{
					for (int wi = 0; wi < j.snow.Length; wi++)
					{
						j.snow[wi] = Mathf.Max(j.snow[wi], 0.55f);
						j.mud[wi] = Mathf.Max(j.mud[wi], 0.45f);
					}
				}
				if (j.tiledArea > 0.25 * j.area && j.tiledArea > 0.0)
				{
					float num2 = SmoothStep(0.22f, 0.5f, (float)(j.tiledUp / j.tiledArea));
					if (num2 > 0.01f)
					{
						for (int i = 0; i < j.snow.Length; i++)
						{
							if (j.snow[i] < num2)
							{
								j.snow[i] = num2;
							}
						}
					}
				}
				Bake(px, w, h, j, snowAmt, bright, mudAmt);
				return px;
			}, (Texture x) =>
			{
				nt = x;
			});
			if ((Object)(object)nt == (Object)null)
			{
				continue;
			}
			Texture val = nt;
			Texture2D val2 = (Texture2D)(object)((val is Texture2D) ? val : null);
			if (val2 != null)
			{
				made.Add(val2);
			}
			foreach (var (val3, text) in j.uses)
			{
				if (!((Object)(object)val3 == (Object)null))
				{
					if (!originals.TryGetValue(val3, out var value))
					{
						value = (originals[val3] = new Dictionary<string, Texture>());
					}
					if (!value.ContainsKey(text))
					{
						value[text] = val3.GetTexture(text);
					}
					val3.SetTexture(text, nt);
					doneMats.Add(val3);
				}
			}
			texs++;
		}
		result(texs, parts, fail);
	}

	private static IEnumerable<Vector3> Corners(Bounds b)
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		for (int i = 0; i < 8; i++)
		{
			yield return b.center + Vector3.Scale(b.extents, new Vector3((float)(((i & 1) != 0) ? 1 : (-1)), (float)(((i & 2) != 0) ? 1 : (-1)), (float)(((i & 4) != 0) ? 1 : (-1))));
		}
	}

	private static void Raster(Job j, MeshData md, int[] tri, Matrix4x4 M, Bounds ub, bool vehicle)
	{
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		//IL_007c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0081: Unknown result type (might be due to invalid IL or missing references)
		//IL_0086: Unknown result type (might be due to invalid IL or missing references)
		//IL_0092: Unknown result type (might be due to invalid IL or missing references)
		//IL_0097: Unknown result type (might be due to invalid IL or missing references)
		//IL_009c: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ad: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bd: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bf: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cb: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00eb: Unknown result type (might be due to invalid IL or missing references)
		//IL_0113: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fb: Unknown result type (might be due to invalid IL or missing references)
		//IL_012f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0134: Unknown result type (might be due to invalid IL or missing references)
		//IL_013e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0143: Unknown result type (might be due to invalid IL or missing references)
		//IL_014d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0152: Unknown result type (might be due to invalid IL or missing references)
		//IL_0154: Unknown result type (might be due to invalid IL or missing references)
		//IL_015b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0162: Unknown result type (might be due to invalid IL or missing references)
		//IL_017a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0181: Unknown result type (might be due to invalid IL or missing references)
		//IL_0188: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a0: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a6: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ab: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b0: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b2: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b8: Unknown result type (might be due to invalid IL or missing references)
		//IL_01bd: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c2: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c4: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ca: Unknown result type (might be due to invalid IL or missing references)
		//IL_01cf: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d4: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e6: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ed: Unknown result type (might be due to invalid IL or missing references)
		//IL_01f4: Unknown result type (might be due to invalid IL or missing references)
		//IL_020c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0213: Unknown result type (might be due to invalid IL or missing references)
		//IL_021a: Unknown result type (might be due to invalid IL or missing references)
		//IL_025a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0267: Unknown result type (might be due to invalid IL or missing references)
		//IL_0274: Unknown result type (might be due to invalid IL or missing references)
		//IL_0281: Unknown result type (might be due to invalid IL or missing references)
		//IL_0285: Unknown result type (might be due to invalid IL or missing references)
		//IL_028a: Unknown result type (might be due to invalid IL or missing references)
		//IL_028c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0290: Unknown result type (might be due to invalid IL or missing references)
		//IL_0295: Unknown result type (might be due to invalid IL or missing references)
		//IL_0297: Unknown result type (might be due to invalid IL or missing references)
		//IL_029b: Unknown result type (might be due to invalid IL or missing references)
		//IL_02a0: Unknown result type (might be due to invalid IL or missing references)
		//IL_02a3: Unknown result type (might be due to invalid IL or missing references)
		//IL_02aa: Unknown result type (might be due to invalid IL or missing references)
		//IL_02b1: Unknown result type (might be due to invalid IL or missing references)
		//IL_02d1: Unknown result type (might be due to invalid IL or missing references)
		//IL_02d8: Unknown result type (might be due to invalid IL or missing references)
		//IL_02df: Unknown result type (might be due to invalid IL or missing references)
		//IL_02fd: Unknown result type (might be due to invalid IL or missing references)
		//IL_0304: Unknown result type (might be due to invalid IL or missing references)
		//IL_030b: Unknown result type (might be due to invalid IL or missing references)
		//IL_032b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0332: Unknown result type (might be due to invalid IL or missing references)
		//IL_0339: Unknown result type (might be due to invalid IL or missing references)
		//IL_0356: Unknown result type (might be due to invalid IL or missing references)
		//IL_035d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0365: Unknown result type (might be due to invalid IL or missing references)
		//IL_036c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0375: Unknown result type (might be due to invalid IL or missing references)
		//IL_037c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0384: Unknown result type (might be due to invalid IL or missing references)
		//IL_038b: Unknown result type (might be due to invalid IL or missing references)
		//IL_03d0: Unknown result type (might be due to invalid IL or missing references)
		//IL_03d7: Unknown result type (might be due to invalid IL or missing references)
		//IL_03e1: Unknown result type (might be due to invalid IL or missing references)
		//IL_03ea: Unknown result type (might be due to invalid IL or missing references)
		//IL_03f1: Unknown result type (might be due to invalid IL or missing references)
		//IL_03fb: Unknown result type (might be due to invalid IL or missing references)
		//IL_040a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0411: Unknown result type (might be due to invalid IL or missing references)
		//IL_041b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0424: Unknown result type (might be due to invalid IL or missing references)
		//IL_042b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0435: Unknown result type (might be due to invalid IL or missing references)
		int res = j.res;
		float y = ub.min.y;
		float num = Mathf.Max(0.3f, ub.size.y);
		for (int i = 0; i + 2 < tri.Length; i += 3)
		{
			int num2 = tri[i];
			int num3 = tri[i + 1];
			int num4 = tri[i + 2];
			if (num2 >= md.pos.Length || num3 >= md.pos.Length || num4 >= md.pos.Length)
			{
				continue;
			}
			Vector3 val = M.MultiplyPoint3x4(md.pos[num2]);
			Vector3 val2 = M.MultiplyPoint3x4(md.pos[num3]);
			Vector3 val3 = M.MultiplyPoint3x4(md.pos[num4]);
			Vector3 val4 = Vector3.Cross(val2 - val, val3 - val);
			float magnitude = val4.magnitude;
			if (magnitude < 1E-08f)
			{
				continue;
			}
			val4 /= magnitude;
			float num5 = (vehicle ? (SmoothStep(0.75f, 0.97f, val4.y) * 0.8f) : SmoothStep(0.3f, 0.7f, val4.y));
			Vector2 val5 = md.uv[num2];
			Vector2 val6 = md.uv[num3];
			Vector2 val7 = md.uv[num4];
			float num6 = Mathf.Floor(Mathf.Min(val5.x, Mathf.Min(val6.x, val7.x)));
			float num7 = Mathf.Floor(Mathf.Min(val5.y, Mathf.Min(val6.y, val7.y)));
			val5 -= new Vector2(num6, num7);
			val6 -= new Vector2(num6, num7);
			val7 -= new Vector2(num6, num7);
			j.area += magnitude;
			if (Mathf.Max(val5.x, Mathf.Max(val6.x, val7.x)) > 1.01f || Mathf.Max(val5.y, Mathf.Max(val6.y, val7.y)) > 1.01f)
			{
				j.tiledArea += magnitude;
				j.tiledUp += magnitude * num5;
				continue;
			}
			float num8 = (val.y - y) / num;
			float num9 = (val2.y - y) / num;
			float num10 = (val3.y - y) / num;
			Vector2 val8 = val5 * (float)res;
			Vector2 val9 = val6 * (float)res;
			Vector2 val10 = val7 * (float)res;
			int num11 = Mathf.Max(0, Mathf.FloorToInt(Mathf.Min(val8.x, Mathf.Min(val9.x, val10.x))));
			int num12 = Mathf.Min(res - 1, Mathf.CeilToInt(Mathf.Max(val8.x, Mathf.Max(val9.x, val10.x))));
			int num13 = Mathf.Max(0, Mathf.FloorToInt(Mathf.Min(val8.y, Mathf.Min(val9.y, val10.y))));
			int num14 = Mathf.Min(res - 1, Mathf.CeilToInt(Mathf.Max(val8.y, Mathf.Max(val9.y, val10.y))));
			float num15 = (val9.y - val10.y) * (val8.x - val10.x) + (val10.x - val9.x) * (val8.y - val10.y);
			if (Mathf.Abs(num15) < 1E-09f)
			{
				continue;
			}
			for (int k = num13; k <= num14; k++)
			{
				for (int l = num11; l <= num12; l++)
				{
					float num16 = (float)l + 0.5f;
					float num17 = (float)k + 0.5f;
					float num18 = ((val9.y - val10.y) * (num16 - val10.x) + (val10.x - val9.x) * (num17 - val10.y)) / num15;
					float num19 = ((val10.y - val8.y) * (num16 - val10.x) + (val8.x - val10.x) * (num17 - val10.y)) / num15;
					float num20 = 1f - num18 - num19;
					if (!(num18 < -0.02f) && !(num19 < -0.02f) && !(num20 < -0.02f))
					{
						int num21 = k * res + l;
						if (num5 > j.snow[num21])
						{
							j.snow[num21] = num5;
						}
						float x = num18 * num8 + num19 * num9 + num20 * num10;
						float num22 = (vehicle ? SmoothStep(0.55f, 0.05f, x) : 0f);
						num22 *= 1f - num5 * 0.7f;
						if (num22 > j.mud[num21])
						{
							j.mud[num21] = num22;
						}
					}
				}
			}
		}
	}

	private static float Hash(int x, int y, int s)
	{
		int num = x * 374761393 + y * 668265263 + s * 1442695041;
		int num2 = (num ^ (num >>> 13)) * 1274126177;
		return (float)(uint)((num2 ^ (num2 >>> 16)) & 0xFFFFFF) / 16777215f;
	}

	private static float Noise(float x, float y, int s)
	{
		int num = Mathf.FloorToInt(x);
		int num2 = Mathf.FloorToInt(y);
		float num3 = x - (float)num;
		float num4 = y - (float)num2;
		num3 = num3 * num3 * (3f - 2f * num3);
		num4 = num4 * num4 * (3f - 2f * num4);
		return Mathf.Lerp(Mathf.Lerp(Hash(num, num2, s), Hash(num + 1, num2, s), num3), Mathf.Lerp(Hash(num, num2 + 1, s), Hash(num + 1, num2 + 1, s), num3), num4);
	}

	private static void Bake(Color32[] px, int w, int h, Job j, float snowAmt, float bright, float mudAmt)
	{
		int R = j.res;
		bool doSnow = WinterPlugin.ObjectSnow.Value;
		bool doMud = WinterPlugin.VehicleMud.Value;
		bool num = j.vehicle && WinterPlugin.WinterCamo.Value;
		double num2 = 0.0;
		if (num)
		{
			for (int i = 0; i < px.Length; i += 13)
			{
				num2 += (0.3 * (double)(int)px[i].r + 0.59 * (double)(int)px[i].g + 0.11 * (double)(int)px[i].b) / 255.0;
			}
			num2 = Math.Max(0.05, num2 / ((double)px.Length / 13.0));
		}
		Parallel.For(0, h, (int y) =>
		{
			//IL_01ae: Unknown result type (might be due to invalid IL or missing references)
			//IL_01b3: Unknown result type (might be due to invalid IL or missing references)
			//IL_01b7: Unknown result type (might be due to invalid IL or missing references)
			//IL_01c5: Unknown result type (might be due to invalid IL or missing references)
			//IL_01d3: Unknown result type (might be due to invalid IL or missing references)
			//IL_01e1: Unknown result type (might be due to invalid IL or missing references)
			//IL_03f8: Unknown result type (might be due to invalid IL or missing references)
			//IL_040b: Unknown result type (might be due to invalid IL or missing references)
			//IL_041e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0431: Unknown result type (might be due to invalid IL or missing references)
			//IL_0438: Unknown result type (might be due to invalid IL or missing references)
			//IL_043d: Unknown result type (might be due to invalid IL or missing references)
			//IL_029e: Unknown result type (might be due to invalid IL or missing references)
			//IL_02b2: Unknown result type (might be due to invalid IL or missing references)
			//IL_02cd: Unknown result type (might be due to invalid IL or missing references)
			//IL_02d2: Unknown result type (might be due to invalid IL or missing references)
			//IL_02d4: Unknown result type (might be due to invalid IL or missing references)
			//IL_02d6: Unknown result type (might be due to invalid IL or missing references)
			//IL_02e6: Unknown result type (might be due to invalid IL or missing references)
			//IL_02f2: Unknown result type (might be due to invalid IL or missing references)
			//IL_02f7: Unknown result type (might be due to invalid IL or missing references)
			//IL_0380: Unknown result type (might be due to invalid IL or missing references)
			//IL_038d: Unknown result type (might be due to invalid IL or missing references)
			//IL_039b: Unknown result type (might be due to invalid IL or missing references)
			//IL_03b5: Unknown result type (might be due to invalid IL or missing references)
			//IL_03c0: Unknown result type (might be due to invalid IL or missing references)
			//IL_03dc: Unknown result type (might be due to invalid IL or missing references)
			//IL_03e1: Unknown result type (might be due to invalid IL or missing references)
			//IL_03e3: Unknown result type (might be due to invalid IL or missing references)
			//IL_03e5: Unknown result type (might be due to invalid IL or missing references)
			//IL_03e9: Unknown result type (might be due to invalid IL or missing references)
			//IL_03ee: Unknown result type (might be due to invalid IL or missing references)
			float num3 = ((float)y + 0.5f) * (float)R / (float)h - 0.5f;
			for (int k = 0; k < w; k++)
			{
				float num4 = ((float)k + 0.5f) * (float)R / (float)w - 0.5f;
				int num5 = Mathf.Clamp((int)num4, 0, R - 1);
				int num6 = Mathf.Clamp((int)num3, 0, R - 1);
				int num7 = Mathf.Min(num5 + 1, R - 1);
				int num8 = Mathf.Min(num6 + 1, R - 1);
				float num9 = Mathf.Clamp01(num4 - (float)num5);
				float num10 = Mathf.Clamp01(num3 - (float)num6);
				float num11 = Mathf.Lerp(Mathf.Lerp(j.snow[num6 * R + num5], j.snow[num6 * R + num7], num9), Mathf.Lerp(j.snow[num8 * R + num5], j.snow[num8 * R + num7], num9), num10);
				float num12 = Mathf.Lerp(Mathf.Lerp(j.mud[num6 * R + num5], j.mud[num6 * R + num7], num9), Mathf.Lerp(j.mud[num8 * R + num5], j.mud[num8 * R + num7], num9), num10);
				if (!(num11 < 0.01f) || !(num12 < 0.01f))
				{
					int num13 = y * w + k;
					Color32 val = px[num13];
					Color val2 = new Color((float)(int)val.r / 255f, (float)(int)val.g / 255f, (float)(int)val.b / 255f);
					float u12 = (float)k / (float)w * 12f;
					float v12 = (float)y / (float)h * 12f;
					float broadDrift = Noise(u12, v12, 3) * 0.65f + Noise(u12 * 2.2f, v12 * 2.2f, 4) * 0.35f;
					float microGrain = Noise(u12 * 8f, v12 * 8f, 12);
					float lum = 0.3f * val2.r + 0.59f * val2.g + 0.11f * val2.b;
					if (doMud && num12 > 0.01f)
					{
						float num17 = Mathf.Clamp01(num12 * 1.05f - 0.12f + (broadDrift - 0.5f) * 0.35f) * mudAmt * (j.wheel ? 0.50f : 0.55f);
						Color val3 = Color.Lerp(new Color(0.30f, 0.27f, 0.24f), new Color(0.20f, 0.20f, 0.21f), microGrain);
						val2 = Color.Lerp(val2, val3 * (0.90f + 0.16f * broadDrift), Mathf.Clamp01(num17));
					}
					if (doSnow && num11 > 0.01f)
					{
						float cover;
						if (j.wheel)
						{
							// Uniform clean frost & packed snow in tread across all wheels
							cover = Mathf.Clamp01(0.22f + broadDrift * 0.18f + (microGrain - 0.5f) * 0.08f) * Mathf.Clamp01(snowAmt + 0.1f);
						}
						else if (j.vehicle)
						{
							// Smooth, natural windblown snow & hoarfrost on upper decks; preserves dark vents/panel lines
							float detailKeep = SmoothStep(0.05f, 0.22f, lum);
							float drift = SmoothStep(0.25f, 0.80f, broadDrift + (snowAmt - 0.85f) * 0.25f);
							cover = Mathf.Clamp01(num11 * (0.20f + drift * 0.42f) * (0.35f + 0.65f * detailKeep));
						}
						else
						{
							// Crisp architectural roof & ledge snow; preserves dark window/crevice contrast
							float archKeep = SmoothStep(0.04f, 0.16f, lum);
							cover = Mathf.Clamp01(SmoothStep(0.18f, 0.70f, broadDrift + (snowAmt - 0.85f) * 0.4f + 0.16f) * num11 * 0.90f * (0.45f + 0.55f * archKeep));
						}
						Color val4 = new Color(0.93f, 0.95f, 0.98f) * bright * (0.94f + 0.06f * microGrain + 0.04f * lum);
						val2 = Color.Lerp(val2, val4, cover);
					}
					px[num13] = new Color32((byte)(Mathf.Clamp01(val2.r) * 255f), (byte)(Mathf.Clamp01(val2.g) * 255f), (byte)(Mathf.Clamp01(val2.b) * 255f), val.a);
				}
			}
		});
	}
}
