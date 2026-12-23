# 🚀 Орбита (Orbita Messenger)

Клиент-серверный мессенджер с обменом сообщениями в реальном времени, построенный на **.NET 10**, **ASP.NET Core**, **SignalR**, **PostgreSQL** и **Blazor WebAssembly** с соблюдением принципов **Clean Architecture** и **CQRS**.

---

## ✨ Основной функционал

* **Real-time обмен сообщениями (SignalR):** мгновенная отправка и получение сообщений в чатах без перезагрузки страницы.
* **Статусы присутствия и прочтения:** отслеживание состояния пользователей в реальном времени («онлайн» / время последнего визита) и индикация статуса сообщений («прочитано» / «не прочитано»).
* **Динамическое обновление чатов:** автоматическое обновление списка диалогов и последних сообщений при получении новых событий с сервера.
* **Обмен медиафайлами:** асинхронная загрузка, передача и хранение изображений и файлов.
* **Контейнеризация и деплой:** полная упаковка сервисов в Docker и развёртывание на Linux VPS (Ubuntu).

---

## 🛠 Технологический стек

### Backend
* **Платформа и язык:** C#, .NET 10, ASP.NET Core (REST API)
* **Архитектура и паттерны:** Clean Architecture, SOLID, CQRS (**MediatR**), Dependency Injection, Options Pattern (`IConfiguration`, `IOptions`), **Mapster**
* **Real-time:** ASP.NET Core **SignalR** (WebSockets)
* **База данных и ORM:** **PostgreSQL**, **Entity Framework Core** (Migrations, `IDesignTimeDbContextFactory`), LINQ (`AsNoTracking`, проекции `Select` для исключения проблемы N+1)
* **Асинхронность:** повсеместное использование `async/await` и `Task`

### Frontend
* **Клиентское приложение:** **Blazor WebAssembly** (`DotNetMessenger.BlazorClient`)
* **Взаимодействие с сервером:** `HttpClient` + SignalR Client

### DevOps и инструменты
* **Контейнеризация и сервер:** Docker, Docker Compose, Linux (Ubuntu VPS), Nginx
* **Инструменты разработки:** VS Code (настроенные Tasks для параллельного запуска API и клиента), Swagger (OpenAPI), pgAdmin 4, DBeaver, Git (Git Flow)

---

## 🏗 Архитектура проекта

Проект разделён на независимые слои согласно **Clean Architecture**:

```text
├── Domain/                         # Доменные сущности, перечисления и базовые интерфейсы
├── Application/                    # Бизнес-логика, CQRS-команды и запросы (MediatR), DTO, маппинг
├── Infrastructure/                 # Реализация доступа к БД (EF Core, PostgreSQL), миграции, работа с файлами
├── WebAPI/                         # REST-контроллеры, SignalR-хабы, конфигурация DI и Middleware
├── DotNetMessenger.BlazorClient/   # Клиентское SPA-приложение на Blazor WebAssembly
├── docker-compose.yml              # Конфигурация запуска контейнеров (API + PostgreSQL)
└── DotNetMessenger.slnx            # Файл решения .NET
```

### Ключевые архитектурные решения
* **Предотвращение проблемы N+1:** все выборки чатов и истории сообщений спроектированы с использованием `AsNoTracking()` и явных проекций `Select()`, что минимизирует количество SQL-запросов и нагрузку на PostgreSQL.
* **Разделение ответственности (CQRS):** операции чтения и изменения состояния изолированы через обработчики `MediatR`, что упрощает тестирование и добавление новых фич.
* **Изоляция миграций:** настроена фабрика `IDesignTimeDbContextFactory` для независимого создания и накатывания миграций EF Core из слоя `Infrastructure`.

---

## 🚀 Локальный запуск

### 1. Подготовка конфигурации
Создайте файл `appsettings.Development.json` (или `appsettings.json`) в директории `WebAPI/` на основе примера и укажите строку подключения к вашей базе данных PostgreSQL:

```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Host=localhost;Port=5432;Database=orbita_db;Username=postgres;Password=your_password"
  }
}
```

### 2. Запуск через Docker Compose
```bash
docker-compose up --build -d
```

### 3. Применение миграций БД
```bash
dotnet ef database update --project Infrastructure --startup-project WebAPI
```

После запуска API и документация **Swagger** будут доступны по адресу: `http://localhost:<port>/swagger`.

