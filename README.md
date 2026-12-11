# EventPlanner

EventPlanner — API для планирования мероприятий. Сервис позволяет создавать и просматривать события, а также управлять докладчиками, сессиями, участниками, регистрациями, посещаемостью и отзывами. Данные хранятся в SQLite.

## Проекты решения

- **EventPlanner.Api** — ASP.NET Core API, контроллеры и Swagger UI.
- **EventPlanner.Core** — модели предметной области, DTO, валидатор и сервис событий.
- **EventPlanner.Infrastructure** — EF Core `AppDbContext`, репозиторий и миграции SQLite.
- **EventPlanner.Tests** — xUnit-тесты валидатора и сервиса событий.

## Запуск

Требуется .NET 10 SDK. Из корневой папки решения выполните:

```powershell
dotnet build EventPlanner.slnx
dotnet run --project EventPlanner.Api/EventPlanner.Api.csproj --launch-profile http
```

Профиль `http` запускает API на `http://localhost:5256` в окружении Development. При старте приложения EF Core применяет миграции. Строка подключения по умолчанию создаёт SQLite-файл `eventplanner.db`.

Swagger UI: [http://localhost:5256/swagger](http://localhost:5256/swagger).

## API

| Ресурс | Маршрут | Операции |
|---|---|---|
| События | `/api/events` | `POST` — создать, `GET` — список |
| Статистика события | `/api/events/{id}/statistics` | `GET` — число регистраций, присутствующих и средняя оценка |
| Докладчики | `/api/speakers` | `GET` список, `GET /{id}`, `POST`, `PUT /{id}`, `DELETE /{id}` |
| Сессии | `/api/sessions` | `GET` список, `GET /{id}`, `POST`, `PUT /{id}`, `DELETE /{id}` |
| Участники | `/api/participants` | `GET` список, `GET /{id}`, `POST`, `PUT /{id}`, `DELETE /{id}` |
| Регистрации | `/api/registrations` | `GET` список, `GET /{id}`, `POST`, `PUT /{id}`, `DELETE /{id}` |
| Посещаемость | `/api/attendances` | `GET` список, `GET /{id}`, `POST`, `PUT /{id}`, `DELETE /{id}` |
| Отзывы | `/api/feedbacks` | `GET` список, `GET /{id}`, `POST`, `PUT /{id}`, `DELETE /{id}` |

### Пример создания события

Для создания отправьте `POST /api/events` с JSON:

```json
{
  "title": "Техническая конференция",
  "description": "Доклады и встречи разработчиков",
  "category": "Technology",
  "startDate": "2030-06-15T09:00:00Z",
  "endDate": "2030-06-15T17:00:00Z",
  "maxSeats": 120
}
```

При успехе API возвращает `201 Created` с созданным событием и сгенерированным `id`. Проверки события: название обязательно, дата начала должна быть в будущем, дата окончания — позже начала, лимит мест — больше нуля. Ошибки валидации возвращаются с кодом `400 Bad Request`.

Для остальных CRUD-ресурсов используйте Swagger UI: там отображаются схемы DTO запросов и ответов. Идентификаторы связанных записей (`eventId`, `speakerId`, `participantId`, `registrationId`) должны ссылаться на существующие записи.

## Тестирование

Из корневой папки решения:

```powershell
dotnet test EventPlanner.Tests/EventPlanner.Tests.csproj
```

## Разработка с TDD

При работе над поведением применялся цикл Red-Green-Refactor: сначала добавлялись тесты, демонстрирующие требуемое поведение (Red), затем минимальная реализация для их прохождения (Green), после чего код структурировался без изменения ожидаемого поведения (Refactor). GitHub Copilot использовался в Visual Studio как помощник при анализе критериев, подготовке изменений и запуске сборки и тестов.
