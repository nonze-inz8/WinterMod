using System;
using System.Reflection;
using UnityEngine;
using static UnityEngine.ParticleSystem;
using UnityEngine.Rendering;

namespace WinterMod;

internal static class Weather
{
	private struct P(string n, float c, float s, float w, float t, float v, float p, float sz, float f = 0f, float r = 0f, float d = 0f)
	{
		public string name = n;

		public float cond = c;

		public float snow = s;

		public float windMs = w;

		public float turb = t;

		public float visKm = v;

		public float puffs = p;

		public float size = sz;

		public float flash = f;

		public float rain = r;

		public float dark = d;
	}

	private static class GameWeather
	{
		private static LevelInfo lv;

		private static float nextFind;

		private static float nextPush;

		private static bool saved;

		private static float sCond;

		private static float sWind;

		private static float sTurb;

		private static float lastWind = -99f;

		private static float lastTurb = -99f;

		private static float lastCond = -99f;

		private static FieldInfo fCond;

		private static FieldInfo fWindSpeed;

		private static FieldInfo fTurb;

		internal static void Apply(bool on, float cond, float windMs, float turb)
		{
			if ((Object)(object)lv == (Object)null && Time.unscaledTime > nextFind)
			{
				nextFind = Time.unscaledTime + 3f;
				lv = Object.FindFirstObjectByType<LevelInfo>();
				saved = false;
				lastWind = (lastTurb = (lastCond = -99f));
			}
			if ((Object)(object)lv == (Object)null)
			{
				return;
			}
			if ((object)fCond == null)
			{
				fCond = typeof(LevelInfo).GetField("conditions", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic);
			}
			if ((object)fWindSpeed == null)
			{
				fWindSpeed = typeof(LevelInfo).GetField("windSpeed", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic);
			}
			if ((object)fTurb == null)
			{
				fTurb = typeof(LevelInfo).GetField("windTurbulence", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic);
			}
			try
			{
				if (!on)
				{
					if (saved)
					{
						fCond?.SetValue(lv, sCond);
						lv.SetWindSpeed(sWind, 2f);
						lv.SetWindTurbulence(sTurb);
						saved = false;
						lastWind = (lastTurb = (lastCond = -99f));
					}
					return;
				}
				if (!saved)
				{
					saved = true;
					sCond = ((fCond != null) ? ((float)fCond.GetValue(lv)) : 0f);
					sWind = ((fWindSpeed != null) ? Convert.ToSingle(fWindSpeed.GetValue(lv)) : 0f);
					sTurb = ((fTurb != null) ? Convert.ToSingle(fTurb.GetValue(lv)) : 0f);
				}
				float num = Mathf.Min(0.95f, Mathf.Lerp(sCond, cond, 0.85f));
				if (Mathf.Abs(num - lastCond) > 0.01f)
				{
					lastCond = num;
					fCond?.SetValue(lv, num);
				}
				float num2 = Mathf.Lerp(sWind, windMs, 0.7f);
				float num3 = Mathf.Lerp(sTurb, turb, 0.6f);
				if (Mathf.Abs(num2 - lastWind) > 0.5f || Mathf.Abs(num3 - lastTurb) > 0.03f)
				{
					lastWind = num2;
					lastTurb = num3;
					lv.SetWindSpeed(num2, 2f);
					lv.SetWindTurbulence(num3);
				}
			}
			catch (Exception ex)
			{
				WinterPlugin.R("!! game weather: " + ex.Message);
				fCond = null;
			}
		}
	}

	internal static class Lightning
	{
		internal static float Bright;

		private static float next = 5f;

		private static float decay;

		private static Texture2D white;

		internal static void Tick()
		{
			if (Flash <= 0f || Underwater || (Object)(object)MainCam == (Object)null)
			{
				Bright = 0f;
				return;
			}
			if (Time.time > next)
			{
				next = Time.time + Random.Range(6f, 22f);
				Bright = Random.Range(0.35f, 0.8f);
				decay = Random.Range(4f, 9f);
				if (Random.value < 0.5f)
				{
					next = Time.time + Random.Range(0.12f, 0.3f);
				}
			}
			Bright = Mathf.MoveTowards(Bright, 0f, Time.deltaTime * decay);
		}

		internal static void Draw()
		{
			//IL_0011: Unknown result type (might be due to invalid IL or missing references)
			//IL_0017: Invalid comparison between Unknown and I4
			//IL_004e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0073: Unknown result type (might be due to invalid IL or missing references)
			//IL_0093: Unknown result type (might be due to invalid IL or missing references)
			//IL_0029: Unknown result type (might be due to invalid IL or missing references)
			//IL_0033: Expected Obj, but got Unknown
			//IL_003a: Unknown result type (might be due to invalid IL or missing references)
			if (!(Bright < 0.01f) && (int)Event.current.type == 7)
			{
				if ((Object)(object)white == (Object)null)
				{
					white = new Texture2D(1, 1);
					white.SetPixel(0, 0, Color.white);
					white.Apply();
				}
				Color color = GUI.color;
				GUI.color = new Color(0.85f, 0.9f, 1f, Bright * 0.45f * Light);
				GUI.DrawTexture(new Rect(0f, 0f, (float)Screen.width, (float)Screen.height), (Texture)(object)white);
				GUI.color = color;
			}
		}
	}

