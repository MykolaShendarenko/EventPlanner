# EventPlanner

EventPlanner is a small event-planning API. It validates event data, stores events in SQLite, and exposes endpoints to create and list events.

## Implemented story: TA42T8-4

The `CreateEventValidator` enforces these rules:

- Title is required.
- Start date must be later than the current time.
- End date must be later than the start date.
- Maximum seats must be greater than zero.

Validation errors are returned by the API as HTTP 400 with a `ValidationProblemDetails` response.

## Project structure

- `EventPlanner.Core` — event models and DTOs, repository interface, validator, and event service.
- `EventPlanner.Infrastructure` — EF Core SQLite `AppDbContext`, repository implementation, and initial migration.
- `EventPlanner.Api` — ASP.NET Core API, `EventsController`, dependency registration, and Swagger UI configuration.
- `EventPlanner.Tests` — xUnit tests for validation and event service behavior, using FluentValidation.TestHelper and Moq.

## Build, test, and run

Requires the .NET 10 SDK.

From the solution root:

```powershell
dotnet build EventPlanner.slnx
dotnet test EventPlanner.Tests/EventPlanner.Tests.csproj
dotnet run --project EventPlanner.Api/EventPlanner.Api.csproj --launch-profile http
```

The `http` launch profile runs the API at `http://localhost:5256` in Development. On startup, the API applies the EF Core migrations to the SQLite database configured as `eventplanner.db` in `EventPlanner.Api/appsettings.json`. Swagger UI is available at [http://localhost:5256/swagger](http://localhost:5256/swagger) in Development.

## Events API

### Create an event

`POST /api/events` accepts a JSON `CreateEventDto`. Use future UTC dates for `startDate` and `endDate`.

PowerShell example:

```powershell
$body = @{
	title = "Community meetup"
	description = "An evening meetup"
	category = "Community"
	startDate = "2030-01-15T18:00:00Z"
	endDate = "2030-01-15T21:00:00Z"
	maxSeats = 40
} | ConvertTo-Json

Invoke-RestMethod -Uri "http://localhost:5256/api/events" `
	-Method Post -ContentType "application/json" -Body $body
```

A successful request returns HTTP 201 and an `EventResponseDto` containing the generated event ID. Invalid event data returns HTTP 400 with field-specific validation errors.

### List events

`GET /api/events` returns the stored events as a JSON array (an empty array when none have been created):

```powershell
Invoke-RestMethod -Uri "http://localhost:5256/api/events" -Method Get
```

Each response item contains `id`, `title`, `description`, `category`, `startDate`, `endDate`, and `maxSeats`.

## TDD and GitHub Copilot

Work followed the Red-Green-Refactor cycle:

1. **Red** — add focused tests for the acceptance criteria and confirm the missing behavior fails.
2. **Green** — implement the minimum validator or service behavior needed to pass those tests.
3. **Refactor** — separate the DTO and validator into their own files and add clear validation messages while keeping the tests passing.

GitHub Copilot was used in Visual Studio as a coding assistant to analyze the acceptance criteria, draft tests and implementation changes in those TDD steps, and run builds and tests to verify the result. The current test suite can be run with the command above.
