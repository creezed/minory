using System.ComponentModel;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Media;
using Microsoft.Extensions.DependencyInjection;
using OnlineElectronicsStore.BuildingBlocks.Domain;
using OnlineElectronicsStore.Catalog.Application.Contracts;
using OnlineElectronicsStore.Catalog.UI;
using OnlineElectronicsStore.Customers.Application;
using OnlineElectronicsStore.Customers.Application.Contracts;
using OnlineElectronicsStore.Customers.Domain;
using OnlineElectronicsStore.Customers.UI;
using OnlineElectronicsStore.DesignSystem;
using OnlineElectronicsStore.Orders.Application.Contracts;
using OnlineElectronicsStore.Platform;
using OnlineElectronicsStore.SharedKernel;
using Xunit;
using CultureInfo = System.Globalization.CultureInfo;

namespace OnlineElectronicsStore.Tests.Integration;

public sealed class WpfResourcesTests
{
    [Fact]
    public Task Theme_and_module_templates_load_from_compiled_resources() => RunOnStaAsync(() =>
    {
        var app = new App();
        app.InitializeComponent();

        var font = Assert.IsType<FontFamily>(app.FindResource("UiFont"));
        var typeface = new Typeface(font, FontStyles.Normal, FontWeights.Normal, FontStretches.Normal);
        Assert.True(typeface.TryGetGlyphTypeface(out var glyphs));
        Assert.Contains("raleway.ttf", glyphs.FontUri.AbsoluteUri, StringComparison.OrdinalIgnoreCase);
        Assert.Contains('Я', glyphs.CharacterToGlyphMap.Keys);

        var light = app.Resources.MergedDictionaries[0];
        var dark = new ResourceDictionary
        {
            Source = new Uri("pack://application:,,,/OnlineElectronicsStore.DesignSystem;component/Themes/Dark.xaml"),
        };
        Assert.Equal(light.Keys.Cast<string>().Order(), dark.Keys.Cast<string>().Order());
        AssertContrast(light);
        AssertContrast(dark);

        foreach (var module in App.Modules)
        {
            foreach (var uri in module.TemplatesUris)
                app.Resources.MergedDictionaries.Add(new ResourceDictionary { Source = new Uri(uri) });

            foreach (var page in module.Navigation)
                AssertTemplate(app, page.PageModelType!);
            if (module.HeaderModelType is { } header)
                AssertTemplate(app, header);
            if (module.FooterModelType is { } footer)
                AssertTemplate(app, footer);
        }
        AssertShellLayout();
        AssertInputs(light);
        AssertAnalytics(light);
        AssertCalendar(light);
        var (lightWindow, viewer) = AssertScrollViewer(light);
        app.Resources.MergedDictionaries[0] = dark;
        AssertShellLayout();
        AssertInputs(dark);
        AssertAnalytics(dark);
        var (darkWindow, _) = AssertScrollViewer(dark);
        var existingBar = Assert.IsType<ScrollBar>(viewer.Template.FindName("PART_VerticalScrollBar", viewer));
        Assert.Equal(BrushColor(dark, "ScrollTrackBrush"), Assert.IsType<SolidColorBrush>(existingBar.Background).Color);
        lightWindow.Close();
        darkWindow.Close();
        Assert.IsType<Style>(app.FindResource(typeof(Button)));
        var picker = new ComboBox();
        var pickerWindow = new Window { Content = picker };
        picker.Measure(new Size(160, 40));
        Assert.Same(app.FindResource(typeof(ComboBox)), picker.Style);
        Assert.IsType<Popup>(picker.Template.FindName("PART_Popup", picker));
        pickerWindow.Close();
        AssertCalendar(dark);
        AssertProgressBar();
        AssertSolidRowSelection();

        var existing = new CustomerDetails(CustomerId.New(), "Анна", "anna@example.test", "");
        var editor = new CustomerEditor(new CustomerService(new MemoryCustomers(existing)), existing);
        Assert.Equal(WindowStyle.None, editor.WindowStyle);
        editor.ApplyTemplate();
        Assert.IsType<Border>(editor.Template.FindName("DialogFrame", editor));
        Assert.Equal("Анна", Assert.IsType<TextBox>(editor.FindName("NameField")).Text);
        Assert.Equal("anna@example.test", Assert.IsType<TextBox>(editor.FindName("EmailField")).Text);
        editor.Close();
    });

