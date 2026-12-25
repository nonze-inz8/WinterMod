using UnityEngine;

namespace WinterMod;

internal static class OriginShift
{
	private static Vector3 last;

	private static bool have;

	internal static Vector3 Delta;

	internal static void Tick()
	{
		Vector3 cur = (Datum.origin != null) ? Datum.origin.position : Vector3.zero;
		Delta = (have ? (cur - last) : Vector3.zero);
		if (Delta.sqrMagnitude > 1E+10f)
		{
			Delta = Vector3.zero;
		}
		last = cur;
		have = true;
	}
}
