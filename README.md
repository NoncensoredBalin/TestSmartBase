## Описание

Двухпанельный файловый менеджер в стиле Total Commander:
- левая и правая панели с отдельной навигацией по дискам и папкам;
- операции над выделенными элементами: копирование, перемещение, удаление;
- разные иконки для типов файлов (папки, текст, картинки, аудио, видео, исполняемые, «неизвестный»);
- человеко‑читаемый размер и дата изменения в формате `dd.MM.yyyy HH:mm:ss`.

## Технологии

- BackEnd: ASP.NET Core (минимальный хост, контроллеры).
- FrontEnd: Vue 3 + TypeScript, Vite.
- Разделённые проекты: `FileCommander.Api` (API) и `frontend` (UI), взаимодействие только через HTTP.

## Структура решения

- `FileCommander.Core` — доменные модели и интерфейсы:
  - `Models/FileSystemItem` — описание файла/директории;
  - `Abstractions/IFileSystemProvider`, `IFileBrowserService`, `IFileOperationsService`.
- `FileCommander.Infrastructure` — работа с `System.IO`:
  - `FileSystemProvider` — низкоуровневые операции с ФС;
  - `FileBrowserService`, `FileOperationsService` — прикладные сервисы.
- `FileCommander.Api` — HTTP‑слой:
  - `Controllers/FileSystemController` — эндпоинты `/api/fs/*`;
  - `Models/*Dto` — DTO для фронтенда, `FileSystemItemMapper` для маппинга и форматирования.
- `frontend` — SPA на Vue 3:
  - `views/CommanderView.vue` — две панели + нижняя панель действий;
  - `components/CommanderPanel.vue` — одна панель списка;
  - `components/ActionBar.vue` — кнопки операций;
  - `api/fileSystemApi.ts` — обёртка над HTTP;
  - `models/fileSystem.ts` — типы DTO.

## Запуск

1. **BackEnd**
   - Перейти в корень решения:
     - `cd d:\TestPerm`
   - Собрать и запустить API:
     - `dotnet run --project FileCommander.Api`
   - API поднимется на адресе из `FileCommander.Api/Properties/launchSettings.json` (по умолчанию `https://localhost:7023` и `http://localhost:5102`).

2. **FrontEnd (dev‑режим)**
   - `cd frontend`
   - `npm install`
   - `npm run dev`
   - Открыть указанный Vite‑URL (обычно `http://localhost:5173`).

3. **FrontEnd (prod‑сборка, раздаётся API)**
   - `cd frontend`
   - `npm install` (один раз)
   - `npm run build` — сборка попадёт в `FileCommander.Api/wwwroot`.
   - `dotnet run --project FileCommander.Api`
   - Открыть URL API (`http://localhost:5102` или `https://localhost:7023`) — UI будет раздаваться напрямую из API.

## Поведение UI

- Активная панель определяется кликом по панели или по строке.
- Операции копирования/перемещения выполняются из активной панели в другую.
- После успешной операции обе панели перечитывают содержимое из API.
- При удалении:
  - если выбраны только файлы — запрашивается простое подтверждение;
  - если выбраны директории — сначала проверяется, пустые ли они, и только для непустых предлагается рекурсивное удаление.