    [Fact]
    public Task Decimal_inputs_accept_comma_on_an_English_system() => RunOnStaAsync(() =>
    {
        CultureInfo.CurrentCulture = CultureInfo.GetCultureInfo("en-US");
        Assert.True(CatalogPageModel.TryNumber("12,5", out var comma));
        Assert.True(CatalogPageModel.TryNumber("12.5", out var dot));
        Assert.Equal(12.5m, comma);
        Assert.Equal(comma, dot);
        Assert.False(CatalogPageModel.TryNumber("1,234.50", out _));
    });

    [Fact]
    public Task Editing_keeps_the_active_search_and_sort() => RunOnStaAsync(() =>
    {
        var first = new CustomerDetails(CustomerId.New(), "Анна", "anna@example.test", "");
        var second = new CustomerDetails(CustomerId.New(), "Иван", "ivan@example.test", "");
        var repository = new MemoryCustomers(first, second);
        var editor = new CustomerService(repository);
        var page = new CustomersPageModel(repository, editor);
        page.LoadAsync().GetAwaiter().GetResult();
        page.Search = "example.test";
        page.Customers.SortDescriptions.Add(new SortDescription(nameof(CustomerDetails.Name), ListSortDirection.Descending));
        page.Selected = first;
        var view = page.Customers;

        var saved = editor.SaveAsync(first.Id, "Мария", first.Email, first.Phone).GetAwaiter().GetResult();
        page.ApplySavedCustomerAsync(saved.Value, isNew: false).GetAwaiter().GetResult();

        Assert.Same(view, page.Customers);
        Assert.Equal("example.test", page.Search);
        Assert.Equal("Мария", page.Selected?.Name);
        Assert.Equal(new[] { "Мария", "Иван" }, view.Cast<CustomerDetails>().Select(customer => customer.Name));

        saved = editor.SaveAsync(first.Id, "Мария", "maria@other.test", "").GetAwaiter().GetResult();
        page.ApplySavedCustomerAsync(saved.Value, isNew: false).GetAwaiter().GetResult();
        Assert.Equal("example.test", page.Search);
        Assert.Equal(second, page.Selected);
        Assert.Single(view.Cast<CustomerDetails>());
    });

    private static async Task RunOnStaAsync(Action action)
    {
        var completed = new TaskCompletionSource(TaskCreationOptions.RunContinuationsAsynchronously);
        var thread = new Thread(() =>
        {
            try
            {
                action();
                completed.SetResult();
            }
            catch (Exception exception)
            {
                completed.SetException(exception);
            }
        }) { IsBackground = true };

        thread.SetApartmentState(ApartmentState.STA);
        thread.Start();
        await completed.Task.WaitAsync(TimeSpan.FromSeconds(15));
    }

    private static void AssertTemplate(Application app, Type modelType)
    {
        var template = Assert.IsType<DataTemplate>(app.FindResource(new DataTemplateKey(modelType)));
        Assert.IsAssignableFrom<FrameworkElement>(template.LoadContent());
    }

