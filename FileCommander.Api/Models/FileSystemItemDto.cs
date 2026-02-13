namespace FileCommander.Api.Models;

/// <summary>
/// DTO для элемента файловой системы.
/// </summary>
public sealed class FileSystemItemDto
{
    /// <summary>
    /// Имя файла или директории без пути.
    /// </summary>
    public string Name { get; init; } = string.Empty;

    /// <summary>
    /// Полный путь до элемента.
    /// </summary>
    public string FullPath { get; init; } = string.Empty;

    /// <summary>
    /// Признак того, что элемент является директорией.
    /// </summary>
    public bool IsDirectory { get; init; }

    /// <summary>
    /// Размер в байтах.
    /// </summary>
    public long? SizeBytes { get; init; }

    /// <summary>
    /// Размер в человеко-понятном виде.
    /// </summary>
    public string SizeHuman { get; init; } = string.Empty;

    /// <summary>
    /// Дата изменения в формате dd.MM.yyyy HH:mm:ss.
    /// </summary>
    public string LastWriteTime { get; init; } = string.Empty;
}

