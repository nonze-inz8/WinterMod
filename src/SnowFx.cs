using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using static UnityEngine.ParticleSystem;
using UnityEngine.Rendering;

namespace WinterMod;

internal static class SnowFx
{
	private class A
	{
		public Aircraft a;

		public ParticleSystem spray;

		public List<GameObject> shells;

		public bool shellsDone;

		public float seen;

		public float still;

		public float cover;

		public float shownCover = -1f;

		public float nextRoof;

		public bool roofed;

		public Material mat;
	}

	private static readonly List<ParticleSystem> pool = new List<ParticleSystem>();

	private static int poolNext;

	private static readonly Dictionary<int, A> craft = new Dictionary<int, A>();

	private static float nextScan;

	private static Material shellMat;

	private static readonly Dictionary<string, Mesh> shellCache = new Dictionary<string, Mesh>();

	private const int StageCount = 8;

	private static Material[] stageMats;

	internal static void Blast(Vector3 pos, float yield)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_0240: Unknown result type (might be due to invalid IL or missing references)
		//IL_024d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0253: Unknown result type (might be due to invalid IL or missing references)
		//IL_025e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0263: Unknown result type (might be due to invalid IL or missing references)
		//IL_027e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0298: Unknown result type (might be due to invalid IL or missing references)
		//IL_02b2: Unknown result type (might be due to invalid IL or missing references)
		//IL_02d2: Unknown result type (might be due to invalid IL or missing references)
		//IL_02eb: Unknown result type (might be due to invalid IL or missing references)
		//IL_02f0: Unknown result type (might be due to invalid IL or missing references)
		//IL_02fb: Unknown result type (might be due to invalid IL or missing references)
		//IL_0300: Unknown result type (might be due to invalid IL or missing references)
		//IL_0309: Unknown result type (might be due to invalid IL or missing references)
		//IL_0339: Unknown result type (might be due to invalid IL or missing references)
		//IL_033e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0361: Unknown result type (might be due to invalid IL or missing references)
		//IL_0366: Unknown result type (might be due to invalid IL or missing references)
		//IL_008b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0090: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ad: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00be: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fd: Unknown result type (might be due to invalid IL or missing references)
		//IL_0102: Unknown result type (might be due to invalid IL or missing references)
		//IL_010c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0113: Expected Obj, but got Unknown
		//IL_011d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0127: Unknown result type (might be due to invalid IL or missing references)
		//IL_012c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0133: Unknown result type (might be due to invalid IL or missing references)
		//IL_013d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0142: Unknown result type (might be due to invalid IL or missing references)
		//IL_0159: Unknown result type (might be due to invalid IL or missing references)
		//IL_015e: Unknown result type (might be due to invalid IL or missing references)
		//IL_016f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0174: Unknown result type (might be due to invalid IL or missing references)
		//IL_0185: Unknown result type (might be due to invalid IL or missing references)
		//IL_018a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0198: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a4: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a9: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d3: Unknown result type (might be due to invalid IL or missing references)
		//IL_01df: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e4: Unknown result type (might be due to invalid IL or missing references)
		//IL_0201: Unknown result type (might be due to invalid IL or missing references)
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		if (!WinterPlugin.SnowBlasts.Value || yield < 0.5f)
		{
			return;
		}
		float num = Weather.GroundBelow(pos);
		if (float.IsNaN(num) || pos.y - num > 12f)
		{
			return;
		}
		try
		{
			if (num < Datum.LocalSeaY + 0.5f)
			{
				return;
			}
		}
		catch
		{
		}
		float num2 = Mathf.Clamp(Mathf.Pow(yield, 1f / 3f), 0.6f, 12f);
		if (pool.Count < 8)
		{
			ParticleSystem val = Weather.MakeSystem("WinterBlastSnow", 500);
			MainModule main = val.main;
			main.loop = false;
			main.duration = 0.5f;
			main.gravityModifier = new ParticleSystem.MinMaxCurve(0.6f);
			ShapeModule shape = val.shape;
			shape.shapeType = (ParticleSystemShapeType)4;
			shape.angle = 28f;
			shape.radius = 0.5f;
			shape.rotation = new Vector3(-90f, 0f, 0f);
			ColorOverLifetimeModule colorOverLifetime = val.colorOverLifetime;
			colorOverLifetime.enabled = true;
			Gradient val2 = new Gradient();
			val2.SetKeys(new GradientColorKey[2]
			{
				new GradientColorKey(Color.white, 0f),
				new GradientColorKey(Color.white, 1f)
			}, new GradientAlphaKey[3]
			{
				new GradientAlphaKey(0.95f, 0f),
				new GradientAlphaKey(0.7f, 0.4f),
				new GradientAlphaKey(0f, 1f)
			});
			colorOverLifetime.color = new ParticleSystem.MinMaxGradient(val2);
			SizeOverLifetimeModule sizeOverLifetime = val.sizeOverLifetime;
			sizeOverLifetime.enabled = true;
			sizeOverLifetime.size = new MinMaxCurve(1f, AnimationCurve.Linear(0f, 0.5f, 1f, 1.8f));
			LimitVelocityOverLifetimeModule limitVelocityOverLifetime = val.limitVelocityOverLifetime;
			limitVelocityOverLifetime.enabled = true;
			limitVelocityOverLifetime.dampen = 0.08f;
			limitVelocityOverLifetime.limit = new ParticleSystem.MinMaxCurve(6f);
			pool.Add(val);
		}
		ParticleSystem val3 = pool[poolNext++ % pool.Count];
		((Component)val3).transform.position = new Vector3(pos.x, num + 0.5f, pos.z);
		MainModule main2 = val3.main;
		main2.startLifetime = new MinMaxCurve(2.5f * Mathf.Sqrt(num2), 5f * Mathf.Sqrt(num2));
		main2.startSpeed = new MinMaxCurve(4f * num2, 14f * num2);
		main2.startSize = new MinMaxCurve(1.5f * num2, 4.5f * num2);
		main2.startColor = new MinMaxGradient(new Color(0.96f, 0.97f, 1f, 0.95f), new Color(0.78f, 0.8f, 0.84f, 0.9f));
		EmissionModule emission = val3.emission;
		emission.rateOverTime = new ParticleSystem.MinMaxCurve(0f);
		emission.SetBursts(new Burst[2]
		{
			new Burst(0f, (short)Mathf.Clamp(40f * num2, 30f, 400f)),
			new Burst(0.15f, (short)Mathf.Clamp(15f * num2, 10f, 150f))
		});
		val3.Clear();
		val3.Play();
	}

	internal static void Tick()
	{
		//IL_0422: Unknown result type (might be due to invalid IL or missing references)
		//IL_042d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0432: Unknown result type (might be due to invalid IL or missing references)
		//IL_0437: Unknown result type (might be due to invalid IL or missing references)
		//IL_0323: Unknown result type (might be due to invalid IL or missing references)
		//IL_032e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0333: Unknown result type (might be due to invalid IL or missing references)
		//IL_0338: Unknown result type (might be due to invalid IL or missing references)
		//IL_050d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0512: Unknown result type (might be due to invalid IL or missing references)
		//IL_0518: Unknown result type (might be due to invalid IL or missing references)
		//IL_02d7: Unknown result type (might be due to invalid IL or missing references)
		//IL_054e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0553: Unknown result type (might be due to invalid IL or missing references)
		//IL_0564: Unknown result type (might be due to invalid IL or missing references)
		//IL_0569: Unknown result type (might be due to invalid IL or missing references)
		//IL_057a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0584: Unknown result type (might be due to invalid IL or missing references)
		//IL_0589: Unknown result type (might be due to invalid IL or missing references)
		//IL_059a: Unknown result type (might be due to invalid IL or missing references)
		//IL_059f: Unknown result type (might be due to invalid IL or missing references)
		//IL_05b6: Unknown result type (might be due to invalid IL or missing references)
		Camera main = Camera.main;
		if ((Object)(object)main == (Object)null)
		{
			return;
		}
		if (Time.time > nextScan)
		{
			nextScan = Time.time + 2f;
			foreach (int item in (from kv in craft
				where (Object)(object)kv.Value.a == (Object)null
				select kv.Key).ToList())
			{
				Drop(craft[item]);
				craft.Remove(item);
			}
			Aircraft[] array = Object.FindObjectsByType<Aircraft>(FindObjectsSortMode.None);
			foreach (Aircraft val in array)
			{
				if ((Object)(object)val != (Object)null && !craft.ContainsKey(((Object)val).GetInstanceID()))
				{
					craft[((Object)val).GetInstanceID()] = new A
					{
						a = val,
						seen = Time.time
					};
				}
			}
		}
		foreach (A value in craft.Values)
		{
			if ((Object)(object)value.a == (Object)null)
			{
				continue;
			}
			float num2 = 0f;
			float num3 = 100f;
			try
			{
				num2 = ((Unit)value.a).speed;
				num3 = ((Unit)value.a).radarAlt;
			}
			catch
			{
			}
			bool flag = false;
			try
			{
				flag = ((Unit)value.a).disabled;
			}
			catch
			{
			}
			bool flag2 = num2 < 0.5f && num3 < 6f && !flag;
			if (!value.shellsDone && Time.time - value.seen > 1.5f)
			{
				value.shellsDone = true;
			}
			value.still = (flag2 ? (value.still + Time.deltaTime) : 0f);
			if (flag2 && value.still > 60f && Time.time > value.nextRoof)
			{
				value.nextRoof = Time.time + 5f;
				value.roofed = Roofed(value.a);
			}
			if (((num2 > 14f) | flag) || !WinterPlugin.ParkedSnow.Value)
			{
				if (value.shells != null)
				{
					foreach (GameObject shell in value.shells)
					{
						if ((Object)(object)shell != (Object)null)
						{
							Object.Destroy((Object)(object)shell);
						}
					}
					value.shells = null;
					if (!flag && value.cover > 0.05f)
					{
						Blast(((Component)value.a).transform.position, 2f * value.cover);
					}
				}
				value.cover = 0f;
				value.shownCover = -1f;
			}
			Vector3 val2;
			if (value.cover > 0.02f)
			{
				val2 = ((Component)value.a).transform.position - ((Component)main).transform.position;
				bool flag3 = val2.sqrMagnitude < 36000000f;
				if ((value.shells == null) & flag3)
				{
					value.shells = BuildShells(value.a, StageMat(0));
					if (value.shells == null)
					{
						value.cover = 0f;
					}
				}
				int num4 = Mathf.Clamp(Mathf.CeilToInt(value.cover * 8f) - 1, 0, 7);
				if (value.shells != null && num4 != (int)value.shownCover)
				{
					value.shownCover = num4;
					Material sharedMaterial = StageMat(num4);
					foreach (GameObject shell2 in value.shells)
					{
						if ((Object)(object)shell2 != (Object)null)
						{
							((Renderer)shell2.GetComponent<MeshRenderer>()).sharedMaterial = sharedMaterial;
						}
					}
				}
			}
			val2 = ((Component)value.a).transform.position - ((Component)main).transform.position;
			bool flag4 = val2.sqrMagnitude < 16000000f;
			float num5 = 0f;
			if ((WinterPlugin.GearSnow.Value & flag4) && !flag)
			{
				if (num3 < 3.5f && num2 > 6f)
				{
					num5 = Mathf.Clamp(num2 * 5f, 0f, 600f);
				}
				else if (num3 < 30f && num2 > 40f)
				{
					num5 = Mathf.Clamp((30f - num3) * num2 * 0.15f, 0f, 400f);
				}
			}
			if (num5 > 0f && (Object)(object)value.spray == (Object)null)
			{
				value.spray = MakeSpray(((Component)value.a).transform);
			}
			if ((Object)(object)value.spray != (Object)null)
			{
				EmissionModule emission = value.spray.emission;
				emission.rateOverTime = new ParticleSystem.MinMaxCurve(num5);
				float num6 = ((num3 < 3.5f) ? 0.3f : num3);
				((Component)value.spray).transform.position = ((Component)value.a).transform.position - Vector3.up * Mathf.Max(0.3f, num6) - ((Component)value.a).transform.forward * 3f;
				MainModule main2 = value.spray.main;
				main2.startSpeed = new MinMaxCurve(2f, 3f + num2 * 0.08f);
			}
		}
	}

	private static ParticleSystem MakeSpray(Transform parent)
	{
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		//IL_004e: Unknown result type (might be due to invalid IL or missing references)
		//IL_005f: Unknown result type (might be due to invalid IL or missing references)
		//IL_007f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0098: Unknown result type (might be due to invalid IL or missing references)
		//IL_009d: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ad: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e7: Expected Obj, but got Unknown
		//IL_00f1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fb: Unknown result type (might be due to invalid IL or missing references)
		//IL_0100: Unknown result type (might be due to invalid IL or missing references)
		//IL_0107: Unknown result type (might be due to invalid IL or missing references)
		//IL_0111: Unknown result type (might be due to invalid IL or missing references)
		//IL_0116: Unknown result type (might be due to invalid IL or missing references)
		//IL_012d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0132: Unknown result type (might be due to invalid IL or missing references)
		//IL_0143: Unknown result type (might be due to invalid IL or missing references)
		//IL_0148: Unknown result type (might be due to invalid IL or missing references)
		//IL_0156: Unknown result type (might be due to invalid IL or missing references)
		//IL_0161: Unknown result type (might be due to invalid IL or missing references)
		//IL_0166: Unknown result type (might be due to invalid IL or missing references)
		//IL_0190: Unknown result type (might be due to invalid IL or missing references)
		ParticleSystem val = Weather.MakeSystem("WinterGearSnow", 1500);
		((Component)val).transform.SetParent(parent, true);
		MainModule main = val.main;
		main.loop = true;
		main.startLifetime = new MinMaxCurve(1.2f, 3f);
		main.startSize = new MinMaxCurve(1.5f, 4.5f);
		main.gravityModifier = new ParticleSystem.MinMaxCurve(0.25f);
		main.startColor = new MinMaxGradient(new Color(0.96f, 0.97f, 1f, 0.55f), new Color(0.85f, 0.88f, 0.92f, 0.4f));
		ShapeModule shape = val.shape;
		shape.shapeType = (ParticleSystemShapeType)5;
		shape.scale = new Vector3(6f, 0.5f, 4f);
		ColorOverLifetimeModule colorOverLifetime = val.colorOverLifetime;
		colorOverLifetime.enabled = true;
		Gradient val2 = new Gradient();
		val2.SetKeys(new GradientColorKey[2]
		{
			new GradientColorKey(Color.white, 0f),
			new GradientColorKey(Color.white, 1f)
		}, new GradientAlphaKey[2]
		{
			new GradientAlphaKey(0.9f, 0f),
			new GradientAlphaKey(0f, 1f)
		});
		colorOverLifetime.color = new ParticleSystem.MinMaxGradient(val2);
		SizeOverLifetimeModule sizeOverLifetime = val.sizeOverLifetime;
		sizeOverLifetime.enabled = true;
		sizeOverLifetime.size = new MinMaxCurve(1f, AnimationCurve.Linear(0f, 0.6f, 1f, 2.2f));
		val.Play();
		return val;
	}

	private static void Drop(A x)
	{
		if ((Object)(object)x.spray != (Object)null)
		{
			Object.Destroy((Object)(object)((Component)x.spray).gameObject);
		}
		if (x.shells == null)
		{
			return;
		}
		foreach (GameObject shell in x.shells)
		{
			if ((Object)(object)shell != (Object)null)
			{
				Object.Destroy((Object)(object)shell);
			}
		}
	}

	private static bool Roofed(Aircraft a)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		//IL_003a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0044: Unknown result type (might be due to invalid IL or missing references)
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		//IL_0056: Unknown result type (might be due to invalid IL or missing references)
		//IL_005b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0065: Unknown result type (might be due to invalid IL or missing references)
		//IL_006a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0076: Unknown result type (might be due to invalid IL or missing references)
		//IL_007b: Unknown result type (might be due to invalid IL or missing references)
		//IL_007c: Unknown result type (might be due to invalid IL or missing references)
		//IL_007d: Unknown result type (might be due to invalid IL or missing references)
		//IL_007e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0083: Unknown result type (might be due to invalid IL or missing references)
		//IL_009f: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a4: Unknown result type (might be due to invalid IL or missing references)
		Vector3 val = ((Component)a).transform.position + Vector3.up * 1.5f;
		Vector3[] array = new Vector3[3]
		{
			Vector3.zero,
			((Component)a).transform.forward * 4f,
			-((Component)a).transform.forward * 4f
		};
		foreach (Vector3 val2 in array)
		{
			RaycastHit[] array2 = Physics.RaycastAll(val + val2, Vector3.up, 60f, -1, (QueryTriggerInteraction)1);
			for (int j = 0; j < array2.Length; j++)
			{
				RaycastHit val3 = array2[j];
				if ((Object)(object)val3.collider != (Object)null && !((Component)val3.collider).transform.IsChildOf(((Component)a).transform))
				{
					return true;
				}
			}
		}
		return false;
	}

	internal static void Clear()
	{
		foreach (A value in craft.Values)
		{
			Drop(value);
		}
		craft.Clear();
	}

	private static float VN(int x, int y, int p)
	{
		x = (x % p + p) % p;
		y = (y % p + p) % p;
		int num = x * 374761393 + y * 668265263;
		int num2 = (num ^ (num >>> 13)) * 1274126177;
		return (float)(uint)((num2 ^ (num2 >>> 16)) & 0xFFFF) / 65535f;
	}

	private static float Noise(float x, float y, int p)
	{
		int num = Mathf.FloorToInt(x);
		int num2 = Mathf.FloorToInt(y);
		float num3 = x - (float)num;
		float num4 = y - (float)num2;
		num3 = num3 * num3 * (3f - 2f * num3);
		num4 = num4 * num4 * (3f - 2f * num4);
		return Mathf.Lerp(Mathf.Lerp(VN(num, num2, p), VN(num + 1, num2, p), num3), Mathf.Lerp(VN(num, num2 + 1, p), VN(num + 1, num2 + 1, p), num3), num4);
	}

	private static Material StageMat(int st)
	{
		//IL_0100: Unknown result type (might be due to invalid IL or missing references)
		//IL_0105: Unknown result type (might be due to invalid IL or missing references)
		//IL_011c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0125: Expected Obj, but got Unknown
		//IL_01af: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b4: Unknown result type (might be due to invalid IL or missing references)
		//IL_01dd: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e2: Unknown result type (might be due to invalid IL or missing references)
		//IL_01fb: Expected Obj, but got Unknown
		if (stageMats == null)
		{
			float[] array = new float[65536];
			for (int i = 0; i < 256; i++)
			{
				for (int j = 0; j < 256; j++)
				{
					float num = (float)j / 256f;
					float num2 = (float)i / 256f;
					array[i * 256 + j] = Noise(num * 4f, num2 * 4f, 4) * 0.5f + Noise(num * 9f, num2 * 9f, 9) * 0.3f + Noise(num * 23f, num2 * 23f, 23) * 0.2f;
				}
			}
			Shader val = Shader.Find("Universal Render Pipeline/Particles/Lit");
			stageMats = new Material[8];
			for (int k = 0; k < 8; k++)
			{
				float num3 = ((float)k + 1f) / 8f;
				float num4 = 1f - num3 * 1.05f;
				Texture2D val2 = new Texture2D(256, 256, (TextureFormat)4, true)
				{
					name = "winter_aircraft_snow_" + k,
					wrapMode = (TextureWrapMode)0
				};
				Color32[] array2 = new Color32[65536];
				for (int l = 0; l < array2.Length; l++)
				{
					float num5 = Mathf.Clamp01((array[l] - num4) / 0.16f);
					num5 = num5 * num5 * (3f - 2f * num5) * Mathf.Lerp(0.75f, 1f, num3);
					float num6 = 0.92f + 0.08f * array[l];
					array2[l] = new Color32((byte)(236f * num6), (byte)(242f * num6), (byte)(252f * num6), (byte)(num5 * 255f));
				}
				val2.SetPixels32(array2);
				val2.Apply(true, true);
				Material val3 = new Material(val)
				{
					name = "WinterAircraftSnow" + k
				};
				val3.SetFloat("_Surface", 1f);
				val3.SetFloat("_Blend", 0f);
				val3.SetFloat("_ZWrite", 0f);
				val3.SetFloat("_SrcBlend", 5f);
				val3.SetFloat("_DstBlend", 10f);
				val3.EnableKeyword("_SURFACE_TYPE_TRANSPARENT");
				val3.renderQueue = 2550 + k;
				val3.SetTexture("_BaseMap", (Texture)(object)val2);
				val3.mainTexture = (Texture)(object)val2;
				val3.SetFloat("_Smoothness", 0.25f);
				val3.SetFloat("_Metallic", 0f);
				stageMats[k] = val3;
			}
		}
		return stageMats[Mathf.Clamp(st, 0, 7)];
	}

	private static List<GameObject> BuildShells(Aircraft a, Material mat)
	{
		//IL_0169: Unknown result type (might be due to invalid IL or missing references)
		//IL_016e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0173: Unknown result type (might be due to invalid IL or missing references)
		//IL_0177: Unknown result type (might be due to invalid IL or missing references)
		//IL_017c: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a6: Unknown result type (might be due to invalid IL or missing references)
		//IL_01cc: Unknown result type (might be due to invalid IL or missing references)
		//IL_01f2: Unknown result type (might be due to invalid IL or missing references)
		//IL_0233: Unknown result type (might be due to invalid IL or missing references)
		//IL_023c: Unknown result type (might be due to invalid IL or missing references)
		//IL_025d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0264: Expected Obj, but got Unknown
		List<GameObject> list = new List<GameObject>();
		HashSet<Renderer> hashSet = new HashSet<Renderer>();
		LODGroup[] componentsInChildren = ((Component)a).GetComponentsInChildren<LODGroup>();
		for (int i = 0; i < componentsInChildren.Length; i++)
		{
			LOD[] lODs = componentsInChildren[i].GetLODs();
			if (lODs.Length < 2)
			{
				continue;
			}
			HashSet<Renderer> hashSet2 = new HashSet<Renderer>(lODs[0].renderers);
			for (int j = 1; j < lODs.Length; j++)
			{
				Renderer[] renderers = lODs[j].renderers;
				foreach (Renderer val in renderers)
				{
					if ((Object)(object)val != (Object)null && !hashSet2.Contains(val))
					{
						hashSet.Add(val);
					}
				}
			}
		}
		MeshRenderer[] componentsInChildren2 = ((Component)a).GetComponentsInChildren<MeshRenderer>();
		foreach (MeshRenderer val2 in componentsInChildren2)
		{
			if (!((Renderer)val2).enabled || hashSet.Contains((Renderer)(object)val2) || ((Object)val2).name.StartsWith("Winter"))
			{
				continue;
			}
			MeshFilter component = ((Component)val2).GetComponent<MeshFilter>();
			if (!((Object)(object)component == (Object)null) && !((Object)(object)component.sharedMesh == (Object)null) && (!((Object)(object)((Renderer)val2).sharedMaterial != (Object)null) || (!((Object)((Renderer)val2).sharedMaterial).name.ToLower().Contains("glass") && !((Object)((Renderer)val2).sharedMaterial).name.ToLower().Contains("canopy"))))
			{
				Vector3 val3 = ((Component)val2).transform.InverseTransformDirection(Vector3.up);
				Vector3 normalized = val3.normalized;
				string key = ((Object)component.sharedMesh).GetInstanceID() + "_" + Mathf.RoundToInt(normalized.x * 10f) + "_" + Mathf.RoundToInt(normalized.y * 10f) + "_" + Mathf.RoundToInt(normalized.z * 10f);
				if (!shellCache.TryGetValue(key, out var value))
				{
					value = (shellCache[key] = Shell(component.sharedMesh, normalized, ((Component)val2).transform.lossyScale));
				}
				if (!((Object)(object)value == (Object)null))
				{
					GameObject val5 = new GameObject("WinterParkedSnow");
					val5.transform.SetParent(((Component)val2).transform, false);
					val5.AddComponent<MeshFilter>().sharedMesh = value;
					MeshRenderer val6 = val5.AddComponent<MeshRenderer>();
					((Renderer)val6).sharedMaterial = mat;
					((Renderer)val6).shadowCastingMode = (ShadowCastingMode)0;
					list.Add(val5);
				}
			}
		}
		if (list.Count <= 0)
		{
			return null;
		}
		return list;
	}

	private static Mesh Shell(Mesh src, Vector3 up, Vector3 scale)
	{
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		//IL_0042: Unknown result type (might be due to invalid IL or missing references)
		//IL_023e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0243: Unknown result type (might be due to invalid IL or missing references)
		//IL_024e: Unknown result type (might be due to invalid IL or missing references)
		//IL_007f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0084: Unknown result type (might be due to invalid IL or missing references)
		//IL_0093: Unknown result type (might be due to invalid IL or missing references)
		//IL_0098: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ac: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ae: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bb: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00df: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e1: Unknown result type (might be due to invalid IL or missing references)
		//IL_0265: Unknown result type (might be due to invalid IL or missing references)
		//IL_026c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0273: Unknown result type (might be due to invalid IL or missing references)
		//IL_027b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0283: Unknown result type (might be due to invalid IL or missing references)
		//IL_028c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0292: Unknown result type (might be due to invalid IL or missing references)
		//IL_029a: Expected Obj, but got Unknown
		//IL_011a: Unknown result type (might be due to invalid IL or missing references)
		//IL_011c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0123: Unknown result type (might be due to invalid IL or missing references)
		//IL_0125: Unknown result type (might be due to invalid IL or missing references)
		//IL_012c: Unknown result type (might be due to invalid IL or missing references)
		//IL_012e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0141: Unknown result type (might be due to invalid IL or missing references)
		//IL_0146: Unknown result type (might be due to invalid IL or missing references)
		//IL_0149: Unknown result type (might be due to invalid IL or missing references)
		//IL_014e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0153: Unknown result type (might be due to invalid IL or missing references)
		//IL_0156: Unknown result type (might be due to invalid IL or missing references)
		//IL_015e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0165: Unknown result type (might be due to invalid IL or missing references)
		//IL_0167: Unknown result type (might be due to invalid IL or missing references)
		//IL_0168: Unknown result type (might be due to invalid IL or missing references)
		//IL_016d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0170: Unknown result type (might be due to invalid IL or missing references)
		//IL_0177: Unknown result type (might be due to invalid IL or missing references)
		//IL_018b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0192: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a6: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d5: Unknown result type (might be due to invalid IL or missing references)
		MeshData meshData = MeshData.Get(src);
		if (meshData?.pos == null)
		{
			return null;
		}
		List<Vector3> list = new List<Vector3>();
		List<Vector3> list2 = new List<Vector3>();
		List<Vector2> list3 = new List<Vector2>();
		List<int> list4 = new List<int>();
		List<Color> list5 = new List<Color>();
		float num = 0.03f / Mathf.Max(0.01f, Mathf.Abs(Vector3.Dot(scale, up)));
		int[][] sub = meshData.sub;
		foreach (int[] array in sub)
		{
			for (int j = 0; j + 2 < array.Length; j += 3)
			{
				Vector3 val = meshData.pos[array[j]];
				Vector3 val2 = meshData.pos[array[j + 1]];
				Vector3 val3 = meshData.pos[array[j + 2]];
				Vector3 val4 = Vector3.Cross(val2 - val, val3 - val);
				if (val4.sqrMagnitude < 1E-10f)
				{
					continue;
				}
				val4.Normalize();
				float num2 = Vector3.Dot(val4, up);
				if (!(num2 < 0.5f))
				{
					float num3 = Mathf.Clamp01((num2 - 0.5f) / 0.35f);
					int count = list.Count;
					Vector3[] array2 = new Vector3[3] { val, val2, val3 };
					for (int k = 0; k < array2.Length; k++)
					{
						Vector3 val5 = array2[k] + up * num;
						list.Add(val5);
						list2.Add(val4);
						Vector3 val6 = Vector3.Scale(val5, scale);
						list3.Add(new Vector2((val6.x + val6.y * 0.3f) * 0.3f, (val6.z + val6.y * 0.3f) * 0.3f));
						list5.Add(new Color(1f, 1f, 1f, num3 * num3 * (3f - 2f * num3)));
					}
					list4.Add(count);
					list4.Add(count + 1);
					list4.Add(count + 2);
				}
			}
		}
		if (list4.Count == 0)
		{
			return null;
		}
		Mesh val7 = new Mesh
		{
			name = "WinterParkedSnow",
			indexFormat = (list.Count > 65000) ? IndexFormat.UInt32 : IndexFormat.UInt16
		};
		val7.SetVertices(list);
		val7.SetNormals(list2);
		val7.SetUVs(0, list3);
		val7.SetColors(list5);
		val7.SetTriangles(list4, 0);
		val7.RecalculateBounds();
		val7.UploadMeshData(true);
		return val7;
	}
}
