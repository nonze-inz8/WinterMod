using System;
using System.Globalization;
using BepInEx;
using BepInEx.Configuration;
using UnityEngine;

namespace WinterMod;

internal static class WinterGui
{
	private static bool show;

	private static Rect win = new Rect(60f, 60f, 560f, 600f);

	private static CursorLockMode prevLock;

	private static bool prevVisible;

	private static int tab;

	private static string msg = "";

	private static Vector2 scroll;

	private static bool skinReady;

	private static GUIStyle sWin;

	private static GUIStyle sTitle;

	private static GUIStyle sSub;

	private static GUIStyle sTab;

	private static GUIStyle sTabOn;

	private static GUIStyle sLabel;

	private static GUIStyle sValue;

	private static GUIStyle sSection;

	private static GUIStyle sBtn;

	private static GUIStyle sBtnPrimary;

	private static GUIStyle sSlider;

	private static GUIStyle sThumb;

	private static GUIStyle sNote;

	private static GUIStyle sClose;

	private static GUIStyle sCoords;

	private static GUIStyle sChip;

	private static Texture2D tTrackFill;

	private static Texture2D tSwOn;

	private static Texture2D tSwOff;

	private static Texture2D tKnob;

	private static Texture2D tLine;

	private static readonly Color Accent = new Color(0.5f, 0.78f, 1f);

	private static readonly Color Text = new Color(0.9f, 0.93f, 0.97f);

	private static readonly Color Muted = new Color(0.58f, 0.64f, 0.72f);

	private static string[] Tabs => new string[6]
	{
		L.T("Снегопад"),
		L.T("Погода"),
		L.T("Мир"),
		L.T("Эффекты"),
		L.T("Объекты"),
		L.T("Система")
	};

	internal static void Toggle()
	{
		//IL_003b: Unknown result type (might be due to invalid IL or missing references)
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		show = !show;
		if (show)
		{
			tab = 0;
			prevLock = Cursor.lockState;
			prevVisible = Cursor.visible;
			Cursor.lockState = (CursorLockMode)0;
			Cursor.visible = true;
		}
		else
		{
			Cursor.lockState = prevLock;
			Cursor.visible = prevVisible;
		}
	}

	private static Texture2D Round(int w, int h, int r, Color fill, Color? border = null)
	{
		//IL_0004: Unknown result type (might be due to invalid IL or missing references)
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		//IL_0020: Expected Obj, but got Unknown
		//IL_009a: Unknown result type (might be due to invalid IL or missing references)
		//IL_009b: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00dc: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e1: Unknown result type (might be due to invalid IL or missing references)
		Texture2D val = new Texture2D(w, h, (TextureFormat)4, false)
		{
			wrapMode = (TextureWrapMode)1,
			filterMode = (FilterMode)1,
			hideFlags = (HideFlags)61
		};
		for (int i = 0; i < h; i++)
		{
			for (int j = 0; j < w; j++)
			{
				float num = Mathf.Max(0f, Mathf.Max((float)(r - j) - 0.5f, (float)j + 0.5f - (float)(w - r)));
				float num2 = Mathf.Max(0f, Mathf.Max((float)(r - i) - 0.5f, (float)i + 0.5f - (float)(h - r)));
				float num3 = Mathf.Sqrt(num * num + num2 * num2);
				float num4 = Mathf.Clamp01((float)r - num3 + 0.5f);
				Color val2 = fill;
				if (border.HasValue && num3 > (float)r - 1.5f)
				{
					val2 = border.Value;
				}
				else if (border.HasValue && (j < 1 || i < 1 || j >= w - 1 || i >= h - 1))
				{
					val2 = border.Value;
				}
				val2.a *= num4;
				val.SetPixel(j, i, val2);
			}
		}
		val.Apply(false, true);
		return val;
	}

