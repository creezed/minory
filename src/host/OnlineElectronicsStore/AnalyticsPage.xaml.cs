using System.Globalization;
using System.Windows;
using System.Windows.Automation;
using System.Windows.Controls;
using System.Windows.Media;
using OnlineElectronicsStore.Catalog.Application.Contracts;

namespace OnlineElectronicsStore;

public partial class AnalyticsPage : UserControl
{
    private static readonly CultureInfo Russian = CultureInfo.GetCultureInfo("ru-RU");
    private OrderBucket[] _timeline = [];
    private double _scale = 2;

    public AnalyticsPage()
    {
        InitializeComponent();
        PeriodPicker.ItemsSource = AnalyticsPageModel.Periods;
        PeriodPicker.SelectedIndex = 0;
    }

    private async void Load(object sender, RoutedEventArgs e)
    {
        var model = (AnalyticsPageModel)DataContext;
        PeriodPicker.IsEnabled = false;
        CategoryPicker.IsEnabled = false;
        try
        {
            await model.LoadAsync();
            CategoryPicker.ItemsSource = model.Categories;
            CategoryPicker.SelectedIndex = 0;
            CategoryPicker.IsEnabled = model.Categories.Count > 1;
            PeriodPicker.IsEnabled = true;
            UpdateCharts();
        }
        catch
        {
            Charts.Visibility = Visibility.Collapsed;
            Message.Visibility = Visibility.Visible;
            MessageText.Text = "Не удалось загрузить аналитику.";
            throw;
        }
    }

    private void FiltersChanged(object sender, SelectionChangedEventArgs e)
    {
        if (PeriodPicker.IsEnabled)
            UpdateCharts();
    }

    private void UpdateCharts()
    {
        var model = (AnalyticsPageModel)DataContext;
        var data = model.ForPeriod((AnalyticsPeriod)PeriodPicker.SelectedItem, CategoryPicker.SelectedItem as CategoryInfo);
        _timeline = data.Timeline;
        CategoryBars.ItemsSource = data.Categories;
        var empty = _timeline.Length == 0;
        Charts.Visibility = empty ? Visibility.Collapsed : Visibility.Visible;
        Message.Visibility = empty ? Visibility.Visible : Visibility.Collapsed;
        if (empty)
        {
            MessageText.Text = "За выбранный период заказов нет.";
            return;
        }

        var total = _timeline.Sum(point => point.Count);
        TimelinePlot.Visibility = total == 0 ? Visibility.Collapsed : Visibility.Visible;
        EmptyTimeline.Visibility = total == 0 ? Visibility.Visible : Visibility.Collapsed;
        OrderTotal.Text = total.ToString("N0", Russian);
        AutomationProperties.SetName(OrderTotal, $"Всего заказов за период: {OrderTotal.Text}");
        if (total == 0)
            return;

        _scale = 2 * Math.Max(1, Math.Ceiling(_timeline.Max(point => point.Count) / 2.0));
        TopValue.Text = _scale.ToString("N0", Russian);
        MiddleValue.Text = (_scale / 2).ToString("N0", Russian);
        var format = data.Monthly ? "MMM yy" : "dd.MM";
        FirstDate.Text = _timeline.Length > 1 ? _timeline[0].Start.ToString(format, Russian) : "";
        MiddleDate.Text = _timeline.Length == 1 || _timeline.Length % 2 == 1
            ? _timeline[_timeline.Length / 2].Start.ToString(format, Russian) : "";
        LastDate.Text = _timeline.Length > 1 ? _timeline[^1].Start.ToString(format, Russian) : "";
        DrawPlot();
    }

    private void ResizeCharts(object sender, SizeChangedEventArgs e)
    {
        var sideBySide = e.NewSize.Width >= 720;
        Grid.SetColumnSpan(TimelineCard, sideBySide ? 1 : 3);
        Grid.SetColumnSpan(CategoriesCard, sideBySide ? 1 : 3);
        Grid.SetColumn(CategoriesCard, sideBySide ? 2 : 0);
        Grid.SetRow(CategoriesCard, sideBySide ? 0 : 1);
        CategoriesCard.Margin = sideBySide ? new Thickness(0) : new Thickness(0, 16, 0, 0);
    }

    private void ResizePlot(object sender, SizeChangedEventArgs e) => DrawPlot();

    private void DrawPlot()
    {
        if (_timeline.Length == 0)
            return;

        var points = new PointCollection(_timeline.Length);
        for (var index = 0; index < _timeline.Length; index++)
        {
            var x = _timeline.Length == 1 ? Plot.ActualWidth / 2 : Plot.ActualWidth * index / (_timeline.Length - 1);
            var y = Plot.ActualHeight * (1 - _timeline[index].Count / _scale);
            points.Add(new Point(x, y));
        }
        Trend.Points = points;
        SinglePoint.Visibility = points.Count == 1 ? Visibility.Visible : Visibility.Collapsed;
        if (points.Count == 1)
        {
            Canvas.SetLeft(SinglePoint, points[0].X - SinglePoint.Width / 2);
            Canvas.SetTop(SinglePoint, points[0].Y - SinglePoint.Height / 2);
        }
    }
}