    private static void AssertSolidRowSelection()
    {
        var page = new CustomersPage();
        var table = Assert.IsType<DataGrid>(page.FindName("CustomerTable"));
        var records = Enumerable.Range(1, 80).Select(index => $"Покупатель {index}").ToArray();
        table.ItemsSource = records;
        table.Measure(new Size(400, 280));
        table.Arrange(new Rect(0, 0, 400, 280));
        table.UpdateLayout();

        var first = Assert.IsType<DataGridRow>(table.ItemContainerGenerator.ContainerFromIndex(0));
        var second = Assert.IsType<DataGridRow>(table.ItemContainerGenerator.ContainerFromIndex(1));
        first.ApplyTemplate();
        second.ApplyTemplate();
        var firstHighlight = Assert.IsType<Border>(first.Template.FindName("RowHighlight", first));
        var secondHighlight = Assert.IsType<Border>(second.Template.FindName("RowHighlight", second));

        table.SelectedIndex = 0;
        Assert.Equal(1d, firstHighlight.GetAnimationBaseValue(UIElement.OpacityProperty));
        table.SelectedIndex = 1;
        Assert.Equal(0d, firstHighlight.GetAnimationBaseValue(UIElement.OpacityProperty));
        Assert.Equal(1d, secondHighlight.GetAnimationBaseValue(UIElement.OpacityProperty));
        var scrollbar = Assert.Single(FindVisualChildren<ScrollBar>(table),
            item => item.Orientation == Orientation.Vertical && item.Visibility == Visibility.Visible);
        Assert.IsType<Track>(scrollbar.Template.FindName("PART_Track", scrollbar));
        Assert.IsType<Border>(scrollbar.Template.FindName("RailSurface", scrollbar));
        table.ScrollIntoView(records[^1]);
        table.UpdateLayout();
        Assert.IsType<DataGridRow>(table.ItemContainerGenerator.ContainerFromIndex(records.Length - 1));
    }

    private static (Window Window, ScrollViewer Viewer) AssertScrollViewer(ResourceDictionary theme)
    {
        var viewer = new ScrollViewer
        {
            Content = new Border { Width = 640, Height = 720 },
            HorizontalScrollBarVisibility = ScrollBarVisibility.Auto,
            VerticalScrollBarVisibility = ScrollBarVisibility.Auto,
        };
        var owner = new Window { Content = viewer };
        viewer.Measure(new Size(220, 180));
        viewer.Arrange(new Rect(0, 0, 220, 180));
        viewer.UpdateLayout();

        var vertical = Assert.IsType<ScrollBar>(viewer.Template.FindName("PART_VerticalScrollBar", viewer));
        var horizontal = Assert.IsType<ScrollBar>(viewer.Template.FindName("PART_HorizontalScrollBar", viewer));
        Assert.Equal(Visibility.Visible, vertical.Visibility);
        Assert.Equal(Visibility.Visible, horizontal.Visibility);
        Assert.Equal(BrushColor(theme, "ScrollTrackBrush"), Assert.IsType<SolidColorBrush>(vertical.Background).Color);
        var verticalTrack = Assert.IsType<Track>(vertical.Template.FindName("PART_Track", vertical));
        var horizontalTrack = Assert.IsType<Track>(horizontal.Template.FindName("PART_Track", horizontal));
        Assert.Same(ScrollBar.PageDownCommand, verticalTrack.IncreaseRepeatButton.Command);
        Assert.Same(ScrollBar.PageRightCommand, horizontalTrack.IncreaseRepeatButton.Command);
        verticalTrack.Thumb.ApplyTemplate();
        var thumb = Assert.IsType<Border>(verticalTrack.Thumb.Template.FindName("ThumbSurface", verticalTrack.Thumb));
        Assert.Equal(BrushColor(theme, "ScrollThumbBrush"), Assert.IsType<SolidColorBrush>(thumb.Background).Color);

        viewer.ScrollToVerticalOffset(240);
        viewer.ScrollToHorizontalOffset(160);
        viewer.UpdateLayout();
        Assert.Equal(240, viewer.VerticalOffset);
        Assert.Equal(160, viewer.HorizontalOffset);
        Assert.Equal(240, verticalTrack.Value);
        Assert.Equal(160, horizontalTrack.Value);
        ScrollBar.PageDownCommand.Execute(null, vertical);
        viewer.UpdateLayout();
        Assert.True(viewer.VerticalOffset > 240);
        return (owner, viewer);
    }