	internal static class Haze
	{
		private static bool gameFogEnabled;

		private static float gameDensity = -1f;

		private static float appliedDensity = -1f;

		private static bool hasApplied;

		internal static float Mul => Mathf.Clamp(Mathf.Lerp(1f, 3.2f, Mathf.InverseLerp(25f, 0.5f, VisKm)), 1f, 3.2f);

		internal static void Hide()
		{
			if (hasApplied)
			{
				if (Mathf.Approximately(RenderSettings.fogDensity, appliedDensity))
				{
					RenderSettings.fog = gameFogEnabled;
					RenderSettings.fogDensity = gameDensity;
				}
				hasApplied = false;
				gameDensity = (appliedDensity = -1f);
			}
		}

		internal static void Tick()
		{
			if (Underwater || (Object)(object)MainCam == (Object)null || !WinterPlugin.GameWeatherOn.Value)
			{
				Hide();
				return;
			}
			if (!hasApplied || !Mathf.Approximately(RenderSettings.fogDensity, appliedDensity))
			{
				gameFogEnabled = RenderSettings.fog;
				gameDensity = RenderSettings.fogDensity;
			}
			float fogBlend = Mathf.SmoothStep(0f, 1f, Mathf.InverseLerp(25f, 1.2f, VisKm));
			float fogNeed = Mathf.Clamp(2.0f / Mathf.Max(VisKm * 1000f, 450f), 0f, 0.0038f);
			appliedDensity = Mathf.Max(gameDensity * Mul, Mathf.Lerp(gameDensity, fogNeed, fogBlend));
			if (fogBlend > 0.02f)
			{
				RenderSettings.fog = true;
			}
			RenderSettings.fogDensity = appliedDensity;
			hasApplied = true;
		}

		internal static void Push()
		{
			if (Underwater || !WinterPlugin.GameWeatherOn.Value || !hasApplied)
			{
				return;
			}
			if (!Mathf.Approximately(RenderSettings.fogDensity, appliedDensity))
			{
				gameFogEnabled = RenderSettings.fog;
				gameDensity = RenderSettings.fogDensity;
			}
			float fogBlend = Mathf.SmoothStep(0f, 1f, Mathf.InverseLerp(25f, 1.2f, VisKm));
			float fogNeed = Mathf.Clamp(2.0f / Mathf.Max(VisKm * 1000f, 450f), 0f, 0.0038f);
			appliedDensity = Mathf.Max(gameDensity * Mul, Mathf.Lerp(gameDensity, fogNeed, fogBlend));
			if (fogBlend > 0.02f)
			{
				RenderSettings.fog = true;
			}
			RenderSettings.fogDensity = appliedDensity;
		}
	}

	private static class Puffs
	{
		private static GameObject go;

		private static Mesh mesh;

		private const int N = 110;

		private const float Half = 750f;

		private const float Top = 1400f;

		private static float ground = float.NaN;

		private static float nextRay;

		private static Vector3[] pos;

		private static Vector3[] v;

		private static float[] size;

		private static float[] alpha;

		private static float[] dist;

		private static int[] order;

		private static Color[] col;

		private static Vector2[] uv;

		internal static void Hide()
		{
			if ((Object)(object)go != (Object)null && go.activeSelf)
			{
				go.SetActive(false);
			}
		}

