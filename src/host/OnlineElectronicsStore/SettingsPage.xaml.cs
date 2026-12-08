using System.IO;
using System.Windows;
using System.Windows.Controls;
using Microsoft.Win32;
using OnlineElectronicsStore.DesignSystem;
using OnlineElectronicsStore.Platform;

namespace OnlineElectronicsStore;

internal sealed record SettingsPageModel(ISettingsService Settings);

public partial class SettingsPage : UserControl
{
    private ISettingsService Settings => ((SettingsPageModel)DataContext).Settings;

    public SettingsPage() => InitializeComponent();

    private void Load(object sender, RoutedEventArgs e)
    {
        var settings = Settings.Current;
        Theme.SelectedIndex = settings.Theme == "Dark" ? 1 : 0;
        AutoRates.IsChecked = settings.AutoRefreshRates;
        RateInterval.Text = settings.AutoRefreshIntervalMinutes.ToString();
        ExportPath.Text = settings.ExportFolder;
    }

    private void ChooseFolder(object sender, RoutedEventArgs e)
    {
        var dialog = new OpenFolderDialog { Title = "Папка экспорта", InitialDirectory = ExportPath.Text };
        if (dialog.ShowDialog(Window.GetWindow(this)) == true)
            ExportPath.Text = dialog.FolderName;
    }

    private async void Save(object sender, RoutedEventArgs e)
    {
        if (!int.TryParse(RateInterval.Text, out var interval) || interval is < 1 or > 1440)
        {
            Message.Text = "Введите интервал от 1 до 1440 минут.";
            return;
        }

        var path = ExportPath.Text.Trim();
        if (path.Length > 0 && !Path.IsPathFullyQualified(path))
        {
            Message.Text = "Выберите папку экспорта.";
            return;
        }

        var theme = Theme.SelectedIndex == 1 ? "Dark" : "Light";
        var autoRates = AutoRates.IsChecked == true;
        Form.IsEnabled = false;
        try
        {
            await Settings.UpdateAsync(settings => settings with
            { Theme = theme, AutoRefreshRates = autoRates, AutoRefreshIntervalMinutes = interval, ExportFolder = path });
            ((App)Application.Current).ApplyTheme(theme);
            Message.Text = "Настройки сохранены.";
        }
        finally { Form.IsEnabled = true; }
    }

    private void About(object sender, RoutedEventArgs e)
        => DialogWindow.ShowMessage(Window.GetWindow(this), "О программе", "Интернет-магазин техники\nИтоговая работа по WPF");
}
