using System.Windows;
using System.Windows.Controls;

namespace OnlineElectronicsStore;

public partial class DashboardPage : UserControl
{
    public DashboardPage() => InitializeComponent();
    private async void Load(object sender, RoutedEventArgs e)
        => await ((DashboardPageModel)DataContext).LoadAsync();
}
