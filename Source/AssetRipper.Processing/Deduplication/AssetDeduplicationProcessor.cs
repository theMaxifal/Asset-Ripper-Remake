using AssetRipper.Assets;
using AssetRipper.Import.Logging;
using AssetRipper.SourceGenerated.Classes.ClassID_21;
using AssetRipper.SourceGenerated.Classes.ClassID_48;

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
				if (IsDuplicate(materials[i], materials[j]))
				{
					MergeMaterials(materials[i], materials[j]);
					merged++;
					Logger.Info(LogCategory.Processing, $"Merged duplicate material '{materials[j].Name}' into '{materials[i].Name}'");
				}
			}
		}

		Logger.Info(LogCategory.Processing, $"Asset deduplication complete. Merged {merged} material(s).");
	}

	private static bool IsDuplicate(IMaterial a, IMaterial b)
	{
		IShader? shaderA = a.Shader_C21P;
		IShader? shaderB = b.Shader_C21P;
		return a.Name == b.Name && shaderA?.Name == shaderB?.Name;
	}

	private static void MergeMaterials(IMaterial keep, IMaterial remove)
	{
		remove.Name = Utf8String.Empty;
	}
}