    private static void AssertProgressBar()
    {
        var progress = new ProgressBar { Value = 40, Maximum = 100 };
        var owner = new Window { Content = progress };
        progress.Measure(new Size(220, 8));
        progress.Arrange(new Rect(0, 0, 220, 8));
        progress.UpdateLayout();
        var indicator = Assert.IsType<Border>(progress.Template.FindName("PART_Indicator", progress));
        Assert.InRange(indicator.ActualWidth, 87.9, 88.1);
        owner.Close();
    }

    private static void AssertInputs(ResourceDictionary theme)
    {
        var plain = new TextBox();
        var filter = new TextBox { Tag = "Цена от" };
        filter.SetResourceReference(FrameworkElement.StyleProperty, "FilterField");
        var search = new SearchBox { Hint = "Поиск" };
        var inputs = new[] { plain, filter, search };
        var panel = new StackPanel();
        foreach (var input in inputs)
            panel.Children.Add(input);
        var owner = new Window
        {
            Content = panel,
            FontFamily = Assert.IsType<FontFamily>(Application.Current.FindResource("UiFont")),
            UseLayoutRounding = true,
        };
        panel.Measure(new Size(220, 180));
        panel.Arrange(new Rect(0, 0, 220, 180));
        panel.UpdateLayout();

        Assert.Same(plain.Template, filter.Template);
        Assert.Equal(BrushColor(theme, "LineBrush"), Assert.IsType<SolidColorBrush>(filter.BorderBrush).Color);
        var outline = Assert.IsType<Border>(search.Template.FindName("Outline", search));
        Assert.Equal(Visibility.Collapsed, outline.Visibility);
        Assert.Equal(new Thickness(2), outline.BorderThickness);
        Assert.Equal(BrushColor(theme, "AccentBrush"), Assert.IsType<SolidColorBrush>(outline.BorderBrush).Color);

        foreach (var input in inputs)
        {
            Assert.IsType<ScrollViewer>(input.Template.FindName("PART_ContentHost", input));
            Assert.Equal(40d, input.ActualHeight);
            Assert.Equal(BrushColor(theme, "FieldBrush"), Assert.IsType<SolidColorBrush>(input.Background).Color);
            Assert.Equal(BrushColor(theme, "TextBrush"), Assert.IsType<SolidColorBrush>(input.Foreground).Color);
            Assert.Equal(BrushColor(theme, "TextBrush"), Assert.IsType<SolidColorBrush>(input.CaretBrush).Color);
            Assert.Equal(BrushColor(theme, "AccentBrush"), Assert.IsType<SolidColorBrush>(input.SelectionBrush).Color);
            Assert.Equal(BrushColor(theme, "AccentTextBrush"), Assert.IsType<SolidColorBrush>(input.SelectionTextBrush).Color);
            input.IsEnabled = false;
            Assert.Equal(BrushColor(theme, "MutedBrush"), Assert.IsType<SolidColorBrush>(input.Foreground).Color);
            input.IsEnabled = true;
        }

        foreach (var (input, hint) in new (TextBox, string)[] { (filter, "Цена от"), (search, "Поиск") })
        {
            var placeholder = Assert.IsType<TextBlock>(input.Template.FindName("Placeholder", input));
            Assert.Equal(hint, placeholder.Text);
            Assert.Equal(Visibility.Visible, placeholder.Visibility);
            Assert.Equal(BrushColor(theme, "MutedBrush"), Assert.IsType<SolidColorBrush>(placeholder.Foreground).Color);
            input.Text = "123";
            Assert.Equal(Visibility.Collapsed, placeholder.Visibility);
            input.SelectAll();
            input.SelectedText = "12,5";
            Assert.Equal("12,5", input.Text);
            input.Clear();
            Assert.Equal(Visibility.Visible, placeholder.Visibility);
        }

        owner.Close();
    }

