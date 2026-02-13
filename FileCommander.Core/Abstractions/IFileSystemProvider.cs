using FileCommander.Core.Models;

namespace FileCommander.Core.Abstractions;

/// <summary>
/// Предоставляет низкоуровневый доступ к файловой системе.
/// </summary>
public interface IFileSystemProvider
{
    /// <summary>
    /// Возвращает список файлов и директорий по указанному пути.
    /// </summary>
    /// <param name="path">Путь к директории.</param>
    /// <returns>Последовательность элементов файловой системы.</returns>
    IEnumerable<FileSystemItem> GetItems(string path);

    /// <summary>
    /// Возвращает список доступных дисков.
    /// </summary>
    /// <returns>Последовательность корневых путей дисков.</returns>
    IEnumerable<string> GetDrives();

    /// <summary>
    /// Копирует элемент в указанную директорию.
    /// </summary>
    /// <param name="sourcePath">Полный путь к исходному элементу.</param>
    /// <param name="targetDirectory">Целевая директория.</param>
    void Copy(string sourcePath, string targetDirectory);

    /// <summary>
    /// Перемещает элемент в указанную директорию.
    /// </summary>
    /// <param name="sourcePath">Полный путь к исходному элементу.</param>
    /// <param name="targetDirectory">Целевая директория.</param>
    void Move(string sourcePath, string targetDirectory);

    /// <summary>
    /// Удаляет файл или директорию по указанному пути.
    /// </summary>
    /// <param name="path">Полный путь к удаляемому элементу.</param>
    /// <param name="recursive">Признак рекурсивного удаления для директорий.</param>
    void Delete(string path, bool recursive);
}

