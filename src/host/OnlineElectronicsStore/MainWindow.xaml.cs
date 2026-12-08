using System.Windows;
using System.Windows.Automation;
using System.Windows.Controls;
using System.Windows.Media;
using Microsoft.Extensions.DependencyInjection;
using OnlineElectronicsStore.Platform;

namespace OnlineElectronicsStore;

public partial class MainWindow : Window
{
    private readonly IServiceProvider _services;
    private readonly ISettingsService _settings;

    internal MainWindow(IServiceProvider services, IReadOnlyList<ModuleDescriptor> modules, ISettingsService settings)
    {
        _services = services;
        _settings = settings;
        Sections = modules.SelectMany(module => module.Navigation)
            .Where(item => item.PageModelType is not null)
            .OrderBy(item => item.Order)
            .ToArray();
        var headerModelType = modules.Select(module => module.HeaderModelType).FirstOrDefault(type => type is not null);
        Header = headerModelType is null ? null : services.GetRequiredService(headerModelType);
        var footerType = modules.Select(module => module.FooterModelType).FirstOrDefault(type => type is not null);
        Footer = footerType is null ? null : services.GetRequiredService(footerType);

        InitializeComponent();
        DataContext = this;
        UpdateThemeButton();
        Navigation.ItemsSource = Sections;
        Navigation.SelectedIndex = 0;
    }

    public IReadOnlyList<ModuleNavItem> Sections { get; }
    public object? Header { get; }
    public object? Footer { get; }

    private void Navigate(object sender, SelectionChangedEventArgs e)
    {
        if (Navigation.SelectedItem is ModuleNavItem { PageModelType: not null } section)
        {
            var page = _services.GetRequiredService(section.PageModelType);
            PageContent.Content = page;
            PageSearch.DataContext = page as ISearchablePage;
            PageSearch.Visibility = page is ISearchablePage ? Visibility.Visible : Visibility.Collapsed;
        }
    }

    private void ToggleMenu(object sender, RoutedEventArgs e)
    {
        var collapse = ProductName.Visibility == Visibility.Visible;
        MenuColumn.Width = new GridLength(collapse ? 72 : 264);
        ProductName.Visibility = collapse ? Visibility.Collapsed : Visibility.Visible;
        Navigation.Tag = collapse;
        MenuButton.Content = collapse ? null : "Свернуть меню";
        MenuButton.HorizontalAlignment = collapse ? HorizontalAlignment.Center : HorizontalAlignment.Stretch;
        SetButtonHint(MenuButton, collapse ? "Развернуть меню" : "Свернуть меню");
    }

    private async void ToggleTheme(object sender, RoutedEventArgs e)
    {
        ThemeButton.IsEnabled = false;
        try
        {
            var next = _settings.Current.Theme == "Dark" ? "Light" : "Dark";
            await _settings.UpdateAsync(settings => settings with { Theme = next });
            ((App)Application.Current).ApplyTheme(next);
        }
        finally
        {
            ThemeButton.IsEnabled = true;
        }
    }

    internal void UpdateThemeButton()
    {
        var dark = _settings.Current.Theme == "Dark";
        ThemeButton.Glyph = (Geometry)FindResource(dark ? "SunIcon" : "ThemeIcon");
        SetButtonHint(ThemeButton, dark ? "Светлая тема" : "Тёмная тема");
    }

    private static void SetButtonHint(Button button, string hint)
    {
        button.ToolTip = hint;
        AutomationProperties.SetName(button, hint);
    }
}
