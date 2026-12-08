using ClosedXML.Excel;

namespace OnlineElectronicsStore.Platform.Infrastructure.Files;

internal sealed class ExcelReport(IClock clock) : ITableReport
{
    public Task WriteAsync(string file, TableReport report, CancellationToken token)
        => Task.Run(() =>
        {
            using var book = new XLWorkbook();
            var sheet = book.Worksheets.Add("Отчёт");
            sheet.Cell(1, 1).Value = report.Title;
            sheet.Cell(1, 1).Style.Font.Bold = true;
            sheet.Cell(2, 1).Value = clock.Now.LocalDateTime;
            sheet.Cell(2, 1).Style.DateFormat.Format = "dd.mm.yyyy hh:mm";
            sheet.Cell(3, 1).Value = report.Filter;
            for (var c = 0; c < report.Columns.Length; c++)
                sheet.Cell(5, c + 1).Value = report.Columns[c];
            sheet.Range(5, 1, 5, report.Columns.Length).Style.Font.Bold = true;
            for (var r = 0; r < report.Rows.Count; r++)
            {
                token.ThrowIfCancellationRequested();
                for (var c = 0; c < report.Rows[r].Length; c++)
                    sheet.Cell(r + 6, c + 1).Value = report.Rows[r][c] switch
                    {
                        decimal value => value,
                        int value => value,
                        _ => report.Rows[r][c]?.ToString() ?? "",
                    };
            }
            sheet.Cell(report.Rows.Count + 7, 1).Value = report.Summary;
            sheet.Columns(1, report.Columns.Length).AdjustToContents(1, 45);
            var stage = $"{file}.{Guid.NewGuid():N}.tmp";
            try
            {
                using (var stream = File.Create(stage))
                    book.SaveAs(stream);
                token.ThrowIfCancellationRequested();
                File.Move(stage, file, overwrite: true);
            }
            finally { File.Delete(stage); }
        }, token);
}
