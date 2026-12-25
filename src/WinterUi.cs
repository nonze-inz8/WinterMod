using System.Collections.Generic;
using UnityEngine;

namespace WinterMod;

internal static class WinterUi
{
	private struct Flake
	{
		public Vector2 p;

		public float s;

		public float v;

		public float ph;
	}

	private static Sprite[] caps;

	private static readonly HashSet<int> done = new HashSet<int>();

	private static readonly List<GameObject> spawned = new List<GameObject>();

	private static float nextScan;

	private static Flake[] flakes;

	private static Texture2D dot;

	private static bool menu;

	private static float Hash(int x, int s)
	{
		int num = x * 374761393 + s * 668265263;
		int num2 = (num ^ (num >>> 13)) * 1274126177;
		return (float)(uint)((num2 ^ (num2 >>> 16)) & 0xFFFF) / 65535f;
	}

	private static float N(float x, int s)
	{
		int num = Mathf.FloorToInt(x);
		float num2 = x - (float)num;
		num2 = num2 * num2 * (3f - 2f * num2);
		return Mathf.Lerp(Hash(num, s), Hash(num + 1, s), num2);
	}

	private static Sprite MakeCap(int seed)
	{
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0034: Expected Obj, but got Unknown
		//IL_0252: Unknown result type (might be due to invalid IL or missing references)
		//IL_0261: Unknown result type (might be due to invalid IL or missing references)
		//IL_01f2: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d4: Unknown result type (might be due to invalid IL or missing references)
		//IL_01f7: Unknown result type (might be due to invalid IL or missing references)
		//IL_0204: Unknown result type (might be due to invalid IL or missing references)
		//IL_0206: Unknown result type (might be due to invalid IL or missing references)
		//IL_020b: Unknown result type (might be due to invalid IL or missing references)
		Texture2D val = new Texture2D(256, 48, (TextureFormat)4, false)
		{
			name = "winter_cap" + seed,
			wrapMode = (TextureWrapMode)1,
			filterMode = (FilterMode)1
		};
		Color32[] array = new Color32[12288];
		for (int i = 0; i < 256; i++)
		{
			float num = (float)Mathf.Min(i, 255 - i) / 18f;
			float num2 = 14f + (6f + 22f * (N((float)i / 37f, seed) * 0.7f + N((float)i / 9f, seed + 1) * 0.3f)) * Mathf.Clamp01(num);
			float num3 = ((Hash(i / 5, seed + 3) > 0.86f) ? (12f * Hash(i / 5, seed + 4) * (1f - (float)Mathf.Abs(i % 5 - 2) / 2.5f)) : 0f);
			float num4 = 11f - 2f * N((float)i / 6f, seed + 5);
			for (int j = 0; j < 48; j++)
			{
				float num5 = ((j < 14) ? Mathf.Max(Mathf.Clamp01((float)j - num4 + 0.5f), Mathf.Clamp01((float)j - (14f - num3) + 0.5f) * (float)((num3 > 0f) ? 1 : 0)) : Mathf.Clamp01(num2 - (float)j + 0.5f));
				if (!(num5 <= 0f))
				{
					float num6 = Mathf.Clamp01((num2 - (float)j) / 10f);
					float num7 = ((j < 14) ? 0.86f : Mathf.Lerp(1f, 0.9f, num6 * 0.6f));
					Color val2 = (((float)j < num4 && num3 > 0f) ? new Color(0.8f, 0.9f, 1f, 0.85f * num5) : new Color(0.95f * num7, 0.97f * num7, 1f * num7, num5));
					array[j * 256 + i] = (Color32)val2;
				}
			}
		}
		val.SetPixels32(array);
		val.Apply(false, true);
		return Sprite.Create(val, new Rect(0f, 0f, 256f, 48f), new Vector2(0.5f, 7f / 24f), 100f);
	}

	internal static void Tick()
	{
		if (!WinterPlugin.Enabled.Value || !WinterPlugin.MenuSnow.Value)
		{
			menu = false;
		}
		else
		{
			UpdateFlakes();
		}
	}

	internal static void Remove()
	{
		foreach (GameObject item in spawned)
		{
			if ((Object)(object)item != (Object)null)
			{
				Object.Destroy((Object)(object)item);
			}
		}
		spawned.Clear();
		done.Clear();
	}

	private static void UpdateFlakes()
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_0019: Invalid comparison between Unknown and I4
		//IL_006a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0074: Expected Obj, but got Unknown
		//IL_00d7: Unknown result type (might be due to invalid IL or missing references)
		menu = WinterPlugin.MenuSnow.Value && Cursor.visible && (int)Cursor.lockState == 0;
		if (!menu)
		{
			return;
		}
		if (flakes == null)
		{
			flakes = new Flake[90];
			for (int i = 0; i < flakes.Length; i++)
			{
				flakes[i] = New(anywhere: true);
			}
			dot = new Texture2D(16, 16, (TextureFormat)4, false);
			for (int j = 0; j < 16; j++)
			{
				for (int k = 0; k < 16; k++)
				{
					float num = ((float)k - 7.5f) / 7.5f;
					float num2 = ((float)j - 7.5f) / 7.5f;
					float num3 = Mathf.Clamp01(1f - Mathf.Sqrt(num * num + num2 * num2));
					dot.SetPixel(k, j, new Color(1f, 1f, 1f, num3 * num3));
				}
			}
			dot.Apply(false, true);
		}
		float num4 = Mathf.Min(Time.unscaledDeltaTime, 0.1f);
		float unscaledTime = Time.unscaledTime;
		for (int l = 0; l < flakes.Length; l++)
		{
			ref Flake reference = ref flakes[l];
			reference.p.y += reference.v * num4 * (float)Screen.height * 0.06f;
			reference.p.x += Mathf.Sin(unscaledTime * 0.7f + reference.ph) * num4 * 18f * reference.s / 4f + num4 * 8f;
			if (reference.p.y > (float)(Screen.height + 10) || reference.p.x > (float)(Screen.width + 10))
			{
				reference = New(anywhere: false);
			}
		}
	}

	private static Flake New(bool anywhere)
	{
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		return new Flake
		{
			p = new Vector2(Random.Range(-20f, (float)Screen.width), anywhere ? Random.Range(0f, (float)Screen.height) : (-10f)),
			s = Random.Range(1.5f, 5.5f),
			v = Random.Range(0.5f, 1.4f),
			ph = Random.Range(0f, 6.28f)
		};
	}

	internal static void Draw()
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_0019: Invalid comparison between Unknown and I4
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		//IL_003a: Unknown result type (might be due to invalid IL or missing references)
		//IL_006c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0077: Unknown result type (might be due to invalid IL or missing references)
		//IL_0082: Unknown result type (might be due to invalid IL or missing references)
		//IL_0098: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b5: Unknown result type (might be due to invalid IL or missing references)
		if (menu && flakes != null && (int)Event.current.type == 7 && WinterPlugin.Enabled.Value && WinterPlugin.MenuSnow.Value)
		{
			Color color = GUI.color;
			for (int i = 0; i < flakes.Length; i++)
			{
				Flake flake = flakes[i];
				GUI.color = new Color(1f, 1f, 1f, 0.22f + flake.s * 0.06f);
				GUI.DrawTexture(new Rect(flake.p.x, flake.p.y, flake.s, flake.s), (Texture)(object)dot);
			}
			GUI.color = color;
		}
	}
}
