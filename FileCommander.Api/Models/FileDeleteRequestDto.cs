namespace FileCommander.Api.Models;

/// <summary>
/// Запрос на удаление элементов файловой системы.
/// </summary>
public sealed class FileDeleteRequestDto
{
    /// <summary>
    /// Пути к удаляемым элементам.
    /// </summary>
    public IReadOnlyCollection<string> Paths { get; init; } = Array.Empty<string>();

    /// <summary>
    /// Признак рекурсивного удаления для директорий.
    /// </summary>
    public bool Recursive { get; init; }
}