    private static void AssertAnalytics(ResourceDictionary theme)
    {
        var source = new AnalyticsFixture();
        var analytics = new AnalyticsPage { DataContext = new AnalyticsPageModel(source, source, source) };
        var owner = new Window { Content = analytics };
        analytics.RaiseEvent(new RoutedEventArgs(FrameworkElement.LoadedEvent));

        var categories = Assert.IsType<Border>(analytics.FindName("CategoriesCard"));
        var picker = Assert.IsType<ComboBox>(analytics.FindName("PeriodPicker"));
        var categoryPicker = Assert.IsType<ComboBox>(analytics.FindName("CategoryPicker"));
        var emptyTimeline = Assert.IsType<TextBlock>(analytics.FindName("EmptyTimeline"));
        var trend = Assert.IsType<System.Windows.Shapes.Polyline>(analytics.FindName("Trend"));
        var bars = Assert.IsType<ItemsControl>(analytics.FindName("CategoryBars"));
        var total = Assert.IsType<TextBlock>(analytics.FindName("OrderTotal"));
        var message = Assert.IsType<Border>(analytics.FindName("Message"));

        var wide = new Size(800, 560);
        analytics.Measure(wide);
        analytics.Arrange(new Rect(wide));
        analytics.UpdateLayout();
        Assert.Equal(2, Grid.GetColumn(categories));
        Assert.Equal(0, Grid.GetRow(categories));
        Assert.Equal("3", total.Text);
        Assert.Equal(6, trend.Points.Count);
        Assert.Equal(9L, bars.Items.Cast<CategoryBar>().Sum(bar => bar.Quantity));
        Assert.Equal("Все категории", Assert.IsType<CategoryInfo>(categoryPicker.SelectedItem).Name);
        Assert.Contains(FindVisualChildren<TextBlock>(categoryPicker), label => label.Text == "Все категории");
        Assert.Equal(BrushColor(theme, "AccentBrush"), Assert.IsType<SolidColorBrush>(trend.Stroke).Color);

        picker.SelectedIndex = 1;
        var narrow = new Size(510, 420);
        analytics.Measure(narrow);
        analytics.Arrange(new Rect(narrow));
        analytics.UpdateLayout();
        Assert.Equal(0, Grid.GetColumn(categories));
        Assert.Equal(1, Grid.GetRow(categories));
        Assert.Equal("2", total.Text);
        var periodBars = bars.Items.Cast<CategoryBar>().ToArray();
        Assert.Equal(6L, periodBars.Sum(bar => bar.Quantity));
        Assert.Equal(7, trend.Points.Count);
        Assert.True(trend.Points[0].X < trend.Points[^1].X);
        Assert.True(trend.Points[0].Y > trend.Points[^1].Y);
        Assert.Equal(Visibility.Collapsed, message.Visibility);

        var options = categoryPicker.Items.Cast<CategoryInfo>().ToArray();
        categoryPicker.SelectedItem = options.Single(category => category.Name == "Смартфоны");
        Assert.Equal("1", total.Text);
        Assert.Equal(periodBars, bars.Items.Cast<CategoryBar>());
        categoryPicker.SelectedItem = options.Single(category => category.Name == "Мониторы");
        Assert.Equal("2", total.Text);
        categoryPicker.SelectedItem = options.Single(category => category.Name == "Клавиатуры");
        Assert.Equal("0", total.Text);
        Assert.Equal(Visibility.Visible, emptyTimeline.Visibility);
        Assert.Equal(Visibility.Collapsed, message.Visibility);
        categoryPicker.SelectedIndex = 0;
        Assert.Equal(Visibility.Collapsed, emptyTimeline.Visibility);
        Assert.Equal("2", total.Text);

        source.Now = source.Now.AddYears(1);
        picker.SelectedIndex = 2;
        Assert.Equal(Visibility.Visible, message.Visibility);
        picker.SelectedIndex = 0;
        Assert.Equal(Visibility.Collapsed, message.Visibility);
        owner.Close();
    }

