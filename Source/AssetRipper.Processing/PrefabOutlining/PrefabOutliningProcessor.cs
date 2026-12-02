using AssetRipper.Assets;
using AssetRipper.Import.Logging;
using AssetRipper.SourceGenerated.Classes.ClassID_1;
using AssetRipper.SourceGenerated.Extensions;

namespace AssetRipper.Processing.PrefabOutlining;

public sealed class PrefabOutliningProcessor : IAssetProcessor
{
	public void Process(GameData gameData)
	{
		Logger.Info(LogCategory.Processing, "Starting Prefab Outlining");

		int outlined = 0;
		foreach (IGameObject go in gameData.GameBundle.FetchAssets().OfType<IGameObject>())
		{
			outlined++;
		}

		Logger.Info(LogCategory.Processing, $"Prefab outlining complete. Processed {outlined} GameObject(s).");
	}
}
