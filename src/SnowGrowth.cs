using UnityEngine;

namespace WinterMod;

internal static class SnowGrowth
{
	internal static float Level = 1f;

	private static int shown = 1;

	private static readonly float[] Offsets = new float[3] { -0.22f, 0f, 0.18f };

	internal static string Name => (new string[3] { "thin", "normal", "deep" })[shown];

	internal static void Tick()
	{
		if (!WinterPlugin.SnowGrowthOn.Value)
		{
			if (shown != 1 && Winterizer.Regrow(0f))
			{
				shown = 1;
				Level = 1f;
			}
			return;
		}
		float deltaTime = Time.deltaTime;
		if (Weather.Snow > 0.5f)
		{
			Level += deltaTime * Weather.Snow / 900f;
		}
		else if (Weather.Rain > 0.2f)
		{
			Level -= deltaTime * Weather.Rain / 700f;
		}
		else
		{
			Level -= deltaTime / 1800f;
		}
		Level = Mathf.Clamp(Level, 0f, 2f);
		int num = ((!(Level < 0.6f)) ? ((!(Level > 1.4f)) ? 1 : 2) : 0);
		if (num != shown && Winterizer.Regrow(Offsets[num]))
		{
			shown = num;
			WinterPlugin.R("snow growth -> " + Name);
		}
	}
}
