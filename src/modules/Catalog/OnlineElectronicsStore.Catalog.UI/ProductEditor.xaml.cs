using System.IO;
using System.Windows;
using Microsoft.Win32;
using OnlineElectronicsStore.Catalog.Application;
using OnlineElectronicsStore.Catalog.Application.Contracts;
using OnlineElectronicsStore.DesignSystem;
using OnlineElectronicsStore.SharedKernel;

namespace OnlineElectronicsStore.Catalog.UI;

public partial class ProductEditor : DialogWindow
{
    private readonly CatalogService _service;
    private readonly ProductInfo? _existing;
    private string? _image;
    private bool _saving;

    internal ProductEditor(CatalogService service, IReadOnlyList<CategoryInfo> categories, ProductInfo? existing)
    {
        _service = service;
        _existing = existing;
        InitializeComponent();
        Title = existing is null ? "Новый товар" : "Изменить товар";
        var data = existing?.Details;
        Category.ItemsSource = categories;
        Category.SelectedItem = categories.FirstOrDefault(c => c.Id == data?.CategoryId) ?? categories.FirstOrDefault();
        CurrencyField.ItemsSource = Enum.GetValues<Currency>();
        CurrencyField.SelectedItem = data?.Currency ?? Currency.Rub;
        ProductName.Text = data?.Name ?? "";
        Sku.Text = data?.Sku ?? "";
        Brand.Text = data?.Brand ?? "";
        Description.Text = data?.Description ?? "";
        Price.Text = data?.Price.ToString("0.##") ?? "";
        Stock.Text = data?.Stock.ToString() ?? "0";
        Rating.Text = data?.Rating.ToString("0.##") ?? "0";
        Released.SelectedDate = data?.Released.ToDateTime(TimeOnly.MinValue) ?? DateTime.Today;
        ImageName.Text = data?.ImagePath ?? "";
        Closing += (_, args) => { if (_saving) args.Cancel = true; };
    }

    internal ProductId? SavedId { get; private set; }

    private void ChooseImage(object sender, RoutedEventArgs e)
    {
        var dialog = new OpenFileDialog { Filter = "Изображения|*.png;*.jpg;*.jpeg;*.bmp;*.gif" };
        if (dialog.ShowDialog(this) != true)
            return;

        _image = dialog.FileName;
        ImageName.Text = Path.GetFileName(_image);
    }

    private async void Save(object sender, RoutedEventArgs e)
    {
        if (Category.SelectedItem is not CategoryInfo category || Released.SelectedDate is not DateTime date ||
            CurrencyField.SelectedItem is not Currency currency ||
            !CatalogPageModel.TryNumber(Price.Text, out var price) || !int.TryParse(Stock.Text, out var stock) ||
            !CatalogPageModel.TryNumber(Rating.Text, out var rating))
        {
            ErrorText.Text = "Проверьте категорию, дату, цену, остаток и оценку.";
            return;
        }

        _saving = true;
        Form.IsEnabled = false;
        ErrorText.Text = "";
        try
        {
            var input = new ProductInput(Sku.Text, ProductName.Text, Brand.Text, Description.Text, category.Id,
                price, currency, (double)rating, stock, DateOnly.FromDateTime(date),
                _existing?.Details.ImagePath, _existing?.Details.SourceUrl);
            var result = await _service.SaveAsync(_existing?.Id, input, _image);
            if (result.IsSuccess)
                SavedId = result.Value;
            else
                ErrorText.Text = result.Error!.Message;
        }
        catch (IOException)
        {
            ErrorText.Text = "Не удалось скопировать изображение.";
        }
        finally
        {
            _saving = false;
            Form.IsEnabled = true;
        }
        if (SavedId is not null)
            DialogResult = true;
    }
}
