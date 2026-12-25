using System;
using System.Collections;
using System.IO;
using System.Text;
using BepInEx;
using BepInEx.Configuration;
using BepInEx.Logging;
using HarmonyLib;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace WinterMod;

[BepInPlugin("winter.mod", "Winter Mod", "1.0.0")]
public class WinterPlugin : BaseUnityPlugin
{
	public const string GUID = "winter.mod";

	public const string VERSION = "1.0.0";

	internal static ManualLogSource Log;

	internal static WinterPlugin I;

	internal static Harmony H;

	internal static readonly StringBuilder report = new StringBuilder();

	internal static ConfigEntry<bool> UseCache;

	internal static ConfigEntry<bool> SnowDust;

	internal static ConfigEntry<bool> UiWinter;

	internal static ConfigEntry<bool> MenuSnow;

	internal static ConfigEntry<bool> ExhaustSteam;

	internal static ConfigEntry<bool> SnowBlasts;

	internal static ConfigEntry<bool> ParkedSnow;

	internal static ConfigEntry<bool> GearSnow;

	internal static ConfigEntry<bool> CanopyFrost;

	internal static ConfigEntry<bool> RunwaySnow;

	internal static ConfigEntry<int> WeatherMode;

	internal static ConfigEntry<bool> GameWeatherOn;

	internal static ConfigEntry<string> Language;

	internal static ConfigEntry<bool> LookOn;

	internal static ConfigEntry<bool> LowPerf;

	internal static ConfigEntry<bool> WinterCamo;

	internal static ConfigEntry<bool> SnowGrowthOn;

	internal static ConfigEntry<bool> WinterMapOn;

	internal static ConfigEntry<float> LookStrength;

	internal static ConfigEntry<float> OffroadSlow;

	internal static ConfigEntry<float> FrostStrength;

	internal static ConfigEntry<float> SnowfallSize;

	internal static ConfigEntry<bool> TracksOn;

	internal static ConfigEntry<bool> GroundDrift;

	internal static ConfigEntry<float> SnowfallWind;

	internal static ConfigEntry<bool> Enabled;

	internal static ConfigEntry<bool> Snowfall;

	internal static ConfigEntry<bool> HideGrass;

	internal static ConfigEntry<bool> Dump;

	internal static ConfigEntry<bool> ObjectSnow;

	internal static ConfigEntry<bool> VehicleMud;

	internal static ConfigEntry<float> SnowAmount;

	internal static ConfigEntry<float> SnowBrightness;

	internal static ConfigEntry<float> MudAmount;

	internal static ConfigEntry<float> SnowfallDensity;

	internal static ConfigEntry<float> MacroScale;

	internal static ConfigEntry<float> TreeFrost;

	internal static ConfigEntry<float> SnowVolume;

	internal static ConfigEntry<float> ShoreIce;

	internal static ConfigEntry<KeyCode> GuiKey;

	internal static void R(string s)
	{
		report.AppendLine(s);
	}

	internal static void Flush()
	{
		try
		{
			File.WriteAllText(Path.Combine(Paths.BepInExRootPath, "Winter_report.txt"), report.ToString());
		}
		catch
		{
		}
	}

