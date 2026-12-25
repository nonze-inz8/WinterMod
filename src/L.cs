using System;
using System.Collections.Generic;
using System.IO;
using UnityEngine;

namespace WinterMod;

internal static class L
{
	internal static readonly string[] Codes = new string[10] { "en", "ru", "es", "de", "fr", "pt", "zh", "ja", "ko", "tr" };

	internal static readonly string[] Names = new string[10] { "English", "Русский", "Español", "Deutsch", "Français", "Português", "中文", "日本語", "한국어", "Türkçe" };

	private static readonly int[] Column = new int[10] { 1, 0, 2, 3, 4, 5, 6, 7, 8, 9 };

	private static Dictionary<string, string[]> table;

	private static int lang = -1;

	internal static int Lang
	{
		get
		{
			if (lang < 0)
			{
				string value = WinterPlugin.Language.Value;
				lang = Array.IndexOf(Codes, value);
				if (lang < 0)
				{
					lang = Auto();
				}
			}
			return lang;
		}
		set
		{
			lang = Mathf.Clamp(value, 0, Codes.Length - 1);
			WinterPlugin.Language.Value = Codes[lang];
		}
	}

	private static int Auto()
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_0009: Invalid comparison between Unknown and I4
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_0028: Invalid comparison between Unknown and I4
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_000d: Invalid comparison between Unknown and I4
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Invalid comparison between Unknown and I4
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		//IL_002d: Invalid comparison between Unknown and I4
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Invalid comparison between Unknown and I4
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0011: Invalid comparison between Unknown and I4
		//IL_003b: Unknown result type (might be due to invalid IL or missing references)
		//IL_003e: Invalid comparison between Unknown and I4
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0032: Invalid comparison between Unknown and I4
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0021: Invalid comparison between Unknown and I4
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_0015: Invalid comparison between Unknown and I4
		//IL_0040: Unknown result type (might be due to invalid IL or missing references)
		//IL_0043: Unknown result type (might be due to invalid IL or missing references)
		//IL_0069: Expected I4, but got Unknown
		SystemLanguage systemLanguage = Application.systemLanguage;
		if ((int)systemLanguage <= 15)
		{
			if ((int)systemLanguage <= 6)
			{
				if ((int)systemLanguage == 3)
				{
					goto IL_006b;
				}
				if ((int)systemLanguage == 6)
				{
					goto IL_0075;
				}
			}
			else
			{
				if ((int)systemLanguage == 14)
				{
					return 4;
				}
				if ((int)systemLanguage == 15)
				{
					return 3;
				}
			}
		}
		else
		{
			if ((int)systemLanguage > 23)
			{
				if ((int)systemLanguage != 28)
				{
					if ((int)systemLanguage != 30)
					{
						switch ((int)systemLanguage - 34)
						{
						case 4:
							break;
						case 0:
							return 2;
						case 6:
						case 7:
							goto IL_0075;
						case 3:
							return 9;
						default:
							goto IL_007e;
						}
					}
					goto IL_006b;
				}
				return 5;
			}
			if ((int)systemLanguage == 22)
			{
				return 7;
			}
			if ((int)systemLanguage == 23)
			{
				return 8;
			}
		}
		goto IL_007e;
		IL_0075:
		return 6;
		IL_007e:
		return 0;
		IL_006b:
		return 1;
	}

	internal static string T(string ru)
	{
		int num = Lang;
		if (num == 1)
		{
			return ru;
		}
		if (table == null)
		{
			Load();
		}
		if (table.TryGetValue(ru, out var value))
		{
			string text = value[Column[num]];
			if (!string.IsNullOrEmpty(text))
			{
				return text;
			}
			return value[1];
		}
		return ru;
	}

	private static void Load()
	{
		table = new Dictionary<string, string[]>();
		try
		{
			using Stream stream = typeof(L).Assembly.GetManifestResourceStream("lang.tsv");
			using StreamReader streamReader = new StreamReader(stream);
			string text;
			while ((text = streamReader.ReadLine()) != null)
			{
				string[] array = text.Split('\t', StringSplitOptions.None);
				if (array.Length >= 10)
				{
					for (int i = 0; i < array.Length; i++)
					{
						array[i] = array[i].Replace("\\n", "\n");
					}
					table[array[0]] = array;
				}
			}
		}
		catch (Exception ex)
		{
			WinterPlugin.R("!! lang: " + ex.Message);
		}
	}
}
