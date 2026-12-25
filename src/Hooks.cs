using System;
using System.Reflection;
using HarmonyLib;
using UnityEngine;

namespace WinterMod;

internal static class Hooks
{
	internal static void Install(Harmony h)
	{
		P(typeof(Encyclopedia), "AfterLoad", Type.EmptyTypes, "AfterEnc");
		P(typeof(LevelInfo), "ApplyMapSettings", null, "AfterMapSettings");
		P(AccessTools.TypeByName("DownwashEffect"), "Start", null, "AfterDust");
		P(AccessTools.TypeByName("Downwash"), "Awake", null, "AfterDust");
		P(AccessTools.TypeByName("CollapseDust"), "Emit", null, "AfterDust");
		P(typeof(DamageEffects), "BlastFrag", null, "AfterBlast");
		P(typeof(LevelInfo), "UpdateTimeOfDayLighting", null, "AfterFog");
		Pre(AccessTools.TypeByName("NuclearOption.Effects.GrassRenderer"), "Render", "NoGrass");
		Pre(AccessTools.TypeByName("NuclearOption.Effects.GrassRenderer"), "UpdatePositions", "NoGrass");
		void P(Type t, string m, Type[] args, string post)
		{
			//IL_0073: Unknown result type (might be due to invalid IL or missing references)
			//IL_0080: Expected Obj, but got Unknown
			try
			{
				MethodInfo methodInfo = ((args == null) ? AccessTools.Method(t, m, (Type[])null, (Type[])null) : AccessTools.Method(t, m, args, (Type[])null));
				if (methodInfo == null)
				{
					WinterPlugin.R("hook " + t?.Name + "." + m + ": not found");
				}
				else
				{
					h.Patch((MethodBase)methodInfo, (HarmonyMethod)null, new HarmonyMethod(typeof(Hooks), post, (Type[])null), (HarmonyMethod)null, (HarmonyMethod)null, (HarmonyMethod)null);
				}
			}
			catch (Exception ex)
			{
				WinterPlugin.Log.LogError((object)("hook " + t?.Name + "." + m + ": " + ex.Message));
			}
		}
	}

	private static void Pre(Type t, string m, string pre)
	{
		//IL_006e: Unknown result type (might be due to invalid IL or missing references)
		//IL_007c: Expected Obj, but got Unknown
		try
		{
			MethodInfo methodInfo = ((t == null) ? null : AccessTools.Method(t, m, (Type[])null, (Type[])null));
			if (methodInfo == null)
			{
				WinterPlugin.R("hook " + t?.Name + "." + m + ": not found");
			}
			else
			{
				WinterPlugin.H.Patch((MethodBase)methodInfo, new HarmonyMethod(typeof(Hooks), pre, (Type[])null), (HarmonyMethod)null, (HarmonyMethod)null, (HarmonyMethod)null, (HarmonyMethod)null);
			}
		}
		catch (Exception ex)
		{
			WinterPlugin.Log.LogError((object)("hook " + t?.Name + "." + m + ": " + ex.Message));
		}
	}

	private static bool NoGrass()
	{
		if (WinterPlugin.Enabled.Value)
		{
			return !WinterPlugin.HideGrass.Value;
		}
		return true;
	}

	private static void AfterFog()
	{
		try
		{
			if (WinterPlugin.Enabled.Value)
			{
				Weather.Haze.Push();
			}
		}
		catch
		{
		}
	}

	private static void AfterBlast(float blastYield, Vector3 blastPosition)
	{
		try
		{
			if (WinterPlugin.Enabled.Value)
			{
				SnowFx.Blast(blastPosition, blastYield);
			}
		}
		catch
		{
		}
	}

	private static void AfterEnc(Encyclopedia __instance)
	{
		ObjectWinter.Enc = __instance;
		ObjectWinter.PrefabsPending = true;
	}

	private static void AfterMapSettings()
	{
		if (WinterPlugin.Enabled.Value)
		{
			Winterizer.Schedule(0.5f);
		}
	}

	private static void AfterDust(object __instance)
	{
		try
		{
			SnowDust.FromComponent(__instance);
		}
		catch
		{
		}
	}
}
