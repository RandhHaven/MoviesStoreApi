# StoreMovie API - Development Prompts & Guidelines

## Project Overview

**StoreMovie API** is a .NET 6 REST API project built with clean architecture principles, CQRS pattern, and Entity Framework Core.

- **Target Framework**: .NET 6
- **C# Version**: 10.0
- **Database**: Entity Framework Core
- **Architecture**: Clean Architecture with CQRS (Commands/Queries)

---

## Project Structure

```
src/
├── StoreMovie.Api.Domain/              # Domain entities and business logic
│   └── Entities/Configuration/         # Domain models (Province, Sales, Bank, Promotion)
├── StoreMovie.Api.Application/         # Application logic (Commands, Queries, Handlers)
│   ├── Areas/                          # Feature areas (Bank, Sales, Promotion, User)
│   ├── Common/EntitiesDto/            # Data Transfer Objects
│   └── DependencyInjection.cs          # Service registration
├── StoreMovie.Api.Infrastructure/      # Data access, migrations, persistence
│   ├── Migrations/                     # EF Core migrations
│   └── Persistence/ApplicationDbContext.cs
├── StoreMovie.Api.WebUI/               # API endpoints and controllers
│   ├── Areas/                          # Feature controllers
│   └── SharedController/
└── tests/
    └── StoreMovie.Application.IntegrationTests/
```

---

## Key Entities

### Configuration Entities
- **Province**: Geographic configuration with `Guid Id`, `int Code`, `string Description`, `int CountryCode`
- **Sales**: Sales configuration entity
- **Bank**: Banking configuration entity
- **Promotion**: Promotional configuration entity

### Key Characteristics
- All entities use `[Key]` and `[DatabaseGenerated(DatabaseGeneratedOption.Identity)]`
- Navigation properties for relationships (e.g., `Country Country`)
- Private setters on Id properties for encapsulation

---

## CQRS Pattern Usage

### Commands (Create/Update/Delete Operations)

**Structure:**
```
Areas/[FeatureArea]/Commands/[Action]/
├── [Action]Command.cs           # Command request
└── [Action]CommandHandler.cs    # Command handler logic
```

**Examples:**
- `CreateBankCommand` / `CreateBankCommandHandler`
- `UpdateBankCommand` / `UpdateBankCommandHandler`
- `DeleteBankCommand` / `DeleteBankCommandHandler`

### Queries (Read Operations)

**Structure:**
```
Areas/[FeatureArea]/Queries/[Action]/
├── [Action]Query.cs             # Query request
└── [Action]QueryHandler.cs      # Query handler logic
```

**Examples:**
- `GetBankAllQuery` / `GetBankAllQueryHandler`

### DTOs (Data Transfer Objects)

**Location:** `src/StoreMovie.Api.Application/Common/EntitiesDto/ConfigurationDto/`

**Examples:**
- `BankDto.cs`
- `SalesDto.cs`

---

## Development Workflow

### Creating a New Feature

When adding a new CRUD feature for an entity:

1. **Create Domain Entity**
   - Location: `src/StoreMovie.Api.Domain/Entities/[Category]/[Entity].cs`
   - Include: `[Key]`, `[DatabaseGenerated(DatabaseGeneratedOption.Identity)]`, navigation properties

2. **Create DTO**
   - Location: `src/StoreMovie.Api.Application/Common/EntitiesDto/[Category]Dto/[Entity]Dto.cs`
   - Map from domain entity

3. **Create CQRS Operations**
   - **Command**: `Areas/[FeatureArea]/Commands/[Action]/[Action][Entity]Command.cs`
   - **Handler**: `Areas/[FeatureArea]/Commands/[Action]/[Action][Entity]CommandHandler.cs`
   - **Query**: `Areas/[FeatureArea]/Queries/[Action]/Get[Entity][Type]Query.cs`
   - **Handler**: `Areas/[FeatureArea]/Queries/[Action]/Get[Entity][Type]QueryHandler.cs`

4. **Register in DependencyInjection.cs**
   - Location: `src/StoreMovie.Api.Application/DependencyInjection.cs`
   - Register handlers and services

5. **Create Controller**
   - Location: `src/StoreMovie.Api.WebUI/Areas/[Feature]/Controllers/`
   - Inherit from `ApiControllerBase`
   - Use injected command/query handlers

6. **Create Integration Tests**
   - Location: `tests/StoreMovie.Application.IntegrationTests/AreasTest/[Feature]/`
   - Test: Create, Read, Update, Delete operations
   - Follow existing test patterns

### Database Changes

1. Create migration: `dotnet ef migrations add [MigrationName]`
2. Update `ApplicationDbContext.cs` with new `DbSet<T>` properties
3. Add DbSet reference in migration
4. Apply migration: `dotnet ef database update`

