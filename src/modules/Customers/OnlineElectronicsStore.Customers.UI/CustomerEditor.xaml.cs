using System.Windows;
using OnlineElectronicsStore.Customers.Application;
using OnlineElectronicsStore.Customers.Application.Contracts;
using OnlineElectronicsStore.DesignSystem;
using OnlineElectronicsStore.SharedKernel;

namespace OnlineElectronicsStore.Customers.UI;

public partial class CustomerEditor : DialogWindow
{
    private readonly CustomerService _editor;
    private readonly CustomerId? _id;
    private bool _saving;

    internal CustomerEditor(CustomerService editor, CustomerDetails? customer)
    {
        _editor = editor;
        _id = customer?.Id;
        InitializeComponent();
        Title = customer is null ? "Новый покупатель" : "Изменить покупателя";
        NameField.Text = customer?.Name ?? string.Empty;
        EmailField.Text = customer?.Email ?? string.Empty;
        PhoneField.Text = customer?.Phone ?? string.Empty;
        Closing += (_, args) => args.Cancel = _saving;
    }

    internal CustomerId? SavedId { get; private set; }

    protected override void OnContentRendered(EventArgs e)
    {
        base.OnContentRendered(e);
        if (NameField.Focus() && _id is not null)
            NameField.SelectAll();
    }

    private async void Save(object sender, RoutedEventArgs e)
    {
        _saving = true;
        Form.IsEnabled = false;
        ValidationMessage.Text = string.Empty;
        try
        {
            var result = await _editor.SaveAsync(_id, NameField.Text, EmailField.Text, PhoneField.Text);
            if (result.IsFailure)
                ValidationMessage.Text = result.Error!.Message;
            else
                SavedId = result.Value;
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
