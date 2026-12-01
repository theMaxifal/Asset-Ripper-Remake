using AssetRipper.Assets;
using AssetRipper.Assets.Collections;
using AssetRipper.GUI.Web.Paths;
using AssetRipper.Text.Html;

namespace AssetRipper.GUI.Web.Pages.Collections;

public sealed class ViewPage : DefaultPage
{
    public required AssetCollection Collection { get; init; }
    public required CollectionPath Path { get; init; }

    private readonly int[] assetsPerPage = [500, 1000, 2000, 3000, 5000];

    public override string GetTitle() => Collection.Name;

    public override void WriteInnerContent(TextWriter writer)
    {
        new H1(writer).WithClass("mb-4").Close(GetTitle());

        // Header with bundle and scene info
        using (new Div(writer).WithClass("row g-4 mb-4").End())
        {
            using (new Div(writer).WithClass("col-md-6").End())
            {
                using (new Div(writer).WithClass("card bg-surface border border-border rounded p-3").End())
                {
                    new H5(writer).WithClass("mb-2 text-muted").Close(Localization.Bundle);
                    PathLinking.WriteLink(writer, Path.BundlePath, Collection.Bundle.Name);
                }
            }

            if (Collection.IsScene)
            {
                using (new Div(writer).WithClass("col-md-6").End())
                {
                    using (new Div(writer).WithClass("card bg-surface border border-border rounded p-3").End())
                    {
                        new H5(writer).WithClass("mb-2 text-muted").Close(Localization.Scene);
                        PathLinking.WriteLink(writer, (ScenePath)Path, Collection.Scene.Name);
                    }
                }
            }
        }

        if (Collection.Count > 0)
        {
            new H2(writer).WithClass("mb-3").Close(Localization.Assets);

            // Filter and pagination controls
            using (new Div(writer).WithClass("row g-3 mb-4").End())
            {
                // Class filter
                var availableClasses = Collection.Select(a => a.ClassName).Distinct().Order(StringComparer.Ordinal).ToList();
                if (availableClasses.Count > 1)
                {
                    using (new Div(writer).WithClass("col-md-3").End())
                    {
                        new Label(writer).WithFor("classFilter").WithClass("form-label me-2 text-muted").Close(Localization.Class);

                        using (new Select(writer)
                            .WithId("classFilter")
                            .WithClass("form-select")
                            .End())
                        {
                            new Option(writer)
                                .WithValue(string.Empty)
                                .Close(Localization.All);

                            foreach (string cn in availableClasses)
                            {
                                new Option(writer)
                                    .WithValue(cn)
                                    .Close(cn);
                            }
                        }
                    }
                }

                // Assets per page
                using (new Div(writer).WithClass("col-md-3").End())
                {
                    new Label(writer).WithFor("assetsPerPage").WithClass("form-label me-2 text-muted").Close(Localization.AssetsPerPage);

                    using (new Select(writer)
                        .WithId("assetsPerPage")
                        .WithClass("form-select")
                        .End())
                    {
                        new Option(writer)
                            .WithValue(string.Empty)
                            .Close(Localization.All);

                        foreach (int count in assetsPerPage)
                        {
                            new Option(writer)
                                .WithValue("" + count)
                                .Close("" + count);
                        }
                    }
                }
            }

            // Pagination controls
            using (new Div(writer).WithClass("d-flex justify-content-between align-items-center mb-4").End())
            {
                using (new Div(writer).WithClass("d-flex gap-2").End())
                {
                    new Button(writer)
                        .WithId("previousButton")
                        .WithClass("btn btn-outline")
                        .WithType("button")
                        .WithCustomAttribute("v-else")
                        .WithCustomAttribute("disabled")
                        .Close(Localization.Previous);

                    new Label(writer)
                        .WithId("pageNumber")
                        .WithClass("ms-2 me-2 text-muted")
                        .Close("1");

                    new Button(writer)
                        .WithId("nextButton")
                        .WithClass("btn btn-outline")
                        .WithType("button")
                        .WithCustomAttribute("v-else")
                        .WithCustomAttribute("disabled")
                        .Close(Localization.Next);
                }

                using (new Div(writer).WithClass("d-flex gap-2").End())
                {
                    new Label(writer).WithClass("me-2 text-muted").Close(Localization.AssetsPerPage);

                    using (new Select(writer)
                        .WithId("assetsPerPage")
                        .WithClass("form-select")
                        .End())
                    {
                        new Option(writer)
                            .WithValue(string.Empty)
                            .Close(Localization.All);

                        foreach (int count in assetsPerPage)
                        {
                            new Option(writer)
                                .WithValue("" + count)
                                .Close("" + count);
                        }
                    }
                }
            }

            // Results table
            using (new Div(writer).WithClass("table-responsive").End())
            {
                using (new Table(writer).WithClass("table table-sm table-hover mb-0").End())
                {
                    using (new Thead(writer).End())
                    {
                        using (new Tr(writer).End())
                        {
                            new Th(writer).WithClass("text-muted").Close(Localization.PathId);
                            new Th(writer).WithClass("text-muted").Close(Localization.Class);
                            new Th(writer).WithClass("text-muted").Close(Localization.Name);
                        }
                    }
                    using (new Tbody(writer).WithId("assetsTable").End())
                    {
                        foreach (IUnityObjectBase asset in Collection)
                        {
                            using (new Tr(writer).WithCustomAttribute("data-class", asset.ClassName).End())
                            {
                                new Td(writer).WithClass("text-muted").Close(asset.PathID.ToString());
                                new Td(writer).WithClass("text-muted").Close(asset.ClassName);
                                using (new Td(writer).End())
                                {
                                    PathLinking.WriteLink(writer, Path.GetAsset(asset.PathID), asset.GetBestName());
                                }
                            }
                        }
                    }
                }
            }
        }

        // Dependencies section
        if (Collection.Dependencies.Count > 1)
        {
            new H2(writer).WithClass("mb-3").Close(Localization.AssetTabDependencies);

            using (new Div(writer).WithClass("table-responsive").End())
            {
                using (new Table(writer).WithClass("table table-sm table-hover mb-0").End())
                {
                    using (new Thead(writer).End())
                    {
                        using (new Tr(writer).End())
                        {
                            new Th(writer).WithClass("text-muted").Close(Localization.FileId);
                            new Th(writer).WithClass("text-muted").Close(Localization.Name);
                        }
                    }
                    using (new Tbody(writer).End())
                    {
                        for (int i = 1; i < Collection.Dependencies.Count; i++)
                        {
                            AssetCollection? dependency = Collection.Dependencies[i];
                            if (dependency is null)
                            {
                                continue;
                            }

                            using (new Tr(writer).End())
                            {
                                new Td(writer).WithClass("text-muted").Close(i.ToString());
                                using (new Td(writer).End())
                                {
                                    PathLinking.WriteLink(writer, dependency);
                                }
                            }
                        }
                    }
                }
            }
        }
    }

