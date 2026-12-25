
<!--
                 _   _ ______ _______      _____    _  _   
                | \ | |  ____|__   __|    / ____| _| || |_ 
                |  \| | |__     | |      | |     |_  __  _|
                | . ` |  __|    | |      | |      _| || |_ 
             _  | |\  | |____   | |      | |____ |_  __  _|
            (_) |_| \_|______|  |_|       \_____|  |_||_|  

                        JUNIOR BACKEND DEVELOPER
                                                                        -->

# Филипп | 22 года

> Начинающий C# / .NET Backend разработчик. 

Изучаю системное и прикладное программирование в «Школе 21» (язык C, алгоритмы, Linux, SQL). 
Самостоятельно разрабатываю клиент-серверные и десктопные пет-проекты на .NET 10 
(ASP.NET Core, EF Core, PostgreSQL, WPF, Blazor WASM). Умею работать с внешними API, настраивать БД,
оборачивать приложение в Docker и разворачивать его на Linux-сервере.

---

## БАЗОВАЯ ИНФОРМАЦИЯ

- **Локация:** РФ (МСК)
- **Обучение:** School 21 (Backend Software Engineering)

- **Резюме (.pdf):** [Резюме](https://resume.philipp.website)
- **Сайт-портфолио:** [philipp.website](https://philipp.website)

- **GitHub:** [filiandun](https://github.com/filiandun)

- **Telegram:** [@filiandun](https://t.me/filiandun)
- **Почта:** [filiandun@gmail.com](mailto:filiandun@gmail.com)

---

## ТЕХНИЧЕСКИЙ СТЕК

```json
{
    "Languages":                    [ "C#", "C" ],
    "Backend":                      [ ".NET 10", "ASP.NET", "Entity Framework", "REST API", "Minimal APIs", "LINQ", "Dependency Injection" ],
    "Desktop & Frontend":           [ "WPF", "Blazor WebAssembly", "HTML", "CSS" ],
    "Databases & Infrastructure":   [ "PostgreSQL", "Docker","Git", "Nginx" ],
    "Tools":                        [ "GitHub", "Visual Studio", "VS Code", "pgAdmin" ]
}
```

---

## КЛЮЧЕВЫЕ ПРОЕКТЫ

### 1. Сайт-портфолио в стиле IDE Visual Studio — philipp.website (Blazor WebAssembly, Web API)

**СТЕК:** C#, .NET 10, ASP.NET Core, EF Core, PostgreSQL, Blazor WASM, Docker

- *Интеграция с GitHub API и Webhooks:*
  Написал сервис синхронизации репозиториев (`GitHubSyncService`), который получает дерево
  проекта через Git Trees API, скачивает исходники одним архивом (`ZipArchive`) с фильтрацией
  нужных файлов и автоматически обновляет проект по push-вебхукам от GitHub (`GitHubWebhookService`).

- *Работа с БД и кэширование:*
  Реализовал слой хранения дерева и текста файлов (`RepositoryStorage`) с обновлением данных
  внутри транзакции, чтением через `AsNoTracking` и кэшированием дерева и файлов в `IMemoryCache`
  (со стартовым прогревом и сбросом при синхронизации).

- *Backend-логика:*
  Подключил серверную подсветку синтаксиса через `TextMateSharp` и разделил получение
  файлов из БД и локальной папки сервера через общие интерфейсы (`ITreeProvider`, `IFileSource`).

- *Клиент и deploy:*
  Сверстал интерфейс IDE на Blazor WASM (дерево решения, вкладки) и написал собственный
  `ILoggerProvider` для вывода логов приложения в панель Output. Настроил сборку бэкенда
  и запуск вместе с PostgreSQL через Docker Compose при помощи GitHub Actions.

---

### 2. RecBinder — Desktop Macro Recorder (WPF)

**СТЕК:** C#, .NET 10, WPF, MVVM, Dependency Injection, System.Text.Json

- *Структура проекта:*
  Разделил приложение на слои (Domain, ApplicationLayer, Infrastructure, Presentation), применил
  паттерн MVVM, подключил DI-контейнер (`Microsoft.Extensions.DependencyInjection`) и логирование.

- *Запись и воспроизведение:*
  Реализовал перехват и эмуляцию действий мыши и клавиатуры через библиотеки `MouseKeyHook`
  и `H.InputSimulator` с поддержкой горячих клавиш, паузы, фильтрации событий и настройки циклов.

- *Хранение данных:*
  Сделал сохранение и загрузку записанных макросов и настроек приложения в JSON-файлы
  (`System.Text.Json`), добавил смену темы оформления и языка интерфейса (RU/EN).

---

### 3. Docx Markdown Editor (VS Code Extension) — VS Marketplace (500+ установок)

**СТЕК:** TypeScript, Node.js, VS Code API, Pandoc CLI

- *Работа с документами:*
  Реализовал предпросмотр `.docx` в редакторе и открытие его как временного Markdown-файла
  с извлечением картинок в отдельную папку и автоконвертацией обратно в `.docx` при сохранении.

- *Конвертация форматов:*
  Написал вызов консольной утилиты `Pandoc` для конвертации между DOCX, Markdown, HTML, PDF
  и EPUB с автоматическим скачиванием утилиты при первом запуске, если она не установлена на ПК.

- *Релиз и публикация:*
  Добавил команды в контекстное меню проводника VS Code, вывод логов в Output
  и опубликовал расширение в Visual Studio Marketplace.

---
