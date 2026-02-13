using FileCommander.Core.Models;

namespace FileCommander.Core.Abstractions;

/// <summary>
/// Предоставляет операции просмотра файловой системы.
/// </summary>
public interface IFileBrowserService
{
    /// <summary>
    /// Возвращает список доступных дисков.
    /// </summary>
    /// <returns>Последовательность корневых путей дисков.</returns>
    IEnumerable<string> GetDrives();

    /// <summary>
    /// Возвращает список элементов в указанной директории.
    /// </summary>
    /// <param name="path">Путь к директории.</param>
    /// <returns>Последовательность элементов файловой системы.</returns>
    IEnumerable<FileSystemItem> GetItems(string path);
}

