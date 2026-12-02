using AssetRipper.Assets;
using AssetRipper.SourceGenerated.Classes.ClassID_48;

namespace AssetRipper.Export.UnityProjects.Shaders;

/// <summary>
/// An exporter for the occasional situation where a shader asset actually contains the shader source code
/// </summary>
public class SimpleShaderExporter : ShaderExporterBase
{
	public override bool TryCreateCollection(IUnityObjectBase asset, [NotNullWhen(true)] out IExportCollection? exportCollection)
	{
		if (asset is IShader shader && shader.Has_Script())
		{
			string scriptText = shader.Script.String;
			// Only skip if it's clearly compiled bytecode (contains multiple "Program" sections
			// with subprogram markers), not just any shader text that happens to mention "Program"
			int programCount = CountOccurrences(scriptText, "\n\t\t\t\tProgram\n");
			int subProgramCount = CountOccurrences(scriptText, "SubProgram");

			// If we have actual compiled programs (multiple Programs section), this is bytecode
			// Otherwise, treat as valid decompiled text
			bool hasCompiledPrograms = programCount > 0 && subProgramCount > 0;

			if (!hasCompiledPrograms && !string.IsNullOrEmpty(scriptText))
			{
				exportCollection = new ShaderExportCollection(this, shader);
				return true;
			}
		}

		exportCollection = null;
		return false;
	}

	public override bool Export(IExportContainer container, IUnityObjectBase asset, string path, FileSystem fileSystem)
	{
		fileSystem.File.WriteAllBytes(path, ((IShader)asset).Script!.Data);
		return true;
	}

	private static int CountOccurrences(string text, string pattern)
	{
		if (string.IsNullOrEmpty(pattern)) return 0;
		int count = 0;
		int index = 0;
		while ((index = text.IndexOf(pattern, index, StringComparison.Ordinal)) != -1)
		{
			count++;
			index += pattern.Length;
		}
		return count;
	}
}
