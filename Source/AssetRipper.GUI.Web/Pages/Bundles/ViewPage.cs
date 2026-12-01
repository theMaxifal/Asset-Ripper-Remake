using AssetRipper.Assets.Bundles;
using AssetRipper.Assets.Collections;
using AssetRipper.GUI.Web.Paths;
using AssetRipper.IO.Files;
using AssetRipper.IO.Files.ResourceFiles;
using AssetRipper.Text.Html;

namespace AssetRipper.GUI.Web.Pages.Bundles;

public sealed class ViewPage : DefaultPage
{
    public required Bundle Bundle { get; init; }
    public required BundlePath Path { get; init; }

    public override string GetTitle() => Bundle.Name;

    public override void WriteInnerContent(TextWriter writer)
    {
        new H1(writer).WithClass("mb-4").Close(GetTitle());

        // Parent bundle
        if (Bundle.Parent is not null)
        {
            new H2(writer).WithClass("mb-3").Close(Localization.Parent);
            using (new Div(writer).WithClass("card bg-surface border border-border rounded p-3 mb-4").End())
            {
                PathLinking.WriteLink(writer, Path.Parent, Bundle.Parent.Name);
            }
        }

        // Child bundles
        if (Bundle.Bundles.Count > 0)
        {
            new H2(writer).WithClass("mb-3").Close(Localization.Bundles);
            using (new Div(writer).WithClass("card bg-surface border border-border rounded p-3 mb-4").End())
            {
                using (new Div(writer).WithClass("list-group list-group-flush").End())
                {
                    (int Index, Bundle Bundle)[] bundles = Bundle.Bundles.Select((bundle, index) => (index, bundle)).ToArray();
                    Array.Sort(bundles, (a, b) => string.Compare(a.Bundle.Name, b.Bundle.Name, StringComparison.Ordinal));
                    for (int i = 0; i < bundles.Length; i++)
                    {
                        using (new Div(writer).WithClass("list-group-item").End())
                        {
                            PathLinking.WriteLink(writer, Path.GetChild(bundles[i].Index), bundles[i].Bundle.Name);
                        }
                    }
                }
            }
        }

        // Collections
        if (Bundle.Collections.Count > 0)
        {
            new H2(writer).WithClass("mb-3").Close(Localization.Collections);
            using (new Div(writer).WithClass("card bg-surface border border-border rounded p-3 mb-4").End())
            {
                using (new Div(writer).WithClass("list-group list-group-flush").End())
                {
                    (int Index, AssetCollection Collection)[] collections = Bundle.Collections.Select((collection, index) => (index, collection)).ToArray();
                    Array.Sort(collections, (a, b) => string.Compare(a.Collection.Name, b.Collection.Name, StringComparison.Ordinal));
                    for (int i = 0; i < collections.Length; i++)
                    {
                        AssetCollection collection = collections[i].Collection;
                        if (collection.Count > 0 || collection is SerializedAssetCollection)
                        {
                            using (new Div(writer).WithClass("list-group-item").End())
                            {
                                PathLinking.WriteLink(writer, Path.GetCollection(collections[i].Index), collection.Name);
                            }
                        }
                    }
                }
            }
        }

        // Resources
        if (Bundle.Resources.Count > 0)
        {
            new H2(writer).WithClass("mb-3").Close(Localization.Resources);
            using (new Div(writer).WithClass("card bg-surface border border-border rounded p-3 mb-4").End())
            {
                using (new Div(writer).WithClass("list-group list-group-flush").End())
                {
                    (int Index, ResourceFile Resource)[] resources = Bundle.Resources.Select((resource, index) => (index, resource)).ToArray();
                    Array.Sort(resources, (a, b) => string.Compare(a.Resource.Name, b.Resource.Name, StringComparison.Ordinal));
                    for (int i = 0; i < resources.Length; i++)
                    {
                        using (new Div(writer).WithClass("list-group-item").End())
                        {
                            PathLinking.WriteLink(writer, Path.GetResource(resources[i].Index), resources[i].Resource.Name);
                        }
                    }
                }
            }
        }

        // Failed files
        if (Bundle.FailedFiles.Count > 0)
        {
            new H2(writer).WithClass("mb-3").Close(Localization.FailedFiles);
            using (new Div(writer).WithClass("card bg-surface border border-border rounded p-3 mb-4").End())
            {
                using (new Div(writer).WithClass("list-group list-group-flush").End())
                {
                    (int Index, FailedFile FailedFile)[] failedFiles = Bundle.FailedFiles.Select((failedFile, index) => (index, failedFile)).ToArray();
                    Array.Sort(failedFiles, (a, b) => string.Compare(a.FailedFile.NameFixed, b.FailedFile.NameFixed, StringComparison.Ordinal));
                    for (int i = 0; i < failedFiles.Length; i++)
                    {
                        using (new Div(writer).WithClass("list-group-item").End())
                        {
                            PathLinking.WriteLink(writer, Path.GetFailedFile(failedFiles[i].Index), failedFiles[i].FailedFile.NameFixed);
                        }
                    }
                }
            }
        }
    }
}