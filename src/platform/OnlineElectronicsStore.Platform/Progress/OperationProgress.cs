namespace OnlineElectronicsStore.Platform;

/// <summary>Снимок хода длительной операции: процент, число обработанных записей и текст для строки состояния.</summary>
public sealed record OperationProgress(double? Percent, string Message, long Processed, long Total)
{
    public static OperationProgress Indeterminate(string message) => new(null, message, 0, 0);

    public static OperationProgress Step(long processed, long total, string message)
        => new(total > 0 ? 100.0 * processed / total : null, message, processed, total);
}
