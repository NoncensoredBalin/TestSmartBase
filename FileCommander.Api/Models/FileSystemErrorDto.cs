namespace FileCommander.Api.Models;

/// <summary>
/// Описание ошибки файловой операции.
/// </summary>
public sealed class FileSystemErrorDto
{
    /// <summary>
    /// Машиночитаемый код ошибки.
    /// </summary>
    public string Code { get; init; } = string.Empty;

    /// <summary>
    /// Человекочитаемое сообщение.
    /// </summary>
    public string Message { get; init; } = string.Empty;
}