		internal static void Tick()
		{
			//IL_0029: Unknown result type (might be due to invalid IL or missing references)
			//IL_002e: Unknown result type (might be due to invalid IL or missing references)
			//IL_004b: Unknown result type (might be due to invalid IL or missing references)
			//IL_006f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0095: Unknown result type (might be due to invalid IL or missing references)
			//IL_009f: Expected Obj, but got Unknown
			//IL_00a9: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ae: Unknown result type (might be due to invalid IL or missing references)
			//IL_00be: Expected Obj, but got Unknown
			//IL_0368: Unknown result type (might be due to invalid IL or missing references)
			//IL_037c: Unknown result type (might be due to invalid IL or missing references)
			//IL_015b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0180: Unknown result type (might be due to invalid IL or missing references)
			//IL_0196: Unknown result type (might be due to invalid IL or missing references)
			//IL_019b: Unknown result type (might be due to invalid IL or missing references)
			//IL_01e1: Unknown result type (might be due to invalid IL or missing references)
			//IL_01e6: Unknown result type (might be due to invalid IL or missing references)
			//IL_0200: Unknown result type (might be due to invalid IL or missing references)
			//IL_0205: Unknown result type (might be due to invalid IL or missing references)
			//IL_021f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0224: Unknown result type (might be due to invalid IL or missing references)
			//IL_023e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0243: Unknown result type (might be due to invalid IL or missing references)
			//IL_02ec: Unknown result type (might be due to invalid IL or missing references)
			//IL_02f1: Unknown result type (might be due to invalid IL or missing references)
			//IL_02fb: Unknown result type (might be due to invalid IL or missing references)
			//IL_0300: Unknown result type (might be due to invalid IL or missing references)
			//IL_03bf: Unknown result type (might be due to invalid IL or missing references)
			//IL_03c4: Unknown result type (might be due to invalid IL or missing references)
			//IL_0414: Unknown result type (might be due to invalid IL or missing references)
			//IL_041a: Unknown result type (might be due to invalid IL or missing references)
			//IL_0421: Unknown result type (might be due to invalid IL or missing references)
			//IL_0435: Unknown result type (might be due to invalid IL or missing references)
			//IL_043b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0442: Unknown result type (might be due to invalid IL or missing references)
			//IL_0456: Unknown result type (might be due to invalid IL or missing references)
			//IL_0473: Unknown result type (might be due to invalid IL or missing references)
			//IL_0475: Unknown result type (might be due to invalid IL or missing references)
			//IL_0481: Unknown result type (might be due to invalid IL or missing references)
			//IL_048d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0495: Unknown result type (might be due to invalid IL or missing references)
			//IL_049c: Unknown result type (might be due to invalid IL or missing references)
			//IL_04a1: Unknown result type (might be due to invalid IL or missing references)
			//IL_04a2: Unknown result type (might be due to invalid IL or missing references)
			//IL_04a7: Unknown result type (might be due to invalid IL or missing references)
			//IL_04e3: Unknown result type (might be due to invalid IL or missing references)
			//IL_04e8: Unknown result type (might be due to invalid IL or missing references)
			//IL_04f0: Unknown result type (might be due to invalid IL or missing references)
			//IL_04f5: Unknown result type (might be due to invalid IL or missing references)
			//IL_05bc: Unknown result type (might be due to invalid IL or missing references)
			//IL_05c1: Unknown result type (might be due to invalid IL or missing references)
			//IL_05c3: Unknown result type (might be due to invalid IL or missing references)
			//IL_0604: Unknown result type (might be due to invalid IL or missing references)
			//IL_0671: Unknown result type (might be due to invalid IL or missing references)
			//IL_0675: Unknown result type (might be due to invalid IL or missing references)
			//IL_067a: Unknown result type (might be due to invalid IL or missing references)
			//IL_067c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0680: Unknown result type (might be due to invalid IL or missing references)
			//IL_0685: Unknown result type (might be due to invalid IL or missing references)
			//IL_0694: Unknown result type (might be due to invalid IL or missing references)
			//IL_0696: Unknown result type (might be due to invalid IL or missing references)
			//IL_0698: Unknown result type (might be due to invalid IL or missing references)
			//IL_069d: Unknown result type (might be due to invalid IL or missing references)
			//IL_069f: Unknown result type (might be due to invalid IL or missing references)
			//IL_06a4: Unknown result type (might be due to invalid IL or missing references)
			//IL_06b2: Unknown result type (might be due to invalid IL or missing references)
			//IL_06b4: Unknown result type (might be due to invalid IL or missing references)
			//IL_06b6: Unknown result type (might be due to invalid IL or missing references)
			//IL_06bb: Unknown result type (might be due to invalid IL or missing references)
			//IL_06bd: Unknown result type (might be due to invalid IL or missing references)
			//IL_06c2: Unknown result type (might be due to invalid IL or missing references)
			//IL_06d0: Unknown result type (might be due to invalid IL or missing references)
			//IL_06d2: Unknown result type (might be due to invalid IL or missing references)
			//IL_06d4: Unknown result type (might be due to invalid IL or missing references)
			//IL_06d9: Unknown result type (might be due to invalid IL or missing references)
			//IL_06db: Unknown result type (might be due to invalid IL or missing references)
			//IL_06e0: Unknown result type (might be due to invalid IL or missing references)
			//IL_06ee: Unknown result type (might be due to invalid IL or missing references)
			//IL_06f0: Unknown result type (might be due to invalid IL or missing references)
			//IL_06f2: Unknown result type (might be due to invalid IL or missing references)
			//IL_06f7: Unknown result type (might be due to invalid IL or missing references)
			//IL_06f9: Unknown result type (might be due to invalid IL or missing references)
			//IL_06fe: Unknown result type (might be due to invalid IL or missing references)
			//IL_0716: Unknown result type (might be due to invalid IL or missing references)
			//IL_073d: Unknown result type (might be due to invalid IL or missing references)
			//IL_073f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0740: Unknown result type (might be due to invalid IL or missing references)
			//IL_0742: Unknown result type (might be due to invalid IL or missing references)
			//IL_0747: Unknown result type (might be due to invalid IL or missing references)
			//IL_0749: Unknown result type (might be due to invalid IL or missing references)
			//IL_074a: Unknown result type (might be due to invalid IL or missing references)
			//IL_074c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0751: Unknown result type (might be due to invalid IL or missing references)
			//IL_0753: Unknown result type (might be due to invalid IL or missing references)
			//IL_0754: Unknown result type (might be due to invalid IL or missing references)
			//IL_0756: Unknown result type (might be due to invalid IL or missing references)
			//IL_075b: Unknown result type (might be due to invalid IL or missing references)
			//IL_075d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0551: Unknown result type (might be due to invalid IL or missing references)
			//IL_0557: Unknown result type (might be due to invalid IL or missing references)
			//IL_0559: Unknown result type (might be due to invalid IL or missing references)
			//IL_055a: Unknown result type (might be due to invalid IL or missing references)
			//IL_055c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0561: Unknown result type (might be due to invalid IL or missing references)
			//IL_0563: Unknown result type (might be due to invalid IL or missing references)
			//IL_0564: Unknown result type (might be due to invalid IL or missing references)
			//IL_0566: Unknown result type (might be due to invalid IL or missing references)
			//IL_056b: Unknown result type (might be due to invalid IL or missing references)
			//IL_056d: Unknown result type (might be due to invalid IL or missing references)
			//IL_056e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0570: Unknown result type (might be due to invalid IL or missing references)
			//IL_0575: Unknown result type (might be due to invalid IL or missing references)
			//IL_0577: Unknown result type (might be due to invalid IL or missing references)
			Camera main = MainCam;
			float puffK = PuffK;
			if ((Object)(object)main == (Object)null || Underwater || puffK < 0.02f)
			{
				Hide();
				return;
			}
			Vector3 position = ((Component)main).transform.position;
			if (Time.time > nextRay)
			{
				nextRay = Time.time + 0.5f;
				float f = GroundBelow(position);
				if (!float.IsNaN(f))
				{
					ground = f;
				}
			}
			if (float.IsNaN(ground))
			{
				ground = position.y - 200f;
			}
			if ((Object)(object)go == (Object)null)
			{
				go = new GameObject("WinterBlizzardClouds");
				Object.DontDestroyOnLoad((Object)(object)go);
				mesh = new Mesh
				{
					name = "WinterBlizzardClouds"
				};
				mesh.MarkDynamic();
				pos = new Vector3[N];
				size = new float[N];
				alpha = new float[N];
				dist = new float[N];
				order = new int[N];
				v = new Vector3[N * 4];
				col = new Color[N * 4];
				uv = new Vector2[N * 4];
				int[] array = new int[N * 6];
				for (int i = 0; i < N; i++)
				{
					order[i] = i;
					pos[i] = new Vector3(position.x + Random.Range(-750f, 750f), Random.Range(0f, 1400f), position.z + Random.Range(-750f, 750f));
					size[i] = Random.Range(110f, 260f);
					alpha[i] = Random.Range(0.45f, 1f);
					uv[i * 4] = new Vector2(0f, 0f);
					uv[i * 4 + 1] = new Vector2(1f, 0f);
					uv[i * 4 + 2] = new Vector2(1f, 1f);
					uv[i * 4 + 3] = new Vector2(0f, 1f);
					array[i * 6] = i * 4;
					array[i * 6 + 1] = i * 4 + 2;
					array[i * 6 + 2] = i * 4 + 1;
					array[i * 6 + 3] = i * 4;
					array[i * 6 + 4] = i * 4 + 3;
					array[i * 6 + 5] = i * 4 + 2;
				}
				mesh.vertices = v;
				mesh.uv = uv;
				mesh.colors = col;
				mesh.triangles = array;
				mesh.bounds = new Bounds(Vector3.zero, Vector3.one * 1000000f);
				go.AddComponent<MeshFilter>().sharedMesh = mesh;
				MeshRenderer val = go.AddComponent<MeshRenderer>();
				((Renderer)val).sharedMaterial = Soft();
				((Renderer)val).shadowCastingMode = (ShadowCastingMode)0;
				((Renderer)val).receiveShadows = false;
				((Renderer)val).lightProbeUsage = (LightProbeUsage)0;
			}
			if (!go.activeSelf)
			{
				go.SetActive(true);
			}
			go.transform.position = Vector3.zero;
			go.transform.rotation = Quaternion.identity;
			float num = 4f + WindMs * 1.1f + 10f * WinterPlugin.SnowfallWind.Value;
			float deltaTime = Time.deltaTime;
			for (int j = 0; j < N; j++)
			{
				Vector3 val2 = pos[j];
				val2.x += num * deltaTime;
				val2.z += num * 0.25f * deltaTime;
				val2.y += Mathf.Sin(Time.time * 0.05f + (float)j) * 0.6f * deltaTime;
				val2.x = position.x + Wrap(val2.x - position.x);
				val2.z = position.z + Wrap(val2.z - position.z);
				val2.y = Mathf.Repeat(val2.y, 1400f);
				pos[j] = val2;
				Vector3 val3 = new Vector3(val2.x, ground + val2.y, val2.z) - position;
				dist[j] = 0f - val3.sqrMagnitude;
			}
			if (Time.frameCount % 3 == 0)
			{
				for (int j = 0; j < N; j++)
				{
					order[j] = j;
				}
				Array.Sort(dist, order);
			}
			Vector3 right = ((Component)main).transform.right;
			Vector3 up = ((Component)main).transform.up;
			int num3 = ((!WinterPlugin.LowPerf.Value) ? 1 : 2);
			for (int k = 0; k < N; k++)
			{
				int num4 = order[k];
				if (num3 > 1 && (num4 & 1) == 1)
				{
					int num5 = k * 4;
					col[num5] = (col[num5 + 1] = (col[num5 + 2] = (col[num5 + 3] = default)));
					continue;
				}
				Vector3 val4 = new Vector3(pos[num4].x, ground + pos[num4].y, pos[num4].z);
				float num6 = Vector3.Distance(val4, position);
				float num7 = Mathf.Clamp01((num6 - size[num4] * 0.3f) / 220f);
				float num8 = 1f - Mathf.Clamp01((num6 - 525f) / 225.00002f);
				float num9 = val4.y - ground;
				float num10 = Mathf.Clamp01(num9 / 120f) * (1f - Mathf.Clamp01((num9 - 900f) / 500f));
				float num11 = Mathf.Min(0.32f, 0.11f * puffK * alpha[num4]) * num7 * num8 * num10;
				float num12 = size[num4] * 0.5f;
				Vector3 val5 = right * num12;
				Vector3 val6 = up * num12;
				int num13 = k * 4;
				v[num13] = val4 - val5 - val6;
				v[num13 + 1] = val4 + val5 - val6;
				v[num13 + 2] = val4 + val5 + val6;
				v[num13 + 3] = val4 - val5 + val6;
				Color puffBase = Color.Lerp(new Color(0.88f, 0.91f, 0.95f), RenderSettings.fogColor, 0.40f);
				Color val7 = new Color(puffBase.r, puffBase.g, puffBase.b, num11);
				col[num13] = (col[num13 + 1] = (col[num13 + 2] = (col[num13 + 3] = val7)));
			}
			mesh.vertices = v;
			mesh.colors = col;
		}

