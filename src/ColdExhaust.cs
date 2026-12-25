using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;

namespace WinterMod;

internal static class ColdExhaust
{
	private class Entry
	{
		public Unit unit;
		public ParticleSystem ps;
		public float nextDist;
	}

	private static readonly Dictionary<int, Entry> active = new Dictionary<int, Entry>();
	private static float nextScan;
	private static Material steamMat;

	private static Material GetMat()
	{
		if (steamMat != null) return steamMat;
		Shader sh = Shader.Find("Universal Render Pipeline/Particles/Unlit") ?? Shader.Find("Particles/Standard Unlit");
		if (sh == null) return null;
		steamMat = new Material(sh) { name = "WinterColdExhaustSteam" };
		steamMat.SetFloat("_Surface", 1f);
		steamMat.SetFloat("_ZWrite", 0f);
		steamMat.EnableKeyword("_SURFACE_TYPE_TRANSPARENT");
		steamMat.renderQueue = 3000;
		steamMat.SetFloat("_SrcBlend", 5f);
		steamMat.SetFloat("_DstBlend", 10f);

		Texture2D tex = new Texture2D(32, 32, TextureFormat.RGBA32, false);
		for (int y = 0; y < 32; y++)
		{
			for (int x = 0; x < 32; x++)
			{
				float dx = (x - 15.5f) / 15.5f;
				float dy = (y - 15.5f) / 15.5f;
				float r = Mathf.Sqrt(dx * dx + dy * dy);
				float a = Mathf.Clamp01(1f - r);
				a = a * a * 0.65f;
				tex.SetPixel(x, y, new Color(0.95f, 0.97f, 1f, a));
			}
		}
		tex.Apply(false, true);
		if (steamMat.HasProperty("_BaseMap")) steamMat.SetTexture("_BaseMap", tex);
		steamMat.mainTexture = tex;
		if (steamMat.HasProperty("_BaseColor")) steamMat.SetColor("_BaseColor", new Color(0.92f, 0.95f, 1f, 0.34f));
		return steamMat;
	}

	internal static void Clear()
	{
		foreach (var kv in active)
		{
			if (kv.Value.ps != null)
			{
				UnityEngine.Object.Destroy(kv.Value.ps.gameObject);
			}
		}
		active.Clear();
	}

	internal static void Tick()
	{
		if (!WinterPlugin.Enabled.Value || !WinterPlugin.ExhaustSteam.Value)
		{
			if (active.Count > 0) Clear();
			return;
		}
		if (Time.time < nextScan) return;
		nextScan = Time.time + 2.0f;

		Camera cam = Camera.main;
		if (cam == null) return;
		Vector3 camPos = cam.transform.position;
		float maxDist = WinterPlugin.LowPerf.Value ? 320f : 600f;
		int maxUnits = WinterPlugin.LowPerf.Value ? 8 : 16;

		// Remove dead or far entries
		var rem = new List<int>();
		foreach (var kv in active)
		{
			var e = kv.Value;
			if (e.unit == null || e.unit.disabled || e.ps == null || Vector3.Distance(e.unit.transform.position, camPos) > maxDist * 1.2f)
			{
				if (e.ps != null) UnityEngine.Object.Destroy(e.ps.gameObject);
				rem.Add(kv.Key);
			}
		}
		for (int i = 0; i < rem.Count; i++) active.Remove(rem[i]);

		if (active.Count >= maxUnits) return;

		var mat = GetMat();
		if (mat == null) return;

		// Nearby ground vehicles
		foreach (GroundVehicle gv in UnityEngine.Object.FindObjectsByType<GroundVehicle>(FindObjectsSortMode.None))
		{
			if (active.Count >= maxUnits) break;
			if (gv == null || gv.disabled) continue;
			int id = gv.GetInstanceID();
			if (active.ContainsKey(id)) continue;
			if (Vector3.Distance(gv.transform.position, camPos) > maxDist) continue;
			Attach(gv, id, mat, isAircraft: false);
		}

		// Nearby parked / taxiing aircraft
		foreach (Aircraft ac in UnityEngine.Object.FindObjectsByType<Aircraft>(FindObjectsSortMode.None))
		{
			if (active.Count >= maxUnits) break;
			if (ac == null || ac.disabled || ac.speed > 55f) continue;
			int id = ac.GetInstanceID();
			if (active.ContainsKey(id)) continue;
			if (Vector3.Distance(ac.transform.position, camPos) > maxDist) continue;
			Attach(ac, id, mat, isAircraft: true);
		}
	}

	private static void Attach(Unit u, int id, Material mat, bool isAircraft)
	{
		float back = Mathf.Clamp(u.maxRadius * (isAircraft ? 0.55f : 0.42f), 1.4f, 9f);
		GameObject go = new GameObject("WinterExhaustSteam");
		go.transform.SetParent(u.transform, false);
		go.transform.localPosition = new Vector3(0f, isAircraft ? 0.8f : 1.0f, -back);
		go.transform.localRotation = Quaternion.Euler(-15f, 180f, 0f);

		ParticleSystem ps = go.AddComponent<ParticleSystem>();
		var main = ps.main;
		main.loop = true;
		main.simulationSpace = ParticleSystemSimulationSpace.World;
		main.startLifetime = new ParticleSystem.MinMaxCurve(1.4f, 2.8f);
		main.startSpeed = new ParticleSystem.MinMaxCurve(isAircraft ? 4.0f : 1.2f, isAircraft ? 7.5f : 2.6f);
		main.startSize = new ParticleSystem.MinMaxCurve(isAircraft ? 0.9f : 0.45f, isAircraft ? 2.4f : 1.15f);
		main.gravityModifier = -0.18f;
		main.maxParticles = isAircraft ? 60 : 35;
		main.startColor = new Color(0.94f, 0.96f, 1f, isAircraft ? 0.28f : 0.24f);

		var em = ps.emission;
		em.rateOverTime = isAircraft ? 16f : 9f;

		var sh = ps.shape;
		sh.shapeType = ParticleSystemShapeType.Cone;
		sh.angle = isAircraft ? 14f : 22f;
		sh.radius = isAircraft ? 0.45f : 0.22f;

		var sz = ps.sizeOverLifetime;
		sz.enabled = true;
		sz.size = new ParticleSystem.MinMaxCurve(1f, AnimationCurve.Linear(0f, 0.55f, 1f, 2.2f));

		var col = ps.colorOverLifetime;
		col.enabled = true;
		Gradient g = new Gradient();
		g.SetKeys(
			new[] { new GradientColorKey(Color.white, 0f), new GradientColorKey(new Color(0.9f, 0.94f, 1f), 1f) },
			new[] { new GradientAlphaKey(0f, 0f), new GradientAlphaKey(0.6f, 0.18f), new GradientAlphaKey(0f, 1f) });
		col.color = g;

		var psr = go.GetComponent<ParticleSystemRenderer>();
		psr.sharedMaterial = mat;
		psr.shadowCastingMode = ShadowCastingMode.Off;

		active[id] = new Entry { unit = u, ps = ps };
	}
}
