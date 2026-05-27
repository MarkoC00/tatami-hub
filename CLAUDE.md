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

Key enums: `Pol` (gender), `Pojas` (belt level), `TipPrijave` (enrollment type — lives on `TurnirTakmicar`, **not** on `Turnir`; a competitor can be enrolled in multiple categories per tournament).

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

Swagger UI is available at the backend root (`http://localhost:5000`) in development.

Authentication uses JWT Bearer tokens. Endpoints that require a logged-in club use `RequireAuthorization()` and read `KlubId` from the `ClaimsPrincipal`.

## Authentication & Seed Accounts

User accounts (`Korisnik`) are seeded at startup in `Program.cs` (not via EF migrations). Credentials come from `appsettings.json`.

| Uloga | KorisnikIme | Lozinka | KlubId |
|---|---|---|---|
| Admin | `Marko` | `0909` | — |
| Klub | `judoklub` | `judo1234` | 1 (Judo Klub Beograda) |

To add more seed accounts, follow the pattern in `Program.cs` under the startup scope block.

## Enrollment Design

A competitor (`Takmicar`) can be enrolled in **multiple categories** (`TipPrijave`) for the same tournament. Each enrollment is a separate `TurnirTakmicar` row. The endpoint `POST /turniri/{id}/prijava` accepts `TurnirPrijavaDto` (`TakmicarId` + `List<TipPrijave> TipoviPrijave`) and skips any categories the competitor is already enrolled in.

`TipPrijave` is **not** a field on `Turnir` — it was removed in migration `UkloniTipPrijaveIzTurnira`.

## Frontend Architecture

Angular 21 SPA in `diplomski-frontend/`. Key conventions:
- All custom identifiers (methods, fields, variables) are in **Serbian**. Framework/Angular names stay in English.
- Services use `BehaviorSubject` for shared state (e.g. `TurnirService.turniri$`).
- Auth state is managed by `AuthService` using Angular Signals (`signal<>`). Guards: `authGuard`, `adminGuard`, `klubGuard`.
- HTTP errors are handled globally in `authInterceptor` (401 → logout, 403/500 → toast).
- Toast notifications use a signal-based `ToastService`; do **not** use `BehaviorSubject` for it.
- `MainLayoutComponent` wraps all authenticated pages. Auth pages (`/login`, `/registracija`) are outside the layout.