		private static float Wrap(float x)
		{
			return Mathf.Repeat(x + 750f, 1500f) - 750f;
		}
	}

	private static class Drift
	{
		private static ParticleSystem ps;

		private const int G = 9;

		private const float Span = 360f;

		private static readonly float[] hgt = new float[81];

		private static Vector3 gridCentre;

		private static bool gridOk;

		private static float nextGrid;

		private static float emitAcc;

		internal static void Hide()
		{
			if ((Object)(object)ps != (Object)null && ((Component)ps).gameObject.activeSelf)
			{
				((Component)ps).gameObject.SetActive(false);
			}
		}

		private static float Height(float x, float z)
		{
			float num = (x - gridCentre.x) / 360f * 8f + 4f;
			float num2 = (z - gridCentre.z) / 360f * 8f + 4f;
			int num3 = Mathf.Clamp((int)num, 0, 7);
			int num4 = Mathf.Clamp((int)num2, 0, 7);
			float num5 = Mathf.Clamp01(num - (float)num3);
			float num6 = Mathf.Clamp01(num2 - (float)num4);
			float num7 = Mathf.Lerp(hgt[num4 * 9 + num3], hgt[num4 * 9 + num3 + 1], num5);
			float num8 = Mathf.Lerp(hgt[(num4 + 1) * 9 + num3], hgt[(num4 + 1) * 9 + num3 + 1], num5);
			return Mathf.Lerp(num7, num8, num6);
		}

