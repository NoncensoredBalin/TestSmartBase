using FileCommander.Api.Models;
using FileCommander.Core.Abstractions;
using Microsoft.AspNetCore.Mvc;

namespace FileCommander.Api.Controllers;

/// <summary>
/// Контроллер для операций с файловой системой.
/// </summary>
[ApiController]
[Route("api/fs")]
public sealed class FileSystemController : ControllerBase
{
    readonly IFileBrowserService fileBrowserService;
    readonly IFileOperationsService fileOperationsService;

    /// <summary>
    /// Создает новый экземпляр <see cref="FileSystemController"/>.
    /// </summary>
    /// <param name="fileBrowserService">Сервис просмотра файловой системы.</param>
    /// <param name="fileOperationsService">Сервис операций над файлами и директориями.</param>
    public FileSystemController(IFileBrowserService fileBrowserService, IFileOperationsService fileOperationsService)
    {
        this.fileBrowserService = fileBrowserService ?? throw new ArgumentNullException(nameof(fileBrowserService));
        this.fileOperationsService = fileOperationsService ?? throw new ArgumentNullException(nameof(fileOperationsService));
    }

    /// <summary>
    /// Возвращает список доступных дисков.
    /// </summary>
    [HttpGet("drives")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    public ActionResult<IEnumerable<string>> GetDrives()
    {
        var drives = fileBrowserService.GetDrives();
        return Ok(drives);
    }

    /// <summary>
    /// Возвращает список элементов в указанной директории.
    /// </summary>
    /// <param name="path">Путь к директории.</param>
    [HttpGet("list")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public ActionResult<IReadOnlyCollection<FileSystemItemDto>> GetItems([FromQuery] string path)
    {
        if (string.IsNullOrWhiteSpace(path))
        {
            return BadRequest(new FileSystemErrorDto
            {
                Code = "InvalidRequest",
                Message = "Путь не задан."
            });
        }

        try
        {
            var items = fileBrowserService
                .GetItems(path)
                .Select(FileSystemItemMapper.ToDto)
                .ToArray();

            return Ok(items);
        }
        catch (DirectoryNotFoundException ex)
        {
            return NotFound(new FileSystemErrorDto
            {
                Code = "DirectoryNotFound",
                Message = ex.Message
            });
        }
    }

    /// <summary>
    /// Копирует указанные элементы в целевую директорию.
    /// </summary>
    /// <param name="request">Параметры операции копирования.</param>
    [HttpPost("copy")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public IActionResult Copy([FromBody] FileOperationRequestDto request)
    {
        if (request.SourcePaths.Count == 0 || string.IsNullOrWhiteSpace(request.TargetDirectory))
        {
            return BadRequest(new FileSystemErrorDto
            {
                Code = "InvalidRequest",
                Message = "Не заданы исходные пути или целевая директория."
            });
        }

        try
        {
            fileOperationsService.Copy(request.SourcePaths, request.TargetDirectory);
            return Ok();
        }
        catch (UnauthorizedAccessException ex)
        {
            return StatusCode(StatusCodes.Status403Forbidden, new FileSystemErrorDto
            {
                Code = "AccessDenied",
                Message = ex.Message
            });
        }
        catch (DirectoryNotFoundException ex)
        {
            return NotFound(new FileSystemErrorDto
            {
                Code = "DirectoryNotFound",
                Message = ex.Message
            });
        }
        catch (FileNotFoundException ex)
        {
            return NotFound(new FileSystemErrorDto
            {
                Code = "FileNotFound",
                Message = ex.Message
            });
        }
        catch (IOException ex)
        {
            return BadRequest(new FileSystemErrorDto
            {
                Code = "IoError",
                Message = ex.Message
            });
        }
    }

    /// <summary>
    /// Перемещает указанные элементы в целевую директорию.
    /// </summary>
    /// <param name="request">Параметры операции перемещения.</param>
    [HttpPost("move")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public IActionResult Move([FromBody] FileOperationRequestDto request)
    {
        if (request.SourcePaths.Count == 0 || string.IsNullOrWhiteSpace(request.TargetDirectory))
        {
            return BadRequest(new FileSystemErrorDto
            {
                Code = "InvalidRequest",
                Message = "Не заданы исходные пути или целевая директория."
            });
        }

        try
        {
            fileOperationsService.Move(request.SourcePaths, request.TargetDirectory);
            return Ok();
        }
        catch (UnauthorizedAccessException ex)
        {
            return StatusCode(StatusCodes.Status403Forbidden, new FileSystemErrorDto
            {
                Code = "AccessDenied",
                Message = ex.Message
            });
        }
        catch (DirectoryNotFoundException ex)
        {
            return NotFound(new FileSystemErrorDto
            {
                Code = "DirectoryNotFound",
                Message = ex.Message
            });
        }
        catch (FileNotFoundException ex)
        {
            return NotFound(new FileSystemErrorDto
            {
                Code = "FileNotFound",
                Message = ex.Message
            });
        }
        catch (IOException ex)
        {
            return BadRequest(new FileSystemErrorDto
            {
                Code = "IoError",
                Message = ex.Message
            });
        }
    }

    /// <summary>
    /// Удаляет указанные элементы файловой системы.
    /// </summary>
    /// <param name="request">Параметры операции удаления.</param>
    [HttpPost("delete")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public IActionResult Delete([FromBody] FileDeleteRequestDto request)
    {
        if (request.Paths.Count == 0)
        {
            return BadRequest(new FileSystemErrorDto
            {
                Code = "InvalidRequest",
                Message = "Не заданы пути для удаления."
            });
        }

        try
        {
            fileOperationsService.Delete(request.Paths, request.Recursive);
            return Ok();
        }
        catch (UnauthorizedAccessException ex)
        {
            return StatusCode(StatusCodes.Status403Forbidden, new FileSystemErrorDto
            {
                Code = "AccessDenied",
                Message = ex.Message
            });
        }
        catch (DirectoryNotFoundException ex)
        {
            return NotFound(new FileSystemErrorDto
            {
                Code = "DirectoryNotFound",
                Message = ex.Message
            });
        }
        catch (FileNotFoundException ex)
        {
            return NotFound(new FileSystemErrorDto
            {
                Code = "FileNotFound",
                Message = ex.Message
            });
        }
        catch (IOException ex)
        {
            return BadRequest(new FileSystemErrorDto
            {
                Code = "IoError",
                Message = ex.Message
            });
        }
    }
}

