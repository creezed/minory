using System.IO;
using System.Net.Http;
using System.Text.Json;
using System.Windows;
using Microsoft.Win32;
using OnlineElectronicsStore.Platform;

namespace OnlineElectronicsStore.Catalog.UI;

public partial class CatalogPage
{
    private const string DataFilters = "CSV (*.csv)|*.csv|JSON (*.json)|*.json";

    private async void Import(object sender, RoutedEventArgs e)
    {
        var dialog = new OpenFileDialog { Filter = DataFilters };
        if (dialog.ShowDialog(Window.GetWindow(this)) == true)
            await ImportPathAsync(dialog.FileName);
    }

    private async void DropFile(object sender, DragEventArgs e)
    {
        if (e.Data.GetData(DataFormats.FileDrop) is string[] { Length: 1 } paths &&
            Path.GetExtension(paths[0]).ToLowerInvariant() is ".csv" or ".json")
        {
            e.Handled = true;
            await ImportPathAsync(paths[0]);
        }
    }

    private Task ImportPathAsync(string path)
        => RunAsync(async (model, progress, token) =>
            (await model.Transfer.ImportAsync(path, progress, token)).Message, refresh: true);

    private async void Scrape(object sender, RoutedEventArgs e)
        => await RunAsync(async (model, progress, token) => (await model.Transfer.ScrapeAsync(progress, token)).Message, refresh: true);

    private async void Export(object sender, RoutedEventArgs e)
    {
        var dialog = new SaveFileDialog { Filter = DataFilters, FileName = "catalog", AddExtension = true,
            InitialDirectory = Model.ExportFolder };
        if (dialog.ShowDialog(Window.GetWindow(this)) != true)
            return;
        var rows = Model.VisibleRows.Select(row => row.Product).ToArray();
        await RunAsync(async (model, _, token) =>
        {
            await model.Transfer.ExportAsync(dialog.FileName, rows, token);
            return $"Экспортировано {rows.Length}.";
        });
    }

    private async void Excel(object sender, RoutedEventArgs e)
    {
        var dialog = new SaveFileDialog { Filter = "Excel (*.xlsx)|*.xlsx", FileName = "catalog.xlsx", AddExtension = true,
            InitialDirectory = Model.ExportFolder };
        if (dialog.ShowDialog(Window.GetWindow(this)) != true)
            return;
        var report = Model.CreateReport();
        await RunAsync(async (model, _, token) =>
        {
            await model.Reports.WriteAsync(dialog.FileName, report, token);
            return $"В отчёте {report.Rows.Count} товаров.";
        });
    }

    private void Cancel(object sender, RoutedEventArgs e) => Model.Operation?.Cancel();

    private async Task RunAsync(Func<CatalogPageModel, IProgress<OperationProgress>, CancellationToken, Task<string>> work, bool refresh = false)
    {
        var model = Model;
        if (model.IsBusy)
            return;
        using var cancellation = new CancellationTokenSource();
        model.Operation = cancellation;
        model.Progress = OperationProgress.Indeterminate("Подготовка");
        var progress = new Progress<OperationProgress>(value =>
        {
            if (ReferenceEquals(model.Operation, cancellation))
                model.Progress = value;
        });

        try
        {
            model.OperationMessage = await work(model, progress, cancellation.Token);
            if (refresh)
                await model.LoadAsync();
        }
        catch (OperationCanceledException) when (cancellation.IsCancellationRequested)
        {
            model.OperationMessage = "Отменено.";
        }
        catch (Exception exception) when (exception is HttpRequestException or TaskCanceledException or JsonException or IOException
            or InvalidDataException or UnauthorizedAccessException)
        {
            await Task.Run(() => model.Logger.Error("Ошибка операции каталога.", exception));
            model.OperationMessage = exception switch
            {
                InvalidDataException => exception.Message,
                JsonException => "Некорректный JSON.",
                HttpRequestException or TaskCanceledException => "Учебный сайт недоступен. Проверьте подключение.",
                _ => "Не удалось открыть или сохранить файл.",
            };
        }
        finally
        {
            model.Operation = null;
        }
    }
}
