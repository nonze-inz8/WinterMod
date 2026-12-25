using System;
using System.Collections.Generic;
using System.Reflection;
using UnityEngine;
using UnityEngine.Rendering;

namespace WinterMod;

internal class MeshData
{
	public Vector3[] pos;

	public Vector2[] uv;

	public int[][] sub;

	public string error;

	private static readonly Dictionary<int, MeshData> cache = new Dictionary<int, MeshData>();

	private static readonly PropertyInfo pStart = typeof(Renderer).GetProperty("subMeshStartIndex", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic);

	private static readonly PropertyInfo pRoot = typeof(Renderer).GetProperty("staticBatchRootTransform", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic);

	internal static MeshData Get(Mesh m)
	{
		if ((Object)(object)m == (Object)null)
		{
			return null;
		}
		int instanceID = ((Object)m).GetInstanceID();
		if (cache.TryGetValue(instanceID, out var value))
		{
			return value;
		}
		value = new MeshData();
		try
		{
			value.Load(m);
		}
		catch (Exception ex)
		{
			value.error = ex.Message;
		}
		if (value.error != null)
		{
			value.pos = null;
		}
		cache[instanceID] = value;
		return value;
	}

	internal static void Clear()
	{
		cache.Clear();
	}

	internal static int SubOffset(Renderer r)
	{
		if (!r.isPartOfStaticBatch || pStart == null)
		{
			return 0;
		}
		try
		{
			return (int)pStart.GetValue(r);
		}
		catch
		{
			return 0;
		}
	}

	internal static Matrix4x4 MeshToWorld(Renderer r)
	{
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0043: Unknown result type (might be due to invalid IL or missing references)
		//IL_003c: Unknown result type (might be due to invalid IL or missing references)
		if (!r.isPartOfStaticBatch)
		{
			return ((Component)r).transform.localToWorldMatrix;
		}
		Transform val = null;
		try
		{
			object obj = pRoot?.GetValue(r);
			val = (Transform)((obj is Transform) ? obj : null);
		}
		catch
		{
		}
		if (!((Object)(object)val != (Object)null))
		{
			return Matrix4x4.identity;
		}
		return val.localToWorldMatrix;
	}

