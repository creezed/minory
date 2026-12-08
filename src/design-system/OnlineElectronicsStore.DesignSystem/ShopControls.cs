using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;
using OnlineElectronicsStore.Platform;

namespace OnlineElectronicsStore.DesignSystem;

public sealed class SearchBox : TextBox
{
    public static readonly DependencyProperty HintProperty = DependencyProperty.Register(
        nameof(Hint), typeof(string), typeof(SearchBox),
        new PropertyMetadata(""));

    public static readonly RoutedEvent SearchSubmittedEvent = EventManager.RegisterRoutedEvent(
        nameof(SearchSubmitted), RoutingStrategy.Bubble, typeof(RoutedEventHandler), typeof(SearchBox));

    public string Hint { get => (string)GetValue(HintProperty); set => SetValue(HintProperty, value); }

    public event RoutedEventHandler SearchSubmitted
    {
        add => AddHandler(SearchSubmittedEvent, value);
        remove => RemoveHandler(SearchSubmittedEvent, value);
    }

    protected override void OnPreviewKeyDown(KeyEventArgs e)
    {
        base.OnPreviewKeyDown(e);
        if (e.Key == Key.Enter)
        {
            e.Handled = true;
            RaiseEvent(new RoutedEventArgs(SearchSubmittedEvent));
        }
    }
}

public sealed class GlyphButton : Button
{
    public static readonly DependencyProperty GlyphProperty = DependencyProperty.Register(
        nameof(Glyph), typeof(Geometry), typeof(GlyphButton),
        new PropertyMetadata(null, (button, args) => button.SetCurrentValue(TagProperty, args.NewValue)));

    public Geometry? Glyph { get => (Geometry?)GetValue(GlyphProperty); set => SetValue(GlyphProperty, value); }
}

public sealed class MetricTile : Control
{
    public static readonly DependencyProperty LabelProperty = DependencyProperty.Register(
        nameof(Label), typeof(string), typeof(MetricTile), new PropertyMetadata(""));
    public static readonly DependencyProperty ValueProperty = DependencyProperty.Register(
        nameof(Value), typeof(int), typeof(MetricTile), new PropertyMetadata(0));

    public string Label { get => (string)GetValue(LabelProperty); set => SetValue(LabelProperty, value); }
    public int Value { get => (int)GetValue(ValueProperty); set => SetValue(ValueProperty, value); }
}

public sealed class StatusBadge : Control
{
    public static readonly DependencyProperty TextProperty = DependencyProperty.Register(
        nameof(Text), typeof(string), typeof(StatusBadge), new PropertyMetadata(""));

    public string Text { get => (string)GetValue(TextProperty); set => SetValue(TextProperty, value); }
}

public sealed class OperationIndicator : Control
{
    public static readonly DependencyProperty ProgressProperty = DependencyProperty.Register(
        nameof(Progress), typeof(OperationProgress), typeof(OperationIndicator),
        new PropertyMetadata(null, (control, _) =>
        {
            var indicator = (OperationIndicator)control;
            indicator.SetValue(TextPropertyKey, indicator.Progress is { Total: > 0 } progress
                ? $"{progress.Message} · {progress.Processed} из {progress.Total}" : indicator.Progress?.Message ?? "");
        }));

    private static readonly DependencyPropertyKey TextPropertyKey = DependencyProperty.RegisterReadOnly(
        nameof(Text), typeof(string), typeof(OperationIndicator), new PropertyMetadata(""));
    public static readonly DependencyProperty TextProperty = TextPropertyKey.DependencyProperty;

    public OperationProgress? Progress
    {
        get => (OperationProgress?)GetValue(ProgressProperty);
        set => SetValue(ProgressProperty, value);
    }

    public string Text => (string)GetValue(TextProperty);
}
