# CLAUDE.md

This file provides guidance to Claude Code (claude.ai/code) when working with code in this repository.

## Commands

### Backend (.NET 10)

```powershell
# Build
dotnet build

# Run API (serves on http://localhost:5000, https://localhost:5001)
cd Diplomski.Prezentacija
dotnet run

# Run all tests
dotnet test

# Run a single test project
dotnet test Diplomski.Tests/Diplomski.Tests.csproj

# EF Core migrations (run from solution root)
dotnet ef migrations add <MigrationName> --project Diplomski.Infrastruktura --startup-project Diplomski.Prezentacija
dotnet ef database update --project Diplomski.Infrastruktura --startup-project Diplomski.Prezentacija
```

### Frontend (Angular 21)

```powershell
cd diplomski-frontend
npm install
npm start        # ng serve → http://localhost:4200
npm run build
npm test         # Vitest
```

## Architecture

Clean Architecture with four layers and an Angular SPA:

```
Diplomski.Domen          → Domain entities and enums (no dependencies)
Diplomski.Aplikacija     → Interfaces, DTOs, services, FluentValidation validators
Diplomski.Infrastruktura → EF Core (SQLite), repositories, migrations, seed data
Diplomski.Prezentacija   → ASP.NET Core Minimal APIs, endpoint registration, mappers
diplomski-frontend       → Angular 21 SPA (separate build/test pipeline)
```

**Key patterns:**
- **Minimal APIs** — endpoints are registered as extension methods (`MapKlubEndpoints`, `MapTurnirEndpoints`, etc.) and called from `Program.cs`. No MVC controllers.
- **Repository pattern** — async repositories in `Diplomski.Infrastruktura/Repos/`. Interfaces live in `Diplomski.Aplikacija/Interfejsi/`.
- **Manual mapping** — a generic `IMapper<TEntity, TDto>` interface with hand-written implementations in `Diplomski.Prezentacija/Mapiranje/`. No AutoMapper.
- **FluentValidation** — validators in `Diplomski.Aplikacija/Validacija/`, registered via DI.

## Domain Language

Entity and property names are in Serbian. Core entities:

| Class | Meaning |
|---|---|
| `Klub` | Sports club |
| `Takmicar` | Competitor |
| `Turnir` | Tournament |
| `TurnirTakmicar` | Enrollment (join table) |
| `Zreb` / `ZrebKategorija` / `PrijavaZrebanja` | Draw / bracket category / bracket entry |

Key enums: `Pol` (gender), `Pojas` (belt level), `TipPrijave` (enrollment type).

## Database

SQLite file (`diplomski.db`) created in `Diplomski.Prezentacija/` at runtime. The path is configured in `Program.cs` and can be overridden via `ConnectionStrings:DefaultConnection` in `appsettings.json`.

Migrations live in `Diplomski.Infrastruktura/Migrations/`. Seed data is applied via the `SeedData` migration and the `DataSeed` class.

## Tournament Draw System

`TurnirServisZrebanja` (in `Diplomski.Aplikacija/Servisi/`) contains the draw/bracket generation logic. It groups competitors into weight and age categories, then assigns bracket positions. Results are persisted via `Zreb` → `ZrebKategorija` → `PrijavaZrebanja`. The relevant endpoints are `POST /turniri/{id}/zreb`, `GET /turniri/{id}/draw`, and `DELETE /turniri/{id}/draw`.

## Tests

- **`Diplomski.Tests`** — unit and integration tests using xUnit + Moq + EF Core InMemory. `CustomWebApplicationFactory` wires up a test host for integration tests.
- **`Diplomski.Prezentacija.Tests`** — presentation-layer tests.
- Frontend tests use Vitest (`npm test` inside `diplomski-frontend/`).

## API

Swagger UI is available at the backend root (`http://localhost:5000`) in development. No authentication is implemented.