		internal static void Tick()
		{
			//IL_0045: Unknown result type (might be due to invalid IL or missing references)
			//IL_004a: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a1: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a2: Unknown result type (might be due to invalid IL or missing references)
			//IL_0057: Unknown result type (might be due to invalid IL or missing references)
			//IL_0068: Unknown result type (might be due to invalid IL or missing references)
			//IL_0079: Unknown result type (might be due to invalid IL or missing references)
			//IL_007e: Unknown result type (might be due to invalid IL or missing references)
			//IL_017f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0185: Unknown result type (might be due to invalid IL or missing references)
			//IL_018b: Unknown result type (might be due to invalid IL or missing references)
			//IL_00bd: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d9: Unknown result type (might be due to invalid IL or missing references)
			//IL_00fe: Unknown result type (might be due to invalid IL or missing references)
			//IL_010c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0111: Unknown result type (might be due to invalid IL or missing references)
			//IL_01f1: Unknown result type (might be due to invalid IL or missing references)
			//IL_01f6: Unknown result type (might be due to invalid IL or missing references)
			//IL_020c: Unknown result type (might be due to invalid IL or missing references)
			//IL_021d: Unknown result type (might be due to invalid IL or missing references)
			//IL_022c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0231: Unknown result type (might be due to invalid IL or missing references)
			//IL_023a: Unknown result type (might be due to invalid IL or missing references)
			//IL_0249: Unknown result type (might be due to invalid IL or missing references)
			//IL_024e: Unknown result type (might be due to invalid IL or missing references)
			//IL_025d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0262: Unknown result type (might be due to invalid IL or missing references)
			//IL_0273: Unknown result type (might be due to invalid IL or missing references)
			//IL_0296: Unknown result type (might be due to invalid IL or missing references)
			//IL_029b: Unknown result type (might be due to invalid IL or missing references)
			//IL_02a5: Unknown result type (might be due to invalid IL or missing references)
			//IL_02ac: Expected Obj, but got Unknown
			//IL_02b6: Unknown result type (might be due to invalid IL or missing references)
			//IL_02c0: Unknown result type (might be due to invalid IL or missing references)
			//IL_02c5: Unknown result type (might be due to invalid IL or missing references)
			//IL_02cc: Unknown result type (might be due to invalid IL or missing references)
			//IL_02d6: Unknown result type (might be due to invalid IL or missing references)
			//IL_02db: Unknown result type (might be due to invalid IL or missing references)
			//IL_02f2: Unknown result type (might be due to invalid IL or missing references)
			//IL_02f7: Unknown result type (might be due to invalid IL or missing references)
			//IL_0308: Unknown result type (might be due to invalid IL or missing references)
			//IL_030d: Unknown result type (might be due to invalid IL or missing references)
			//IL_031e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0323: Unknown result type (might be due to invalid IL or missing references)
			//IL_0334: Unknown result type (might be due to invalid IL or missing references)
			//IL_0339: Unknown result type (might be due to invalid IL or missing references)
			//IL_0347: Unknown result type (might be due to invalid IL or missing references)
			//IL_0128: Unknown result type (might be due to invalid IL or missing references)
			//IL_0143: Unknown result type (might be due to invalid IL or missing references)
			//IL_0411: Unknown result type (might be due to invalid IL or missing references)
			//IL_044a: Unknown result type (might be due to invalid IL or missing references)
			//IL_045d: Unknown result type (might be due to invalid IL or missing references)
			//IL_048f: Unknown result type (might be due to invalid IL or missing references)
			//IL_04cb: Unknown result type (might be due to invalid IL or missing references)
			//IL_0510: Unknown result type (might be due to invalid IL or missing references)
			//IL_0515: Unknown result type (might be due to invalid IL or missing references)
			//IL_0524: Unknown result type (might be due to invalid IL or missing references)
			Camera main = MainCam;
			float num = Mathf.Clamp01(WinterPlugin.SnowfallWind.Value + WindAdd);
			if ((Object)(object)main == (Object)null || Underwater || num < 0.2f || !WinterPlugin.GroundDrift.Value)
			{
				Hide();
				return;
			}
			Vector3 position = ((Component)main).transform.position;
			if (!(Time.time > nextGrid))
			{
				Vector2 val = new Vector2(position.x - gridCentre.x, position.z - gridCentre.z);
				if (!(val.sqrMagnitude > 3600f))
				{
					goto IL_017f;
				}
			}
			nextGrid = Time.time + 0.5f;
			gridCentre = position;
			gridOk = true;
			RaycastHit val2 = default;
			for (int i = 0; i < 9; i++)
			{
				for (int j = 0; j < 9; j++)
				{
					float num2 = position.x + ((float)j - 4f) * 360f / 8f;
					float num3 = position.z + ((float)i - 4f) * 360f / 8f;
					float num4 = float.NaN;
					if (Physics.Raycast(new Vector3(num2, position.y + 3000f, num3), Vector3.down, out val2, 30000f, -1, (QueryTriggerInteraction)1))
					{
						num4 = val2.point.y;
					}
					if (float.IsNaN(num4))
					{
						gridOk = false;
						num4 = position.y - 1000f;
					}
					hgt[i * 9 + j] = num4;
				}
			}
			goto IL_017f;
			IL_017f:
			float num5 = position.y - Height(position.x, position.z);
			float num6 = Mathf.Clamp01(1f - (num5 - 120f) / 280f);
			if (!gridOk || num6 <= 0.01f)
			{
				Hide();
				return;
			}
			if ((Object)(object)ps == (Object)null)
			{
				ps = MakeSystem("WinterDrift", 5000);
				MainModule main2 = ps.main;
				main2.loop = true;
				main2.startLifetime = new MinMaxCurve(1.2f, 2.6f);
				main2.startSpeed = new ParticleSystem.MinMaxCurve(0f);
				EmissionModule emission = ps.emission;
				emission.rateOverTime = new ParticleSystem.MinMaxCurve(0f);
				ShapeModule shape = ps.shape;
				shape.enabled = false;
				NoiseModule noise = ps.noise;
				noise.enabled = true;
				noise.strength = new ParticleSystem.MinMaxCurve(0.35f);
				noise.frequency = 0.25f;
				noise.quality = (ParticleSystemNoiseQuality)0;
				ColorOverLifetimeModule colorOverLifetime = ps.colorOverLifetime;
				colorOverLifetime.enabled = true;
				Gradient val3 = new Gradient();
				val3.SetKeys(new GradientColorKey[2]
				{
					new GradientColorKey(Color.white, 0f),
					new GradientColorKey(Color.white, 1f)
				}, new GradientAlphaKey[4]
				{
					new GradientAlphaKey(0f, 0f),
					new GradientAlphaKey(1f, 0.3f),
					new GradientAlphaKey(0.8f, 0.7f),
					new GradientAlphaKey(0f, 1f)
				});
				colorOverLifetime.color = new ParticleSystem.MinMaxGradient(val3);
				ParticleSystemRenderer component = ((Component)ps).GetComponent<ParticleSystemRenderer>();
				component.renderMode = (ParticleSystemRenderMode)1;
				component.lengthScale = 2.5f;
				component.velocityScale = 0.06f;
				ps.Play();
			}
			if (!((Component)ps).gameObject.activeSelf)
			{
				((Component)ps).gameObject.SetActive(true);
				ps.Play();
			}
			float num7 = 3f + 11f * num;
			emitAcc += Time.deltaTime * 1400f * num * num6 * (WinterPlugin.LowPerf.Value ? 0.4f : 1f);
			int num8 = Mathf.Min((int)emitAcc, 400);
			emitAcc -= num8;
			EmitParams val4 = default;
			for (int k = 0; k < num8; k++)
			{
				float num9 = Mathf.Sqrt(Random.value) * 360f * 0.5f;
				float num10 = Random.value * (float)Math.PI * 2f;
				float num11 = position.x + Mathf.Cos(num10) * num9;
				float num12 = position.z + Mathf.Sin(num10) * num9;
				val4.position = new Vector3(num11, Height(num11, num12) + Random.Range(0.05f, 0.9f), num12);
				val4.velocity = new Vector3(num7 * Random.Range(0.8f, 1.2f), Random.Range(-0.1f, 0.35f), Random.Range(-0.8f, 1.2f));
				val4.startSize = Random.Range(0.15f, 0.55f);
				val4.startColor = (Color32)new Color(0.95f, 0.97f, 1f, (0.18f + 0.15f * Blizzard) * num6);
				ps.Emit(val4, 1);
			}
		}
	}

