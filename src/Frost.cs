using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using UnityEngine;
using UnityEngine.Rendering;

namespace WinterMod;

internal static class Frost
{
	private const int Stages = 10;

	private const int Res = 512;

	private static Texture2D[] stages;

	private static Task<Color32[][]> baking;

	private static float amount;

	private static float nextFind;

	private static Aircraft own;

	private static readonly List<GameObject> layers = new List<GameObject>();

	private static Material mat;

	private static int shownStage = -1;

	private static readonly Dictionary<string, Mesh> meshCache = new Dictionary<string, Mesh>();

	internal static void Draw()
	{
	}

	internal static void Tick()
	{
		//IL_007a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0085: Unknown result type (might be due to invalid IL or missing references)
		//IL_008a: Unknown result type (might be due to invalid IL or missing references)
		//IL_008f: Unknown result type (might be due to invalid IL or missing references)
		//IL_015c: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00dc: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e6: Unknown result type (might be due to invalid IL or missing references)
		Camera main = Camera.main;
		if ((Object)(object)main == (Object)null || !WinterPlugin.CanopyFrost.Value)
		{
			amount = 0f;
			Apply();
			return;
		}
		Aircraft val;
		if (Time.unscaledTime > nextFind)
		{
			nextFind = Time.unscaledTime + 1f;
			val = null;
			Aircraft[] array = Object.FindObjectsByType<Aircraft>(FindObjectsSortMode.None);
			Vector3 val4;
			foreach (Aircraft val2 in array)
			{
				Transform val3 = null;
				try
				{
					val3 = ((Unit)val2).cockpitViewPoint;
				}
				catch
				{
				}
				if ((Object)(object)val3 != (Object)null)
				{
					val4 = val3.position - ((Component)main).transform.position;
					if (val4.sqrMagnitude < 6.25f)
					{
						val = val2;
						break;
					}
				}
			}
			if ((Object)(object)val == (Object)null && (Object)(object)own != (Object)null)
			{
				val4 = ((Component)own).transform.position - ((Component)main).transform.position;
				if (val4.sqrMagnitude > 160000f)
				{
					val = null;
					goto IL_0109;
				}
			}
			if ((Object)(object)val == (Object)null)
			{
				val = own;
			}
			goto IL_0109;
		}
		goto IL_0121;
		IL_0121:
		float num = 0f;
		if ((Object)(object)own != (Object)null)
		{
			bool flag = false;
			try
			{
				flag = ((Unit)own).disabled;
			}
			catch
			{
			}
			float num2 = 0f;
			try
			{
				num2 = GlobalPositionExtensions.GlobalPosition(((Component)own).transform).y;
			}
			catch
			{
			}
			float num3 = 0f;
			try
			{
				num3 = ((Unit)own).speed;
			}
			catch
			{
			}
			num = Mathf.Max(Mathf.InverseLerp(5000f, 9500f, num2), Weather.Blizzard * 0.65f);
			if (num3 < 1f)
			{
				num = Mathf.Max(num, Weather.Blizzard * 0.9f);
			}
			if (flag)
			{
				num = 0f;
			}
			num *= WinterPlugin.FrostStrength.Value;
		}
		amount = Mathf.MoveTowards(amount, num, Time.deltaTime / ((num > amount) ? 90f : 45f));
		Apply();
		return;
		IL_0109:
		if ((Object)(object)val != (Object)(object)own)
		{
			Remove();
			own = val;
		}
		goto IL_0121;
	}

	private static void Apply()
	{
		int num = Mathf.Clamp(Mathf.FloorToInt(amount * 10f + 0.35f), 0, 10);
		if (num == 0)
		{
			if (layers.Count > 0)
			{
				foreach (GameObject layer in layers)
				{
					if ((Object)(object)layer != (Object)null)
					{
						layer.SetActive(false);
					}
				}
			}
			shownStage = 0;
		}
		else
		{
			if (!Ready() || (Object)(object)own == (Object)null)
			{
				return;
			}
			if (layers.Count == 0 || layers.TrueForAll((GameObject g) => (Object)(object)g == (Object)null))
			{
				layers.Clear();
				Build();
			}
			if (num == shownStage)
			{
				return;
			}
			shownStage = num;
			mat.SetTexture("_BaseMap", (Texture)(object)stages[num - 1]);
			foreach (GameObject layer2 in layers)
			{
				if ((Object)(object)layer2 != (Object)null)
				{
					layer2.SetActive(true);
				}
			}
		}
	}

