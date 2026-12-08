using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using OnlineElectronicsStore.DesignSystem;

namespace OnlineElectronicsStore.Catalog.UI;

public partial class CatalogPage : UserControl
{
    private CatalogPageModel Model => (CatalogPageModel)DataContext;

    public CatalogPage() => InitializeComponent();

    private async void Load(object sender, RoutedEventArgs e) => await Model.LoadAsync();

    private void ToggleLayout(object sender, RoutedEventArgs e)
    {
        Model.Tiles = !Model.Tiles;
    }

    private async void Add(object sender, RoutedEventArgs e) => await OpenAsync(null);

    private async void Edit(object sender, RoutedEventArgs e)
    {
        if (Model.Selected is { } selected)
            await OpenAsync(selected);
    }

    private void OpenDetailRow(object sender, MouseButtonEventArgs e)
    {
        if (e.ChangedButton == MouseButton.Left && e.OriginalSource is DependencyObject source &&
            ItemsControl.ContainerFromElement((DataGrid)sender, source) is DataGridRow { Item: CatalogRow row })
        {
            e.Handled = true;
            Model.Selected = row;
            Model.DetailsOpen = true;
        }
    }

    private void OpenDetailWithKeyboard(object sender, KeyEventArgs e)
    {
        if (e.Key == Key.Enter && Model.Selected is not null && e.OriginalSource is DependencyObject source &&
            ItemsControl.ContainerFromElement((DataGrid)sender, source) is DataGridRow)
        {
            e.Handled = true;
            Model.DetailsOpen = true;
        }
    }

    private void OpenDetails(object sender, RoutedEventArgs e) => Model.DetailsOpen = Model.Selected is not null;
    private void Back(object sender, RoutedEventArgs e) => Model.DetailsOpen = false;

    private async Task OpenAsync(CatalogRow? row)
    {
        var model = Model;
        var editor = new ProductEditor(model.Service, model.Categories.Where(c => c.Id != Guid.Empty).ToArray(), row?.Product);
        if (editor.ShowOver(Window.GetWindow(this)) == true)
            await model.LoadAsync(editor.SavedId);
    }

    private async void Delete(object sender, RoutedEventArgs e)
    {
        var model = Model;
        var owner = Window.GetWindow(this);
        if (model.Selected is not { } selected || !DialogWindow.ConfirmRemoval(owner, "Удаление товара", $"Удалить «{selected.Name}»?"))
            return;

        var result = await model.Service.DeleteAsync(selected.Product.Id);
        if (!result.IsSuccess)
            DialogWindow.ShowMessage(owner, "Каталог", result.Error!.Message);
        await model.LoadAsync();
    }
}
