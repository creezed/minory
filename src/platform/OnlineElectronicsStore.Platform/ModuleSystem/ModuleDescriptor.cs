namespace OnlineElectronicsStore.Platform;

public sealed record ModuleNavItem(string Route, string Title, string IconKey, int Order, Type? PageModelType = null);

public interface ISearchablePage
{
    string? Search { get; set; }
}

public sealed record ModuleDescriptor(
    string Name,
    string Description,
    IReadOnlyList<ModuleNavItem> Navigation,
    IReadOnlyList<string> TemplatesUris,
    Type? HeaderModelType = null,
    Func<IServiceProvider, Task>? InitializeAsync = null,
    Type? FooterModelType = null);
