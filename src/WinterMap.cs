using System.Collections;
using System.Reflection;
using UnityEngine;
using UnityEngine.UI;

namespace WinterMod;

internal static class WinterMap
{
	private static Texture2D original;

	private static Texture winter;

	private static object settings;

	private static FieldInfo fImg;

	internal static IEnumerator ApplyCo()
	{
		if (!WinterPlugin.WinterMapOn.Value)
		{
			yield break;
		}
		LevelInfo val = Object.FindFirstObjectByType<LevelInfo>();
		if ((Object)(object)val == (Object)null)
		{
			yield break;
		}
		object ms = null;
		try
		{
			ms = typeof(LevelInfo).GetProperty("LoadedMapSettings", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic)?.GetValue(val);
		}
		catch
		{
		}
		if (ms == null)
		{
			yield break;
		}
		if ((object)fImg == null)
		{
			fImg = ms.GetType().GetField("MapImage", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic);
		}
		if (fImg == null)
		{
			yield break;
		}
		object value = fImg.GetValue(ms);
		Texture src = (Texture)((value is Texture) ? value : null);
		if ((Object)(object)src == (Object)null || ((Object)src).name.EndsWith("_winter"))
		{
			Push();
			yield break;
		}
		int w = Mathf.Min(src.width, 2048);
		int h = Mathf.Max(1, src.height * w / Mathf.Max(1, src.width));
		Texture made = null;
		yield return Winterizer.CachedCo(string.Format("MAP|{0}|{1}x{2}|{3}", ((Object)src).name, src.width, src.height, "r9"), ((Object)src).name + "_winter", src, linear: false, () => (px: Winterizer.Read(src, w, h), w: w, h: h), Paint, (Texture t) =>
		{
			made = t;
		});
		if (!((Object)(object)made == (Object)null))
		{
			Texture val2 = src;
			original = (Texture2D)(object)((val2 is Texture2D) ? val2 : null);
			winter = made;
			settings = ms;
			fImg.SetValue(ms, made);
			Push();
			WinterPlugin.R("winter map: " + ((Object)src).name);
		}
	}

	private static void Push()
	{
		//IL_010f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0134: Unknown result type (might be due to invalid IL or missing references)
		//IL_0143: Unknown result type (might be due to invalid IL or missing references)
		//IL_014d: Expected Obj, but got Unknown
		if ((Object)(object)winter == (Object)null)
		{
			return;
		}
		DynamicMap[] array = Object.FindObjectsOfType<DynamicMap>(true);
		foreach (DynamicMap obj in array)
		{
			FieldInfo[] fields = typeof(DynamicMap).GetFields(BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic);
			foreach (FieldInfo fieldInfo in fields)
			{
				if (fieldInfo.Name != "mapImage" && fieldInfo.Name != "mapBackground")
				{
					continue;
				}
				object value = fieldInfo.GetValue(obj);
				RawImage val = (RawImage)((value is RawImage) ? value : null);
				if (val != null && (Object)(object)val.texture != (Object)null)
				{
					if (!((Object)(object)val.texture == (Object)(object)original))
					{
						string name = ((Object)val.texture).name;
						Texture2D val2 = original;
						if (!(name == ((val2 != null) ? ((Object)val2).name : null)))
						{
							goto IL_00d4;
						}
					}
					val.texture = winter;
					continue;
				}
				goto IL_00d4;
				IL_00d4:
				Image val3 = (Image)((value is Image) ? value : null);
				if (val3 != null && (Object)(object)val3.sprite != (Object)null && (Object)(object)val3.sprite.texture == (Object)(object)original)
				{
					val3.sprite = Sprite.Create((Texture2D)winter, new Rect(0f, 0f, (float)winter.width, (float)winter.height), new Vector2(0.5f, 0.5f));
				}
			}
		}
	}

	internal static void Restore()
	{
		if (settings != null && (Object)(object)original != (Object)null)
		{
			try
			{
				fImg.SetValue(settings, original);
			}
			catch
			{
			}
		}
		DynamicMap[] array = Object.FindObjectsOfType<DynamicMap>(true);
		foreach (DynamicMap obj2 in array)
		{
			FieldInfo[] fields = typeof(DynamicMap).GetFields(BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic);
			for (int j = 0; j < fields.Length; j++)
			{
				object value = fields[j].GetValue(obj2);
				RawImage val = (RawImage)((value is RawImage) ? value : null);
				if (val != null && (Object)(object)val.texture == (Object)(object)winter)
				{
					val.texture = (Texture)(object)original;
				}
			}
		}
		winter = null;
		settings = null;
	}

	private static Color32[] Paint(Color32[] px)
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ce: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f4: Unknown result type (might be due to invalid IL or missing references)
		//IL_0108: Unknown result type (might be due to invalid IL or missing references)
		//IL_0115: Unknown result type (might be due to invalid IL or missing references)
		//IL_011a: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b8: Unknown result type (might be due to invalid IL or missing references)
		//IL_011e: Unknown result type (might be due to invalid IL or missing references)
		//IL_012c: Unknown result type (might be due to invalid IL or missing references)
		//IL_013a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0148: Unknown result type (might be due to invalid IL or missing references)
		//IL_014e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0153: Unknown result type (might be due to invalid IL or missing references)
		Color32[] array = new Color32[px.Length];
		for (int i = 0; i < px.Length; i++)
		{
			Color32 val = px[i];
			float num = (float)(int)val.r / 255f;
			float num2 = (float)(int)val.g / 255f;
			float num3 = (float)(int)val.b / 255f;
			float num4 = 0.3f * num + 0.59f * num2 + 0.11f * num3;
			bool num5 = num3 > num + 0.06f && num3 > num2 + 0.02f;
			float num6 = Mathf.Clamp01((num2 - (num + num3) * 0.5f) * 4f);
			Color val2 = ((!num5) ? Color.Lerp(Color.Lerp(new Color(0.3f, 0.34f, 0.4f), new Color(0.86f, 0.9f, 0.96f), Mathf.Clamp01(num4 * 1.35f)), new Color(0.78f, 0.95f, 1f), num6 * 0.85f) : new Color(num * 0.7f, num2 * 0.8f, Mathf.Min(1f, num3 * 1.05f)));
			array[i] = new Color32((byte)(val2.r * 255f), (byte)(val2.g * 255f), (byte)(val2.b * 255f), val.a);
		}
		return array;
	}
}
