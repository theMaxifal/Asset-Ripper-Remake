using AssetRipper.Assets;
using AssetRipper.Assets.Collections;
using AssetRipper.Import.Logging;
using AssetRipper.Numerics;
using AssetRipper.SourceGenerated.Classes.ClassID_43;
using AssetRipper.SourceGenerated.Extensions;
using AssetRipper.SourceGenerated.Subclasses.SubMesh;
using System.Numerics;

namespace AssetRipper.Processing.Meshes;

/// <summary>
/// Splits static mesh assets into individual sub-meshes based on connectivity.
/// Only applies when mesh has >= 2 sub-mesh groups and is not named like a combined mesh.
/// </summary>
public sealed class StaticMeshSeparationProcessor : IAssetProcessor
{
	public void Process(GameData gameData)
	{
		Logger.Info(LogCategory.Processing, "Starting Static Mesh Separation");
		int separated = 0;

		foreach (IMesh mesh in gameData.GameBundle.FetchAssets().OfType<IMesh>())
		{
			if (!mesh.HasAnyVertices()) continue;
			if (mesh.SubMeshes.Count < 2) continue;
			if (mesh.IsCombinedMesh()) continue;

			separated += SeparateMeshPart(gameData, mesh);
		}

		Logger.Info(LogCategory.Processing, $"Static Mesh Separation complete. Created {separated} part(s).");
	}

	private static int SeparateMeshPart(GameData gameData, IMesh original)
	{
		string baseName = original.Name ?? "unnamed";
		List<int> usedParts = new();

		for (int si = 0; si < original.SubMeshes.Count; si++)
		{
			ISubMesh sm = original.SubMeshes[si];
			if (sm.TriangleCount > 0) usedParts.Add(si);
		}
		if (usedParts.Count <= 1) return 0;

		original.ReadData(
			out var vertices,
			out _, out _, out _,
			out _, out _, out _, out _, out _, out _, out _, out _,
			out _, out _, out _);

		uint[] indices = original.GetProcessedIndexBuffer();
		if (indices.Length == 0 || vertices == null) return 0;

		List<(Vector3[] v, uint[] i)> parts = new();
		Dictionary<int, int> vmap = new();

		for (int pi = 0; pi < usedParts.Count; pi++)
		{
			ISubMesh sm = original.SubMeshes[usedParts[pi]];
			int triCount = (int)sm.TriangleCount;
			if (triCount == 0) continue;

			int is16Bit = original.GetIndexFormat().Size == sizeof(ushort) ? 1 : 0;
			uint firstIdx = sm.GetFirstIndex(is16Bit != 0);
			List<Vector3> localVerts = new();
			List<uint> localTris = new();
			vmap.Clear();

			for (uint ti = 0; ti < (uint)triCount * 3; ti++)
			{
				uint srcIdx = indices[firstIdx + ti];
				if (srcIdx >= (uint)vertices.Length) continue;

				Vector3 v = vertices[srcIdx];
				if (!vmap.TryGetValue((int)srcIdx, out int remapped))
				{
					remapped = localVerts.Count;
					vmap[(int)srcIdx] = remapped;
					localVerts.Add(v);
				}
				localTris.Add((uint)remapped);
			}

			if (localTris.Count >= 3)
				parts.Add((localVerts.ToArray(), localTris.ToArray()));
		}

		if (parts.Count == 0) return 0;

		int count = 0;
		ProcessedAssetCollection collection = gameData.AddNewProcessedCollection("Generated Static Mesh Parts");

		for (int pi = 0; pi < parts.Count; pi++)
		{
			string name = pi == 0 ? baseName : $"{baseName}_part_{pi}";
			IMesh clone = collection.CreateMesh();
			clone.Name = name;
			FillMeshData(clone, parts[pi].v, parts[pi].i);
			count++;
		}
		return count;
	}

	private static void FillMeshData(IMesh mesh, Vector3[] vertices, uint[] indices)
	{
		mesh.CompressedMesh.SetVertices(vertices);
		mesh.CompressedMesh.SetTriangles(indices);
		mesh.VertexData.VertexCount = (uint)vertices.Length;
		mesh.KeepIndices = true;
		mesh.KeepVertices = true;
	}
}