	private void Awake()
	{
		//IL_063e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0648: Expected Obj, but got Unknown
		I = this;
		Log = this.Logger;
		Enabled = ((BaseUnityPlugin)this).Config.Bind<bool>("General", "Enabled", true, "Turn the winter look on/off");
		SnowAmount = ((BaseUnityPlugin)this).Config.Bind<float>("Terrain", "SnowAmount", 0.85f, "0..1 how much of the ground is covered (rest shows mud/soil)");
		SnowBrightness = ((BaseUnityPlugin)this).Config.Bind<float>("Terrain", "SnowBrightness", 0.92f, "Brightness of snow (0.7 = grey/dirty, 1 = bright)");
		MudAmount = ((BaseUnityPlugin)this).Config.Bind<float>("Terrain", "MudAmount", 0.6f, "How dark/brown the exposed ground and furrows are");
		MacroScale = ((BaseUnityPlugin)this).Config.Bind<float>("Terrain", "MacroResolution", 4096f, "Resolution of the winter colour map (2048/4096/8192). Lower = faster load, less memory");
		TreeFrost = ((BaseUnityPlugin)this).Config.Bind<float>("Terrain", "TreeFrost", 0.8f, "0..1 bare, snow-covered deciduous crowns");
		SnowVolume = ((BaseUnityPlugin)this).Config.Bind<float>("Terrain", "SnowVolume", 0.6f, "0..1 relief of snow (drifts, deeper shading)");
		ShoreIce = ((BaseUnityPlugin)this).Config.Bind<float>("Water", "ShoreIce", 0.6f, "0..1 ice along the shores");
		GuiKey = ((BaseUnityPlugin)this).Config.Bind<KeyCode>("General", "MenuKey", (KeyCode)288, "Key that opens the winter settings window");
		ObjectSnow = ((BaseUnityPlugin)this).Config.Bind<bool>("Objects", "SnowOnRoofs", true, "Snow on roofs and upper surfaces of buildings and vehicles");
		VehicleMud = ((BaseUnityPlugin)this).Config.Bind<bool>("Objects", "VehicleMud", true, "Snow slush and grime on the lower part of ground vehicles");
		ExhaustSteam = ((BaseUnityPlugin)this).Config.Bind<bool>("Effects", "ExhaustSteam", true, "Cold-air white exhaust steam from vehicles and engines");
		HideGrass = ((BaseUnityPlugin)this).Config.Bind<bool>("Terrain", "HideGrass", true, "Hide the instanced grass (under the snow). Also saves GPU time");
		Snowfall = ((BaseUnityPlugin)this).Config.Bind<bool>("Weather", "Snowfall", true, "Falling snow around the camera");
		SnowfallDensity = ((BaseUnityPlugin)this).Config.Bind<float>("Weather", "SnowfallDensity", 1f, "Snowfall density multiplier (0.2 .. 3)");
		UseCache = ((BaseUnityPlugin)this).Config.Bind<bool>("General", "TextureCache", true, "Keep generated textures in BepInEx/cache/winter: after the first launch maps load almost instantly");
		SnowDust = ((BaseUnityPlugin)this).Config.Bind<bool>("Effects", "SnowDust", true, "Dust kicked up by low-flying aircraft, impacts and collapses becomes snow");
		WeatherMode = ((BaseUnityPlugin)this).Config.Bind<int>("Weather", "Preset", 0, "0 auto (by game clock), 1 as in mission, 2 clear, 3 overcast, 4 light snow, 5 snowfall, 6 heavy snow, 7 blizzard, 8 whiteout, 9 ice fog, 10 thundersnow");
		LookOn = ((BaseUnityPlugin)this).Config.Bind<bool>("Graphics", "WinterLook", true, "Rich winter colour grade (contrast, colour, cool shadows, warm sunlit snow, soft glow); adapts to the weather");
		LookStrength = ((BaseUnityPlugin)this).Config.Bind<float>("Graphics", "LookStrength", 0.7f, "0..1");
		LowPerf = ((BaseUnityPlugin)this).Config.Bind<bool>("General", "LowPerformanceMode", false, "Halves particles, clouds and tracks for weaker PCs");
		WinterCamo = ((BaseUnityPlugin)this).Config.Bind<bool>("Objects", "WinterCamo", false, "Paint ground vehicles in white winter camouflage (needs Apply)");
		SnowGrowthOn = ((BaseUnityPlugin)this).Config.Bind<bool>("Terrain", "SnowGrowth", true, "Ground snow thickens during long snowfalls and thins in clear weather");
		WinterMapOn = ((BaseUnityPlugin)this).Config.Bind<bool>("Interface", "WinterMap", true, "Winter colours for the tactical map");
		OffroadSlow = ((BaseUnityPlugin)this).Config.Bind<float>("Effects", "OffroadSpeed", 0.85f, "Ground vehicle off-road speed in snow (1 = normal)");
		Language = ((BaseUnityPlugin)this).Config.Bind<string>("General", "Language", "auto", "UI language: auto, en, ru, es, de, fr, pt, zh, ja, ko, tr");
		GameWeatherOn = ((BaseUnityPlugin)this).Config.Bind<bool>("Weather", "ChangeGameSkyWindFogV2", true, "Change the game's cloud cover, wind, sky mood and fog visibility for winter weather presets");
		GroundDrift = ((BaseUnityPlugin)this).Config.Bind<bool>("Weather", "GroundDrift", true, "Snow blown along the ground in wind");
		TracksOn = ((BaseUnityPlugin)this).Config.Bind<bool>("Effects", "VehicleTracks", true, "Ruts behind ground vehicles");
		SnowBlasts = ((BaseUnityPlugin)this).Config.Bind<bool>("Effects", "SnowExplosions", true, "Ground explosions throw up snow");
		GearSnow = ((BaseUnityPlugin)this).Config.Bind<bool>("Effects", "GearSnow", true, "Snow spray from aircraft rolling on / skimming the ground");
		ParkedSnow = ((BaseUnityPlugin)this).Config.Bind<bool>("Effects", "ParkedAircraftSnow", true, "Snow on parked aircraft, blown off on take-off");
		CanopyFrost = ((BaseUnityPlugin)this).Config.Bind<bool>("Effects", "CanopyFrost", false, "Frost on the canopy at altitude / in a blizzard (cockpit view)");
		FrostStrength = ((BaseUnityPlugin)this).Config.Bind<float>("Effects", "FrostStrength", 0.65f, "0..1");
		RunwaySnow = ((BaseUnityPlugin)this).Config.Bind<bool>("Terrain", "RunwaySnow", true, "Snow banks along runways and taxiways, cleared dark center");
		UiWinter = ((BaseUnityPlugin)this).Config.Bind<bool>("Interface", "WinterUI2", false, "Winter touches in menus");
		MenuSnow = ((BaseUnityPlugin)this).Config.Bind<bool>("Interface", "MenuSnow", false, "Snowflakes over menus");
		SnowfallSize = ((BaseUnityPlugin)this).Config.Bind<float>("Weather", "FlakeSize", 1f, "Snowflake size multiplier");
		SnowfallWind = ((BaseUnityPlugin)this).Config.Bind<float>("Weather", "Wind", 0.3f, "0..1 wind drift of falling snow");
		Dump = ((BaseUnityPlugin)this).Config.Bind<bool>("Debug", "DumpTextures2", false, "Save small copies of the original terrain/road/tree textures to BepInEx/winter_dump (for tuning)");
		H = new Harmony("winter.mod");
		Hooks.Install(H);
		SceneManager.sceneLoaded += (Scene s, LoadSceneMode m) =>
		{
			if (Enabled.Value)
			{
				Winterizer.Schedule(2f);
			}
		};
		Log.LogInfo((object)"Winter Mod 2.0.0 ready (Nuclear Option 0.35 / Unity 6)");
	}

