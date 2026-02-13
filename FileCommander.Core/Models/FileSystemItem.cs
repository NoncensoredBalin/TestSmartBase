namespace FileCommander.Core.Models;

/// <summary>
/// Описывает файл или директорию в файловой системе.
/// </summary>
public sealed class FileSystemItem
{
    /// <summary>
    /// Имя файла или директории без пути.
    /// </summary>
    public string Name { get; }

    /// <summary>
    /// Полный путь до элемента.
    /// </summary>
    public string FullPath { get; }

    /// <summary>
    /// Признак того, что элемент является директорией.
    /// </summary>
    public bool IsDirectory { get; }

    /// <summary>
    /// Размер в байтах. Для директорий может быть не задан.
    /// </summary>
    public long? SizeBytes { get; }

    /// <summary>
    /// Дата и время последнего изменения.
    /// </summary>
    public DateTime LastWriteTime { get; }

    /// <summary>
    /// Создает новый экземпляр <see cref="FileSystemItem"/>.
    /// </summary>
    /// <param name="name">Имя файла или директории.</param>
    /// <param name="fullPath">Полный путь до элемента.</param>
    /// <param name="isDirectory">Признак того, что элемент является директорией.</param>
    /// <param name="sizeBytes">Размер элемента в байтах.</param>
    /// <param name="lastWriteTime">Дата и время последнего изменения.</param>
    public FileSystemItem(string name, string fullPath, bool isDirectory, long? sizeBytes, DateTime lastWriteTime)
    {
        Name = name;
        FullPath = fullPath;
        IsDirectory = isDirectory;
        SizeBytes = sizeBytes;
        LastWriteTime = lastWriteTime;
    }
}

