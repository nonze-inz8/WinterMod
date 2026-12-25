using System.Collections.Generic;
using UnityEngine;

namespace WinterMod;

internal static class Water
{
	private static readonly Dictionary<Material, Dictionary<string, object>> orig = new Dictionary<Material, Dictionary<string, object>>();

	private static void Save(Material m, string p)
	{
		//IL_003a: Unknown result type (might be due to invalid IL or missing references)
		if (!m.HasProperty(p))
		{
			return;
		}
		if (!orig.TryGetValue(m, out var value))
		{
			value = (orig[m] = new Dictionary<string, object>());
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
		}
		if (value.ContainsKey(p))
		{
			return;
		}
		try
		{
			value[p] = m.GetFloat(p);
		}
		catch
		{
		}
	}

	internal static void Apply()
	{
		//IL_0173: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ed: Unknown result type (might be due to invalid IL or missing references)
		float value = WinterPlugin.ShoreIce.Value;
		int num = 0;
		Material[] array = Resources.FindObjectsOfTypeAll<Material>();
		foreach (Material val in array)
		{
			if ((Object)(object)val == (Object)null || (Object)(object)val.shader == (Object)null || !((Object)val.shader).name.Contains("WaterSurface"))
			{
				continue;
			}
			string[] array2 = new string[5] { "Shallow_Water_Color", "Deep_Water_Color", "_ShoreRoughWidth", "_EdgeStrength", "_Whitecaps" };
			foreach (string p in array2)
			{
				Save(val, p);
			}
			if (value > 0.01f)
			{
				if (val.HasProperty("Shallow_Water_Color"))
				{
					val.SetColor("Shallow_Water_Color", new Color(0.78f, 0.86f, 0.9f, Mathf.Clamp01(0.35f + value * 0.6f)));
				}
				if (val.HasProperty("_ShoreRoughWidth"))
				{
					val.SetFloat("_ShoreRoughWidth", 5.56f + value * 40f);
				}
				if (val.HasProperty("_EdgeStrength"))
				{
					val.SetFloat("_EdgeStrength", Mathf.Clamp01(0.645f + value * 0.35f));
				}
			}
			if (val.HasProperty("Deep_Water_Color"))
			{
				val.SetColor("Deep_Water_Color", new Color(0f, 0.13f, 0.22f, 1f));
			}
			if (val.HasProperty("_Whitecaps"))
			{
				val.SetFloat("_Whitecaps", 0.8f);
			}
			num++;
		}
		WinterPlugin.R($"water materials: {num}, shore ice {value:F2}");
	}

	internal static void Restore()
	{
		//IL_0055: Unknown result type (might be due to invalid IL or missing references)
		//IL_005a: Unknown result type (might be due to invalid IL or missing references)
		//IL_006a: Unknown result type (might be due to invalid IL or missing references)
		foreach (KeyValuePair<Material, Dictionary<string, object>> item in orig)
		{
			if ((Object)(object)item.Key == (Object)null)
			{
				continue;
			}
			foreach (KeyValuePair<string, object> item2 in item.Value)
			{
				if (item2.Value is Color val)
				{
					item.Key.SetColor(item2.Key, val);
				}
				else if (item2.Value is float num)
				{
					item.Key.SetFloat(item2.Key, num);
				}
			}
		}
	}
}