	private static void Remove()
	{
		foreach (GameObject layer in layers)
		{
			if ((Object)(object)layer != (Object)null)
			{
				Object.Destroy((Object)(object)layer);
			}
		}
		layers.Clear();
		shownStage = -1;
	}

	private static void Build()
	{
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		//IL_003b: Unknown result type (might be due to invalid IL or missing references)
		//IL_004b: Expected Obj, but got Unknown
		//IL_00ff: Unknown result type (might be due to invalid IL or missing references)
		//IL_0217: Unknown result type (might be due to invalid IL or missing references)
		//IL_021c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0220: Unknown result type (might be due to invalid IL or missing references)
		//IL_0226: Unknown result type (might be due to invalid IL or missing references)
		//IL_0262: Unknown result type (might be due to invalid IL or missing references)
		//IL_026d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0272: Unknown result type (might be due to invalid IL or missing references)
		//IL_0277: Unknown result type (might be due to invalid IL or missing references)
		//IL_02ce: Unknown result type (might be due to invalid IL or missing references)
		//IL_02ec: Unknown result type (might be due to invalid IL or missing references)
		//IL_02f3: Expected Obj, but got Unknown
		Transform val = null;
		try
		{
			val = ((Unit)own).cockpitViewPoint;
		}
		catch
		{
		}
		if ((Object)(object)val == (Object)null)
		{
			return;
		}
		if ((Object)(object)mat == (Object)null)
		{
			mat = new Material(Shader.Find("Universal Render Pipeline/Lit"))
			{
				name = "WinterCanopyFrost"
			};
			mat.SetFloat("_Surface", 1f);
			mat.SetFloat("_Blend", 0f);
			mat.SetFloat("_ZWrite", 0f);
			mat.SetFloat("_Cull", 0f);
			mat.SetFloat("_SrcBlend", 5f);
			mat.SetFloat("_DstBlend", 10f);
			mat.EnableKeyword("_SURFACE_TYPE_TRANSPARENT");
			mat.renderQueue = 3050;
			mat.SetColor("_BaseColor", new Color(0.9f, 0.95f, 1f, 0.92f));
			mat.SetFloat("_Smoothness", 0.55f);
		}
		MeshRenderer[] componentsInChildren = ((Component)own).GetComponentsInChildren<MeshRenderer>();
		foreach (MeshRenderer val2 in componentsInChildren)
		{
			if ((Object)(object)val2 == (Object)null || !((Renderer)val2).enabled || ((Object)val2).name.StartsWith("Winter"))
			{
				continue;
			}
			Material sharedMaterial = ((Renderer)val2).sharedMaterial;
			if ((Object)(object)sharedMaterial == (Object)null)
			{
				continue;
			}
			string text = (((Object)sharedMaterial).name + " " + ((Object)val2).name).ToLowerInvariant();
			if ((!text.Contains("glass") && !text.Contains("canopy") && !text.Contains("windscreen") && !text.Contains("windshield") && sharedMaterial.renderQueue < 2900) || text.Contains("hud") || text.Contains("light") || text.Contains("lens"))
			{
				continue;
			}
			Bounds bounds = ((Renderer)val2).bounds;
			if (Vector3.Distance(bounds.center, val.position) > 6f)
			{
				continue;
			}
			MeshFilter component = ((Component)val2).GetComponent<MeshFilter>();
			if (!((Object)(object)component == (Object)null) && !((Object)(object)component.sharedMesh == (Object)null))
			{
				Matrix4x4 toEye = val.worldToLocalMatrix * ((Component)val2).transform.localToWorldMatrix;
				string key = ((Object)component.sharedMesh).GetInstanceID() + "|" + ((object)toEye/*cast due to constrained. prefix*/).GetHashCode();
				if (!meshCache.TryGetValue(key, out var value))
				{
					value = (meshCache[key] = Layer(component.sharedMesh, toEye));
				}
				if (!((Object)(object)value == (Object)null))
				{
					GameObject val4 = new GameObject("WinterCanopyFrost");
					val4.transform.SetParent(((Component)val2).transform, false);
					val4.AddComponent<MeshFilter>().sharedMesh = value;
					MeshRenderer val5 = val4.AddComponent<MeshRenderer>();
					((Renderer)val5).sharedMaterial = mat;
					((Renderer)val5).shadowCastingMode = (ShadowCastingMode)0;
					layers.Add(val4);
				}
			}
		}
		WinterPlugin.R($"canopy frost: {layers.Count} glass parts on {((Object)own).name}");
	}

