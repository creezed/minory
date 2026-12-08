namespace OnlineElectronicsStore.BuildingBlocks.Domain;

/// <summary>Ошибка домена или сценария: машиночитаемый код и текст для пользователя.</summary>
public sealed record Error(string Code, string Message)
{
    public static Error Validation(string message) => new("validation", message);
    public static Error NotFound(string message) => new("not_found", message);
    public static Error Conflict(string message) => new("conflict", message);
    public static Error Unexpected(string message) => new("unexpected", message);
}
