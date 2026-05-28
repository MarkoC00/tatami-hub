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

# EF Core migrations (run from solution root)
dotnet ef migrations add <MigrationName> --project Diplomski.Infrastruktura --startup-project Diplomski.Prezentacija
dotnet ef database update --project Diplomski.Infrastruktura --startup-project Diplomski.Prezentacija
```

### Frontend (Angular 21)

```powershell
cd diplomski-frontend
npm install
npm start        # ng serve → http://localhost:4200
npm test         # Vitest
```

## Session Workflow
- `/clear` — use when switching to an unrelated task; resets context to ~14% baseline.
- `/compact` — use mid-session on a long ongoing task; summarizes history while keeping the thread.
- `/rewind` — use to undo an incorrect Claude response and reprompt cleanly, instead of appending corrections.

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
- **Minimal APIs** — registered as extension methods (`MapKlubEndpoints`, `MapTurnirEndpoints`, etc.) in `Program.cs`. No MVC controllers.
- **Repository pattern** — async repos in `Diplomski.Infrastruktura/Repos/`; interfaces in `Diplomski.Aplikacija/Interfejsi/`.
- **Manual mapping** — `IMapper<TEntity, TDto>` implemented in `Diplomski.Prezentacija/Mapiranje/`. No AutoMapper.
- **FluentValidation** — validators in `Diplomski.Aplikacija/Validacija/`.

## Domain Language

Entity and property names are in Serbian.

| Class | Meaning |
|---|---|
| `Klub` | Sports club |
| `Takmicar` | Competitor |
| `Turnir` | Tournament |
| `TurnirTakmicar` | Enrollment (join table) |
| `Zreb` / `ZrebKategorija` / `PrijavaZrebanja` | Draw / bracket category / bracket entry |
| `MecZrebanja` | Single bracket match (contestants, BYE flags, winner, round, leg) |
| `Sezona` | Competition season scoping the SKS category system |
| `UzrasnaKategorija` | Age cohort (Poletarci → Seniori), defined by birth-year range + discipline |
| `TezinskaKategorija` | Weight category for fights, scoped to cohort + gender + competition type |
| `KataKategorija` | Kata category (cohort/belt-class/APS) |

Key enums: `Pol` (gender), `Pojas` (belt), `TipPrijave` (enrollment type — on `TurnirTakmicar`, **not** on `Turnir`), `Disciplina` (Borbe/Kate), `TipTakmicenja` (Prvenstvo/Kup/Pozivni — on `Turnir`), `Klasa` (A–E), `TezinskaKlasa` (Kadeti A/B), `StatusTurnira` (NaCekanju/Aktivan/Odbijen/**UToku**).

## Database

SQLite (`diplomski.db`) in `Diplomski.Prezentacija/`. Migrations in `Diplomski.Infrastruktura/Migrations/`.

Demo seed (`DataSeed`) uses `DateTime.Today.AddDays(...)` — EF detects daily model changes and would throw `PendingModelChangesWarning`. This is suppressed via `ConfigureWarnings(... Ignore(PendingModelChangesWarning))` in `Program.cs`. **This also hides genuine schema drift** — if a migration isn't taking effect, check this suppression first.

The SKS category system is seeded at runtime (if-empty) by `SksSeed.Seed(...)` in `Program.cs`, not via `HasData`, because it's admin-editable.

## Tournament Draw & Bracket System

`TurnirServisZrebanja` (`Diplomski.Aplikacija/Servisi/`) generates the draw using SKS categories configured per `Sezona` (falls back to `Sezona.Aktivna` if `SezonaId` is null). Results: `Zreb` → `ZrebKategorija` → `PrijavaZrebanja` + `MecZrebanja`.

**Bracket rules:**
- ≤16 contestants → one leg; 17–32 → two legs (up to 16 each) + grand final + grand 3rd place
- BYEs randomly distributed to fill slots to the next power of 2; 3rd place match only when ≥4 contestants
- Category type detected from `ZrebKategorija.Naziv` prefix: `"Borbe •"` / `"Ekipno borbe •"` = fighting bracket; `"Kate •"` / `"Ekipno kate •"` = flat draw list
- Leg matches: `MecZrebanja.Noga = 1 or 2`; grand final / grand 3rd place: `Noga = null`

`StatusTurnira.UToku` — set by admin after draw is generated and enrollment closed. Draw is locked (cannot be deleted); admins can set match winners via the bracket UI.

## Tests

- **`Diplomski.Tests`** — xUnit + Moq + EF InMemory. `CustomWebApplicationFactory` for integration tests.
- **`Diplomski.Prezentacija.Tests`** — presentation-layer tests.
- Frontend: Vitest (`npm test` in `diplomski-frontend/`).

> Known: `GetKlubovi_ReturnsOk` fails due to SQLite+InMemory dual-provider conflict in the test factory. Pre-existing, unrelated to app logic.

## API

Swagger at `http://localhost:5000` in development. Auth: JWT Bearer; `KlubId` read from `ClaimsPrincipal`.

Key endpoints:
- `POST /turniri/{id}/zreb` — generate draw (admin)
- `GET /turniri/{id}/draw` — fetch draw with bracket matches
- `DELETE /turniri/{id}/draw` — delete draw (admin, blocked when `UToku`)
- `PUT /turniri/mecevi/{mecId}/pobednik` — set match winner `{ PobednikId }` (admin)
- `PUT /turniri/{id}/status` — change tournament status `{ Status }` (admin)
- `POST /turniri/{id}/prijava` — enroll competitor `{ TakmicarId, TipoviPrijave[] }` (klub)
- SKS config: full CRUD under `/sezone` — see `MapSksEndpoints` in `Diplomski.Prezentacija/Endpoints/SksEndpoints.cs`

`Turnir` carries `SezonaId` (nullable) and `TipTakmicenja`; only admins may set `SezonaId`.

## Authentication & Seed Accounts

Seeded at startup in `Program.cs` (not via EF migrations). Credentials from `appsettings.json`.

| Uloga | KorisnikIme | Lozinka | KlubId |
|---|---|---|---|
| Admin | `Marko` | `0909` | — |
| Klub | `judoklub` | `judo1234` | 1 (Judo Klub Beograda) |

## Enrollment Design

A competitor can enroll in **multiple categories** (`TipPrijave`) per tournament — each is a separate `TurnirTakmicar` row. `TipPrijave` is **not** a field on `Turnir` (removed in migration `UkloniTipPrijaveIzTurnira`).

## Frontend Architecture

See `diplomski-frontend/CLAUDE.md` for Angular conventions, component locations, and auth patterns.