	private static Mesh Layer(Mesh src, Matrix4x4 toEye)
	{
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		//IL_0037: Unknown result type (might be due to invalid IL or missing references)
		//IL_0205: Unknown result type (might be due to invalid IL or missing references)
		//IL_020a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0215: Unknown result type (might be due to invalid IL or missing references)
		//IL_006b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0070: Unknown result type (might be due to invalid IL or missing references)
		//IL_007f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0084: Unknown result type (might be due to invalid IL or missing references)
		//IL_0093: Unknown result type (might be due to invalid IL or missing references)
		//IL_0098: Unknown result type (might be due to invalid IL or missing references)
		//IL_009a: Unknown result type (might be due to invalid IL or missing references)
		//IL_009c: Unknown result type (might be due to invalid IL or missing references)
		//IL_009e: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ac: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ba: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cd: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cf: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d8: Unknown result type (might be due to invalid IL or missing references)
		//IL_022c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0233: Unknown result type (might be due to invalid IL or missing references)
		//IL_023a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0242: Unknown result type (might be due to invalid IL or missing references)
		//IL_024b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0251: Unknown result type (might be due to invalid IL or missing references)
		//IL_0259: Expected Obj, but got Unknown
		//IL_00eb: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fb: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ff: Unknown result type (might be due to invalid IL or missing references)
		//IL_0103: Unknown result type (might be due to invalid IL or missing references)
		//IL_010d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0112: Unknown result type (might be due to invalid IL or missing references)
		//IL_0117: Unknown result type (might be due to invalid IL or missing references)
		//IL_011c: Unknown result type (might be due to invalid IL or missing references)
		//IL_011f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0127: Unknown result type (might be due to invalid IL or missing references)
		//IL_0130: Unknown result type (might be due to invalid IL or missing references)
		//IL_0135: Unknown result type (might be due to invalid IL or missing references)
		//IL_0137: Unknown result type (might be due to invalid IL or missing references)
		//IL_015a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0161: Unknown result type (might be due to invalid IL or missing references)
		//IL_019c: Unknown result type (might be due to invalid IL or missing references)
		MeshData meshData = MeshData.Get(src);
		if (meshData?.pos == null)
		{
			return null;
		}
		List<Vector3> list = new List<Vector3>();
		List<Vector3> list2 = new List<Vector3>();
		List<Vector2> list3 = new List<Vector2>();
		List<int> list4 = new List<int>();
		Matrix4x4 inverse = toEye.inverse;
		int[][] sub = meshData.sub;
		foreach (int[] array in sub)
		{
			for (int j = 0; j + 2 < array.Length; j += 3)
			{
				int count = list.Count;
				Vector3 val = meshData.pos[array[j]];
				Vector3 val2 = meshData.pos[array[j + 1]];
				Vector3 val3 = meshData.pos[array[j + 2]];
				Vector3 val4 = Vector3.Cross(val2 - val, val3 - val);
				Vector3 normalized = val4.normalized;
				Vector3[] array2 = new Vector3[3] { val, val2, val3 };
				foreach (Vector3 val5 in array2)
				{
					Vector3 val6 = toEye.MultiplyPoint3x4(val5);
					Vector3 item = inverse.MultiplyPoint3x4(val6 - val6.normalized * 0.004f);
					list.Add(item);
					list2.Add(normalized);
					Vector3 normalized2 = val6.normalized;
					float num = Mathf.Acos(Mathf.Clamp(normalized2.z, -1f, 1f)) / ((float)Math.PI * 3f / 4f);
					float num2 = Mathf.Atan2(normalized2.y, normalized2.x);
					list3.Add(new Vector2(0.5f + 0.5f * num * Mathf.Cos(num2), 0.5f + 0.5f * num * Mathf.Sin(num2)));
				}
				list4.Add(count);
				list4.Add(count + 1);
				list4.Add(count + 2);
			}
		}
		if (list4.Count == 0)
		{
			return null;
		}
		Mesh val7 = new Mesh
		{
			name = "WinterCanopyFrost",
			indexFormat = (list.Count > 65000) ? IndexFormat.UInt32 : IndexFormat.UInt16
		};
		val7.SetVertices(list);
		val7.SetNormals(list2);
		val7.SetUVs(0, list3);
		val7.SetTriangles(list4, 0);
		val7.RecalculateBounds();
		val7.UploadMeshData(true);
		return val7;
	}

