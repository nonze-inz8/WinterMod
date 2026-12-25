using UnityEngine;
using static UnityEngine.ParticleSystem;
using UnityEngine.Rendering;

namespace WinterMod;

internal static class SnowFall
{
	private static GameObject go;

	private static ParticleSystem ps;

	private static ParticleSystemRenderer psr;

	private static Camera cam;

	private static float density = -1f;

	private static float size = -1f;

	private static float wind = -1f;

	private static float lastLight = -1f;

	private static Particle[] buf;

	private static Material flakeMat;

	private static bool high;

	private static readonly Vector3 Box = new Vector3(76f, 36f, 76f);

	private const int MaxFlakes = 16000;

	internal static void Hide()
	{
		if ((Object)(object)go != (Object)null && go.activeSelf)
		{
			go.SetActive(false);
		}
	}

	internal static void Tick()
	{
		//IL_0064: Unknown result type (might be due to invalid IL or missing references)
		//IL_0069: Unknown result type (might be due to invalid IL or missing references)
		//IL_006a: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fa: Unknown result type (might be due to invalid IL or missing references)
		//IL_0106: Unknown result type (might be due to invalid IL or missing references)
		//IL_007b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0187: Unknown result type (might be due to invalid IL or missing references)
		//IL_018c: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b3: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d2: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d7: Unknown result type (might be due to invalid IL or missing references)
		//IL_0200: Unknown result type (might be due to invalid IL or missing references)
		//IL_0228: Unknown result type (might be due to invalid IL or missing references)
		//IL_02df: Unknown result type (might be due to invalid IL or missing references)
		//IL_02e9: Unknown result type (might be due to invalid IL or missing references)
		//IL_02ee: Unknown result type (might be due to invalid IL or missing references)
		//IL_0304: Unknown result type (might be due to invalid IL or missing references)
		//IL_0309: Unknown result type (might be due to invalid IL or missing references)
		//IL_030b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0310: Unknown result type (might be due to invalid IL or missing references)
		//IL_0315: Unknown result type (might be due to invalid IL or missing references)
		//IL_031c: Unknown result type (might be due to invalid IL or missing references)
		//IL_033f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0346: Unknown result type (might be due to invalid IL or missing references)
		//IL_0503: Unknown result type (might be due to invalid IL or missing references)
		//IL_0368: Unknown result type (might be due to invalid IL or missing references)
		//IL_036f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0392: Unknown result type (might be due to invalid IL or missing references)
		//IL_0399: Unknown result type (might be due to invalid IL or missing references)
		//IL_03bb: Unknown result type (might be due to invalid IL or missing references)
		//IL_03c2: Unknown result type (might be due to invalid IL or missing references)
		//IL_03e5: Unknown result type (might be due to invalid IL or missing references)
		//IL_03ec: Unknown result type (might be due to invalid IL or missing references)
		//IL_0415: Unknown result type (might be due to invalid IL or missing references)
		//IL_0421: Unknown result type (might be due to invalid IL or missing references)
		//IL_0456: Unknown result type (might be due to invalid IL or missing references)
		//IL_045e: Unknown result type (might be due to invalid IL or missing references)
		//IL_046a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0472: Unknown result type (might be due to invalid IL or missing references)
		//IL_047e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0486: Unknown result type (might be due to invalid IL or missing references)
		//IL_0492: Unknown result type (might be due to invalid IL or missing references)
		//IL_042a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0436: Unknown result type (might be due to invalid IL or missing references)
		//IL_04a3: Unknown result type (might be due to invalid IL or missing references)
		//IL_04a5: Unknown result type (might be due to invalid IL or missing references)
		//IL_04a7: Unknown result type (might be due to invalid IL or missing references)
		//IL_043f: Unknown result type (might be due to invalid IL or missing references)
		//IL_044b: Unknown result type (might be due to invalid IL or missing references)
		Camera main = Weather.MainCam;
		if ((Object)(object)main == (Object)null)
		{
			main = Camera.main;
		}
		if ((Object)(object)main != (Object)null)
		{
			cam = main;
		}
		if ((Object)(object)cam == (Object)null)
		{
			return;
		}
		if (Weather.Underwater)
		{
			Hide();
			return;
		}
		if ((Object)(object)go == (Object)null)
		{
			Create();
		}
		if ((Object)(object)go == (Object)null)
		{
			return;
		}
		if (!go.activeSelf)
		{
			go.SetActive(true);
		}
		Vector3 position = ((Component)cam).transform.position;
		float y = Weather.CamGlobalY;
		if (high && y < 3300f)
		{
			high = false;
		}
		else if (!high && y > 3700f)
		{
			high = true;
		}
		if ((Object)(object)psr != (Object)null && ((Renderer)psr).enabled == high)
		{
			((Renderer)psr).enabled = !high;
		}
		if (high)
		{
			return;
		}
		Vector3 val = position + Vector3.up * 8f;
		go.transform.position = val;
		float seaLocalY = position.y - y;
		float num = WinterPlugin.SnowfallDensity.Value * Weather.DensityMul;
		float num2 = WinterPlugin.SnowfallSize.Value * Weather.SizeK;
		float num3 = Mathf.Clamp01(WinterPlugin.SnowfallWind.Value + Weather.WindAdd);
		num = Mathf.Round(num * 50f) / 50f;
		num3 = Mathf.Round(num3 * 50f) / 50f;
		if (num2 != size)
		{
			size = num2;
			MainModule main2 = ps.main;
			float num4 = Mathf.Clamp(num2, 0.3f, 3f);
			main2.startSize = new MinMaxCurve(0.04f * num4, 0.11f * num4);
		}
		if (num3 != wind)
		{
			wind = num3;
			VelocityOverLifetimeModule velocityOverLifetime = ps.velocityOverLifetime;
			float num5 = Mathf.Clamp01(num3) * 9f;
			velocityOverLifetime.x = new MinMaxCurve(-0.6f + num5, 0.9f + num5 * 1.3f);
			velocityOverLifetime.z = new MinMaxCurve(-0.6f + num5 * 0.3f, 0.6f + num5 * 0.5f);
		}
		int num6 = Mathf.Clamp((int)(11000f * num * (WinterPlugin.LowPerf.Value ? 0.45f : 1f)), 0, MaxFlakes);
		if (buf == null)
		{
			buf = new Particle[MaxFlakes];
		}
		int num7 = ps.GetParticles(buf);
		if (num7 < num6)
		{
			ps.Emit(Mathf.Min(num6 - num7, (num7 < 200) ? 8000 : 1000));
			num7 = ps.GetParticles(buf);
		}
		if (num7 > num6)
		{
			num7 = Mathf.Max(num6, num7 - 600);
		}
		Vector3 val2 = Box * 0.5f;
		for (int i = 0; i < num7; i++)
		{
			Vector3 val3 = buf[i].position - val;
			bool flag = false;
			if (val3.x > val2.x)
			{
				val3.x -= Box.x;
				flag = true;
			}
			else if (val3.x < 0f - val2.x)
			{
				val3.x += Box.x;
				flag = true;
			}
			if (val3.y > val2.y)
			{
				val3.y -= Box.y;
				flag = true;
			}
			else if (val3.y < 0f - val2.y)
			{
				val3.y += Box.y;
				flag = true;
			}
			if (val3.z > val2.z)
			{
				val3.z -= Box.z;
				flag = true;
			}
			else if (val3.z < 0f - val2.z)
			{
				val3.z += Box.z;
				flag = true;
			}
			if (val.y + val3.y < seaLocalY + 0.15f)
			{
				val3.y = val2.y - Random.Range(0f, 4f);
				flag = true;
			}
			if (flag)
			{
				if (Mathf.Abs(val3.x) > val2.x || Mathf.Abs(val3.y) > val2.y || Mathf.Abs(val3.z) > val2.z)
				{
					val3 = new Vector3(Random.Range(0f - val2.x, val2.x), Random.Range(0f - val2.y, val2.y), Random.Range(0f - val2.z, val2.z));
				}
				buf[i].position = val + val3;
			}
		}
		ps.SetParticles(buf, num7);
		if ((Object)(object)flakeMat != (Object)null)
		{
			float light = Weather.Light;
			if (Mathf.Abs(light - lastLight) > 0.005f)
			{
				lastLight = light;
				flakeMat.SetColor("_BaseColor", new Color(light, light, light, 0.55f + 0.25f * light));
			}
		}
	}

