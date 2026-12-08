namespace OnlineElectronicsStore.Platform;

public sealed record TableReport(string Title, string Filter, string[] Columns, IReadOnlyList<object[]> Rows, string Summary);

public interface ITableReport
{
    Task WriteAsync(string file, TableReport report, CancellationToken token);
}
