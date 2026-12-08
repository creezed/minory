using System.Xml.Linq;
using Xunit;

namespace OnlineElectronicsStore.Tests.Architecture;

/// <summary>
/// Архитектурные правила: направление ссылок между группами и модулями.
/// Компилятор охраняет границы через отсутствие ссылок, тест фиксирует правила явно.
/// </summary>
public class ArchitectureTests
{
    private static readonly string[] Modules = ["Catalog", "Orders", "Customers", "Exchange"];
    private static readonly string[] Layers = ["Domain", "Application", "Infrastructure", "UI"];

    private static Dictionary<string, string[]> LoadGraph()
    {
        var root = FindSolutionRoot();
        var graph = new Dictionary<string, string[]>();

        foreach (var csproj in Directory.EnumerateFiles(Path.Combine(root, "src"), "*.csproj", SearchOption.AllDirectories))
        {
            var doc = XDocument.Load(csproj);
            var refs = doc.Descendants("ProjectReference")
                .Select(e => Path.GetFileNameWithoutExtension(e.Attribute("Include")!.Value))
                .ToArray();
            graph[Path.GetFileNameWithoutExtension(csproj)] = refs;
        }

        return graph;
    }

    private static string FindSolutionRoot()
    {
        var dir = new DirectoryInfo(AppContext.BaseDirectory);
        while (dir is not null && !File.Exists(Path.Combine(dir.FullName, "OnlineElectronicsStore.sln")))
            dir = dir.Parent;
        return dir?.FullName ?? throw new InvalidOperationException("Корень решения не найден.");
    }

    [Fact]
    public void BuildingBlocks_domain_does_not_reference_anything()
        => Assert.Empty(LoadGraph()["OnlineElectronicsStore.BuildingBlocks.Domain"]);

    [Fact]
    public void SharedKernel_references_only_building_blocks_domain()
        => Assert.Equal(["OnlineElectronicsStore.BuildingBlocks.Domain"],
            LoadGraph()["OnlineElectronicsStore.SharedKernel"]);

    [Fact]
    public void Platform_does_not_reference_modules_or_design_system()
    {
        var graph = LoadGraph();
        foreach (var name in new[] { "OnlineElectronicsStore.Platform", "OnlineElectronicsStore.Platform.Infrastructure" })
        {
            var foreign = graph[name].Where(r =>
                Modules.Any(m => r.StartsWith($"OnlineElectronicsStore.{m}.", StringComparison.Ordinal)) ||
                r.StartsWith("OnlineElectronicsStore.DesignSystem", StringComparison.Ordinal));
            Assert.Empty(foreign);
        }
    }

    [Fact]
    public void Design_system_references_only_platform()
        => Assert.Equal(["OnlineElectronicsStore.Platform"], LoadGraph()["OnlineElectronicsStore.DesignSystem"]);

    [Fact]
    public void Module_domain_references_only_building_blocks_and_shared_kernel()
    {
        var graph = LoadGraph();
        foreach (var module in Modules)
        {
            var allowed = new[] { "OnlineElectronicsStore.BuildingBlocks.Domain", "OnlineElectronicsStore.SharedKernel" };
            var foreign = graph[$"OnlineElectronicsStore.{module}.Domain"].Except(allowed);
            Assert.Empty(foreign);
        }
    }

    [Fact]
    public void Modules_never_reference_other_modules_non_application_layers()
    {
        var graph = LoadGraph();
        foreach (var consumer in Modules)
        foreach (var layer in Layers)
        foreach (var provider in Modules.Where(m => m != consumer))
        foreach (var forbidden in Layers.Where(l => l != "Application"))
            Assert.DoesNotContain($"OnlineElectronicsStore.{provider}.{forbidden}",
                graph[$"OnlineElectronicsStore.{consumer}.{layer}"]);
    }