	private static GUIStyle Style(GUIStyle baseStyle, int size, Color col, FontStyle fs = (FontStyle)0, TextAnchor anchor = (TextAnchor)3)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Expected Obj, but got Unknown
		//IL_0043: Unknown result type (might be due to invalid IL or missing references)
		//IL_0044: Unknown result type (might be due to invalid IL or missing references)
		//IL_0045: Unknown result type (might be due to invalid IL or missing references)
		//IL_004b: Unknown result type (might be due to invalid IL or missing references)
		//IL_004c: Unknown result type (might be due to invalid IL or missing references)
		//IL_004d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0053: Unknown result type (might be due to invalid IL or missing references)
		//IL_0054: Unknown result type (might be due to invalid IL or missing references)
		//IL_0055: Unknown result type (might be due to invalid IL or missing references)
		//IL_005b: Unknown result type (might be due to invalid IL or missing references)
		GUIStyle val = new GUIStyle(baseStyle)
		{
			fontSize = size,
			fontStyle = fs,
			alignment = anchor,
			richText = true,
			wordWrap = false
		};
		GUIStyleState normal = val.normal;
		GUIStyleState hover = val.hover;
		GUIStyleState active = val.active;
		Color val2 = (val.focused.textColor = col);
		Color val4 = (active.textColor = val2);
		Color textColor = (hover.textColor = val4);
		normal.textColor = textColor;
		return val;
	}

	private static void Skin()
	{
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0026: Expected Obj, but got Unknown
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Expected Obj, but got Unknown
		//IL_003e: Expected Obj, but got Unknown
		//IL_006c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0085: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ad: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ca: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e7: Unknown result type (might be due to invalid IL or missing references)
		//IL_0104: Unknown result type (might be due to invalid IL or missing references)
		//IL_0121: Unknown result type (might be due to invalid IL or missing references)
		//IL_013e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0166: Unknown result type (might be due to invalid IL or missing references)
		//IL_0183: Unknown result type (might be due to invalid IL or missing references)
		//IL_019d: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a7: Expected Obj, but got Unknown
		//IL_01b1: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c0: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c5: Unknown result type (might be due to invalid IL or missing references)
		//IL_01cc: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d1: Unknown result type (might be due to invalid IL or missing references)
		//IL_01db: Expected Obj, but got Unknown
		//IL_01e0: Expected Obj, but got Unknown
		//IL_01f4: Unknown result type (might be due to invalid IL or missing references)
		//IL_01f9: Unknown result type (might be due to invalid IL or missing references)
		//IL_01fa: Unknown result type (might be due to invalid IL or missing references)
		//IL_0200: Unknown result type (might be due to invalid IL or missing references)
		//IL_0233: Unknown result type (might be due to invalid IL or missing references)
		//IL_025f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0279: Unknown result type (might be due to invalid IL or missing references)
		//IL_0283: Expected Obj, but got Unknown
		//IL_028e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0298: Expected Obj, but got Unknown
		//IL_02a1: Unknown result type (might be due to invalid IL or missing references)
		//IL_02ab: Expected Obj, but got Unknown
		//IL_02ce: Unknown result type (might be due to invalid IL or missing references)
		//IL_0309: Unknown result type (might be due to invalid IL or missing references)
		//IL_0344: Unknown result type (might be due to invalid IL or missing references)
		//IL_0361: Unknown result type (might be due to invalid IL or missing references)
		//IL_0366: Unknown result type (might be due to invalid IL or missing references)
		//IL_0372: Expected Obj, but got Unknown
		//IL_0397: Unknown result type (might be due to invalid IL or missing references)
		//IL_039c: Unknown result type (might be due to invalid IL or missing references)
		//IL_03a2: Unknown result type (might be due to invalid IL or missing references)
		//IL_03b7: Unknown result type (might be due to invalid IL or missing references)
		//IL_03de: Unknown result type (might be due to invalid IL or missing references)
		//IL_03e3: Unknown result type (might be due to invalid IL or missing references)
		//IL_03ed: Unknown result type (might be due to invalid IL or missing references)
		//IL_0414: Unknown result type (might be due to invalid IL or missing references)
		//IL_0419: Unknown result type (might be due to invalid IL or missing references)
		//IL_0423: Unknown result type (might be due to invalid IL or missing references)
		//IL_0440: Unknown result type (might be due to invalid IL or missing references)
		//IL_0445: Unknown result type (might be due to invalid IL or missing references)
		//IL_044d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0452: Unknown result type (might be due to invalid IL or missing references)
		//IL_045c: Expected Obj, but got Unknown
		//IL_0461: Expected Obj, but got Unknown
		//IL_046d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0488: Unknown result type (might be due to invalid IL or missing references)
		//IL_0498: Unknown result type (might be due to invalid IL or missing references)
		//IL_049d: Unknown result type (might be due to invalid IL or missing references)
		//IL_04a4: Unknown result type (might be due to invalid IL or missing references)
		//IL_04ad: Expected Obj, but got Unknown
		//IL_051f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0524: Unknown result type (might be due to invalid IL or missing references)
		//IL_0529: Unknown result type (might be due to invalid IL or missing references)
		//IL_0533: Expected Obj, but got Unknown
		//IL_0533: Unknown result type (might be due to invalid IL or missing references)
		//IL_053e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0543: Unknown result type (might be due to invalid IL or missing references)
		//IL_054d: Expected Obj, but got Unknown
		//IL_0552: Expected Obj, but got Unknown
		//IL_0562: Unknown result type (might be due to invalid IL or missing references)
		//IL_0567: Unknown result type (might be due to invalid IL or missing references)
		//IL_0572: Unknown result type (might be due to invalid IL or missing references)
		//IL_057d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0582: Unknown result type (might be due to invalid IL or missing references)
		//IL_058c: Expected Obj, but got Unknown
		//IL_0591: Expected Obj, but got Unknown
		//IL_05b5: Unknown result type (might be due to invalid IL or missing references)
		//IL_05e2: Unknown result type (might be due to invalid IL or missing references)
		//IL_0600: Unknown result type (might be due to invalid IL or missing references)
		//IL_0632: Unknown result type (might be due to invalid IL or missing references)
		//IL_0650: Unknown result type (might be due to invalid IL or missing references)
		//IL_067f: Unknown result type (might be due to invalid IL or missing references)
		//IL_04da: Unknown result type (might be due to invalid IL or missing references)
		//IL_04f5: Unknown result type (might be due to invalid IL or missing references)
		if (skinReady)
		{
			return;
		}
		skinReady = true;
		sWin = new GUIStyle
		{
			border = new RectOffset(14, 14, 14, 14),
			padding = new RectOffset(18, 18, 14, 16)
		};
		GUIStyleState normal = sWin.normal;
		Texture2D background = (sWin.onNormal.background = Round(64, 64, 14, new Color(0.07f, 0.085f, 0.11f, 0.96f), new Color(1f, 1f, 1f, 0.07f)));
		normal.background = background;
		sTitle = Style(GUI.skin.label, 17, Text, (FontStyle)1, (TextAnchor)3);
		sSub = Style(GUI.skin.label, 11, Muted, (FontStyle)0, (TextAnchor)3);
		sLabel = Style(GUI.skin.label, 13, Text, (FontStyle)0, (TextAnchor)3);
		sValue = Style(GUI.skin.label, 12, Accent, (FontStyle)1, (TextAnchor)5);
		sSection = Style(GUI.skin.label, 10, Muted, (FontStyle)1, (TextAnchor)3);
		sNote = Style(GUI.skin.label, 11, Muted, (FontStyle)0, (TextAnchor)3);
		sNote.wordWrap = true;
		sCoords = Style(GUI.skin.label, 14, Text, (FontStyle)1, (TextAnchor)3);
		sTab = Style(GUI.skin.label, 11, Muted, (FontStyle)0, (TextAnchor)4);
		sTab.padding = new RectOffset(6, 6, 6, 6);
		sTab.hover.textColor = Text;
		sTabOn = new GUIStyle(sTab)
		{
			fontStyle = (FontStyle)1,
			border = new RectOffset(8, 8, 8, 8)
		};
		GUIStyleState normal2 = sTabOn.normal;
		Color textColor = (sTabOn.hover.textColor = Color.white);
		normal2.textColor = textColor;
		GUIStyleState normal3 = sTabOn.normal;
		background = (sTabOn.hover.background = Round(32, 32, 8, new Color(0.5f, 0.78f, 1f, 0.16f)));
		normal3.background = background;
		sBtn = Style(GUI.skin.button, 12, Text, (FontStyle)0, (TextAnchor)4);
		sBtn.border = new RectOffset(8, 8, 8, 8);
		sBtn.padding = new RectOffset(10, 10, 7, 7);
		sBtn.margin = new RectOffset(3, 3, 3, 3);
		sBtn.normal.background = Round(32, 32, 8, new Color(1f, 1f, 1f, 0.06f));
		sBtn.hover.background = Round(32, 32, 8, new Color(1f, 1f, 1f, 0.11f));
		sBtn.active.background = Round(32, 32, 8, new Color(1f, 1f, 1f, 0.16f));
		sBtnPrimary = new GUIStyle(sBtn)
		{
			fontStyle = (FontStyle)1
		};
		GUIStyleState normal4 = sBtnPrimary.normal;
		textColor = (sBtnPrimary.hover.textColor = new Color(0.04f, 0.08f, 0.14f));
		normal4.textColor = textColor;
		sBtnPrimary.normal.background = Round(32, 32, 8, Accent);
		sBtnPrimary.hover.background = Round(32, 32, 8, Color.Lerp(Accent, Color.white, 0.25f));
		sBtnPrimary.active.background = Round(32, 32, 8, Color.Lerp(Accent, Color.black, 0.15f));
		sChip = new GUIStyle(sBtn)
		{
			fontSize = 12,
			padding = new RectOffset(8, 8, 6, 6)
		};
		sClose = Style(GUI.skin.label, 16, Muted, (FontStyle)0, (TextAnchor)4);
		sClose.hover.textColor = Color.white;
		Texture2D val4 = new Texture2D(16, 16, (TextureFormat)4, false)
		{
			wrapMode = (TextureWrapMode)1,
			hideFlags = (HideFlags)61
		};
		for (int i = 0; i < 16; i++)
		{
			for (int j = 0; j < 16; j++)
			{
				val4.SetPixel(j, i, (i >= 7 && i <= 8) ? new Color(1f, 1f, 1f, 0.14f) : new Color(0f, 0f, 0f, 0f));
			}
		}
		val4.Apply(false, true);
		sSlider = new GUIStyle
		{
			border = new RectOffset(2, 2, 0, 0),
			fixedHeight = 16f,
			margin = new RectOffset(0, 0, 4, 4)
		};
		sSlider.normal.background = val4;
		sThumb = new GUIStyle
		{
			fixedWidth = 14f,
			fixedHeight = 14f,
			margin = new RectOffset(0, 0, 1, 1)
		};
		GUIStyleState normal5 = sThumb.normal;
		GUIStyleState hover = sThumb.hover;
		Texture2D val5 = (sThumb.active.background = Round(28, 28, 14, Color.white));
		background = (hover.background = val5);
		normal5.background = background;
		tTrackFill = Round(8, 4, 2, Accent);
		tSwOn = Round(40, 22, 11, Accent);
		tSwOff = Round(40, 22, 11, new Color(1f, 1f, 1f, 0.14f));
		tKnob = Round(18, 18, 9, Color.white);
		tLine = Round(4, 4, 0, new Color(1f, 1f, 1f, 0.06f));
	}

	private static void Section(string s)
	{
		GUILayout.Space(10f);
		GUILayout.Label(s.ToUpperInvariant(), sSection, Array.Empty<GUILayoutOption>());
		GUILayout.Space(2f);
	}

	private static bool Switch(string label, bool v)
	{
		//IL_0065: Unknown result type (might be due to invalid IL or missing references)
		//IL_006a: Unknown result type (might be due to invalid IL or missing references)
		//IL_007e: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00dd: Unknown result type (might be due to invalid IL or missing references)
		GUILayout.BeginHorizontal(new GUILayoutOption[1] { GUILayout.Height(28f) });
		GUILayout.Label(label, sLabel, new GUILayoutOption[1] { GUILayout.Height(28f) });
		GUILayout.FlexibleSpace();
		Rect rect = GUILayoutUtility.GetRect(40f, 22f, new GUILayoutOption[2]
		{
			GUILayout.Width(40f),
			GUILayout.Height(22f)
		});
		rect.y += 3f;
		GUI.DrawTexture(rect, (Texture)(object)(v ? tSwOn : tSwOff));
		GUI.DrawTexture(new Rect(v ? (rect.xMax - 20f) : (rect.x + 2f), rect.y + 2f, 18f, 18f), (Texture)(object)tKnob);
		GUILayout.EndHorizontal();
		if (GUI.Button(GUILayoutUtility.GetLastRect(), GUIContent.none, GUIStyle.none))
		{
			v = !v;
		}
		return v;
	}

	private static void Sw(ConfigEntry<bool> e, string label)
	{
		bool flag = Switch(label, e.Value);
		if (flag != e.Value)
		{
			e.Value = flag;
		}
	}

	private static float Slider(string label, float v, float min, float max, string fmt = "F2")
	{
		//IL_0070: Unknown result type (might be due to invalid IL or missing references)
		//IL_0075: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ad: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bc: Unknown result type (might be due to invalid IL or missing references)
		GUILayout.BeginHorizontal(Array.Empty<GUILayoutOption>());
		GUILayout.Label(label, sLabel, Array.Empty<GUILayoutOption>());
		GUILayout.FlexibleSpace();
		GUILayout.Label(v.ToString(fmt), sValue, new GUILayoutOption[1] { GUILayout.Width(50f) });
		GUILayout.EndHorizontal();
		Rect rect = GUILayoutUtility.GetRect(100f, 16f, new GUILayoutOption[2]
		{
			GUILayout.ExpandWidth(true),
			GUILayout.Height(16f)
		});
		float num = Mathf.InverseLerp(min, max, v);
		GUI.DrawTexture(new Rect(rect.x + 1f, rect.y + 6f, (rect.width - 2f) * num, 4f), (Texture)(object)tTrackFill);
		v = GUI.HorizontalSlider(rect, v, min, max, sSlider, sThumb);
		GUILayout.Space(4f);
		return v;
	}

	private static void Sl(ConfigEntry<float> e, string label, float min, float max, string fmt = "F2")
	{
		float num = Slider(label, e.Value, min, max, fmt);
		if (Mathf.Abs(num - e.Value) > 0.0001f)
		{
			e.Value = num;
		}
	}

	private static void Divider()
	{
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		GUILayout.Space(6f);
		GUI.DrawTexture(GUILayoutUtility.GetRect(1f, 1f, new GUILayoutOption[1] { GUILayout.ExpandWidth(true) }), (Texture)(object)tLine);
		GUILayout.Space(6f);
	}

	private static void ApplyRow(string hint)
	{
		Divider();
		GUILayout.Label(hint, sNote, Array.Empty<GUILayoutOption>());
		GUI.enabled = !Winterizer.Busy;
		if (GUILayout.Button(Winterizer.Busy ? L.T("Обработка…") : L.T("Применить"), sBtnPrimary, new GUILayoutOption[1] { GUILayout.Height(32f) }))
		{
			WinterPlugin.Enabled.Value = true;
			((BaseUnityPlugin)WinterPlugin.I).Config.Save();
			Winterizer.Restore();
			Winterizer.Schedule(0.1f);
			Winterizer.Status = L.T("обработка...");
		}
		GUI.enabled = true;
	}

	internal static void Draw()
	{
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		//IL_0045: Expected Obj, but got Unknown
		//IL_0040: Unknown result type (might be due to invalid IL or missing references)
		//IL_0045: Unknown result type (might be due to invalid IL or missing references)
		if (show)
		{
			Skin();
			if ((int)Cursor.lockState != 0)
			{
				Cursor.lockState = (CursorLockMode)0;
				Cursor.visible = true;
			}
			win = GUI.Window(358929, win, Body, GUIContent.none, sWin);
		}
	}

	private static void Body(int id)
	{
		//IL_0096: Unknown result type (might be due to invalid IL or missing references)
		//IL_0111: Unknown result type (might be due to invalid IL or missing references)
		//IL_0125: Unknown result type (might be due to invalid IL or missing references)
		//IL_012a: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ea: Unknown result type (might be due to invalid IL or missing references)
		GUILayout.BeginHorizontal(Array.Empty<GUILayoutOption>());
		GUILayout.Label(L.T("Зима"), sTitle, Array.Empty<GUILayoutOption>());
		GUILayout.Label("v1.0.0  ·  F7", sSub, Array.Empty<GUILayoutOption>());
		GUILayout.FlexibleSpace();
		if (GUILayout.Button("×", sClose, new GUILayoutOption[2]
		{
			GUILayout.Width(26f),
			GUILayout.Height(24f)
		}))
		{
			Toggle();
		}
		GUILayout.EndHorizontal();
		GUI.DragWindow(new Rect(0f, 0f, win.width - 40f, 40f));
		GUILayout.Space(8f);
		GUILayout.BeginHorizontal(Array.Empty<GUILayoutOption>());
		for (int i = 0; i < Tabs.Length; i++)
		{
			if (GUILayout.Button(Tabs[i], (i == tab) ? sTabOn : sTab, Array.Empty<GUILayoutOption>()))
			{
				tab = i;
				scroll = Vector2.zero;
				msg = "";
			}
		}
		GUILayout.EndHorizontal();
		Divider();
		scroll = GUILayout.BeginScrollView(scroll, GUIStyle.none, GUIStyle.none, Array.Empty<GUILayoutOption>());
		switch (tab)
		{
		case 0:
			TabSnowfall();
			break;
		case 1:
			TabWeather();
			break;
		case 2:
			TabWorld();
			break;
		case 3:
			TabEffects();
			break;
		case 4:
			TabObjects();
			break;
		case 5:
			TabSystem();
			break;
		}
		GUILayout.EndScrollView();
	}

	private static void TabSnowfall()
	{
		Sw(WinterPlugin.Snowfall, L.T("Снегопад"));
		GUILayout.Space(6f);
		Sl(WinterPlugin.SnowfallDensity, L.T("Плотность"), 0.05f, 3f);
		Sl(WinterPlugin.SnowfallSize, L.T("Размер снежинок"), 0.3f, 3f);
		Sl(WinterPlugin.SnowfallWind, L.T("Ветер"), 0f, 1f);
		Divider();
		GUILayout.Label(L.T("Меняется сразу, без перезагрузки."), sNote, Array.Empty<GUILayoutOption>());
	}

	private static void TabWeather()
	{
		Section(L.T("Погода"));
		for (int i = 0; i < Weather.ModeNames.Length; i += 3)
		{
			GUILayout.BeginHorizontal(Array.Empty<GUILayoutOption>());
			for (int j = i; j < Mathf.Min(i + 3, Weather.ModeNames.Length); j++)
			{
				if (GUILayout.Button(Weather.ModeNames[j], (j == WinterPlugin.WeatherMode.Value) ? sTabOn : sChip, new GUILayoutOption[1] { GUILayout.Height(28f) }))
				{
					WinterPlugin.WeatherMode.Value = j;
				}
			}
			GUILayout.EndHorizontal();
		}
		GUILayout.Label(L.T("Сейчас: ") + Weather.ModeNames[Weather.Current] + string.Format(L.T("  ·  ветер {0:0} м/с  ·  видимость {1:0.0} км"), Weather.WindMs, Weather.VisKm) + ((WinterPlugin.WeatherMode.Value == 0) ? L.T("\nАвто: меняется по игровым часам, у всех игроков одинаково") : ""), sNote, Array.Empty<GUILayoutOption>());
		Sw(WinterPlugin.GameWeatherOn, L.T("Усилить погоду игры (облака, ветер, дымка)"));
		GUILayout.Label(L.T("Выключено — родная картинка игры + наш снег. Включено — мягко добавляет облачность, ветер и сгущает родную дымку по режиму, свет и вода не темнеют."), sNote, Array.Empty<GUILayoutOption>());
		Sw(WinterPlugin.GroundDrift, L.T("Позёмка"));
		Section(L.T("Время суток"));
		float? num = TimeCtl.Get();
		if (num.HasValue)
		{
			int num2 = (int)num.Value;
			int num3 = (int)((num.Value - (float)num2) * 60f);
			float num4 = Slider(L.T("Время  ") + num2.ToString("00") + ":" + num3.ToString("00"), num.Value, 0f, 24f, "0.0");
			if (Mathf.Abs(num4 - num.Value) > 0.02f)
			{
				TimeCtl.Set(num4);
			}
			GUILayout.BeginHorizontal(Array.Empty<GUILayoutOption>());
			(string, float)[] array = new (string, float)[4]
			{
				(L.T("Утро"), 8f),
				(L.T("День"), 13f),
				(L.T("Закат"), 18.5f),
				(L.T("Ночь"), 23f)
			};
			for (int k = 0; k < array.Length; k++)
			{
				var (text, h) = array[k];
				if (GUILayout.Button(text, sChip, Array.Empty<GUILayoutOption>()))
				{
					TimeCtl.Set(h);
				}
			}
			GUILayout.EndHorizontal();
		}
		else
		{
			GUILayout.Label(L.T("доступно в миссии"), sNote, Array.Empty<GUILayoutOption>());
		}
		Section(L.T("Картинка"));
		Sw(WinterPlugin.LookOn, L.T("Сочная зимняя картинка"));
		Sl(WinterPlugin.LookStrength, L.T("Сила"), 0f, 1f);
		GUILayout.Label(L.T("Контраст, цвет, холодные тени, тёплое солнце на снегу, мягкое свечение. Подстраивается под погоду."), sNote, Array.Empty<GUILayoutOption>());
		if (msg.Length > 0)
		{
			GUILayout.Label(msg, sValue, Array.Empty<GUILayoutOption>());
		}
	}

	private static void TabEffects()
	{
		Section(L.T("Сразу"));
		Sw(WinterPlugin.TracksOn, L.T("Колеи от техники"));
		Sw(WinterPlugin.SnowBlasts, L.T("Снежные взрывы"));
		Sw(WinterPlugin.GearSnow, L.T("Снег из-под шасси и выхлопа"));
		Sw(WinterPlugin.ExhaustSteam, "Cold exhaust steam (vehicles & engines)");
		Sw(WinterPlugin.CanopyFrost, L.T("Иней на фонаре кабины"));
		Sl(WinterPlugin.FrostStrength, L.T("Сила инея"), 0f, 1f);
		Sw(WinterPlugin.SnowDust, L.T("Снежная пыль от самолётов"));
		Sl(WinterPlugin.OffroadSlow, L.T("Скорость техники по снегу"), 0.3f, 1f);
		Section(L.T("После «Применить»"));
		Sw(WinterPlugin.RunwaySnow, L.T("Снежные валы на ВПП и рулёжках"));
		ApplyRow(L.T("ВПП перерисовываются после «Применить»."));
	}

	private static void TabWorld()
	{
		Section(L.T("Земля"));
		Sw(WinterPlugin.SnowGrowthOn, L.T("Снег нарастает в снегопад и тает в ясную погоду"));
		string text = L.T("Слой снега: ");
		string ru;
		if (SnowGrowth.Level < 0.6f)
		{
			ru = "тонкий";
		}
		else
		{
			ru = ((SnowGrowth.Level > 1.4f) ? "глубокий" : "обычный");
		}
		GUILayout.Label(text + L.T(ru) + $"  ({SnowGrowth.Level:0.00})", sNote, Array.Empty<GUILayoutOption>());
		Sl(WinterPlugin.SnowAmount, L.T("Количество снега"), 0.3f, 1.2f);
		Sl(WinterPlugin.SnowBrightness, L.T("Яркость снега"), 0.6f, 1f);
		Sl(WinterPlugin.MudAmount, L.T("Грязь"), 0f, 1f);
		Sl(WinterPlugin.TreeFrost, L.T("Иней на деревьях"), 0f, 1f);
		Section(L.T("Сразу"));
		bool flag = Switch(L.T("Спрятать траву"), WinterPlugin.HideGrass.Value);
		if (flag != WinterPlugin.HideGrass.Value)
		{
			WinterPlugin.HideGrass.Value = flag;
		}
		ApplyRow(L.T("Снег на земле перерисовывается после «Применить»."));
	}

	private static void TabObjects()
	{
		Sw(WinterPlugin.ObjectSnow, L.T("Снег на крышах и технике"));
		Sw(WinterPlugin.VehicleMud, L.T("Грязь на технике"));
		Sw(WinterPlugin.WinterCamo, L.T("Зимний камуфляж техники"));
		ApplyRow(L.T("Перерисовка техники и зданий."));
		GUILayout.Label(ObjectWinter.PrefabStatus, sNote, Array.Empty<GUILayoutOption>());
		GUILayout.Label(ObjectWinter.Status, sNote, Array.Empty<GUILayoutOption>());
	}

	private static void Preset(string name)
	{
		bool flag = false;
		switch (name)
		{
		case "light":
			WinterPlugin.SnowAmount.Value = 0.65f;
			WinterPlugin.MudAmount.Value = 0.75f;
			WinterPlugin.TreeFrost.Value = 0.5f;
			WinterPlugin.SnowfallDensity.Value = 0.4f;
			WinterPlugin.SnowfallWind.Value = 0.15f;
			WinterPlugin.WeatherMode.Value = 0;
			flag = true;
			break;
		case "deep":
			WinterPlugin.SnowAmount.Value = 1.1f;
			WinterPlugin.MudAmount.Value = 0.35f;
			WinterPlugin.TreeFrost.Value = 1f;
			WinterPlugin.SnowBrightness.Value = 0.95f;
			WinterPlugin.SnowfallDensity.Value = 1.2f;
			WinterPlugin.WeatherMode.Value = 2;
			flag = true;
			break;
		case "blizzard":
			WinterPlugin.WeatherMode.Value = 3;
			WinterPlugin.SnowfallDensity.Value = 1.4f;
			WinterPlugin.SnowfallWind.Value = 0.7f;
			WinterPlugin.GroundDrift.Value = true;
			WinterPlugin.CanopyFrost.Value = true;
			break;
		}
		((BaseUnityPlugin)WinterPlugin.I).Config.Save();
		if (flag && !Winterizer.Busy)
		{
			Winterizer.Restore();
			Winterizer.Schedule(0.1f);
			Winterizer.Status = L.T("обработка...");
		}
		msg = L.T("пресет применён");
	}

	private static void TabSystem()
	{
		Section(L.T("Язык"));
		for (int i = 0; i < L.Names.Length; i += 5)
		{
			GUILayout.BeginHorizontal(Array.Empty<GUILayoutOption>());
			for (int j = i; j < Mathf.Min(i + 5, L.Names.Length); j++)
			{
				if (GUILayout.Button(L.Names[j], (j == L.Lang) ? sTabOn : sChip, Array.Empty<GUILayoutOption>()))
				{
					L.Lang = j;
					((BaseUnityPlugin)WinterPlugin.I).Config.Save();
				}
			}
			GUILayout.EndHorizontal();
		}
		Section(L.T("Пресеты"));
		GUILayout.BeginHorizontal(Array.Empty<GUILayoutOption>());
		if (GUILayout.Button(L.T("Лёгкая зима"), sChip, Array.Empty<GUILayoutOption>()))
		{
			Preset("light");
		}
		if (GUILayout.Button(L.T("Глубокий снег"), sChip, Array.Empty<GUILayoutOption>()))
		{
			Preset("deep");
		}
		if (GUILayout.Button(L.T("Новый год"), sChip, Array.Empty<GUILayoutOption>()))
		{
			Preset("newyear");
		}
		if (GUILayout.Button(L.T("Метель"), sChip, Array.Empty<GUILayoutOption>()))
		{
			Preset("blizzard");
		}
		GUILayout.EndHorizontal();
		Section(L.T("Общее"));
		bool flag = Switch(L.T("Зима включена"), WinterPlugin.Enabled.Value);
		if (flag != WinterPlugin.Enabled.Value && !Winterizer.Busy)
		{
			WinterPlugin.Enabled.Value = flag;
			Winterizer.Restore();
			if (flag)
			{
				Winterizer.Schedule(0.1f);
				Winterizer.Status = L.T("обработка...");
			}
		}
		Sw(WinterPlugin.MenuSnow, L.T("Снежинки в меню"));
		Sw(WinterPlugin.UseCache, L.T("Кэш текстур"));
		Sw(WinterPlugin.LowPerf, L.T("Режим для слабого ПК"));
		Sw(WinterPlugin.WinterMapOn, L.T("Зимняя тактическая карта"));
		Divider();
		GUILayout.BeginHorizontal(Array.Empty<GUILayoutOption>());
		if (GUILayout.Button(L.T("Сохранить настройки"), sBtn, Array.Empty<GUILayoutOption>()))
		{
			((BaseUnityPlugin)WinterPlugin.I).Config.Save();
			msg = L.T("сохранено");
		}
		if (GUILayout.Button(L.T("Очистить кэш"), sBtn, Array.Empty<GUILayoutOption>()))
		{
			TexCache.Clear();
			msg = L.T("кэш очищен");
		}
		GUILayout.EndHorizontal();
		if (msg.Length > 0)
		{
			GUILayout.Label(msg, sValue, Array.Empty<GUILayoutOption>());
		}
		Section(L.T("Состояние"));
		GUILayout.Label(Winterizer.Status, sNote, Array.Empty<GUILayoutOption>());
		GUILayout.Label(ObjectWinter.PrefabStatus, sNote, Array.Empty<GUILayoutOption>());
		GUILayout.Label(ObjectWinter.Status, sNote, Array.Empty<GUILayoutOption>());
		GUILayout.Label(L.T("Текстуры рисуются в фоне, игра не замирает. Результат кладётся в кэш — со второго запуска мгновенно."), sNote, Array.Empty<GUILayoutOption>());
		Section(L.T("Мультиплеер"));
		GUILayout.Label(L.T("Погода в режиме «Авто», салют и разрушение декора считаются от общих игровых часов и взрывов — у всех игроков с модом картина одинаковая. Расстановка декора вшита в dll, поэтому совпадает у всех с одной версией мода."), sNote, Array.Empty<GUILayoutOption>());
	}

	static WinterGui()
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_0037: Unknown result type (might be due to invalid IL or missing references)
		//IL_003c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0050: Unknown result type (might be due to invalid IL or missing references)
		//IL_0055: Unknown result type (might be due to invalid IL or missing references)
		//IL_0069: Unknown result type (might be due to invalid IL or missing references)
		//IL_006e: Unknown result type (might be due to invalid IL or missing references)
	}
}
