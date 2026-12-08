using System.Windows;
using System.Windows.Controls;
using CommunityToolkit.Mvvm.ComponentModel;
using OnlineElectronicsStore.Catalog.Application;
using OnlineElectronicsStore.Catalog.Application.Contracts;
using OnlineElectronicsStore.DesignSystem;

namespace OnlineElectronicsStore.Catalog.UI;

internal sealed partial class CategoryPageModel(CatalogService service) : ObservableObject
{
    internal CatalogService Service => service;
    [ObservableProperty] public partial IReadOnlyList<CategoryInfo>? Items { get; set; }
    [ObservableProperty] public partial CategoryInfo? Selected { get; set; }
    internal async Task LoadAsync() => Items = await service.CategoriesAsync();
}

public partial class CategoryPage : UserControl
{
    private CategoryPageModel Model => (CategoryPageModel)DataContext;
    public CategoryPage() => InitializeComponent();

    private async void Load(object sender, RoutedEventArgs e) => await Model.LoadAsync();
    private async void Add(object sender, RoutedEventArgs e) => await OpenAsync(null);
    private async void Edit(object sender, RoutedEventArgs e)
    {
        if (Model.Selected is { } category)
            await OpenAsync(category);
    }

    private async void Delete(object sender, RoutedEventArgs e)
    {
        var model = Model;
        var owner = Window.GetWindow(this);
        if (model.Selected is not { } category || !DialogWindow.ConfirmRemoval(owner, "Категории", $"Удалить «{category.Name}»?"))
            return;
        var result = await model.Service.DeleteCategoryAsync(category.Id);
        if (!result.IsSuccess)
            DialogWindow.ShowMessage(owner, "Категории", result.Error!.Message);
        await model.LoadAsync();
    }

    private async Task OpenAsync(CategoryInfo? category)
    {
        var model = Model;
        var input = new TextBox { Text = category?.Name ?? "", MaxLength = 80 };
        var error = new TextBlock { Style = (Style)FindResource("InlineError"), Margin = new Thickness(0, 8, 0, 0) };
        var save = new Button { Content = "Сохранить", IsDefault = true, Style = (Style)FindResource("PrimaryButton") };
        var actions = new StackPanel { Orientation = Orientation.Horizontal, HorizontalAlignment = HorizontalAlignment.Right, Margin = new Thickness(0, 8, 0, 0) };
        actions.Children.Add(new Button { Content = "Отмена", IsCancel = true, Margin = new Thickness(0, 0, 12, 0),
            Style = (Style)FindResource("FieldButton") });
        actions.Children.Add(save);
        var form = new StackPanel();
        form.Children.Add(new Label { Content = "Название", Target = input });
        form.Children.Add(input);
        form.Children.Add(error);
        form.Children.Add(actions);
        var dialog = new DialogWindow
        {
            Title = category is null ? "Новая категория" : "Изменить категорию",
            Width = 480, SizeToContent = SizeToContent.Height, Content = form,
        };
        dialog.Loaded += (_, _) => input.Focus();
        var saving = false;
        dialog.Closing += (_, args) => { if (saving) args.Cancel = true; };
        save.Click += async (_, _) =>
        {
            saving = true;
            form.IsEnabled = false;
            try
            {
                var result = await model.Service.SaveCategoryAsync(category?.Id, input.Text);
                if (result.IsFailure)
                    error.Text = result.Error!.Message;
                saving = false;
                if (result.IsSuccess)
                    dialog.DialogResult = true;
            }
            finally
            {
                saving = false;
                form.IsEnabled = true;
            }
        };
        if (dialog.ShowOver(Window.GetWindow(this)) == true)
            await model.LoadAsync();
    }
}
