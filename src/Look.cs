using System;
using System.Linq;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;

namespace WinterMod;

internal static class Look
{
	private static GameObject go;

	private static Volume vol;

	private static ColorAdjustments ca;

	private static WhiteBalance wb;

	private static ShadowsMidtonesHighlights smh;

	private static Bloom bloom;

	private static Vignette vig;

	private static LiftGammaGain lgg;

	private static float nextLayer;

	internal static void Tick()
	{
		//IL_01bb: Unknown result type (might be due to invalid IL or missing references)
		//IL_01cf: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d5: Unknown result type (might be due to invalid IL or missing references)
		//IL_0230: Unknown result type (might be due to invalid IL or missing references)
		//IL_0258: Unknown result type (might be due to invalid IL or missing references)
		//IL_0288: Unknown result type (might be due to invalid IL or missing references)
		//IL_02bb: Unknown result type (might be due to invalid IL or missing references)
		//IL_0325: Unknown result type (might be due to invalid IL or missing references)
		//IL_037b: Unknown result type (might be due to invalid IL or missing references)
		if (!WinterPlugin.Enabled.Value || !WinterPlugin.LookOn.Value || Weather.Underwater)
		{
			if ((Object)(object)vol != (Object)null)
			{
				vol.weight = 0f;
			}
			return;
		}
		if ((Object)(object)go == (Object)null)
		{
			Create();
		}
		if ((Object)(object)vol == (Object)null)
		{
			return;
		}
		if (Time.unscaledTime > nextLayer)
		{
			nextLayer = Time.unscaledTime + 5f;
			try
			{
				Volume val = Object.FindObjectsByType<Volume>(FindObjectsSortMode.None).FirstOrDefault((Volume x) => (Object)(object)x != (Object)(object)vol);
				if ((Object)(object)val != (Object)null && go.layer != ((Component)val).gameObject.layer)
				{
					go.layer = ((Component)val).gameObject.layer;
				}
			}
			catch
			{
			}
		}
		float value = WinterPlugin.LookStrength.Value;
		float storm = Mathf.Clamp01(Weather.Snow / 3.2f + Weather.Rain / 2f + Mathf.InverseLerp(10f, 0.6f, Weather.VisKm) * 0.55f);
		float dark = Weather.StormDark;
		float num2 = 1f - Weather.Light;
		vol.weight = Mathf.Clamp01(value);
		((VolumeParameter<float>)(object)ca.contrast).Override(Mathf.Lerp(11f, 3f, storm));
		((VolumeParameter<float>)(object)ca.saturation).Override(Mathf.Lerp(6f, -18f, Mathf.Max(storm, dark)) * (1f - num2 * 0.35f));
		((VolumeParameter<float>)(object)ca.postExposure).Override(Mathf.Lerp(0.08f, -0.32f, dark) + (1f - dark) * Mathf.InverseLerp(4f, 0.5f, Weather.VisKm) * 0.06f);
		((VolumeParameter<Color>)(object)ca.colorFilter).Override(Color.Lerp(new Color(1f, 0.996f, 0.99f), new Color(0.84f, 0.90f, 0.98f), dark * 0.85f));
		((VolumeParameter<float>)(object)wb.temperature).Override(Mathf.Lerp(-3f, -12f, Mathf.Max(storm, dark)));
		((VolumeParameter<float>)(object)wb.tint).Override(1f);
		((VolumeParameter<Vector4>)(object)smh.shadows).Override(new Vector4(0.96f, 0.98f, 1.04f, -0.01f));
		((VolumeParameter<Vector4>)(object)smh.midtones).Override(new Vector4(1f, 1f, 1.005f, 0f));
		((VolumeParameter<Vector4>)(object)smh.highlights).Override(new Vector4(1.05f, 1.01f, 0.96f, 0.02f * (1f - storm)));
		((VolumeParameter<Vector4>)(object)lgg.gamma).Override(new Vector4(1f, 1f, 1f, Mathf.Lerp(-0.03f, 0.02f, storm)));
		((VolumeParameter<float>)(object)bloom.threshold).Override(1.05f);
		((VolumeParameter<float>)(object)bloom.intensity).Override(Mathf.Lerp(0.45f, 0.25f, storm));
		((VolumeParameter<float>)(object)bloom.scatter).Override(0.68f);
		((VolumeParameter<Color>)(object)bloom.tint).Override(new Color(0.96f, 0.98f, 1f));
		((VolumeParameter<float>)(object)vig.intensity).Override(Mathf.Lerp(0.14f, 0.30f, dark));
		((VolumeParameter<float>)(object)vig.smoothness).Override(0.5f);
		((VolumeParameter<Color>)(object)vig.color).Override(new Color(0.03f, 0.05f, 0.09f));
	}

	private static void Create()
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Expected Obj, but got Unknown
		try
		{
			go = new GameObject("WinterLook");
			Object.DontDestroyOnLoad((Object)(object)go);
			vol = go.AddComponent<Volume>();
			vol.isGlobal = true;
			vol.priority = 60f;
			VolumeProfile val = ScriptableObject.CreateInstance<VolumeProfile>();
			((Object)val).name = "WinterLook";
			ca = val.Add<ColorAdjustments>(false);
			wb = val.Add<WhiteBalance>(false);
			smh = val.Add<ShadowsMidtonesHighlights>(false);
			bloom = val.Add<Bloom>(false);
			vig = val.Add<Vignette>(false);
			lgg = val.Add<LiftGammaGain>(false);
			vol.sharedProfile = val;
		}
		catch (Exception ex)
		{
			WinterPlugin.R("!! look: " + ex.Message);
			vol = null;
		}
	}
}
