# Kalapila — Migrated to .NET 8 + EF Core + Repository Pattern

## What Changed

| Old | New |
|-----|-----|
| .NET Framework 4.7.2 (Data) + .NET Core 3.0 (Web) | **.NET 8** throughout |
| Dapper with raw SQL strings | **Entity Framework Core 8** |
| Hardcoded `SqlConnection` in service | **Repository pattern** via DI |
| `Startup.cs` | **`Program.cs`** (minimal hosting model) |
| SQL Server only | **SQL Server OR MySQL** — switch in config |

---

## Project Structure

```
Kalapila.sln
├── Pandithan.Project.Kalapila.Data/
│   ├── Entities/               ← EF Core entity classes (DB tables)
│   ├── Context/
│   │   └── KalapilaDbContext.cs
│   ├── Repositories/
│   │   ├── Interfaces/         ← IRepository<T>, IUserRepository, etc.
│   │   └── Implementations/    ← EF Core implementations
│   ├── Services/
│   │   └── KalaPilaService.cs  ← Orchestration layer (was Dapper service)
│   ├── Models/
│   │   └── KalapilaModels.cs   ← View/DTO models (unchanged shape)
│   ├── Extensions/
│   │   └── ServiceCollectionExtensions.cs  ← One-call DI registration
│   └── Migrations/             ← EF Core migrations
│
└── Pandithan.Project.KalaPila.Website/
    ├── Program.cs              ← .NET 8 minimal host
    ├── Hubs/ChatHub.cs
    └── appsettings.json
```

---

## Switching Between SQL Server and MySQL

Only **`appsettings.json`** needs to change — no code modifications required.

### SQL Server (default)
```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Server=localhost;Database=Pandithan_KalaPila;Trusted_Connection=True;"
  },
  "DatabaseProvider": {
    "Type": "SqlServer"
  }
}
```

### MySQL
```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Server=localhost;Port=3306;Database=Pandithan_KalaPila;User=root;Password=yourpassword;"
  },
  "DatabaseProvider": {
    "Type": "MySql"
  }
}
```

---

## Running Migrations

From the **solution root**:

```bash
# Apply migrations (SQL Server)
dotnet ef database update \
  --project Pandithan.Project.Kalapila.Data \
  --startup-project Pandithan.Project.KalaPila.Website

# Add a new migration
dotnet ef migrations add YourMigrationName \
  --project Pandithan.Project.Kalapila.Data \
  --startup-project Pandithan.Project.KalaPila.Website
```

---

## Repository Pattern

Each aggregate has its own interface + implementation:

| Interface | Implementation |
|-----------|---------------|
| `IUserRepository` | `UserRepository` |
| `ITopicRepository` | `TopicRepository` |
| `ICompetorRepository` | `CompetorRepository` |
| `IMessageRepository` | `MessageRepository` |
| `IVoteRepository` | `VoteRepository` |

All implement the generic `IRepository<TEntity>` base with `GetByIdAsync`, `FindAsync`, `AddAsync`, `Update`, `Remove`, `SaveChangesAsync`.

The `KalaPilaService` takes all repositories via constructor injection and contains the business logic — controllers should inject `KalaPilaService` directly.