	private static readonly P[] Presets = new P[12]
	{
		new P("Авто", 0f, 0f, 0f, 0f, 0f, 0f, 1f, 0f, 0f, 0f),
		new P("Как в миссии", -1f, 0.6f, 4f, 0.1f, 40f, 0.3f, 1f, 0f, 0f, 0f),
		new P("Ясно", 0.05f, 0f, 3f, 0.05f, 60f, 0f, 1f, 0f, 0f, 0f),
		new P("Облачно", 0.5f, 0.05f, 6f, 0.15f, 25f, 0.15f, 1f, 0f, 0f, 0.45f),
		new P("Лёгкий снег", 0.6f, 0.6f, 4f, 0.1f, 12f, 0.3f, 0.9f, 0f, 0f, 0.35f),
		new P("Снегопад", 0.72f, 1.6f, 7f, 0.2f, 5f, 0.6f, 1f, 0f, 0f, 0.50f),
		new P("Сильный снегопад", 0.85f, 2.8f, 10f, 0.3f, 2.5f, 0.85f, 1.15f, 0f, 0f, 0.68f),
		new P("Метель", 0.95f, 3.6f, 17f, 0.55f, 1.2f, 1.1f, 1.1f, 0f, 0f, 0.78f),
		new P("Буран", 1f, 4.6f, 26f, 0.85f, 0.5f, 1.7f, 1f, 0f, 0f, 0.25f),
		new P("Ледяной туман", 0.6f, 0.25f, 1f, 0.02f, 0.9f, 0.5f, 0.45f, 0f, 0f, 0.15f),
		new P("Снежная гроза", 1f, 3.2f, 15f, 0.7f, 1.6f, 0.9f, 1.15f, 1f, 0f, 0.95f),
		new P("Туман", 0.55f, 0f, 1f, 0.02f, 0.6f, 0.9f, 1f, 0f, 0f, 0.20f)
	};

