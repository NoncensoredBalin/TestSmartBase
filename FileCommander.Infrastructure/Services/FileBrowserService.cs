using FileCommander.Core.Abstractions;
using FileCommander.Core.Models;

namespace FileCommander.Infrastructure.Services;

/// <summary>
/// Сервис для просмотра содержимого файловой системы.
/// </summary>
public sealed class FileBrowserService : IFileBrowserService
{
    readonly IFileSystemProvider fileSystemProvider;

    /// <summary>
    /// Создает новый экземпляр <see cref="FileBrowserService"/>.
    /// </summary>
    /// <param name="fileSystemProvider">Провайдер работы с файловой системой.</param>
    public FileBrowserService(IFileSystemProvider fileSystemProvider)
    {
        this.fileSystemProvider = fileSystemProvider ?? throw new ArgumentNullException(nameof(fileSystemProvider));
    }

    /// <inheritdoc />
    public IEnumerable<string> GetDrives()
    {
        return fileSystemProvider.GetDrives();
    }

    /// <inheritdoc />
    public IEnumerable<FileSystemItem> GetItems(string path)
    {
        return fileSystemProvider.GetItems(path);
    }
}