	private void Load(Mesh m)
	{
		//IL_00fc: Unknown result type (might be due to invalid IL or missing references)
		//IL_0101: Unknown result type (might be due to invalid IL or missing references)
		//IL_0105: Unknown result type (might be due to invalid IL or missing references)
		//IL_0079: Unknown result type (might be due to invalid IL or missing references)
		//IL_007e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0082: Unknown result type (might be due to invalid IL or missing references)
		//IL_010e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0114: Invalid comparison between Unknown and I4
		//IL_0231: Unknown result type (might be due to invalid IL or missing references)
		//IL_0237: Invalid comparison between Unknown and I4
		//IL_0159: Unknown result type (might be due to invalid IL or missing references)
		//IL_0256: Unknown result type (might be due to invalid IL or missing references)
		//IL_025b: Unknown result type (might be due to invalid IL or missing references)
		//IL_025f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0179: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d5: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e6: Unknown result type (might be due to invalid IL or missing references)
		//IL_01f1: Unknown result type (might be due to invalid IL or missing references)
		//IL_01f6: Unknown result type (might be due to invalid IL or missing references)
		//IL_018e: Unknown result type (might be due to invalid IL or missing references)
		//IL_019f: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b0: Unknown result type (might be due to invalid IL or missing references)
		//IL_01bb: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c0: Unknown result type (might be due to invalid IL or missing references)
		int vertexCount = m.vertexCount;
		if (vertexCount == 0)
		{
			error = "empty";
			return;
		}
		if (m.isReadable)
		{
			pos = m.vertices;
			uv = m.uv;
			if (uv == null || uv.Length != vertexCount)
			{
				error = "no uv";
				return;
			}
			sub = new int[m.subMeshCount][];
			for (int i = 0; i < m.subMeshCount; i++)
			{
				int[][] array = sub;
				int num = i;
				SubMeshDescriptor subMesh = m.GetSubMesh(i);
				array[num] = (((int)subMesh.topology == 0) ? m.GetTriangles(i) : new int[0]);
			}
			return;
		}
		if (!m.HasVertexAttribute((VertexAttribute)0) || !m.HasVertexAttribute((VertexAttribute)4))
		{
			error = "no uv";
			return;
		}
		VertexAttributeDescriptor[] vertexAttributes = m.GetVertexAttributes();
		byte[][] array2 = new byte[8][];
		pos = new Vector3[vertexCount];
		uv = new Vector2[vertexCount];
		VertexAttributeDescriptor[] array3 = vertexAttributes;
		for (int j = 0; j < array3.Length; j++)
		{
			VertexAttributeDescriptor val = array3[j];
			if ((int)val.attribute != 0 && (int)val.attribute != 4)
			{
				continue;
			}
			int stream = val.stream;
			if (array2[stream] == null)
			{
				array2[stream] = ReadVB(m, stream);
			}
			if (array2[stream] == null)
			{
				error = "vb readback failed";
				return;
			}
			byte[] b = array2[stream];
			int vertexBufferStride = m.GetVertexBufferStride(stream);
			int vertexAttributeOffset = m.GetVertexAttributeOffset(val.attribute);
			for (int k = 0; k < vertexCount; k++)
			{
				int o = k * vertexBufferStride + vertexAttributeOffset;
				if ((int)val.attribute == 0)
				{
					pos[k] = new Vector3(F(b, o, val.format, 0), F(b, o, val.format, 1), F(b, o, val.format, 2));
				}
				else
				{
					uv[k] = new Vector2(F(b, o, val.format, 0), F(b, o, val.format, 1));
				}
			}
		}
		byte[] array4 = ReadIB(m);
		if (array4 == null)
		{
			error = "ib readback failed";
			return;
		}
		bool flag = (int)m.indexFormat == 0;
		sub = new int[m.subMeshCount][];
		for (int l = 0; l < m.subMeshCount; l++)
		{
			SubMeshDescriptor subMesh2 = m.GetSubMesh(l);
			if ((int)subMesh2.topology != 0)
			{
				sub[l] = new int[0];
				continue;
			}
			int[] array5 = new int[subMesh2.indexCount];
			for (int n = 0; n < subMesh2.indexCount; n++)
			{
				int num2 = (flag ? BitConverter.ToUInt16(array4, (subMesh2.indexStart + n) * 2) : BitConverter.ToInt32(array4, (subMesh2.indexStart + n) * 4));
				array5[n] = num2 + subMesh2.baseVertex;
			}
			sub[l] = array5;
		}
	}

	private static float F(byte[] b, int o, VertexAttributeFormat f, int c)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_001e: Expected I4, but got Unknown
		return (int)f switch
		{
			0 => BitConverter.ToSingle(b, o + c * 4), 
			1 => Mathf.HalfToFloat(BitConverter.ToUInt16(b, o + c * 2)), 
			4 => (float)(int)BitConverter.ToUInt16(b, o + c * 2) / 65535f, 
			5 => Mathf.Max((float)BitConverter.ToInt16(b, o + c * 2) / 32767f, -1f), 
			2 => (float)(int)b[o + c] / 255f, 
			3 => Mathf.Max((float)(sbyte)b[o + c] / 127f, -1f), 
			_ => 0f, 
		};
	}

	private static byte[] ReadVB(Mesh m, int stream)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		GraphicsBuffer val = null;
		try
		{
			val = m.GetVertexBuffer(stream);
			if (val == null)
			{
				return null;
			}
			AsyncGPUReadbackRequest val2 = AsyncGPUReadback.Request(val, (Action<AsyncGPUReadbackRequest>)null);
			val2.WaitForCompletion();
			if (val2.hasError)
			{
				return null;
			}
			return val2.GetData<byte>(0).ToArray();
		}
		catch
		{
			return null;
		}
		finally
		{
			if (val != null)
			{
				val.Dispose();
			}
		}
	}

	private static byte[] ReadIB(Mesh m)
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		GraphicsBuffer val = null;
		try
		{
			val = m.GetIndexBuffer();
			if (val == null)
			{
				return null;
			}
			AsyncGPUReadbackRequest val2 = AsyncGPUReadback.Request(val, (Action<AsyncGPUReadbackRequest>)null);
			val2.WaitForCompletion();
			if (val2.hasError)
			{
				return null;
			}
			return val2.GetData<byte>(0).ToArray();
		}
		catch
		{
			return null;
		}
		finally
		{
			if (val != null)
			{
				val.Dispose();
			}
		}
	}
}
