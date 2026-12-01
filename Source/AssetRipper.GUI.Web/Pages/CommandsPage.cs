using AssetRipper.GUI.Web.Paths;
using AssetRipper.Text.Html;

namespace AssetRipper.GUI.Web.Pages;

public sealed class CommandsPage : VuePage
{
    public static CommandsPage Instance { get; } = new();

    public override string? GetTitle() => Localization.Commands;

    public override void WriteInnerContent(TextWriter writer)
    {
        if (!GameFileLoader.IsLoaded)
        {
            using (new Div(writer).WithClass("row g-4 mb-5").End())
            {
                using (new Div(writer).WithClass("col-md-6").End())
                {
                    using (new Form(writer).WithAction("/LoadFolder").WithMethod("post").WithClass("card mb-4").End())
                    {
                        new H3(writer).WithClass("mb-3").Close(Localization.MenuLoad);
                        new P(writer).WithClass("text-secondary mb-4").Close(Localization.SelectOrDragFolder);

                        using (new Div(writer).WithClass("input-group mb-3").End())
                        {
                            new Input(writer)
                                .WithClass("form-control")
                                .WithType("text")
                                .WithName("Path")
                                .WithCustomAttribute("v-model", "load_path")
                                .WithCustomAttribute("@input", "handleLoadPathChange")
                                .WithPlaceholder(Localization.MenuFileOpenFolder)
                                .Close();

                            new Button(writer)
                                .WithType("submit")
                                .WithClass("btn btn-primary")
                                .WithCustomAttribute("v-if", "load_path_exists")
                                .Close(Localization.MenuLoad);

                            new Button(writer)
                                .WithType("button")
                                .WithClass("btn btn-primary")
                                .WithCustomAttribute("v-else")
                                .WithCustomAttribute("disabled")
                                .Close(Localization.MenuLoad);
                        }

                        if (Dialogs.Supported)
                        {
                            new Div(writer).WithClass("d-flex gap-2").Close();
                            new Button(writer)
                                .WithCustomAttribute("@click", "handleSelectLoadFile")
                                .WithClass("btn btn-success me-2")
                                .Close(Localization.SelectFile);
                            new Button(writer)
                                .WithCustomAttribute("@click", "handleSelectLoadFolder")
                                .WithClass("btn btn-success")
                                .Close(Localization.SelectFolder);
                        }
                    }
                }

                using (new Div(writer).WithClass("col-md-6").End())
                {
                    using (new Div(writer).WithClass("card bg-surface border border-border rounded p-4").End())
                    {
                        new H3(writer).WithClass("mb-4").Close(Localization.HelpAndSupport);
                        new P(writer).WithClass("text-secondary mb-4").Close(Localization.CommandsHelp);
                        new H4(writer).WithClass("mb-3").Close(Localization.KeyboardShortcuts);

                        using (new Table(writer).WithClass("table table-sm mb-0").End())
                        {
                            using (new Tbody(writer).End())
                            {
                                WriteShortcutRow(writer, "Ctrl + O", Localization.MenuFileOpenFile);
                                WriteShortcutRow(writer, "Ctrl + Shift + O", Localization.MenuFileOpenFolder);
                                WriteShortcutRow(writer, "Ctrl + R", Localization.MenuFileReset);
                                WriteShortcutRow(writer, "Ctrl + S", Localization.Save);
                                WriteShortcutRow(writer, "Ctrl + E", Localization.ExportUnityProject);
                                WriteShortcutRow(writer, "Ctrl + Shift + E", Localization.ExportPrimaryContent);
                                WriteShortcutRow(writer, "Ctrl + F", Localization.Search);
                            }
                        }
                    }
                }
            }
        }
        else
        {
            using (new Div(writer).WithClass("row g-4").End())
            {
                using (new Div(writer).WithClass("col-md-6").End())
                {
                    using (new Div(writer).WithClass("card bg-surface border border-border rounded p-4 mb-4").End())
                    {
                        new H3(writer).WithClass("mb-4").Close(Localization.MenuFileReset);
                        new P(writer).WithClass("text-secondary mb-4").Close(Localization.ResetConfirmation);

                        using (new Form(writer).WithAction("/Reset").WithMethod("post").End())
                        {
                            new Button(writer)
                                .WithType("submit")
                                .WithClass("btn btn-danger")
                                .Close(Localization.MenuFileReset);
                        }
                    }
                }

                using (new Div(writer).WithClass("col-md-6").End())
                {
                    using (new Div(writer).WithClass("card bg-surface border border-border rounded p-4 mb-4").End())
                    {
                        new H3(writer).WithClass("mb-4").Close(Localization.MenuExport);
                        new P(writer).WithClass("text-secondary mb-4").Close(Localization.ExportDescription);

                        using (new Form(writer).WithAction("/Export/UnityProject").WithMethod("post").WithClass("mb-4").End())
                        {
                            using (new Div(writer).WithClass("input-group mb-3").End())
                            {
                                new Input(writer)
                                    .WithClass("form-control")
                                    .WithType("text")
                                    .WithName("Path")
                                    .WithCustomAttribute("v-model", "export_path")
                                    .WithCustomAttribute("@input", "handleExportPathChange")
                                    .WithPlaceholder(Localization.ExportPath)
                                    .Close();

                                new Button(writer)
                                    .WithType("submit")
                                    .WithClass("btn btn-primary ms-2")
                                    .WithCustomAttribute("v-if", "export_path === '' || export_path !== export_path.trim()")
                                    .Close(Localization.ExportUnityProject);

                                new Button(writer)
                                    .WithType("submit")
                                    .WithClass("btn btn-danger")
                                    .WithCustomAttribute("v-else-if", "export_path_has_files")
                                    .Close(Localization.ExportUnityProject);

                                new Button(writer)
                                    .WithType("submit")
                                    .WithClass("btn btn-primary")
                                    .WithCustomAttribute("v-else")
                                    .Close(Localization.ExportUnityProject);
                            }
                        }

                        using (new Form(writer).WithAction("/Export/PrimaryContent").WithMethod("post").WithClass("mb-4").End())
                        {
                            new Input(writer)
                                .WithType("hidden")
                                .WithName("Path")
                                .WithCustomAttribute("v-model", "export_path")
                                .Close();
                            new Input(writer)
                                .WithType("hidden")
                                .WithName("CreateSubfolder")
                                .WithCustomAttribute("v-model", "create_subfolder")
                                .Close();

                            new Button(writer)
                                .WithType("submit")
                                .WithClass("btn btn-primary me-2")
                                .WithCustomAttribute("v-if", "export_path === '' || export_path !== export_path.trim()")
                                .Close(Localization.ExportPrimaryContent);

                            new Button(writer)
                                .WithType("submit")
                                .WithClass("btn btn-danger")
                                .WithCustomAttribute("v-else-if", "export_path_has_files")
                                .Close(Localization.ExportPrimaryContent);

                            new Button(writer)
                                .WithType("submit")
                                .WithClass("btn btn-primary")
                                .WithCustomAttribute("v-else")
                                .Close(Localization.ExportPrimaryContent);
                        }

                        if (Dialogs.Supported)
                        {
                            new Button(writer)
                                .WithCustomAttribute("@click", "handleSelectExportFolder")
                                .WithClass("btn btn-success")
                                .Close(Localization.SelectFolder);
                        }

                        using (new Div(writer).WithClass("alert alert-info mt-4 p-3").End())
                        {
                            new P(writer).WithClass("mb-0").Close(Localization.WarningThisDirectoryIsNotEmptyAllContentWillBeDeleted);
                        }
                    }
                }
            }
        }
    }

    private void WriteShortcutRow(TextWriter writer, string shortcut, string action)
    {
        using (new Tr(writer).End())
        {
            using (new Td(writer).WithClass("text-muted").End())
            {
                new Code(writer).Close(shortcut);
            }
            new Td(writer).Close(action);
        }
    }

    protected override void WriteScriptReferences(TextWriter writer)
    {
        base.WriteScriptReferences(writer);
        new Script(writer).WithSrc("/js/commands_page.js").Close();
    }

    private static void WriteLink(TextWriter writer, string url, string name, string? @class = null)
    {
        using (new Form(writer).WithAction(url).WithMethod("post").End())
        {
            new Input(writer)
                .WithType("submit")
                .WithClass(@class)
                .WithValue(name.ToHtml())
                .Close();
        }
    }
}