	internal static Camera MainCam;

	internal static float CamGlobalY;

	internal static bool Underwater;

	internal static float StormDark;

	private static readonly RaycastHit[] hitBuf = new RaycastHit[8];

	private static float lastSoftLight = -1f;

	internal static bool RefreshCamera()
	{
		Camera c = Camera.main;
		if ((Object)(object)c != (Object)null)
		{
			MainCam = c;
		}
		if ((Object)(object)MainCam == (Object)null)
		{
			Underwater = false;
			return false;
		}
		float y = ((Component)MainCam).transform.position.y;
		try
		{
			y = GlobalPositionExtensions.GlobalPosition(((Component)MainCam).transform).y;
		}
		catch
		{
		}
		CamGlobalY = y;
		Underwater = y < 0.15f;
		return true;
	}

	internal static int Current = 5;

	internal static float Snow = 1f;

	internal static float Rain;

	internal static float WindMs = 5f;

	internal static float Turb = 0.1f;

	internal static float VisKm = 20f;

	internal static float PuffK;

	internal static float SizeK = 1f;

	internal static float Flash;

	internal static float Cond = 0.6f;

	private static Material soft;

	internal static float Light = 1f;

	private static LevelInfo lvl;

	private static float nextLvl;

	internal static string[] ModeNames => Array.ConvertAll(Presets, (P x) => L.T(x.name));

	internal static float DensityMul => Snow;

	internal static float WindAdd => Mathf.Clamp01((WindMs - 4f) / 22f);

	internal static float Blizzard => Mathf.Clamp01((Snow - 1.8f) / 2.2f + PuffK * 0.3f);

	internal static float Intensity => Snow;

	internal static void Tick()
	{
		RefreshCamera();
		int num = Mathf.Clamp(WinterPlugin.WeatherMode.Value, 0, Presets.Length - 1);
		if (num == 0)
		{
			float? num2 = TimeCtl.Get();
			Current = 5;
			if (num2.HasValue)
			{
				int num3 = (int)(Mathf.FloorToInt(num2.Value * 60f / 40f) * 2654435761u) ^ -1640531527;
				int num4 = (num3 ^ (num3 >>> 15)) * -2048144777;
				float num5 = (float)(uint)((num4 ^ (num4 >>> 13)) & 0xFFFF) / 65535f;
				int[] array = new int[16]
				{
					2, 3, 3, 4, 4, 5, 5, 5, 6, 6,
					7, 7, 8, 9, 10, 11
				};
				Current = array[Mathf.Min(array.Length - 1, (int)(num5 * (float)array.Length))];
			}
		}
		else
		{
			Current = num;
		}
		P p = Presets[Current];
		float num6 = Time.deltaTime / 10f;
		Snow = Mathf.MoveTowards(Snow, p.snow, num6 * 5f);
		Rain = Mathf.MoveTowards(Rain, p.rain, num6 * 3f);
		WindMs = Mathf.MoveTowards(WindMs, p.windMs, num6 * 26f);
		Turb = Mathf.MoveTowards(Turb, p.turb, num6);
		VisKm = Mathf.MoveTowards(VisKm, p.visKm, num6 * 60f * Mathf.Max(0.05f, Mathf.Abs(VisKm - p.visKm) / 60f));
		PuffK = Mathf.MoveTowards(PuffK, p.puffs, num6 * 2f);
		SizeK = Mathf.MoveTowards(SizeK, p.size, num6);
		StormDark = Mathf.MoveTowards(StormDark, p.dark, num6 * 2f);
		Flash = p.flash;
		if (p.cond >= 0f)
		{
			Cond = Mathf.MoveTowards(Cond, p.cond, num6);
		}
		GameWeather.Apply(p.cond >= 0f && WinterPlugin.GameWeatherOn.Value, Cond, WindMs, Turb);
		UpdateLight();
		if (Underwater)
		{
			Haze.Hide();
			Puffs.Hide();
			Drift.Hide();
			Lightning.Bright = 0f;
			return;
		}
		Haze.Tick();
		Puffs.Tick();
		Drift.Tick();
		Lightning.Tick();
	}

