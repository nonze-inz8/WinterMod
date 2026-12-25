using System;
using System.Collections.Generic;
using System.Reflection;
using UnityEngine;
using UnityEngine.Rendering;

namespace WinterMod;

internal static class Tracks
{
	private class T
	{
		public GroundVehicle v;

		public TrailRenderer l;

		public TrailRenderer r;

		public Transform tl;

		public Transform tr;

		public float half;
	}

	private static readonly Dictionary<int, T> all = new Dictionary<int, T>();

	private static float nextScan;

	private static Material mat;

	private static Vector3[] buf = new Vector3[4096];

	private static bool hooked;

	private static readonly Dictionary<int, float> origOff = new Dictionary<int, float>();

	private static FieldInfo fOff;

	private static Material Mat()
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0032: Expected Obj, but got Unknown
		//IL_00a6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ab: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00be: Expected Obj, but got Unknown
		//IL_01a6: Unknown result type (might be due to invalid IL or missing references)
		//IL_0143: Unknown result type (might be due to invalid IL or missing references)
		if ((Object)(object)mat != (Object)null)
		{
			return mat;
		}
		mat = new Material(Shader.Find("Universal Render Pipeline/Particles/Unlit"))
		{
			name = "WinterTracks"
		};
		mat.SetFloat("_Surface", 1f);
		mat.SetFloat("_ZWrite", 0f);
		mat.EnableKeyword("_SURFACE_TYPE_TRANSPARENT");
		mat.renderQueue = 2460;
		mat.SetFloat("_SrcBlend", 5f);
		mat.SetFloat("_DstBlend", 10f);
		Texture2D val = new Texture2D(64, 64, (TextureFormat)4, true)
		{
			name = "winter_tread",
			wrapMode = (TextureWrapMode)0
		};
		for (int i = 0; i < 64; i++)
		{
			for (int j = 0; j < 64; j++)
			{
				float num = Mathf.Abs((float)i - 31.5f) / 31.5f;
				float num2 = Mathf.Clamp01((1f - num) * 4f);
				float num3 = ((j % 16 < 9) ? 1f : 0.55f);
				float num4 = num2 * num3 * (0.8f + 0.2f * Mathf.PerlinNoise((float)j * 0.3f, (float)i * 0.3f));
				val.SetPixel(j, i, new Color(0.3f, 0.27f, 0.24f, num4));
			}
		}
		val.Apply(true, true);
		mat.SetTexture("_BaseMap", (Texture)(object)val);
		mat.mainTexture = (Texture)(object)val;
		mat.SetColor("_BaseColor", new Color(1f, 1f, 1f, 0.55f));
		return mat;
	}

	private static void BeforeRender(ScriptableRenderContext ctx, List<Camera> cams)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		//IL_0043: Unknown result type (might be due to invalid IL or missing references)
		OriginShift.Tick();
		Vector3 delta = OriginShift.Delta;
		if (delta == Vector3.zero)
		{
			return;
		}
		foreach (T value in all.Values)
		{
			Shift(value.l, delta);
			Shift(value.r, delta);
		}
	}

	internal static void Tick()
	{
		if (!hooked)
		{
			hooked = true;
			RenderPipelineManager.beginContextRendering += BeforeRender;
		}
		if (!WinterPlugin.TracksOn.Value)
		{
			Clear();
		}
		else
		{
			if (Time.time < nextScan)
			{
				return;
			}
			nextScan = Time.time + 2f;
			List<int> list = new List<int>();
			foreach (KeyValuePair<int, T> item in all)
			{
				if ((Object)(object)item.Value.v == (Object)null)
				{
					if ((Object)(object)item.Value.l != (Object)null)
					{
						Object.Destroy((Object)(object)((Component)item.Value.l).gameObject);
					}
					if ((Object)(object)item.Value.r != (Object)null)
					{
						Object.Destroy((Object)(object)((Component)item.Value.r).gameObject);
					}
					list.Add(item.Key);
				}
			}
			foreach (int item2 in list)
			{
				all.Remove(item2);
			}
			GroundVehicle[] array = Object.FindObjectsByType<GroundVehicle>(FindObjectsSortMode.None);
			foreach (GroundVehicle val in array)
			{
				Slow(val);
				if (!((Object)(object)val == (Object)null) && !all.ContainsKey(((Object)val).GetInstanceID()))
				{
					float num = 1.2f;
					try
					{
						// Compute actual track width from wheel/chassis renderers when available
						float maxAbsX = 0f;
						foreach (Renderer wr in val.GetComponentsInChildren<Renderer>(false))
						{
							if (wr == null) continue;
							string wn = wr.name.ToLowerInvariant();
							if (wn.Contains("wheel") || wn.Contains("tire") || wn.Contains("tyre") || wn.Contains("track") || wn.Contains("tread"))
							{
								Vector3 lp = val.transform.InverseTransformPoint(wr.bounds.center);
								maxAbsX = Mathf.Max(maxAbsX, Mathf.Abs(lp.x));
							}
						}
						num = maxAbsX > 0.4f ? Mathf.Clamp(maxAbsX, 0.7f, 2.8f) : Mathf.Clamp(((Unit)val).maxRadius * 0.38f, 0.8f, 2.0f);
					}
					catch
					{
					}
					T t = new T
					{
						v = val,
						half = num
					};
					t.l = Make(((Component)val).transform, 0f - num);
					t.r = Make(((Component)val).transform, num);
					all[((Object)val).GetInstanceID()] = t;
				}
			}
			foreach (T value in all.Values)
			{
				bool emitting = false;
				try
				{
					emitting = (Object)(object)value.v != (Object)null && !((Unit)value.v).disabled && ((Unit)value.v).speed > 0.6f;
				}
				catch
				{
				}
				Sane(value.l);
				Sane(value.r);
				if ((Object)(object)value.l != (Object)null)
				{
					value.l.emitting = emitting;
				}
				if ((Object)(object)value.r != (Object)null)
				{
					value.r.emitting = emitting;
				}
			}
		}
	}

	private static void Slow(GroundVehicle v)
	{
		try
		{
			if ((object)fOff == null)
			{
				fOff = typeof(GroundVehicle).GetField("topSpeedOffroad", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic);
			}
			if (!(fOff == null))
			{
				int instanceID = ((Object)v).GetInstanceID();
				if (!origOff.TryGetValue(instanceID, out var value))
				{
					value = (origOff[instanceID] = (float)fOff.GetValue(v));
				}
				float num2 = value * Mathf.Clamp(WinterPlugin.OffroadSlow.Value, 0.3f, 1f) * (1f - 0.15f * (SnowGrowth.Level - 1f));
				if (Mathf.Abs((float)fOff.GetValue(v) - num2) > 0.01f)
				{
					fOff.SetValue(v, num2);
				}
			}
		}
		catch
		{
		}
	}

	private static TrailRenderer Make(Transform parent, float x)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		//IL_003d: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bd: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c3: Expected Obj, but got Unknown
		//IL_00cc: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00db: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ec: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f1: Unknown result type (might be due to invalid IL or missing references)
		//IL_0108: Unknown result type (might be due to invalid IL or missing references)
		//IL_010d: Unknown result type (might be due to invalid IL or missing references)
		//IL_011e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0123: Unknown result type (might be due to invalid IL or missing references)
		//IL_0134: Unknown result type (might be due to invalid IL or missing references)
		//IL_0139: Unknown result type (might be due to invalid IL or missing references)
		GameObject val = new GameObject("WinterTrack");
		val.transform.SetParent(parent, false);
		val.transform.localPosition = new Vector3(x, 0.12f, -0.5f);
		val.transform.rotation = Quaternion.LookRotation(Vector3.up);
		TrailRenderer val2 = val.AddComponent<TrailRenderer>();
		val2.alignment = (LineAlignment)1;
		val2.time = (WinterPlugin.LowPerf.Value ? 60f : 150f);
		val2.minVertexDistance = 1.2f;
		val2.widthMultiplier = 0.7f;
		val2.textureMode = (LineTextureMode)1;
		((Renderer)val2).sharedMaterial = Mat();
		((Renderer)val2).shadowCastingMode = (ShadowCastingMode)0;
		((Renderer)val2).receiveShadows = false;
		val2.numCapVertices = 0;
		val2.autodestruct = false;
		val2.emitting = false;
		Gradient val3 = new Gradient();
		val3.SetKeys(new GradientColorKey[2]
		{
			new GradientColorKey(Color.white, 0f),
			new GradientColorKey(Color.white, 1f)
		}, new GradientAlphaKey[3]
		{
			new GradientAlphaKey(1f, 0f),
			new GradientAlphaKey(0.8f, 0.7f),
			new GradientAlphaKey(0f, 1f)
		});
		val2.colorGradient = val3;
		return val2;
	}

	private static void Shift(TrailRenderer tr, Vector3 d)
	{
		//IL_004f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0054: Unknown result type (might be due to invalid IL or missing references)
		//IL_0055: Unknown result type (might be due to invalid IL or missing references)
		//IL_005a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0071: Unknown result type (might be due to invalid IL or missing references)
		//IL_007e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0083: Unknown result type (might be due to invalid IL or missing references)
		//IL_0088: Unknown result type (might be due to invalid IL or missing references)
		if ((Object)(object)tr == (Object)null || tr.positionCount == 0)
		{
			return;
		}
		if (buf.Length < tr.positionCount)
		{
			buf = new Vector3[tr.positionCount * 2];
		}
		int positions = tr.GetPositions(buf);
		for (int i = 0; i < positions; i++)
		{
			ref Vector3 reference = ref buf[i];
			reference += d;
		}
		for (int j = 1; j < positions; j++)
		{
			Vector3 val = buf[j] - buf[j - 1];
			if (val.sqrMagnitude > 22500f)
			{
				tr.Clear();
				return;
			}
		}
		Vector3[] array = new Vector3[positions];
		Array.Copy(buf, array, positions);
		tr.SetPositions(array);
	}

	private static void Sane(TrailRenderer tr)
	{
		//IL_004a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0057: Unknown result type (might be due to invalid IL or missing references)
		//IL_005c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0061: Unknown result type (might be due to invalid IL or missing references)
		if ((Object)(object)tr == (Object)null || tr.positionCount < 2)
		{
			return;
		}
		if (buf.Length < tr.positionCount)
		{
			buf = new Vector3[tr.positionCount * 2];
		}
		int positions = tr.GetPositions(buf);
		for (int i = 1; i < positions; i++)
		{
			Vector3 val = buf[i] - buf[i - 1];
			if (val.sqrMagnitude > 22500f)
			{
				tr.Clear();
				break;
			}
		}
	}

	internal static void Clear()
	{
		foreach (T value in all.Values)
		{
			if ((Object)(object)value.l != (Object)null)
			{
				Object.Destroy((Object)(object)((Component)value.l).gameObject);
			}
			if ((Object)(object)value.r != (Object)null)
			{
				Object.Destroy((Object)(object)((Component)value.r).gameObject);
			}
		}
		all.Clear();
	}
}