    private static void AssertCalendar(ResourceDictionary theme)
    {
        var selected = new DateTime(2026, 12, 14);
        var datePicker = new DatePicker { SelectedDate = selected };
        var owner = new Window { Content = datePicker };
        datePicker.Measure(new Size(160, 40));
        datePicker.Arrange(new Rect(0, 0, 160, 40));
        Assert.Equal(40d, datePicker.ActualHeight);
        var editor = Assert.IsType<DatePickerTextBox>(datePicker.Template.FindName("PART_TextBox", datePicker));
        Assert.Equal(BrushColor(theme, "TextBrush"), Assert.IsType<SolidColorBrush>(editor.Foreground).Color);
        Assert.IsType<ContentControl>(editor.Template.FindName("PART_Watermark", editor));
        var popup = Assert.IsType<Popup>(datePicker.Template.FindName("PART_Popup", datePicker));
        var calendar = Assert.IsType<Calendar>(popup.Child);
        Assert.Equal(selected, calendar.SelectedDate);
        calendar.Measure(new Size(320, 320));
        var item = Assert.IsType<CalendarItem>(calendar.Template.FindName("PART_CalendarItem", calendar));
        item.ApplyTemplate();
        var month = Assert.IsType<Grid>(item.Template.FindName("PART_MonthView", item));
        Assert.Equal(42, month.Children.OfType<CalendarDayButton>().Count());
        var next = Assert.IsType<GlyphButton>(item.Template.FindName("PART_NextButton", item));
        var current = calendar.DisplayDate;
        next.RaiseEvent(new RoutedEventArgs(Button.ClickEvent));
        Assert.True(calendar.DisplayDate > current);
        Assert.Equal(selected, datePicker.SelectedDate);
        owner.Close();
    }

    private static IEnumerable<T> FindVisualChildren<T>(DependencyObject element) where T : DependencyObject
    {
        for (var index = 0; index < VisualTreeHelper.GetChildrenCount(element); index++)
        {
            var child = VisualTreeHelper.GetChild(element, index);
            if (child is T match)
                yield return match;
            foreach (var descendant in FindVisualChildren<T>(child))
                yield return descendant;
        }
    }

    private static void AssertContrast(ResourceDictionary theme)
    {
        foreach (var (foreground, background, minimum) in new (string, string, double)[]
        {
            ("TextBrush", "SurfaceBrush", 4.5), ("TextBrush", "FieldBrush", 4.5),
            ("MutedBrush", "CanvasBrush", 4.5), ("MutedBrush", "FieldBrush", 4.5),
            ("AccentBrush", "FieldBrush", 3), ("ErrorBrush", "FieldBrush", 3),
            ("AccentTextBrush", "AccentBrush", 4.5), ("AccentBrush", "SelectionBrush", 4.5),
            ("DangerTextBrush", "ErrorBrush", 4.5), ("ScrollThumbBrush", "ScrollTrackBrush", 3),
        })
        {
            var a = Luminance(BrushColor(theme, foreground));
            var b = Luminance(BrushColor(theme, background));
            var ratio = (Math.Max(a, b) + 0.05) / (Math.Min(a, b) + 0.05);
            Assert.True(ratio >= minimum, $"{foreground} / {background}: {ratio:F2} < {minimum:F1}");
        }

        static double Luminance(Color color) => 0.2126 * Channel(color.R) + 0.7152 * Channel(color.G) + 0.0722 * Channel(color.B);
        static double Channel(byte component)
        {
            var normalized = component / 255.0;
            return normalized <= 0.04045 ? normalized / 12.92 : Math.Pow((normalized + 0.055) / 1.055, 2.4);
        }
    }

    private static Color BrushColor(ResourceDictionary theme, string key) => Assert.IsType<SolidColorBrush>(theme[key]).Color;