	internal static void Hide()
	{
		Haze.Hide();
		Drift.Hide();
		Puffs.Hide();
		GameWeather.Apply(on: false, 0f, 0f, 0f);
	}

	internal static Material Soft()
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0032: Expected Obj, but got Unknown
		//IL_00a6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ab: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b7: Expected Obj, but got Unknown
		//IL_0138: Unknown result type (might be due to invalid IL or missing references)
		if ((Object)(object)soft != (Object)null)
		{
			return soft;
		}
		soft = new Material(Shader.Find("Universal Render Pipeline/Particles/Unlit"))
		{
			name = "WinterSoft"
		};
		soft.SetFloat("_Surface", 1f);
		soft.SetFloat("_ZWrite", 0f);
		soft.EnableKeyword("_SURFACE_TYPE_TRANSPARENT");
		soft.renderQueue = 3000;
		soft.SetFloat("_SrcBlend", 5f);
		soft.SetFloat("_DstBlend", 10f);
		Texture2D val = new Texture2D(64, 64, (TextureFormat)4, true)
		{
			name = "winter_soft"
		};
		for (int i = 0; i < 64; i++)
		{
			for (int j = 0; j < 64; j++)
			{
				float num = ((float)j - 31.5f) / 31.5f;
				float num2 = ((float)i - 31.5f) / 31.5f;
				float num3 = Mathf.Clamp01(1f - Mathf.Sqrt(num * num + num2 * num2));
				val.SetPixel(j, i, new Color(1f, 1f, 1f, num3 * num3 * (0.65f + 0.35f * Mathf.PerlinNoise((float)j * 0.15f, (float)i * 0.15f))));
			}
		}
		val.Apply(true, true);
		soft.SetTexture("_BaseMap", (Texture)(object)val);
		soft.mainTexture = (Texture)(object)val;
		return soft;
	}

	internal static ParticleSystem MakeSystem(string name, int max)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Expected Obj, but got Unknown
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		GameObject val = new GameObject(name);
		Object.DontDestroyOnLoad((Object)val);
		ParticleSystem val2 = val.AddComponent<ParticleSystem>();
		val2.Stop(true, (ParticleSystemStopBehavior)0);
		MainModule main = val2.main;
		main.maxParticles = max;
		main.simulationSpace = (ParticleSystemSimulationSpace)1;
		main.playOnAwake = false;
		ParticleSystemRenderer component = val.GetComponent<ParticleSystemRenderer>();
		((Renderer)component).sharedMaterial = Soft();
		((Renderer)component).shadowCastingMode = (ShadowCastingMode)0;
		((Renderer)component).receiveShadows = false;
		return val2;
	}

	internal static float GroundBelow(Vector3 p)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		//IL_0058: Unknown result type (might be due to invalid IL or missing references)
		int count = Physics.RaycastNonAlloc(p + Vector3.up * 5f, Vector3.down, hitBuf, 30000f, -1, (QueryTriggerInteraction)1);
		for (int i = 0; i < count; i++)
		{
			RaycastHit val = hitBuf[i];
			if ((Object)(object)val.collider != (Object)null && (Object)(object)val.collider.attachedRigidbody == (Object)null)
			{
				return val.point.y;
			}
		}
		return float.NaN;
	}

	private static void UpdateLight()
	{
		//IL_00c9: Unknown result type (might be due to invalid IL or missing references)
		//IL_0067: Unknown result type (might be due to invalid IL or missing references)
		if ((Object)(object)lvl == (Object)null && Time.unscaledTime > nextLvl)
		{
			nextLvl = Time.unscaledTime + 3f;
			lvl = Object.FindFirstObjectByType<LevelInfo>();
		}
		float num = 0.5f;
		try
		{
			if ((Object)(object)lvl != (Object)null && (Object)(object)lvl.sun != (Object)null)
			{
				num = 0f - ((Component)lvl.sun).transform.forward.y;
			}
		}
		catch
		{
		}
		Light = Mathf.Lerp(0.3f, 1f, Mathf.Clamp01((num + 0.05f) / 0.25f));
		if ((Object)(object)soft != (Object)null && Mathf.Abs(Light - lastSoftLight) > 0.005f)
		{
			lastSoftLight = Light;
			soft.SetColor("_BaseColor", new Color(Light, Light, Light, 1f));
		}
	}
}
