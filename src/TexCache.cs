using System;
using System.IO;
using System.Threading.Tasks;
using BepInEx;
using UnityEngine;

namespace WinterMod;

internal static class TexCache
{
	private const int Magic = 1464421937;

	internal const string RecipeVersion = "r21_u6";

	private static string dir;

	private static bool versionChecked;

	internal static int Hits;

	internal static int Misses;

	private static string Dir
	{
		get
		{
			if (dir == null)
			{
				dir = Path.Combine(Paths.BepInExRootPath, "cache", "winter");
				try
				{
					Directory.CreateDirectory(dir);
				}
				catch
				{
				}
			}
			if (!versionChecked)
			{
				versionChecked = true;
				try
				{
					string vf = Path.Combine(dir, "version.txt");
					string cur = File.Exists(vf) ? File.ReadAllText(vf).Trim() : "";
					if (cur != RecipeVersion)
					{
						Clear();
						File.WriteAllText(vf, RecipeVersion);
						WinterPlugin.R("cache reset for version " + RecipeVersion);
					}
				}
				catch
				{
				}
			}
			return dir;
		}
	}

	internal static string TerrainSettings => string.Format("{0}|{1:F2}|{2:F2}|{3:F2}|{4:F2}|{5:F0}", RecipeVersion, WinterPlugin.SnowAmount.Value + Winterizer.CoverOffset, WinterPlugin.SnowBrightness.Value, WinterPlugin.MudAmount.Value, WinterPlugin.TreeFrost.Value, WinterPlugin.MacroScale.Value);

	internal static string ObjectSettings => string.Format("{0}|{1:F2}|{2:F2}|{3:F2}|{4}|{5}|{6}", RecipeVersion, WinterPlugin.SnowAmount.Value, WinterPlugin.SnowBrightness.Value, WinterPlugin.MudAmount.Value, WinterPlugin.ObjectSnow.Value, WinterPlugin.VehicleMud.Value, WinterPlugin.WinterCamo.Value);

	internal static string Key(string s)
	{
		ulong num = 14695981039346656037uL;
		foreach (char c in s)
		{
			num ^= c;
			num *= 1099511628211L;
		}
		return num.ToString("x16");
	}

	private static string FileOf(string key)
	{
		return Path.Combine(Dir, key + ".tex");
	}

	internal static bool Has(string key)
	{
		if (WinterPlugin.UseCache.Value)
		{
			return File.Exists(FileOf(key));
		}
		return false;
	}

	internal static void Clear()
	{
		try
		{
			string[] files = Directory.GetFiles(Dir, "*.tex");
			for (int i = 0; i < files.Length; i++)
			{
				File.Delete(files[i]);
			}
		}
		catch
		{
		}
	}

	internal static Texture2D Load(string key, string name, bool linear, Texture like)
	{
		//IL_00a4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cf: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ff: Unknown result type (might be due to invalid IL or missing references)
		//IL_0115: Expected Obj, but got Unknown
		if (!WinterPlugin.UseCache.Value)
		{
			return null;
		}
		string path = FileOf(key);
		if (!File.Exists(path))
		{
			Misses++;
			return null;
		}
		try
		{
			byte[] all = File.ReadAllBytes(path);
			int o = 0;
			if (I() != 1464421937)
			{
				return null;
			}
			int num = I();
			int num2 = I();
			int num3 = I();
			int num4 = I();
			int num5 = I();
			int num6 = I();
			int anisoLevel = I();
			int num7 = I();
			Texture2D val = new Texture2D(num, num2, (TextureFormat)num3, num4, num5 != 0)
			{
				name = name
			};
			byte[] array = new byte[num7];
			Buffer.BlockCopy(all, o, array, 0, num7);
			val.LoadRawTextureData(array);
			((Texture)val).wrapMode = (TextureWrapMode)((!((Object)(object)like != (Object)null)) ? num6 : ((int)like.wrapMode));
			((Texture)val).filterMode = (FilterMode)2;
			((Texture)val).anisoLevel = anisoLevel;
			val.Apply(false, true);
			Hits++;
			return val;
			int I()
			{
				int result = BitConverter.ToInt32(all, o);
				o += 4;
				return result;
			}
		}
		catch (Exception ex)
		{
			WinterPlugin.R("!! cache " + name + ": " + ex.Message);
			try
			{
				File.Delete(path);
			}
			catch
			{
			}
			return null;
		}
	}

	internal static void Save(string key, Texture2D t)
	{
		//IL_0045: Unknown result type (might be due to invalid IL or missing references)
		//IL_004b: Expected I4, but got Unknown
		//IL_0057: Unknown result type (might be due to invalid IL or missing references)
		//IL_005c: Unknown result type (might be due to invalid IL or missing references)
		//IL_007b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0081: Expected I4, but got Unknown
		if (!WinterPlugin.UseCache.Value)
		{
			return;
		}
		try
		{
			byte[] raw = t.GetRawTextureData();
			int[] hdr = new int[9]
			{
				1464421937,
				((Texture)t).width,
				((Texture)t).height,
				(int)t.format,
				((Texture)t).mipmapCount,
				(!((object)((Texture)t).graphicsFormat/*cast due to constrained. prefix*/).ToString().Contains("SRGB")) ? 1 : 0,
				(int)((Texture)t).wrapMode,
				((Texture)t).anisoLevel,
				raw.Length
			};
			string f = FileOf(key);
			Task.Run(() =>
			{
				try
				{
					using FileStream fileStream = new FileStream(f + ".tmp", FileMode.Create, FileAccess.Write);
					int[] array = hdr;
					foreach (int value in array)
					{
						fileStream.Write(BitConverter.GetBytes(value), 0, 4);
					}
					fileStream.Write(raw, 0, raw.Length);
					fileStream.Close();
					if (File.Exists(f))
					{
						File.Delete(f);
					}
					File.Move(f + ".tmp", f);
				}
				catch
				{
				}
			});
		}
		catch (Exception ex)
		{
			WinterPlugin.R("!! cache save " + ((Object)t).name + ": " + ex.Message);
		}
	}
}
