using System.Windows;
using System.Windows.Threading;
using Microsoft.Extensions.DependencyInjection;
using OnlineElectronicsStore.Catalog.Infrastructure;
using OnlineElectronicsStore.Catalog.UI;
using OnlineElectronicsStore.Customers.UI;
using OnlineElectronicsStore.Exchange.UI;
using OnlineElectronicsStore.Orders.UI;
using OnlineElectronicsStore.Platform;
using OnlineElectronicsStore.Platform.Infrastructure;

namespace OnlineElectronicsStore;

public partial class App : Application
{
    private static readonly ModuleDescriptor Host = new("Приложение", "Главная, аналитика и настройки",
        [new("home", "Главная", "home", 0, typeof(DashboardPageModel)),
         new("analytics", "Аналитика", "analytics", 35, typeof(AnalyticsPageModel)),
         new("settings", "Настройки", "settings", 50, typeof(SettingsPageModel))],
        ["pack://application:,,,/OnlineElectronicsStore;component/HostTemplates.xaml"]);

    internal static readonly ModuleDescriptor[] Modules =
        [Host, CatalogModule.Descriptor, OrdersModule.Descriptor, CustomersModule.Descriptor, ExchangeModule.Descriptor];

    private ServiceProvider? _services;

    protected override async void OnStartup(StartupEventArgs e)
    {
        base.OnStartup(e);

        try
        {
            _services = AddDesktopUi(new ServiceCollection().AddStore())
                .BuildServiceProvider(new ServiceProviderOptions { ValidateOnBuild = true, ValidateScopes = true });

            var settings = _services.GetRequiredService<ISettingsService>();
            await Task.Run(() => settings.LoadAsync());
            if (settings.Current.Theme == "Dark")
                ApplyTheme("Dark");

            await _services.MigrateStoreAsync();
            await _services.PrepareCatalogImagesAsync();
            foreach (var module in Modules)
            {
                foreach (var uri in module.TemplatesUris)
                    Resources.MergedDictionaries.Add(new ResourceDictionary { Source = new Uri(uri, UriKind.Absolute) });
                if (module.InitializeAsync is not null)
                    await module.InitializeAsync(_services);
            }

            var window = new MainWindow(_services, Modules, settings);
            MainWindow = window;
            DispatcherUnhandledException += OnDispatcherError;
            TaskScheduler.UnobservedTaskException += OnTaskError;
            window.Show();
            ShutdownMode = ShutdownMode.OnMainWindowClose;
        }
        catch (Exception exception)
        {
            await ReportAsync("Не удалось открыть приложение.", exception);
            Shutdown(1);
        }
    }

    internal static IServiceCollection AddDesktopUi(IServiceCollection services)
        => services.AddCatalogUi()
            .AddOrdersUi()
            .AddCustomersUi()
            .AddExchangeUi()
            .AddSingleton<DashboardPageModel>()
            .AddTransient<AnalyticsPageModel>()
            .AddSingleton<SettingsPageModel>();

    internal void ApplyTheme(string theme)
    {
        var name = theme == "Dark" ? "Dark" : "Light";
        Resources.MergedDictionaries[0] = new ResourceDictionary
        {
            Source = new Uri($"pack://application:,,,/OnlineElectronicsStore.DesignSystem;component/Themes/{name}.xaml"),
        };
        if (MainWindow is MainWindow shell)
            shell.UpdateThemeButton();
    }

    private async void OnDispatcherError(object sender, DispatcherUnhandledExceptionEventArgs e)
    {
        e.Handled = true;
        await ReportAsync("Не удалось выполнить операцию.", e.Exception);
    }

    private void OnTaskError(object? sender, UnobservedTaskExceptionEventArgs e)
    {
        e.SetObserved();
        if (!Dispatcher.HasShutdownStarted)
            Dispatcher.BeginInvoke(new Action(async () => await ReportAsync("Сбой фоновой операции.", e.Exception)));
    }

    private async Task ReportAsync(string message, Exception exception)
    {
        var logger = _services?.GetService<IAppLogger>();
        if (logger is not null)
            await Task.Run(() => logger.Error(message, exception));

        MessageBox.Show(message, "Интернет-магазин техники", MessageBoxButton.OK, MessageBoxImage.Error);
    }

    protected override void OnExit(ExitEventArgs e)
    {
        TaskScheduler.UnobservedTaskException -= OnTaskError;
        DispatcherUnhandledException -= OnDispatcherError;
        _services?.Dispose();
        base.OnExit(e);
    }
}
