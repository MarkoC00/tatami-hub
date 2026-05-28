# Architecture

## Solution Structure

Clean Architecture with four layers and an Angular SPA:

```text
Diplomski.Domen          → Domain entities and enums (no dependencies)
Diplomski.Aplikacija     → Interfaces, DTOs, services, FluentValidation validators
Diplomski.Infrastruktura → EF Core (SQLite), repositories, migrations, seed data
Diplomski.Prezentacija   → ASP.NET Core Minimal APIs, endpoint registration, mappers
diplomski-frontend       → Angular 21 SPA
```

## Architectural Patterns

### Minimal APIs

Endpoints are registered as extension methods:

* `MapAuthEndpoints`
* `MapKlubEndpoints`
* `MapTakmicarEndpoints`
* `MapTurnirEndpoints`
* `MapPrijaveEndpoints`
* `MapAdminEndpoints`
* `MapSksEndpoints`
* `MapStatistikeEndpoints`

Defined in `Program.cs`.

No MVC controllers are used.

### Repository Pattern

* Repository implementations:
  `Diplomski.Infrastruktura/Repos/`

* Interfaces:
  `Diplomski.Aplikacija/Interfejsi/`

Repositories are async-first.

### Mapping

Manual mapping only.

Pattern:

```csharp
IMapiranje<TEntity, TDto>
```

Interface methods: `UDto()` and `UEntitet()`.

Location:

```text
Diplomski.Prezentacija/Mapiranje/
```

AutoMapper is intentionally not used.

### Validation

FluentValidation validators live in:

```text
Diplomski.Aplikacija/Validacija/
```

## Tournament Draw System

**Services** (`Diplomski.Aplikacija/Servisi/`):

- `TurnirServisZrebanja` — bracket generation, draw retrieval, winner propagation
- `TurnirServis` — enrollment date validation (`MozeLiTakmicarDaSePrijavi`)
- `AuthServis` — registration, login, JWT generation

Hierarchy:

```text
Zreb
└── ZrebKategorija
    ├── PrijavaZrebanja
    └── MecZrebanja
```

## Bracket Rules

* ≤16 contestants:

  * single leg

* 17–32 contestants:

  * two legs
  * grand final
  * grand 3rd place

* BYEs distributed randomly to nearest power-of-2 bracket size

* 3rd place match only exists when category has ≥4 contestants

### Match Legs

```text
MecZrebanja.Noga
```

* `1` or `2` = bracket leg
* `null` = grand final / grand 3rd place

## Category Detection

Based on `ZrebKategorija.Naziv` prefix:

### Fighting Brackets

* `Borbe •`
* `Ekipno borbe •`

### Flat Draw Lists

* `Kate •`
* `Ekipno kate •`
