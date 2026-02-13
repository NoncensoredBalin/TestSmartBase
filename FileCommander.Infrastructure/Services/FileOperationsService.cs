using FileCommander.Core.Abstractions;

namespace FileCommander.Infrastructure.Services;

/// <summary>
/// Сервис для выполнения операций над файлами и директориями.
/// </summary>
public sealed class FileOperationsService : IFileOperationsService
{
    readonly IFileSystemProvider fileSystemProvider;

    /// <summary>
    /// Создает новый экземпляр <see cref="FileOperationsService"/>.
    /// </summary>
    /// <param name="fileSystemProvider">Провайдер работы с файловой системой.</param>
    public FileOperationsService(IFileSystemProvider fileSystemProvider)
    {
        this.fileSystemProvider = fileSystemProvider ?? throw new ArgumentNullException(nameof(fileSystemProvider));
    }

    /// <inheritdoc />
    public void Copy(IEnumerable<string> sourcePaths, string targetDirectory)
    {
        if (sourcePaths is null)
        {
            throw new ArgumentNullException(nameof(sourcePaths));
        }

        foreach (var sourcePath in sourcePaths)
        {
            fileSystemProvider.Copy(sourcePath, targetDirectory);
        }
    }

    /// <inheritdoc />
    public void Move(IEnumerable<string> sourcePaths, string targetDirectory)
    {
        if (sourcePaths is null)
        {
            throw new ArgumentNullException(nameof(sourcePaths));
        }

        foreach (var sourcePath in sourcePaths)
        {
            fileSystemProvider.Move(sourcePath, targetDirectory);
        }
    }

    /// <inheritdoc />
    public void Delete(IEnumerable<string> paths, bool recursive)
    {
        if (paths is null)
        {
            throw new ArgumentNullException(nameof(paths));
        }

        foreach (var path in paths)
        {
            fileSystemProvider.Delete(path, recursive);
        }
    }
}

