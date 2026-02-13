namespace FileCommander.Api.Models;

/// <summary>
/// Запрос на копирование или перемещение элементов.
/// </summary>
public sealed class FileOperationRequestDto
{
    /// <summary>
    /// Пути к исходным элементам.
    /// </summary>
    public IReadOnlyCollection<string> SourcePaths { get; init; } = Array.Empty<string>();

    /// <summary>
    /// Целевая директория.
    /// </summary>
    public string TargetDirectory { get; init; } = string.Empty;
}

