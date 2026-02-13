using FileCommander.Core.Abstractions;
using FileCommander.Core.Models;

namespace FileCommander.Infrastructure.Services;

/// <summary>
/// Реализация провайдера файловой системы на основе <see cref="System.IO"/>.
/// </summary>
public sealed class FileSystemProvider : IFileSystemProvider
{
    /// <inheritdoc />
    public IEnumerable<FileSystemItem> GetItems(string path)
    {
        if (string.IsNullOrWhiteSpace(path))
        {
            throw new ArgumentException("Путь не задан.", nameof(path));
        }

        if (!Directory.Exists(path))
        {
            throw new DirectoryNotFoundException($"Директория \"{path}\" не найдена.");
        }

        var directoryInfo = new DirectoryInfo(path);

        foreach (var directory in directoryInfo.EnumerateDirectories())
        {
            yield return new FileSystemItem(
                directory.Name,
                directory.FullName,
                true,
                null,
                directory.LastWriteTime);
        }

        foreach (var file in directoryInfo.EnumerateFiles())
        {
            yield return new FileSystemItem(
                file.Name,
                file.FullName,
                false,
                file.Length,
                file.LastWriteTime);
        }
    }

    /// <inheritdoc />
    public IEnumerable<string> GetDrives()
    {
        return DriveInfo
            .GetDrives()
            .Where(drive => drive.DriveType is DriveType.Fixed or DriveType.Removable)
            .Select(drive => drive.Name);
    }

    /// <inheritdoc />
    public void Copy(string sourcePath, string targetDirectory)
    {
        if (string.IsNullOrWhiteSpace(sourcePath))
        {
            throw new ArgumentException("Путь источника не задан.", nameof(sourcePath));
        }

        if (string.IsNullOrWhiteSpace(targetDirectory))
        {
            throw new ArgumentException("Путь назначения не задан.", nameof(targetDirectory));
        }

        var sourceFile = new FileInfo(sourcePath);

        if (!sourceFile.Exists)
        {
            throw new FileNotFoundException($"Файл \"{sourcePath}\" не найден.", sourcePath);
        }

        if (!Directory.Exists(targetDirectory))
        {
            throw new DirectoryNotFoundException($"Целевая директория \"{targetDirectory}\" не найдена.");
        }

        var destinationPath = Path.Combine(targetDirectory, sourceFile.Name);

        File.Copy(sourcePath, destinationPath, true);
    }

    /// <inheritdoc />
    public void Move(string sourcePath, string targetDirectory)
    {
        if (string.IsNullOrWhiteSpace(sourcePath))
        {
            throw new ArgumentException("Путь источника не задан.", nameof(sourcePath));
        }

        if (string.IsNullOrWhiteSpace(targetDirectory))
        {
            throw new ArgumentException("Путь назначения не задан.", nameof(targetDirectory));
        }

        var sourceFile = new FileInfo(sourcePath);

        if (!sourceFile.Exists)
        {
            throw new FileNotFoundException($"Файл \"{sourcePath}\" не найден.", sourcePath);
        }

        if (!Directory.Exists(targetDirectory))
        {
            throw new DirectoryNotFoundException($"Целевая директория \"{targetDirectory}\" не найдена.");
        }

        var destinationPath = Path.Combine(targetDirectory, sourceFile.Name);

        File.Move(sourcePath, destinationPath, true);
    }

    /// <inheritdoc />
    public void Delete(string path, bool recursive)
    {
        if (string.IsNullOrWhiteSpace(path))
        {
            throw new ArgumentException("Путь не задан.", nameof(path));
        }

        if (File.Exists(path))
        {
            File.Delete(path);
            return;
        }

        if (!Directory.Exists(path))
        {
            throw new DirectoryNotFoundException($"Элемент \"{path}\" не найден.");
        }

        Directory.Delete(path, recursive);
    }
}

