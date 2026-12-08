using System.ComponentModel;
using System.Windows.Data;
using CommunityToolkit.Mvvm.ComponentModel;
using OnlineElectronicsStore.BuildingBlocks.Domain;
using OnlineElectronicsStore.Customers.Application;
using OnlineElectronicsStore.Customers.Application.Contracts;
using OnlineElectronicsStore.Platform;
using OnlineElectronicsStore.SharedKernel;

namespace OnlineElectronicsStore.Customers.UI;

internal sealed partial class CustomersPageModel : ObservableObject, ISearchablePage
{
    private readonly List<CustomerDetails> _rows = [];
    private readonly ICustomersQuery _query;

    public CustomersPageModel(ICustomersQuery query, CustomerService editor)
    {
        _query = query;
        Editor = editor;
        Customers = CollectionViewSource.GetDefaultView(_rows);
        Customers.Filter = item => item is CustomerDetails customer && Matches(customer);
    }

    public ICollectionView Customers { get; }

    [ObservableProperty]
    public partial CustomerDetails? Selected { get; set; }

    [ObservableProperty]
    public partial string? Search { get; set; }

    [ObservableProperty]
    public partial int VisibleCount { get; private set; }

    [ObservableProperty]
    public partial bool IsBusy { get; private set; }

    public string EmptyMessage => string.IsNullOrWhiteSpace(Search)
        ? "Покупателей пока нет."
        : "Ничего не найдено. Очистите поиск.";

    internal CustomerService Editor { get; }

    internal async Task LoadAsync()
    {
        if (IsBusy)
            return;

        IsBusy = true;
        try
        {
            await ReloadAsync(Selected?.Id);
        }
        finally
        {
            IsBusy = false;
        }
    }

    internal async Task<Result> DeleteAsync(CustomerId id)
    {
        IsBusy = true;
        try
        {
            var result = await Editor.DeleteAsync(id);
            await ReloadAsync(null);
            return result;
        }
        finally
        {
            IsBusy = false;
        }
    }

    internal async Task ApplySavedCustomerAsync(CustomerId id, bool isNew)
    {
        IsBusy = true;
        try
        {
            var saved = await _query.FindAsync(id);
            if (saved is null)
            {
                await ReloadAsync(Selected?.Id);
                return;
            }

            var index = _rows.FindIndex(customer => customer.Id == id);
            if (index < 0)
                _rows.Add(saved);
            else
                _rows[index] = saved;

            if (isNew && !Matches(saved))
                Search = string.Empty;
            else
                Customers.Refresh();

            UpdateSelection(id);
        }
        finally
        {
            IsBusy = false;
        }
    }

    private async Task ReloadAsync(CustomerId? select)
    {
        var rows = await _query.ListAsync();
        _rows.Clear();
        _rows.AddRange(rows);
        Customers.Refresh();
        UpdateSelection(select);
    }

    partial void OnSearchChanged(string? value)
    {
        OnPropertyChanged(nameof(EmptyMessage));
        var previousId = Selected?.Id;
        Customers.Refresh();
        UpdateSelection(previousId);
    }

    private void UpdateSelection(CustomerId? previousId)
    {
        var visible = Customers.Cast<CustomerDetails>().ToArray();
        VisibleCount = visible.Length;
        Selected = visible.FirstOrDefault(customer => customer.Id == previousId) ?? visible.FirstOrDefault();
    }

    private bool Matches(CustomerDetails customer)
    {
        var term = Search?.Trim() ?? string.Empty;
        return customer.Name.Contains(term, StringComparison.CurrentCultureIgnoreCase)
            || customer.Email.Contains(term, StringComparison.OrdinalIgnoreCase)
            || customer.Phone.Contains(term, StringComparison.OrdinalIgnoreCase);
    }
}
