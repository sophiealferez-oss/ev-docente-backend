# Qwen Code - MicroServicio Evaluación Docente

## Project Overview

This is a **.NET 8.0 microservice for teacher evaluation** built following Clean Architecture and Domain-Driven Design (DDD) principles. The system automates and centralizes the collection of student feedback on professor performance, featuring base questions, custom questions driven by AI for low scores, evaluation session management, response tracking, and metric generation.

### Architecture
The system follows Clean Architecture with four main layers:
- **Domain**: Core business logic, entities, value objects, and domain events (technology-independent)
- **Application**: Application logic, CQRS orchestration, commands and queries - depends on Domain
- **Infrastructure**: Technical implementations for data persistence (EF Core), external services, and configuration - depends on Domain and Application
- **WebAPI**: Presentation layer exposing functionality through a RESTful API - depends on Application and Infrastructure

### Technologies Used
- **C#** and **.NET 8.0**: Primary development stack
- **Entity Framework Core**: ORM for data persistence
- **PostgreSQL**: Database (using Npgsql provider)
- **MediatR**: CQRS and mediator pattern implementation
- **ErrorOr**: Functional error handling
- **FluentValidation**: Input validation
- **OpenAI API**: AI-driven question generation and analysis
- **Polly**: Resilience and transient fault handling
- **Swashbuckle**: API documentation (Swagger)
- **Tiktoken**: Token encoding/decoding for OpenAI

### Project Structure
```
Application/          # Application logic and use cases
├── Abstractions/     # Interfaces and contracts
├── Common/           # Common components (behaviors, mappers)
├── UseCase/          # Use cases organized by entity
│   ├── BaseQuestions/    # Base question use cases
│   ├── CustomQuestions/  # Custom question use cases
│   ├── EvaluationSessions/ # Evaluation session use cases
│   └── Students/         # Student use cases
├── Validators/       # FluentValidation validators
└── DependencyInjection.cs # Dependency injection configuration

Domain/              # Core business logic and domain models
├── Abstractions/     # Repository and service interfaces
├── Common/           # Domain common components
├── DomainErrors/     # Domain error definitions
├── DomainEvents/     # Domain events
├── Entities/         # Domain entities
├── Primitives/       # Primitive types and base classes
├── Specifications/   # Specification pattern
└── ValueObjects/     # Value objects

Infrastructure/      # Data persistence and external service implementations
├── Migrations/       # Database migrations
├── Persistence/      # EF Core configuration and repositories
│   ├── Configurations/ # Mapping configurations
│   ├── Repositories/   # Repository implementations
│   └── ValueConverters/ # Custom converters
├── Services/         # External services (OpenAI, etc.)
└── DependencyInjection.cs # Infrastructure configuration

WebAPI/              # API REST entry points and configuration
├── Controllers/      # API controllers
├── Json/             # Custom converters
├── Properties/       # Project configurations
├── appsettings.json  # General configuration
└── Program.cs        # Entry point and configuration
```

## Building and Running

### Prerequisites
- .NET 8.0 SDK
- PostgreSQL 12 or higher
- Visual Studio, VS Code, or command line tools

### Setup Steps
1. **Clone and restore dependencies**:
   ```bash
   git clone <repository-url>
   cd MicroServicio-Evaluacion-Docente
   dotnet restore
   ```

2. **Set up the database**:
   - Ensure PostgreSQL is installed and running
   - Configure the connection string in `WebAPI/appsettings.Development.json`:
   ```json
   {
     "ConnectionStrings": {
       "Database": "Host=localhost;Port=5432;Database=EvaluacionDocente;Username=postgres;Password=your_password"
     }
   }
   ```

3. **Configure OpenAI**:
   - Get a valid OpenAI API key
   - Add the key in `WebAPI/appsettings.Development.json`:
   ```json
    {
      "OpenAISettings": {
        "ApiKey": "key",
        "Model": "gpt-4o-mini",
        "CacheEnabled": true
      }
    }
   ```

4. **Apply migrations**:
   ```bash
   dotnet tool restore
   dotnet ef database update --project Infrastructure --startup-project WebAPI
   ```

### Running the Project
```bash
# Build the project
dotnet build

# Run the application
dotnet run --project WebAPI

# The API will be available at https://localhost:5000
```

The API will be accessible at `https://localhost:5000` and Swagger documentation will be available at `https://localhost:5000/swagger`.

## Development Conventions

### Architecture Patterns
- **Clean Architecture**: Strict separation of concerns between layers
- **CQRS (Command Query Responsibility Segregation)**: Separate models for commands and queries
- **Mediator Pattern**: Using MediatR for handling commands and queries
- **Functional Error Handling**: Using ErrorOr for error propagation
- **Repository Pattern**: Abstract data access through repository interfaces
- **Dependency Injection**: All services are registered and injected via DI container

### Error Handling
- Uses `ErrorOr<T>` for functional error handling instead of exceptions
- Standardized error types: `NotFound`, `Validation`, `Conflict`, `Failure`
- Controllers return appropriate HTTP status codes based on error types

### API Design
- RESTful API with conventional HTTP verbs
- All controllers inherit from `BaseController` for consistent error handling
- CORS configured to allow local frontend development
- JSON serialization with case-insensitive property names
- Strongly-typed ID JSON converters for domain entities

### Testing and Validation
- Input validation using FluentValidation
- CQRS behaviors for validation and unit of work patterns
- Resilience patterns implemented with Polly (retry, circuit breaker)
- Comprehensive repository pattern for testable data access

### Infrastructure Features
- Connection pooling with PostgreSQL for better scalability
- HTTP client with timeout, retry, and circuit breaker for external API calls
- Entity Framework migrations for database schema management
- Proper configuration management via .NET Configuration system
- Asynchronous programming throughout for better performance

### Documentation
- Comprehensive README with architecture diagrams
- Layer-specific documentation in the docs/ folder
- API documentation via Swagger/OpenAPI
- Mermaid diagrams for architecture and domain relationships