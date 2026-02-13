namespace FileCommander.Core.Abstractions;

/// <summary>
/// Определяет операции над файлами и директориями.
/// </summary>
public interface IFileOperationsService
{
    /// <summary>
    /// Копирует указанные элементы в целевую директорию.
    /// </summary>
    /// <param name="sourcePaths">Последовательность путей к исходным элементам.</param>
    /// <param name="targetDirectory">Целевая директория.</param>
    void Copy(IEnumerable<string> sourcePaths, string targetDirectory);

    /// <summary>
    /// Перемещает указанные элементы в целевую директорию.
    /// </summary>
    /// <param name="sourcePaths">Последовательность путей к исходным элементам.</param>
    /// <param name="targetDirectory">Целевая директория.</param>
    void Move(IEnumerable<string> sourcePaths, string targetDirectory);

    /// <summary>
    /// Удаляет указанные элементы.
    /// </summary>
    /// <param name="paths">Последовательность путей к удаляемым элементам.</param>
    /// <param name="recursive">Признак рекурсивного удаления для директорий.</param>
    void Delete(IEnumerable<string> paths, bool recursive);
}