	private void Update()
	{
		if (Input.GetKeyDown(GuiKey.Value))
		{
			WinterGui.Toggle();
		}
		Winterizer.Tick();
		if (Enabled.Value && Snowfall.Value)
		{
			SnowFall.Tick();
		}
		else
		{
			SnowFall.Hide();
		}
		if (Enabled.Value && (Object)(object)ObjectWinter.Enc != (Object)null && ObjectWinter.PrefabsPending)
		{
			ObjectWinter.PrefabsPending = false;
			((MonoBehaviour)this).StartCoroutine(StartupPass());
		}
		if (Enabled.Value)
		{
			try
			{
				Weather.Tick();
			}
			catch (Exception ex)
			{
				R("!! weather: " + ex.Message);
				Flush();
			}
			try
			{
				Tracks.Tick();
			}
			catch
			{
			}
			try
			{
				SnowFx.Tick();
			}
			catch
			{
			}
			try
			{
				ColdExhaust.Tick();
			}
			catch
			{
			}
			try
			{
				Frost.Tick();
			}
			catch
			{
			}
			try
			{
				Look.Tick();
			}
			catch
			{
			}
			try
			{
				SnowGrowth.Tick();
			}
			catch (Exception ex2)
			{
				R("!! growth: " + ex2.Message);
			}
		}
		else
		{
			Weather.Hide();
			Tracks.Clear();
			SnowFx.Clear();
			ColdExhaust.Clear();
			Look.Tick();
		}
		WinterUi.Tick();
	}

	private IEnumerator StartupPass()
	{
		Winterizer.Busy = true;
		yield return Winterizer.Safe(ObjectWinter.ApplyPrefabsCo(), "prefabs");
		try
		{
			WinterMod.SnowDust.Apply();
		}
		catch (Exception ex)
		{
			R("!! dust: " + ex);
		}
		Winterizer.Busy = false;
		Flush();
	}

	private void OnGUI()
	{
		if (Enabled.Value)
		{
			Weather.Lightning.Draw();
		}
		WinterUi.Draw();
		WinterGui.Draw();
	}
}