    protected override void WriteScriptReferences(TextWriter writer)
    {
        base.WriteScriptReferences(writer);

        // Add client-side filtering and pagination script
        using (new Script(writer).End())
        {
            writer.Write("""
                document.addEventListener('DOMContentLoaded', function() {
                    const classFilter = document.getElementById('classFilter');
                    const pageFilter = document.getElementById('assetsPerPage');
                    const previousButton = document.getElementById('previousButton');
                    const nextButton = document.getElementById('nextButton');

                    function updatePagination() {
                        let selectedClass = '';
                        let query = '#assetsTable tr';
                        if(classFilter && classFilter.value != ''){
                            selectedClass = classFilter.value;
                            query +=  '[data-class=\"' + selectedClass + '\"]';
                        }

                        const rows = document.querySelectorAll(query);
                        const pageNumber = parseInt(document.getElementById('pageNumber').innerHTML);

                        const selected = pageFilter.value;
                        if(selected == ''){
                            for(var i = 0; i < rows.length; ++i){
                                rows[i].style.display = '';
                            }

                            if(previousButton){
                                previousButton.disabled = true;
                            }

                            if(nextButton){
                                nextButton.disabled = true;
                            }

                            document.getElementById('pageNumber').innerHTML = '1';
                        }else {
                            const selectedCount = parseInt(this.value);

                            if(rows.length < selectedCount * pageNumber){
                                pageNumber = Math.ceil(rows.length / selectedCount);
                                document.getElementById('pageNumber').innerHTML = '' + pageNumber;

                                if(nextButton){
                                    nextButton.disabled = true;
                                }

                                if(pageNumber == 1){
                                    if(previousButton){
                                        previousButton.disabled = true;
                                    }
                                }
                            }else if(rows.length >= selectedCount * pageNumber){
                                if(nextButton){
                                    nextButton.disabled = false;
                                }
                            }

                            const start = selectedCount * (pageNumber - 1);
                            for(var i = 0; i < rows.length; ++i){
                                if(i >= start && i < selectedCount * pageNumber){
                                    rows[i].style.display = '';
                                }else {
                                    rows[i].style.display = 'none';
                                }
                            }
                        }
                    }

                    if (classFilter) {
                        classFilter.addEventListener('change', function() {
                            const selectedClass = this.value;
                            const rows = document.querySelectorAll('#assetsTable tr');

                            rows.forEach(function(row) {
                                const rowClass = row.getAttribute('data-class');
                                if (selectedClass === '' || rowClass === selectedClass) {
                                    row.style.display = '';
                                } else {
                                    row.style.display = 'none';
                                }
                            });

                            if (pageFilter) {
                                pageFilter.dispatchEvent(new Event('change'));
                            }
                        });
                    }

                    if(pageFilter){
                        pageFilter.addEventListener('change', updatePagination);
                    }

                    if(previousButton){
                        previousButton.addEventListener('click', function() {
                            var pageNumber = parseInt(document.getElementById('pageNumber').innerHTML);
                            --pageNumber;
                            document.getElementById('pageNumber').innerHTML = "" + pageNumber;

                            if(pageNumber == 1){
                                if(previousButton){
                                    previousButton.disabled = true;
                                }
                            }

                            if(nextButton){
                                nextButton.disabled = false;
                            }

                            if (pageFilter) {
                                var event = new Event('change');
                                pageFilter.dispatchEvent(event);
                            }
                        });
                    }

                    if(nextButton){
                        nextButton.addEventListener('click', function() {
                            var pageNumber = parseInt(document.getElementById('pageNumber').innerHTML);
                            ++pageNumber;
                            document.getElementById('pageNumber').innerHTML = "" + pageNumber;

                            if (pageFilter) {
                                var query = '#assetsTable tr';
                                if(classFilter && classFilter.value != ''){
                                    selectedClass = classFilter.value;
                                    query +=  '[data-class=\"' + selectedClass + '\"]';
                                }
                                const rows = document.querySelectorAll(query);
                                const selectedCount = parseInt(pageFilter.value);
                                if(rows.length < selectedCount * pageNumber){
                                    this.disabled = true;
                                }

                                var event = new Event('change');
                                pageFilter.dispatchEvent(event);
                            }
                        });
                    }
                });
            """);
        }
    }
}