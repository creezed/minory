namespace OnlineElectronicsStore.BuildingBlocks.Domain;

/// <summary>Проверки аргументов и состояния: падают ArgumentException/InvalidOperationException.</summary>
public static class Guard
{
    public static T NotNull<T>(T? value, [System.Runtime.CompilerServices.CallerArgumentExpression(nameof(value))] string? name = null)
        where T : class
        => value ?? throw new ArgumentNullException(name);

    public static string NotNullOrWhiteSpace(string? value, [System.Runtime.CompilerServices.CallerArgumentExpression(nameof(value))] string? name = null)
        => string.IsNullOrWhiteSpace(value)
            ? throw new ArgumentException("Значение не может быть пустым.", name)
            : value!;

    public static void NotNegative(decimal value, [System.Runtime.CompilerServices.CallerArgumentExpression(nameof(value))] string? name = null)
    {
        if (value < 0) throw new ArgumentOutOfRangeException(name, "Значение не может быть отрицательным.");
    }

    public static void NotNegative(int value, [System.Runtime.CompilerServices.CallerArgumentExpression(nameof(value))] string? name = null)
    {
        if (value < 0) throw new ArgumentOutOfRangeException(name, "Значение не может быть отрицательным.");
    }

    public static void InRangeInclusive(decimal value, decimal min, decimal max,
        [System.Runtime.CompilerServices.CallerArgumentExpression(nameof(value))] string? name = null)
    {
        if (value < min || value > max) throw new ArgumentOutOfRangeException(name, $"Значение должно быть в диапазоне от {min} до {max}.");
    }
}
