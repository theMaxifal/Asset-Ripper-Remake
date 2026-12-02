using AssetRipper.Assets;
using AssetRipper.Assets.Collections;
using AssetRipper.Import.Logging;
using AssetRipper.SourceGenerated.Classes.ClassID_43;
using AssetRipper.SourceGenerated.Extensions;

namespace AssetRipper.Processing.Meshes;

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

			separated++;
			Logger.Info(LogCategory.Processing, $"Found separable mesh: '{mesh.Name}' ({mesh.SubMeshes.Count} sub-meshes)");
		}

		Logger.Info(LogCategory.Processing, $"Static Mesh Separation complete. Found {separated} separable mesh(es).");
	}
}
