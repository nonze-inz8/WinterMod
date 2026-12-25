using System;
using System.Reflection;
using UnityEngine;

namespace WinterMod;

internal static class TimeCtl
{
	private static LevelInfo level;

	private static FieldInfo f;

	private static float nextFind;

	private static bool Find()
	{
		if ((Object)(object)level != (Object)null && f != null)
		{
			return true;
		}
		if (Time.unscaledTime < nextFind)
		{
			return false;
		}
		nextFind = Time.unscaledTime + 2f;
		level = Object.FindFirstObjectByType<LevelInfo>();
		if ((object)f == null)
		{
			f = typeof(LevelInfo).GetField("timeOfDay", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic);
		}
		if ((Object)(object)level != (Object)null)
		{
			return f != null;
		}
		return false;
	}

	internal static float? Get()
	{
		if (!Find())
		{
			return null;
		}
		try
		{
			object value = f.GetValue(level);
			float? result;
			if (value is float value2)
			{
				result = value2;
			}
			else
			{
				result = ((value is double num) ? new float?((float)num) : ((float?)null));
			}
			return result;
		}
		catch
		{
			return null;
		}
	}

	internal static void Set(float h)
	{
		if (!Find())
		{
			return;
		}
		h = Mathf.Repeat(h, 24f);
		try
		{
			level.SetTimeOfDay(h);
		}
		catch (Exception ex)
		{
			WinterPlugin.R("!! time: " + ex.Message);
			try
			{
				if (f.FieldType == typeof(double))
				{
					f.SetValue(level, (double)h);
				}
				else
				{
					f.SetValue(level, h);
				}
			}
			catch
			{
			}
		}
	}
}
