using FileCommander.Core.Models;

namespace FileCommander.Api.Models;

/// <summary>
/// Вспомогательные методы для преобразования доменных моделей в DTO.
/// </summary>
public static class FileSystemItemMapper
{
    /// <summary>
    /// Преобразует доменную модель в DTO.
    /// </summary>
    /// <param name="item">Доменная модель элемента файловой системы.</param>
    /// <returns>Экземпляр <see cref="FileSystemItemDto"/>.</returns>
    public static FileSystemItemDto ToDto(FileSystemItem item)
    {
        return new FileSystemItemDto
        {
            Name = item.Name,
            FullPath = item.FullPath,
            IsDirectory = item.IsDirectory,
            SizeBytes = item.SizeBytes,
            SizeHuman = FormatSize(item.SizeBytes),
            LastWriteTime = item.LastWriteTime.ToString("dd.MM.yyyy HH:mm:ss")
        };
    }

    static string FormatSize(long? sizeBytes)
    {
        if (!sizeBytes.HasValue || sizeBytes.Value < 0)
        {
            return string.Empty;
        }

        var size = (double)sizeBytes.Value;

        if (size < 1024)
        {
            return $"{sizeBytes.Value} б";
        }

        size /= 1024;
        if (size < 1024)
        {
            return $"{size:F1} Кб";
        }

        size /= 1024;
        if (size < 1024)
        {
            return $"{size:F1} Мб";
        }

        size /= 1024;
        return $"{size:F1} Гб";
    }
}