    [Fact]
    public void Cross_module_application_references_follow_direction_matrix()
    {
        var graph = LoadGraph();
        var allowed = new Dictionary<string, string[]>
        {
            ["Catalog"] = ["OnlineElectronicsStore.Exchange.Application"],
            ["Orders"] = ["OnlineElectronicsStore.Catalog.Application", "OnlineElectronicsStore.Customers.Application", "OnlineElectronicsStore.Exchange.Application"],
            ["Customers"] = [],
            ["Exchange"] = [],
        };

        foreach (var (consumer, providers) in allowed)
        {
            // чужие модули; собственные ссылки (Domain и т. п.) не рассматриваются.
            // Матрица задаёт разрешённые направления, а не обязательные:
            // модуль подключает поставщика только если его сервису это действительно нужно.
            var actual = graph[$"OnlineElectronicsStore.{consumer}.Application"]
                .Where(r => Modules.Where(m => m != consumer)
                    .Any(m => r.StartsWith($"OnlineElectronicsStore.{m}.", StringComparison.Ordinal)))
                .OrderBy(x => x)
                .ToArray();
            Assert.Subset(providers.ToHashSet(), actual.ToHashSet());
        }
    }

    [Fact]
    public void Module_infrastructure_references_only_own_layers_and_shared_foundations()
    {
        var graph = LoadGraph();
        foreach (var module in Modules)
        {
            var refs = graph[$"OnlineElectronicsStore.{module}.Infrastructure"];
            string[] allowed =
            [
                $"OnlineElectronicsStore.{module}.Application", $"OnlineElectronicsStore.{module}.Domain",
                "OnlineElectronicsStore.BuildingBlocks.Domain", "OnlineElectronicsStore.SharedKernel",
                "OnlineElectronicsStore.Platform", "OnlineElectronicsStore.Platform.Infrastructure",
            ];
            var foreign = refs.Except(allowed);
            Assert.Empty(foreign);
        }
    }

    [Fact]
    public void Module_ui_references_only_own_application_and_shared_foundations()
    {
        var graph = LoadGraph();
        foreach (var module in Modules)
        {
            var allowed = new[]
            {
                $"OnlineElectronicsStore.{module}.Application",
                "OnlineElectronicsStore.BuildingBlocks.Domain",
                "OnlineElectronicsStore.SharedKernel",
                "OnlineElectronicsStore.Platform",
                "OnlineElectronicsStore.DesignSystem",
            };
            var foreign = graph[$"OnlineElectronicsStore.{module}.UI"]
                .Where(r => r.StartsWith("OnlineElectronicsStore.", StringComparison.Ordinal))
                .Except(allowed);
            Assert.Empty(foreign);
        }
    }

    [Fact]
    public void Host_references_every_module_and_nobody_references_host()
    {
        var graph = LoadGraph();
        var host = "OnlineElectronicsStore";
        foreach (var module in Modules)
        foreach (var layer in new[] { "Infrastructure", "UI" })
            Assert.Contains($"OnlineElectronicsStore.{module}.{layer}", graph[host]);

        foreach (var (_, refs) in graph)
            Assert.DoesNotContain(host, refs);
    }

    [Fact]
    public void Ef_packages_live_only_in_infrastructure_projects()
    {
        var root = FindSolutionRoot();
        foreach (var csproj in Directory.EnumerateFiles(Path.Combine(root, "src"), "*.csproj", SearchOption.AllDirectories))
        {
            var name = Path.GetFileNameWithoutExtension(csproj);
            var isInfrastructure = name.EndsWith(".Infrastructure", StringComparison.Ordinal) || name == "OnlineElectronicsStore";
            var ef = XDocument.Load(csproj).Descendants("PackageReference")
                .Select(e => e.Attribute("Include")!.Value)
                .Where(p => p.StartsWith("Microsoft.EntityFrameworkCore", StringComparison.Ordinal) && p != "Microsoft.EntityFrameworkCore.Design")
                .ToArray();
            if (isInfrastructure)
                continue;
            Assert.Empty(ef);
        }
    }
}