	private static void Create()
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Expected Obj, but got Unknown
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		//IL_003e: Unknown result type (might be due to invalid IL or missing references)
		//IL_004e: Unknown result type (might be due to invalid IL or missing references)
		//IL_005f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0075: Unknown result type (might be due to invalid IL or missing references)
		//IL_0095: Unknown result type (might be due to invalid IL or missing references)
		//IL_009a: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00db: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f7: Unknown result type (might be due to invalid IL or missing references)
		//IL_0102: Unknown result type (might be due to invalid IL or missing references)
		//IL_0111: Unknown result type (might be due to invalid IL or missing references)
		//IL_0116: Unknown result type (might be due to invalid IL or missing references)
		//IL_0133: Unknown result type (might be due to invalid IL or missing references)
		//IL_0149: Unknown result type (might be due to invalid IL or missing references)
		//IL_015f: Unknown result type (might be due to invalid IL or missing references)
		//IL_016e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0173: Unknown result type (might be due to invalid IL or missing references)
		//IL_0184: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a7: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ac: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b6: Unknown result type (might be due to invalid IL or missing references)
		//IL_01bd: Expected Obj, but got Unknown
		//IL_01c7: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d1: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d6: Unknown result type (might be due to invalid IL or missing references)
		//IL_01dd: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e7: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ec: Unknown result type (might be due to invalid IL or missing references)
		//IL_0203: Unknown result type (might be due to invalid IL or missing references)
		//IL_0208: Unknown result type (might be due to invalid IL or missing references)
		//IL_0219: Unknown result type (might be due to invalid IL or missing references)
		//IL_021e: Unknown result type (might be due to invalid IL or missing references)
		//IL_022f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0234: Unknown result type (might be due to invalid IL or missing references)
		//IL_0245: Unknown result type (might be due to invalid IL or missing references)
		//IL_024a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0258: Unknown result type (might be due to invalid IL or missing references)
		//IL_02b0: Unknown result type (might be due to invalid IL or missing references)
		//IL_02b5: Unknown result type (might be due to invalid IL or missing references)
		//IL_02c2: Expected Obj, but got Unknown
		//IL_03ab: Unknown result type (might be due to invalid IL or missing references)
		//IL_03b0: Unknown result type (might be due to invalid IL or missing references)
		//IL_03bd: Expected Obj, but got Unknown
		//IL_0381: Unknown result type (might be due to invalid IL or missing references)
		//IL_0388: Expected Obj, but got Unknown
		//IL_0424: Unknown result type (might be due to invalid IL or missing references)
		//IL_049f: Unknown result type (might be due to invalid IL or missing references)
		go = new GameObject("WinterSnowfall");
		Object.DontDestroyOnLoad((Object)(object)go);
		ps = go.AddComponent<ParticleSystem>();
		ps.Stop(true, (ParticleSystemStopBehavior)0);
		MainModule main = ps.main;
		main.loop = true;
		main.startLifetime = new ParticleSystem.MinMaxCurve(1000000f);
		main.startSpeed = new ParticleSystem.MinMaxCurve(0f);
		main.startSize = new MinMaxCurve(0.04f, 0.11f);
		main.startColor = new ParticleSystem.MinMaxGradient(new Color(1f, 1f, 1f, 0.9f));
		main.simulationSpace = (ParticleSystemSimulationSpace)1;
		main.gravityModifier = new ParticleSystem.MinMaxCurve(0f);
		main.maxParticles = MaxFlakes;
		main.playOnAwake = true;
		EmissionModule emission = ps.emission;
		emission.rateOverTime = new ParticleSystem.MinMaxCurve(0f);
		ShapeModule shape = ps.shape;
		shape.shapeType = (ParticleSystemShapeType)5;
		shape.scale = Box;
		VelocityOverLifetimeModule velocityOverLifetime = ps.velocityOverLifetime;
		velocityOverLifetime.enabled = true;
		velocityOverLifetime.space = (ParticleSystemSimulationSpace)1;
		velocityOverLifetime.x = new MinMaxCurve(-0.6f, 0.9f);
		velocityOverLifetime.y = new MinMaxCurve(-2.2f, -1.2f);
		velocityOverLifetime.z = new MinMaxCurve(-0.6f, 0.6f);
		NoiseModule noise = ps.noise;
		noise.enabled = true;
		noise.strength = new ParticleSystem.MinMaxCurve(0.6f);
		noise.frequency = 0.3f;
		noise.quality = (ParticleSystemNoiseQuality)0;
		ColorOverLifetimeModule colorOverLifetime = ps.colorOverLifetime;
		colorOverLifetime.enabled = false;
		Gradient val = new Gradient();
		val.SetKeys(new GradientColorKey[2]
		{
			new GradientColorKey(Color.white, 0f),
			new GradientColorKey(Color.white, 1f)
		}, new GradientAlphaKey[4]
		{
			new GradientAlphaKey(0f, 0f),
			new GradientAlphaKey(0.9f, 0.1f),
			new GradientAlphaKey(0.9f, 0.85f),
			new GradientAlphaKey(0f, 1f)
		});
		colorOverLifetime.color = new ParticleSystem.MinMaxGradient(val);
		ParticleSystemRenderer component = go.GetComponent<ParticleSystemRenderer>();
		psr = component;
		component.renderMode = (ParticleSystemRenderMode)0;
		((Renderer)component).shadowCastingMode = (ShadowCastingMode)0;
		((Renderer)component).receiveShadows = false;
		component.maxParticleSize = 0.006f;
		Shader val2 = Shader.Find("Universal Render Pipeline/Particles/Unlit");
		Material val3 = null;
		if ((Object)(object)val2 != (Object)null)
		{
			val3 = new Material(val2)
			{
				name = "WinterSnowflake"
			};
			val3.SetFloat("_Surface", 1f);
			val3.SetFloat("_Blend", 0f);
			val3.SetFloat("_SrcBlend", 5f);
			val3.SetFloat("_DstBlend", 10f);
			val3.SetFloat("_ZWrite", 0f);
			val3.EnableKeyword("_SURFACE_TYPE_TRANSPARENT");
			val3.renderQueue = 3000;
		}
		else
		{
			ParticleSystemRenderer[] array = Resources.FindObjectsOfTypeAll<ParticleSystemRenderer>();
			foreach (ParticleSystemRenderer val4 in array)
			{
				if ((Object)(object)val4 != (Object)null && (Object)(object)((Renderer)val4).sharedMaterial != (Object)null && ((Object)((Renderer)val4).sharedMaterial).name.ToLower().Contains("smoke"))
				{
					val3 = new Material(((Renderer)val4).sharedMaterial);
					break;
				}
			}
		}
		if ((Object)(object)val3 != (Object)null)
		{
			Texture2D val5 = new Texture2D(32, 32, (TextureFormat)4, true)
			{
				name = "snowflake"
			};
			for (int j = 0; j < 32; j++)
			{
				for (int k = 0; k < 32; k++)
				{
					float num = ((float)k - 15.5f) / 15.5f;
					float num2 = ((float)j - 15.5f) / 15.5f;
					float num3 = Mathf.Clamp01(1f - Mathf.Sqrt(num * num + num2 * num2));
					num3 *= num3;
					val5.SetPixel(k, j, new Color(1f, 1f, 1f, num3));
				}
			}
			val5.Apply(true);
			val3.mainTexture = (Texture)(object)val5;
			if (val3.HasProperty("_BaseMap"))
			{
				val3.SetTexture("_BaseMap", (Texture)(object)val5);
			}
			if (val3.HasProperty("_BaseColor"))
			{
				val3.SetColor("_BaseColor", new Color(1f, 1f, 1f, 0.85f));
			}
			((Renderer)component).sharedMaterial = val3;
			flakeMat = val3;
		}
		WinterPlugin.R("snowfall: shader " + (((Object)(object)val2 != (Object)null) ? ((Object)val2).name : "fallback"));
		ps.Play();
	}

	static SnowFall()
	{
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
	}
}
