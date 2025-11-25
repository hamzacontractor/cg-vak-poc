# Text Echo Service

**Architecture:** Clean Architecture · CQRS (MediatR)

**Backend:** .NET 10, ASP.NET Core MVC & Web API, MediatR (CQRS), FluentValidation, Swagger/OpenAPI

**Frontend:** Bootstrap 5, jQuery with Validation plugins, Bootstrap Icons

**Testing:** xUnit, FluentAssertions, Moq | 49/49 tests passing | ~85% Test Coverage

## Table of Contents

- [Flow](#flow)
- [Architecture](#architecture)
- [Project Structure](#project-structure)
- [Getting Started](#getting-started)
- [API Documentation](#api-documentation)
- [Validation Rules](#validation-rules)
- [Testing](#testing)

## Flow

1. User enters text in a web form
2. Client-side validation runs (jQuery Unobtrusive Validation)
3. AJAX sends request to Web API
4. Server-side validation runs (Data Annotations + FluentValidation)
5. Command handler processes the request (MediatR)
6. Domain validation checks business rules (Value Objects)
7. API returns the echoed text with a timestamp

## Architecture

The application uses Clean Architecture with strict layer separation:

**Presentation Layer (POC.MVC)**

- .NET 10 - MVC application
- Client-side validation
- Static assets (CSS, JS)

**API Layer (POC.API)**

- Thin controllers (orchestration only)
- Request/Response DTOs
- Global exception handling
- Swagger documentation

**Application Layer (POC.Application)**

- Commands and command handlers (CQRS)
- FluentValidation validators
- MediatR pipeline behaviors

**Domain Layer (POC.Domain)**

- Value objects (TextInput)
- Domain services (TextValidator)
- Business rules and invariants
- Domain constants

### CQRS Implementation

Commands handle write operations:

```
User submits form
  → Client validation (jQuery)
  → AJAX POST to API
  → API controller validates
  → EchoTextCommand dispatched via MediatR
  → ValidationBehavior runs FluentValidation
  → EchoTextHandler processes command
  → Domain validates via TextInput value object
  → Response returned
  → MVC view updates DOM
```

## Project Structure

```
src/
├── POC.MVC/              # Web application
│   ├── Controllers/      # Presentation only
│   ├── Models/           # ViewModels
│   ├── Views/            # Razor views
│   └── wwwroot/          # Static files
│
├── POC.API/              # RESTful API
│   ├── Controllers/      # Thin orchestration
│   ├── Configuration/    # Strongly-typed config
│   ├── Middleware/       # Exception handling
│   └── Models/           # Request/Response DTOs
│
├── POC.Application/      # Business orchestration
│   ├── Commands/         # CQRS commands & handlers
│   └── Behaviors/        # MediatR pipeline behaviors
│
└── POC.Domain/           # Core business logic
    ├── ValueObjects/     # TextInput with validation
    ├── Services/         # Domain validation service
    └── Constants/        # Business rules

tests/
├── POC.Domain.Tests/         # 25 tests
├── POC.Application.Tests/    # 14 tests
└── POC.API.Tests/            # 11 tests
```

## Key Features

### Multi-Layer Validation

Validation runs at three levels:

**Client-Side:** jQuery Unobtrusive Validation gives real-time feedback, character counter, and inline errors.

**API Layer:** Data Annotations validate incoming requests.

**Application Layer:** FluentValidation runs in MediatR pipeline.

**Domain Layer:** Value objects enforce business rules.

### CQRS with MediatR

Commands represent write operations. Handlers orchestrate business logic. Pipeline behaviors handle cross-cutting concerns like validation and logging.

### Exception Handling

Global middleware catches exceptions and returns structured JSON:

- ValidationException → 400 Bad Request
- Generic exceptions → 500 Internal Server Error

### CORS Configuration

The API uses the IOptions pattern with strongly-typed configuration for CORS. See `MvcClientOptions.cs` and `Startup.cs` for implementation details.

### Modern Frontend

Bootstrap 5 utility classes, modular JavaScript in page-specific files.

## Getting Started

**Prerequisites:**

- .NET 10 SDK
- Visual Studio 2026 or VS Code with C# extension

**Installation:**

```powershell
git clone <repository-url>
cd poc-cg-vak
dotnet restore
```

**Running (Both Projects Required):**

Visual Studio: Open `POC.sln`, set multiple startup projects (POC.API + POC.MVC) and run the solution.

Command Line (two terminals):

```powershell
# Terminal 1 - API
cd src\POC.API
dotnet run

# Terminal 2 - MVC
cd src\POC.MVC
dotnet run
```

**URLs:**

- MVC Web App: https://localhost:7094
- API Swagger: https://localhost:7048/swagger

### Configuration

**API (`src/POC.API/appsettings.json`):**

```json
{
  "MvcClient": {
    "BaseUrl": "https://localhost:7094"
  }
}
```

The API uses IOptions pattern with `MvcClientOptions` for type-safe CORS configuration.

**MVC (`src/POC.MVC/appsettings.json`):**

```json
{
  "ApiBaseUrl": "https://localhost:7048"
}
```

If ports change in `launchSettings.json`, update these URLs.

## API Documentation

**POST /api/text/echo**

Request:

```json
{ "text": "Hello World 123" }
```

Success (200):

```json
{ "echoedText": "Hello World 123", "timestamp": "2025-11-23T10:30:00Z" }
```

Validation Error (400):

```json
{
  "type": "ValidationError",
  "title": "One or more validation errors occurred.",
  "status": 400,
  "errors": [{ "field": "Text", "message": "Only alphanumeric..." }]
}
```

Test with Swagger at https://localhost:7048/swagger

## Validation Rules

| Rule     | Constraint                 |
| -------- | -------------------------- |
| Required | Cannot be empty/whitespace |
| Length   | 1-500 characters           |
| Pattern  | Alphanumeric + spaces only |

Valid: `Hello World`, `Test 123`, `ABC xyz 789`

Invalid: `Hello@World` (special chars), `` (empty), 501+ characters (too long)

## Testing

49 automated tests with ~85% coverage on core business logic. All tests pass.

**Domain Layer (25 tests):**

- TextInputTests: Value object creation, validation, equality, edge cases
- TextValidatorTests: Domain service validation logic
- ValidationResultTests: Result wrapper functionality

**Application Layer (14 tests):**

- EchoTextHandlerTests: Command handler with mocked dependencies
- EchoTextValidatorTests: FluentValidation rules (empty, null, too long, special chars)
- ValidationBehaviorTests: MediatR pipeline validation behavior

**API Layer (10 tests):**

- TextControllerTests: Integration tests using WebApplicationFactory (valid/invalid inputs, status codes)
- ExceptionHandlingMiddlewareTests: Global exception handling paths

### Running Tests

```powershell
# All tests
dotnet test

# Specific project
dotnet test tests\POC.Domain.Tests\POC.Domain.Tests.csproj
```

**Test Patterns:**

- AAA pattern (Arrange-Act-Assert)
- Theory tests with `[InlineData]` for multiple scenarios
- Mocking with Moq
- WebApplicationFactory for integration tests
- Fast execution (no external dependencies)

**Coverage by Layer:**

- Domain: ~95% (value objects, services, business rules)
- Application: ~85% (handlers, validators, behaviors)
- API: ~80% (controllers, middleware)
