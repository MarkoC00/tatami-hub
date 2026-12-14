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

## Domain Entities

| Entity | Key Fields | Relations |
|--------|-----------|-----------|
| `Klub` | Id, Naziv, Grad, Drzava, Adresa, PostanskiBroj, Email, BrojTelefona, Trener | → Takmicar, → Turnir |
| `Korisnik` | Id, KorisnikIme, LozinkaHash, Uloga, KlubId | → Klub |
| `Takmicar` | Id, KlubId, Ime, Prezime, DatumRodjenja, Pol, Tezina, Pojas | → TurnirTakmicar |
| `Turnir` | Id, Naziv, Grad, Status, TipTakmicenja, DatumOdrzavanja, SezonaId, PodnosilacKlubId | → TurnirTakmicar, → Zreb |
| `TurnirTakmicar` | Id, TurnirId, TakmicarId, TipPrijave, KataKategorijaId?, TezinskaKategorijaId? | join table; optional chosen category (FK, `SetNull` on delete) |
| `Sezona` | Id, Naziv, Aktivna | → UzrasnaKategorija, TezinskaKategorija, KataKategorija |
| `Zreb` | Id, TurnirId, NapravljenoU | → ZrebKategorija |
| `ZrebKategorija` | Id, ZrebId, Naziv | → PrijavaZrebanja, MecZrebanja |
| `PrijavaZrebanja` | Id, ZrebKategorijaId, TakmicarId, Pozicija | draw seed slot |
| `MecZrebanja` | Id, ZrebKategorijaId, Noga?, Runda, BrojMecaURundi, Takmicar1Id, Takmicar2Id, PobednikId, JeFinale, JeTreceMesto | |
| `UzrasnaKategorija` | Id, SezonaId, Naziv, Disciplina, GodisteMin?, GodisteMax?, Redosled | |
| `TezinskaKategorija` | Id, SezonaId, UzrasnaKategorijaId, Pol, TipTakmicenja, Klasa?, Oznaka, GranicaDo? | |
| `KataKategorija` | Id, SezonaId, UzrasnaKategorijaId, TipTakmicenja, Apsolutno, Ekipno, Oznaka | → KataKategorijaKlasa |

## Enums

| Enum | Values |
|------|--------|
| `StatusTurnira` | NaCekanju, Aktivan, Odbijen, UToku, Zavrsen |
| `TipPrijave` | PojedinacneKate, PojedinacneBorbe, EkipnoKate, EkipnoBorbe |
| `TipTakmicenja` | Prvenstvo, Kup, Pozivni |
| `Disciplina` | Borbe, Kate |
| `Pol` | muski, zenski |
| `Pojas` | beli, zuti, narandzasti, zeleni, plavi, braon, crni |
| `Klasa` | A, B, C, D, E (kata belt classes) |
| `TezinskaKlasa` | A, B (cadet weight classes only) |
| `Uloga` | Admin, Klub |

## Category Detection

Based on `ZrebKategorija.Naziv` prefix:

### Fighting Brackets

* `Borbe •`
* `Ekipno borbe •`

### Flat Draw Lists

* `Kate •`
* `Ekipno kate •`
