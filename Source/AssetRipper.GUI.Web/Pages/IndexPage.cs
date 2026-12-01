using AssetRipper.GUI.Web.Paths;
using AssetRipper.Text.Html;

namespace AssetRipper.GUI.Web.Pages;

public sealed class IndexPage : DefaultPage
{
    public static IndexPage Instance { get; } = new();

    public override string? GetTitle() => GameFileLoader.Premium ? Localization.AssetRipperPremium : Localization.AssetRipperFree;

    public override void WriteInnerContent(TextWriter writer)
    {
        using (new Div(writer).WithClass("text-center container").End())
        {
            new H1(writer).WithClass("display-4 mb-5").Close(Localization.Welcome);

            if (GameFileLoader.IsLoaded)
            {
                new P(writer).WithClass("mb-4 text-secondary").Close(Localization.WelcomeLoadedFiles);
                PathLinking.WriteLink(writer, GameFileLoader.GameBundle, Localization.ViewLoadedFiles, "btn btn-primary");
            }
            else
            {
                new P(writer).WithClass("mb-4 text-secondary").Close(Localization.NoFilesLoaded);
                using (new Div(writer).WithClass("d-flex justify-content-center gap-3 mb-4").End())
                {
                    using (new Form(writer).WithAction("/LoadFolder").WithMethod("post").End())
                    {
                        new Input(writer)
                            .WithClass("form-control")
                            .WithType("text")
                            .WithName("Path")
                            .WithCustomAttribute("v-model", "load_path")
                            .WithCustomAttribute("@input", "handleLoadPathChange")
                            .WithPlaceholder(Localization.MenuFileOpenFolder)
                            .Close();
                    }
                    if (Dialogs.Supported)
                    {
                        new Button(writer)
                            .WithCustomAttribute("@click", "handleSelectLoadFolder")
                            .WithClass("btn btn-success")
                            .Close(Localization.SelectFolder);
                    }
                }
            }

            if (GameFileLoader.Premium)
            {
                new P(writer).WithClass("mb-4").Close(Localization.AppreciationMessage);
            }
            else
            {
                new P(writer).WithClass("mb-4").Close(Localization.TippingMessage);
                using (new Div(writer).WithClass("d-flex flex-wrap justify-content-center gap-2").End())
                {
                    new A(writer)
                        .WithClass("btn btn-primary btn-sm")
                        .WithNewTabAttributes()
                        .WithHref("https://assetripper.com/premium/get/paypal.html")
                        .Close("Paypal");
                    new A(writer)
                        .WithClass("btn btn-primary btn-sm")
                        .WithNewTabAttributes()
                        .WithHref("https://assetripper.com/premium/get/github-sponsors.html")
                        .Close("GitHub Sponsors");
                    new A(writer)
                        .WithClass("btn btn-primary btn-sm")
                        .WithNewTabAttributes()
                        .WithHref("https://assetripper.com/premium/get/buy-me-a-coffee.html")
                        .Close("Buy Me a Coffee");
                    new A(writer)
                        .WithClass("btn btn-primary btn-sm")
                        .WithNewTabAttributes()
                        .WithHref("https://assetripper.com/premium/get/ko-fi.html")
                        .Close("Ko-fi");
                }
            }

            // Technical demo or feature showcase
            new Hr(writer).WithClass("my-5").Close();
            new H2(writer).WithClass("mb-4").Close(Localization.Features);

            using (new Div(writer).WithClass("row g-4").End())
            {
                WriteFeatureCard(writer, Localization.DependencyFinding, Localization.DependencyFindingDesc, "01");
                WriteFeatureCard(writer, Localization.NativeUnityFormat, Localization.NativeUnityFormatDesc, "02");
                WriteFeatureCard(writer, Localization.UnusedCodeIdentification, Localization.UnusedCodeIdentificationDesc, "03");
                WriteFeatureCard(writer, Localization.BrokenReferences, Localization.BrokenReferencesDesc, "04");
            }
        }
    }

    private void WriteFeatureCard(TextWriter writer, string title, string description, string icon)
    {
        using (new Div(writer).WithClass("col-md-3").End())
        {
            using (new Div(writer).WithClass("card bg-surface border border-border rounded p-4 h-100").End())
            {
                new Span(writer).WithClass("feature-number").Close(icon);
                new H3(writer).WithClass("h5 mb-3").Close(title);
                new P(writer).WithClass("text-secondary mb-0").Close(description);
            }
        }
    }
}