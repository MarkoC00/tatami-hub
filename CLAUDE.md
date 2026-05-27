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
| `Sezona` | Competition season (e.g. "2025/2026") that scopes the SKS category system |
| `UzrasnaKategorija` | Age cohort (Poletarci, Pioniri, Nade, Kadeti, Juniori, Mladi seniori, Seniori), defined by birth-year range and discipline |
| `TezinskaKategorija` | Weight category for fights (borbe), scoped to cohort + gender + competition type |
| `KataKategorija` / `KataKategorijaKlasa` | Kata category (by cohort/belt-class/APS) and its belt-class join rows |

Key enums: `Pol` (gender), `Pojas` (belt level), `TipPrijave` (enrollment type — lives on `TurnirTakmicar`, **not** on `Turnir`; a competitor can be enrolled in multiple categories per tournament), `Disciplina` (Borbe/Kate), `TipTakmicenja` (Prvenstvo/Kup/Pozivni — lives on `Turnir`, selects which category tables the draw uses), `Klasa` (kata belt class A–E), `TezinskaKlasa` (Kadeti weight split A/B).

## Database

SQLite file (`diplomski.db`) created in `Diplomski.Prezentacija/` at runtime. The path is configured in `Program.cs` and can be overridden via `ConnectionStrings:DefaultConnection` in `appsettings.json`.

Migrations live in `Diplomski.Infrastruktura/Migrations/`. Demo seed data (clubs, competitors, 2 tournaments) is applied via `HasData` in the `DataSeed` class.

The SKS category system (`Sezona` + all category tables) is **seeded at runtime, if-empty**, by `SksSeed.Seed(...)` called from `Program.cs` after `Database.Migrate()` — *not* via `HasData`, because that data is admin-editable and `HasData` would fight admin edits on every migration.

> **Note:** `DataSeed` seeds the demo tournaments with relative dates (`DateTime.Today.AddDays(...)`), so the EF model "changes" every day and `Database.Migrate()` would throw `PendingModelChangesWarning`. This is suppressed via `ConfigureWarnings(... Ignore(PendingModelChangesWarning))` in `Program.cs`. Be aware this also hides genuine model/snapshot drift — if a schema change isn't taking effect, this suppression is why.

## Tournament Draw System (SKS category system)

`TurnirServisZrebanja` (in `Diplomski.Aplikacija/Servisi/`) generates the draw using the **Serbian Karate Federation (SKS) category system**, configured per `Sezona`. Results are persisted via `Zreb` → `ZrebKategorija` → `PrijavaZrebanja`. Endpoints: `POST /turniri/{id}/zreb`, `GET /turniri/{id}/draw`, `DELETE /turniri/{id}/draw` (all admin-only).

How grouping works:
- The draw uses the tournament's `SezonaId`; if null, it **falls back to the active season** (`Sezona.Aktivna`). The competition tables used are filtered by the tournament's `TipTakmicenja` (Prvenstvo/Kup/Pozivni).
- **Age cohort** is resolved from the competitor's birth year against `UzrasnaKategorija` rows (per discipline). Cohort year ranges overlap; the deterministic rule picks the cohort with the **greatest `GodisteMin`** (the youngest/most-specific match).
- **Belt → class** mapping lives in `KlasaPojasaHelper` (kata class A–E, and the Kadeti weight A/B split). It is a static mapping, not configurable.
- **Kata** (`PojedinacneKate`) groups by cohort + belt-class; for older cohorts that's a single "svi pojasevi" category. APS categories are seeded/configurable but the individual draw uses per-class. `EkipnoKate` groups by cohort only.
- **Borbe** (`PojedinacneBorbe`) groups by cohort + gender + fixed weight category (and Kadeti A/B class). `EkipnoBorbe` groups by cohort + gender (no weight).
- `ZrebKategorija.Naziv` is a human-readable label rendered directly by the frontend, e.g. `Kate • Seniori • svi pojasevi`, `Borbe • Kadeti • M • A klasa • -52`.

Category data is managed by admins via `MapSksEndpoints` (`/sezone` group) — see the API section.

## Tests

- **`Diplomski.Tests`** — unit and integration tests using xUnit + Moq + EF Core InMemory. `CustomWebApplicationFactory` wires up a test host for integration tests.
- **`Diplomski.Prezentacija.Tests`** — presentation-layer tests.
- Frontend tests use Vitest (`npm test` inside `diplomski-frontend/`).

## API

Swagger UI is available at the backend root (`http://localhost:5000`) in development.

Authentication uses JWT Bearer tokens. Endpoints that require a logged-in club use `RequireAuthorization()` and read `KlubId` from the `ClaimsPrincipal`.

### SKS category configuration API (admin-only)

`MapSksEndpoints` (`Diplomski.Prezentacija/Endpoints/SksEndpoints.cs`) exposes admin CRUD under `/sezone`:
- Seasons: `GET /sezone`, `GET /sezone/{id}` (full config), `POST /sezone`, `PUT /sezone/{id}` (activating one deactivates the rest), `DELETE /sezone/{id}`.
- Age cohorts: `POST /sezone/{sezonaId}/uzrasne`, `PUT /uzrasne/{id}`, `DELETE /uzrasne/{id}` (blocked if weight/kata categories reference it).
- Weight categories: `POST /sezone/{sezonaId}/tezinske`, `PUT /tezinske/{id}`, `DELETE /tezinske/{id}`.
- Kata categories: `POST /sezone/{sezonaId}/kata`, `PUT /kata/{id}`, `DELETE /kata/{id}`.

`Turnir` carries `SezonaId` (nullable) and `TipTakmicenja`; only admins may set `SezonaId` via `PUT /turniri/{id}`.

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
- The admin panel (`AdminComponent`) has a **"Sezone i kategorije"** tab rendering `SezoneAdminComponent` (`features/admin/sezone/`), which manages the SKS season config via `SezonaService` (`core/services/sezona.service.ts`) and models in `core/models/sezona.model.ts`. The tournament form (`TurnirFormComponent`) includes a `tipTakmicenja` selector.