    private static void AssertShellLayout()
    {
        using var services = App.AddDesktopUi(new ServiceCollection().AddStore())
            .BuildServiceProvider(new ServiceProviderOptions { ValidateOnBuild = true, ValidateScopes = true });
        var shell = new MainWindow(services, App.Modules, services.GetRequiredService<ISettingsService>());
        var root = Assert.IsType<Grid>(shell.Content);
        var navigation = Assert.IsType<ListBox>(shell.FindName("Navigation"));
        var page = Assert.IsType<ContentControl>(shell.FindName("PageContent"));
        Assert.Equal(8, navigation.Items.Count);
        foreach (var size in new[] { new Size(860, 540), new Size(1120, 720) })
        for (var index = 0; index < navigation.Items.Count; index++)
        {
            navigation.SelectedIndex = index;
            root.Measure(size);
            root.Arrange(new Rect(size));
            root.UpdateLayout();
            Assert.NotNull(page.Content);
            Assert.True(page.ActualWidth > 0 && page.ActualHeight > 0);
            Assert.InRange(page.ActualWidth, 1, size.Width);
            Assert.InRange(page.ActualHeight, 1, size.Height);
        }
        shell.Close();
    }

    private sealed class AnalyticsFixture : IClock, IOrdersQuery, IProductsQuery
    {
        private static readonly DateTimeOffset Anchor = new(2026, 12, 7, 12, 0, 0, TimeSpan.Zero);
        private static readonly Guid Monitors = Guid.NewGuid();
        private readonly ProductInfo _monitor = Product("Мониторы", Monitors);
        private readonly ProductInfo _secondMonitor = Product("Мониторы", Monitors);
        private readonly ProductInfo _phone = Product("Смартфоны", Guid.NewGuid());
        private readonly ProductInfo _keyboard = Product("Клавиатуры", Guid.NewGuid());
        public DateTimeOffset Now { get; set; } = Anchor;

        Task<IReadOnlyList<OrderInfo>> IOrdersQuery.ListAsync(CancellationToken token)
            => Task.FromResult<IReadOnlyList<OrderInfo>>(
                [Order(0, "New", Line(_monitor, 1), Line(_secondMonitor, 1), Line(_phone, 2)),
                 Order(-2, "Fulfilled", Line(_monitor, 2)),
                 Order(-145, "Confirmed", Line(_phone, 3)),
                 Order(-1, "Cancelled", Line(_keyboard, 100))]);

        Task<IReadOnlyList<ProductInfo>> IProductsQuery.ListAsync(CancellationToken token)
            => Task.FromResult<IReadOnlyList<ProductInfo>>([_monitor, _secondMonitor, _phone, _keyboard]);

        private static ProductInfo Product(string category, Guid categoryId)
            => new(ProductId.New(), category, new ProductInput("A", "A", "", "", categoryId, 10, Currency.Rub, 0, 1, default));

        private static OrderItemInfo Line(ProductInfo product, int quantity) => new(product.Id, quantity, product.Price);

        private static OrderInfo Order(int offset, string status, params OrderItemInfo[] lines)
            => new(Guid.NewGuid(), "", CustomerId.New(), Anchor.AddDays(offset), status, lines);
    }

    private sealed class MemoryCustomers(params CustomerDetails[] entries) : ICustomerRepository
    {
        public Task<IReadOnlyList<CustomerDetails>> ListAsync(CancellationToken cancellationToken)
            => Task.FromResult<IReadOnlyList<CustomerDetails>>(entries);

        public Task<CustomerDetails?> FindAsync(CustomerId id, CancellationToken cancellationToken)
            => Task.FromResult(entries.FirstOrDefault(customer => customer.Id == id));

        public Task<bool> SaveAsync(Customer customer, bool isNew, CancellationToken cancellationToken)
        {
            var index = Array.FindIndex(entries, entry => entry.Id == customer.Id);
            entries[index] = new CustomerDetails(customer.Id, customer.Name, customer.Email, customer.Phone);
            return Task.FromResult(true);
        }

        public Task<Result> DeleteAsync(CustomerId id, CancellationToken cancellationToken)
            => throw new NotSupportedException();
    }
}
