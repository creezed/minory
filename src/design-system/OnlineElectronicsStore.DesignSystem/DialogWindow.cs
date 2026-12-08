using System.Windows;
using System.Windows.Controls;
using System.Windows.Documents;
using System.Windows.Media;
using System.Windows.Media.Animation;

namespace OnlineElectronicsStore.DesignSystem;

public class DialogWindow : Window
{
    public DialogWindow()
    {
        WindowStyle = WindowStyle.None;
        AllowsTransparency = true;
        ResizeMode = ResizeMode.NoResize;
        ShowInTaskbar = false;
        WindowStartupLocation = WindowStartupLocation.CenterOwner;
        SetResourceReference(StyleProperty, typeof(DialogWindow));
    }

    public bool? ShowOver(Window? owner)
    {
        if (owner is null)
        {
            WindowStartupLocation = WindowStartupLocation.CenterScreen;
            return ShowDialog();
        }

        Owner = owner;
        if (owner.Content is not UIElement surface || AdornerLayer.GetAdornerLayer(surface) is not { } layer)
            return ShowDialog();

        var backdrop = new DialogBackdrop(surface, (Brush)FindResource("DialogScrimBrush")) { IsHitTestVisible = false };
        layer.Add(backdrop);
        if (SystemParameters.ClientAreaAnimation)
            backdrop.BeginAnimation(OpacityProperty,
                new DoubleAnimation(0, 1, TimeSpan.FromMilliseconds(160)) { FillBehavior = FillBehavior.Stop });

        try { return ShowDialog(); }
        finally { layer.Remove(backdrop); }
    }

    public static bool ConfirmRemoval(Window? owner, string title, string message)
        => ShowPrompt(owner, title, message, confirmRemoval: true) == true;

    public static void ShowMessage(Window? owner, string title, string message)
        => ShowPrompt(owner, title, message, confirmRemoval: false);

    protected override void OnContentRendered(EventArgs e)
    {
        base.OnContentRendered(e);
        if (SystemParameters.ClientAreaAnimation && Template?.FindName("DialogFrame", this) is UIElement frame)
            frame.BeginAnimation(OpacityProperty,
                new DoubleAnimation(0.65, 1, TimeSpan.FromMilliseconds(180)) { FillBehavior = FillBehavior.Stop });
    }

    private static bool? ShowPrompt(Window? owner, string title, string message, bool confirmRemoval)
    {
        var dialog = new DialogWindow { Title = title, Width = 480, SizeToContent = SizeToContent.Height };
        var body = new StackPanel();
        body.Children.Add(new TextBlock { Text = message, TextWrapping = TextWrapping.Wrap });

        var buttons = new StackPanel { Orientation = Orientation.Horizontal, HorizontalAlignment = HorizontalAlignment.Right,
            Margin = new Thickness(0, 16, 0, 0) };
        if (confirmRemoval)
        {
            var cancel = new Button { Content = "Отмена", IsCancel = true, IsDefault = true, Margin = new Thickness(0, 0, 12, 0) };
            cancel.SetResourceReference(StyleProperty, "FieldButton");
            buttons.Children.Add(cancel);
            dialog.Loaded += (_, _) => cancel.Focus();
        }

        var confirm = new Button { Content = confirmRemoval ? "Удалить" : "Закрыть",
            IsDefault = !confirmRemoval, IsCancel = !confirmRemoval };
        confirm.SetResourceReference(StyleProperty, confirmRemoval ? "DangerButton" : "PrimaryButton");
        confirm.Click += (_, _) => dialog.DialogResult = true;
        buttons.Children.Add(confirm);
        body.Children.Add(buttons);
        dialog.Content = body;
        return dialog.ShowOver(owner);
    }

    private sealed class DialogBackdrop(UIElement element, Brush brush) : Adorner(element)
    {
        protected override void OnRender(DrawingContext drawingContext)
            => drawingContext.DrawRectangle(brush, null, new Rect(AdornedElement.RenderSize));
    }
}
