using System.Collections;
using System.Collections.Generic;
using System.Reflection;
using UnityEngine;
using static UnityEngine.ParticleSystem;

namespace WinterMod;

internal static class SnowDust
{
	private static readonly HashSet<int> done = new HashSet<int>();

	private static readonly string[] Words = new string[7] { "dust", "sand", "downwash", "dirt", "debris", "collapse", "impact" };

	private static readonly string[] Not = new string[19]
	{
		"water", "spray", "foam", "splash", "fire", "flame", "spark", "muzzle", "glow", "light",
		"oil", "steam", "smoke", "contrail", "trail", "rocket", "exhaust", "flare", "laser"
	};

	internal static int Count;

	internal static Color Snow(Color c)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0051: Unknown result type (might be due to invalid IL or missing references)
		//IL_0057: Unknown result type (might be due to invalid IL or missing references)
		float num = Mathf.Lerp(0.3f * c.r + 0.59f * c.g + 0.11f * c.b, 1f, 0.7f) * 0.96f;
		return new Color(num * 0.97f, num * 0.99f, num * 1.03f, c.a);
	}

	private static Gradient Snow(Gradient g)
	{
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		//IL_0037: Unknown result type (might be due to invalid IL or missing references)
		//IL_003c: Unknown result type (might be due to invalid IL or missing references)
		//IL_003e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0048: Unknown result type (might be due to invalid IL or missing references)
		//IL_0056: Expected Obj, but got Unknown
		if (g == null)
		{
			return null;
		}
		GradientColorKey[] colorKeys = g.colorKeys;
		for (int i = 0; i < colorKeys.Length; i++)
		{
			colorKeys[i].color = Snow(colorKeys[i].color);
		}
		Gradient val = new Gradient
		{
			mode = g.mode
		};
		val.SetKeys(colorKeys, g.alphaKeys);
		return val;
	}

	private static MinMaxGradient Snow(MinMaxGradient m)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_0022: Expected I4, but got Unknown
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		//IL_0060: Unknown result type (might be due to invalid IL or missing references)
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		//IL_003d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0044: Unknown result type (might be due to invalid IL or missing references)
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		//IL_004e: Unknown result type (might be due to invalid IL or missing references)
		//IL_007e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0092: Unknown result type (might be due to invalid IL or missing references)
		//IL_009f: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a1: Unknown result type (might be due to invalid IL or missing references)
		ParticleSystemGradientMode mode = m.mode;
		switch ((int)mode)
		{
		case 0:
			return new MinMaxGradient(Snow(m.color));
		case 2:
			return new MinMaxGradient(Snow(m.colorMin), Snow(m.colorMax));
		case 1:
			return new MinMaxGradient(Snow(m.gradient));
		case 3:
			return new MinMaxGradient(Snow(m.gradientMin), Snow(m.gradientMax));
		case 4:
		{
			MinMaxGradient result = new MinMaxGradient(Snow(m.gradient));
			result.mode = (ParticleSystemGradientMode)4;
			return result;
		}
		default:
			return m;
		}
	}

	internal static void Snowify(ParticleSystem ps)
	{
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		//IL_003d: Unknown result type (might be due to invalid IL or missing references)
		//IL_005b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0060: Unknown result type (might be due to invalid IL or missing references)
		//IL_004b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0050: Unknown result type (might be due to invalid IL or missing references)
		//IL_006e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0073: Unknown result type (might be due to invalid IL or missing references)
		if ((Object)(object)ps == (Object)null || !done.Add(((Object)ps).GetInstanceID()))
		{
			return;
		}
		try
		{
			MainModule main = ps.main;
			main.startColor = Snow(main.startColor);
			ColorOverLifetimeModule colorOverLifetime = ps.colorOverLifetime;
			if (colorOverLifetime.enabled)
			{
				colorOverLifetime.color = Snow(colorOverLifetime.color);
			}
			ColorBySpeedModule colorBySpeed = ps.colorBySpeed;
			if (colorBySpeed.enabled)
			{
				colorBySpeed.color = Snow(colorBySpeed.color);
			}
			Count++;
		}
		catch
		{
		}
	}

	private static bool Match(string n)
	{
		n = n.ToLowerInvariant();
		if ((n.Contains("dust") || n.Contains("sand") || n.Contains("downwash")) && !n.Contains("water") && !n.Contains("spray"))
		{
			return true;
		}
		string[] not = Not;
		foreach (string value in not)
		{
			if (n.Contains(value))
			{
				return false;
			}
		}
		not = Words;
		foreach (string value2 in not)
		{
			if (n.Contains(value2))
			{
				return true;
			}
		}
		return false;
	}

	internal static void Apply()
	{
		if (!WinterPlugin.SnowDust.Value)
		{
			return;
		}
		int count = Count;
		ParticleSystem[] array = Resources.FindObjectsOfTypeAll<ParticleSystem>();
		foreach (ParticleSystem val in array)
		{
			if (!((Object)(object)val == (Object)null))
			{
				string text = ((Object)val).name;
				Transform parent = ((Component)val).transform.parent;
				if ((Object)(object)parent != (Object)null)
				{
					text = text + "/" + ((Object)parent).name;
				}
				if (Match(text))
				{
					Snowify(val);
				}
			}
		}
		WinterPlugin.R($"dust: {Count - count} particle systems made snowy");
	}

	internal static void FromComponent(object comp)
	{
		if (!WinterPlugin.Enabled.Value || !WinterPlugin.SnowDust.Value || comp == null)
		{
			return;
		}
		FieldInfo[] fields = comp.GetType().GetFields(BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic);
		foreach (FieldInfo fieldInfo in fields)
		{
			string text = fieldInfo.Name.ToLowerInvariant();
			if (!text.Contains("water") && (text.Contains("land") || text.Contains("dust") || text.Contains("emit") || text.Contains("effect")))
			{
				object value;
				try
				{
					value = fieldInfo.GetValue(comp);
				}
				catch
				{
					continue;
				}
				Take(value);
			}
		}
	}

	private static void Take(object v)
	{
		if (v == null)
		{
			return;
		}
		ParticleSystem val = (ParticleSystem)((v is ParticleSystem) ? v : null);
		if (val == null)
		{
			GameObject val2 = (GameObject)((v is GameObject) ? v : null);
			if (val2 == null)
			{
				Component val3 = (Component)((v is Component) ? v : null);
				if (val3 == null)
				{
					if (v is string || !(v is IEnumerable enumerable))
					{
						return;
					}
					{
						foreach (object item in enumerable)
						{
							if (item is Object)
							{
								Take(item);
							}
						}
						return;
					}
				}
				ParticleSystem[] componentsInChildren = val3.GetComponentsInChildren<ParticleSystem>(true);
				for (int i = 0; i < componentsInChildren.Length; i++)
				{
					Snowify(componentsInChildren[i]);
				}
			}
			else
			{
				ParticleSystem[] componentsInChildren = val2.GetComponentsInChildren<ParticleSystem>(true);
				for (int i = 0; i < componentsInChildren.Length; i++)
				{
					Snowify(componentsInChildren[i]);
				}
			}
		}
		else
		{
			ParticleSystem[] componentsInChildren = ((Component)val).GetComponentsInChildren<ParticleSystem>(true);
			for (int i = 0; i < componentsInChildren.Length; i++)
			{
				Snowify(componentsInChildren[i]);
			}
		}
	}
}