---

## Testing Guidelines

### Integration Test Structure

- **Location**: `tests/StoreMovie.Application.IntegrationTests/AreasTest/`
- **Pattern**: Feature → Command/Query → Tests
- **Examples**:
  - `CreateBankCommandHandlerTests.cs`
  - `UpdateBankCommandTests.cs`
  - `DeleteBankCommandTests.cs`
  - `GetBankAllQueryHandlerTests.cs`

### Test Naming Convention

- Handler tests: `[Command/Query]HandlerTests.cs`
- Command/Query tests: `[Command/Query]Tests.cs`
- Test methods: `[Scenario]_[Expected]` or `Should_[ExpectedBehavior]_When_[Condition]`

---

## Common Patterns

### Creating a Command Handler

```csharp
public class Create[Entity]CommandHandler : IRequestHandler<Create[Entity]Command, [Entity]Dto>
{
    private readonly IApplicationDbContext _context;
    
    public Create[Entity]CommandHandler(IApplicationDbContext context)
    {
        _context = context;
    }
    
    public async Task<[Entity]Dto> Handle(Create[Entity]Command request, CancellationToken cancellationToken)
    {
        var entity = new [Entity] { /* properties */ };
        _context.[Entities].Add(entity);
        await _context.SaveChangesAsync(cancellationToken);
        
        return new [Entity]Dto { /* map properties */ };
    }
}
```

### Creating a Query Handler

```csharp
public class Get[Entity]AllQueryHandler : IRequestHandler<Get[Entity]AllQuery, List<[Entity]Dto>>
{
    private readonly IApplicationDbContext _context;
    
    public Get[Entity]AllQueryHandler(IApplicationDbContext context)
    {
        _context = context;
    }
    
    public async Task<List<[Entity]Dto>> Handle(Get[Entity]AllQuery request, CancellationToken cancellationToken)
    {
        return await _context.[Entities]
            .Select(e => new [Entity]Dto { /* map */ })
            .ToListAsync(cancellationToken);
    }
}
```

---

## AI Assistant Instructions for Team

### When Asking for Help:

1. **Specify the Feature Area**
   - Example: "Create a new CRUD feature for the Movie entity in the MovieConfiguration area"

2. **Provide Context**
   - Entity properties and relationships
   - Any special business logic
   - Related entities

3. **Request Level**
   - Full implementation (all files)
   - Specific files only (Commands, Handlers, Tests, etc.)
   - Code review/validation

### Common Prompts:

- **"Create a complete CRUD feature for [Entity]"**
  - Generates: Command/Query classes, Handlers, DTOs, Controller, Tests

- **"Add validation to [Entity]Command"**
  - Adds: FluentValidation rules, error handling

- **"Create a migration for [Entity]"**
  - Generates: Migration file, DbContext update

- **"Write integration tests for [Entity] operations"**
  - Creates: Complete test suite following project patterns

- **"Generate a query handler for [specific operation]"**
  - Creates: Query class and handler with proper CQRS pattern

---

## Code Style & Conventions

- **Namespaces**: Follow folder structure
- **Naming**: PascalCase for classes, camelCase for properties (private)
- **Access Modifiers**: Use private setters on entity Ids for encapsulation
- **Async/Await**: Use async operations consistently
- **DTOs**: Map from entities, use for API responses
- **Validation**: Use FluentValidation in command handlers

---

## Git Workflow

- **Repository**: `https://dev.azure.com/MoviesStore/MoviesStoreApi/_git/MoviesStoreApi`
- **Main Branch**: `main`
- **Feature Branches**: `feature/[feature-name]`
- **Bug Branches**: `bugfix/[bug-name]`

---

## Useful Commands

```powershell
# Build solution
dotnet build

# Run tests
dotnet test

# Create migration
dotnet ef migrations add [MigrationName] --project src\StoreMovie.Api.Infrastructure --startup-project src\StoreMovie.Api.WebUI

# Update database
dotnet ef database update --project src\StoreMovie.Api.Infrastructure --startup-project src\StoreMovie.Api.WebUI

# Run API
dotnet run --project src\StoreMovie.Api.WebUI
```

---

## Resources & References

- **Entity Framework Core**: [EF Core Documentation](https://docs.microsoft.com/ef/core/)
- **MediatR (CQRS)**: [MediatR GitHub](https://github.com/jbogard/MediatR)
- **FluentValidation**: [FluentValidation GitHub](https://github.com/FluentValidation/FluentValidation)
- **.NET 6 Features**: [.NET 6 Release Notes](https://github.com/dotnet/core/releases/tag/v6.0.0)

---

## Contact & Support

For questions about project structure or development guidelines, refer to the git repository documentation or contact the development team.