	private static bool Ready()
	{
		//IL_0061: Unknown result type (might be due to invalid IL or missing references)
		//IL_0066: Unknown result type (might be due to invalid IL or missing references)
		//IL_007d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0085: Expected Obj, but got Unknown
		if (stages != null)
		{
			return true;
		}
		if (baking == null)
		{
			baking = Task.Run((Func<Color32[][]>)Bake);
		}
		if (!baking.IsCompleted)
		{
			return false;
		}
		Color32[][] result = baking.Result;
		stages = new Texture2D[10];
		for (int i = 0; i < 10; i++)
		{
			stages[i] = new Texture2D(512, 512, (TextureFormat)4, true)
			{
				name = "winter_frost_" + i,
				wrapMode = (TextureWrapMode)1
			};
			stages[i].SetPixels32(result[i]);
			stages[i].Apply(true, true);
		}
		return true;
	}

	private static float H(int x, int y)
	{
		int num = x * 374761393 + y * 668265263;
		int num2 = (num ^ (num >>> 13)) * 1274126177;
		return (float)(uint)((num2 ^ (num2 >>> 16)) & 0xFFFF) / 65535f;
	}

	private static float VN(float x, float y)
	{
		int num = (int)Math.Floor(x);
		int num2 = (int)Math.Floor(y);
		float num3 = x - (float)num;
		float num4 = y - (float)num2;
		num3 = num3 * num3 * (3f - 2f * num3);
		num4 = num4 * num4 * (3f - 2f * num4);
		float num5 = H(num, num2) + (H(num + 1, num2) - H(num, num2)) * num3;
		float num6 = H(num, num2 + 1) + (H(num + 1, num2 + 1) - H(num, num2 + 1)) * num3;
		return num5 + (num6 - num5) * num4;
	}

	private static float Ridge(float x, float y)
	{
		float num = VN(x, y);
		return 1f - Mathf.Abs(2f * num - 1f);
	}

	private static Color32[][] Bake()
	{
		//IL_0301: Unknown result type (might be due to invalid IL or missing references)
		//IL_0306: Unknown result type (might be due to invalid IL or missing references)
		float[] array = new float[262144];
		float[] array2 = new float[262144];
		for (int i = 0; i < 512; i++)
		{
			for (int j = 0; j < 512; j++)
			{
				float num = (float)j / 512f;
				float num2 = (float)i / 512f;
				float num3 = num - 0.5f;
				float num4 = num2 - 0.5f;
				float num5 = (float)Math.Sqrt(num3 * num3 + num4 * num4) * 2f;
				float num6 = (float)Math.Atan2(num4, num3);
				float num7 = 0f;
				for (int k = 0; k < 3; k++)
				{
					float num8 = (float)k * (float)Math.PI / 3f + 0.3f;
					float num9 = num * (float)Math.Cos(num8) - num2 * (float)Math.Sin(num8);
					float num10 = num * (float)Math.Sin(num8) + num2 * (float)Math.Cos(num8);
					num7 = Mathf.Max(num7, (float)Math.Pow(Ridge(num9 * 9f + (float)k * 7f, num10 * 38f + (float)k * 3f), 6.0));
					num7 = Mathf.Max(num7, (float)Math.Pow(Ridge(num9 * 26f + (float)k * 11f, num10 * 90f), 8.0) * 0.7f);
				}
				float num11 = (float)Math.Pow(Ridge(num6 * 18f, num5 * 6f), 10.0) * 0.8f;
				float num12 = VN(num * 7f + 50f, num2 * 7f) * 0.5f + VN(num * 23f, num2 * 23f + 9f) * 0.25f;
				array[i * 512 + j] = Mathf.Clamp01(Mathf.Max(num7, num11) * 0.85f + num12 * 0.35f);
				array2[i * 512 + j] = Mathf.Clamp01(num5 * 1.1f + Mathf.Max(num7, num11) * 0.25f + (num12 - 0.4f) * 0.2f);
			}
		}
		Color32[][] array3 = new Color32[10][];
		for (int l = 0; l < 10; l++)
		{
			float num13 = (float)(l + 1) / 10f;
			float num14 = 1.05f - num13 * 0.85f;
			Color32[] array4 = new Color32[262144];
			for (int m = 0; m < array4.Length; m++)
			{
				float num15 = Mathf.Clamp01((array2[m] - num14) / 0.12f) * (0.25f + 0.75f * array[m]) * (0.5f + 0.5f * num13);
				float num16 = 0.85f + 0.15f * array[m];
				array4[m] = new Color32((byte)(225f * num16), (byte)(240f * num16), byte.MaxValue, (byte)(Mathf.Clamp01(num15) * 255f));
			}
			array3[l] = array4;
		}
		return array3;
	}
}
