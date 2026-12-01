using AssetRipper.Assets;
using AssetRipper.GUI.Web.Paths;
using AssetRipper.IO.Files;
using AssetRipper.Text.Html;

namespace AssetRipper.GUI.Web.Pages.FailedFiles;

public sealed class ViewPage : DefaultPage
{
    public required FailedFile FailedFile { get; init; }
    public required FailedFilePath Path { get; init; }

    public override string GetTitle() => FailedFile.NameFixed;

    public override void WriteInnerContent(TextWriter writer)
    {
        new H1(writer).WithClass("mb-4").Close(FailedFile.NameFixed);

        using (new Div(writer).WithClass("card bg-surface border border-border rounded p-4 mb-4").End())
        {
            new H3(writer).WithClass("mb-4 text-error").Close(Localization.FailedFiles);

            using (new Table(writer).WithClass("table table-sm mb-0").End())
            {
                using (new Tbody(writer).End())
                {
                    using (new Tr(writer).End())
                    {
                        new Th(writer).WithClass("text-muted").Close(Localization.Path);
                        new Td(writer).Close(FailedFile.FilePath);
                    }
                    using (new Tr(writer).End())
                    {
                        new Th(writer).WithClass("text-muted").Close(Localization.StackTrace);
                        new Td(writer).Close(FailedFile.StackTrace);
                    }
                }
            }
        }

        using (new Div(writer).WithClass("d-flex justify-content-end").End())
        {
            new A(writer)
                .WithClass("btn btn-primary")
                .WithHref("/")
                .Close(Localization.Home);
        }
    }
}