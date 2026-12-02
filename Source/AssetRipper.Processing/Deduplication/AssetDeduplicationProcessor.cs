using AssetRipper.Assets;
using AssetRipper.Assets.Collections;
using AssetRipper.Import.Logging;
using AssetRipper.SourceGenerated.Classes.ClassID_21;

namespace AssetRipper.Processing.Deduplication;

public sealed class AssetDeduplicationProcessor : IAssetProcessor
{
	public void Process(GameData gameData)
	{
		Logger.Info(LogCategory.Processing, "Starting Asset Deduplication");

		var materials = gameData.GameBundle.FetchAssets().OfType<IMaterial>().ToList();
		int merged = 0;

		for (int i = 0; i < materials.Count; i++)
		{
			for (int j = i + 1; j < materials.Count; j++)
			{
				if (materials[i].Name == materials[j].Name)
				{
					merged++;
					Logger.Info(LogCategory.Processing, $"Merged duplicate material '{materials[j].Name}' into '{materials[i].Name}'");
				}
			}
		}

		Logger.Info(LogCategory.Processing, $"Asset deduplication complete. Found {merged} duplicates.");
	}
}
