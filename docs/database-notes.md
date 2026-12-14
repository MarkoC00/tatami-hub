# Database Notes

## Provider

SQLite via EF Core 10.0.8.

**Database file:** `Diplomski.Prezentacija/diplomski.db`

The `.db` file is excluded from git via `.gitignore`. It is created automatically on first run.

---

## DbContext

`ApplicationDbContext` — `Diplomski.Infrastruktura/Podaci/ApplicationDbContext.cs`

**DbSets:**

| DbSet | Entity |
|-------|--------|
| `Klubovi` | Club |
| `Takmicari` | Competitor |
| `Turniri` | Tournament |
| `TurnirTakmicari` | Enrollment join table |
| `Korisnici` | User accounts |
| `Zreb` | Draw container |
| `ZrebKategorija` | Category within a draw |
| `PrijaveZrebanja` | Competitor position in draw |
| `MeceviZrebanja` | Individual bracket matches |
| `Sezone` | Competition seasons |
| `UzrasneKategorije` | Age categories |
| `TezinskeKategorije` | Weight categories |
| `KataKategorije` | Kata categories |
| `KataKategorijaKlase` | Belt class → kata category map |

---

## Migrations

Location: `Diplomski.Infrastruktura/Migrations/`

Latest migration: `PrijavaIzborKategorije` — adds nullable `KataKategorijaId` and `TezinskaKategorijaId` to `TurnirTakmicari` (FKs to `KataKategorije` / `TezinskeKategorije`, `ON DELETE SET NULL`). Existing enrollments keep null = automatic category in the draw. The generated `UpdateData` calls only set the two new columns to null on seeded rows.

Previous migration: `KotizacijaRsdEur` — replaces `Valuta` + `KontenzacijaPojedinacne/Ekipne` with four fee columns (`KotizacijaPojedinacneRsd`, `KotizacijaEkipneRsd`, `KotizacijaPojedinacneEur`, `KotizacijaEkipneEur`). Existing amounts move to the RSD columns when `Valuta` was RSD, otherwise (EUR/USD) to the EUR columns.

**Add migration:**

```bash
dotnet ef migrations add <NazivMigracije> \
  --project Diplomski.Infrastruktura \
  --startup-project Diplomski.Prezentacija
```

**Apply migration:**

```bash
dotnet ef database update \
  --project Diplomski.Infrastruktura \
  --startup-project Diplomski.Prezentacija
```

---

## Seeding

### DataSeed (migration-time)

Run once inside a migration's `Up()` method. Seeds:

- 10 clubs with 20–50 competitors each (fixed random seed `42` for reproducibility)
- 60 fixed competitors (IDs 1001–1060) assigned to club 5, all born 2001, controlled age/weight for demo brackets
- 3 tournaments with enrollments: 2 upcoming + 1 seeded `UToku` ("Mali Karate Kup 2026")

### Tournament season backfill (runtime)

On every app start (after `SksSeed` and `DemoZrebSeed`), tournaments with `SezonaId = NULL` get the active season (`ExecuteUpdate`, logged with the count). Relational databases only.

### SksSeed (runtime, idempotent)

Runs on every app start. Skips if `Sezone` table is non-empty.

Seeds the full SKS (Karate Savez Srbije) 2025/2026 season:
- 18 `UzrasneKategorije` (age cohorts)
- 224 `TezinskeKategorije` (weight categories across 3 competition types)
- 122 `KataKategorije` (kata categories)

After seeding, assigns the active season to any existing tournaments missing `SezonaId`.

### DemoZrebSeed (runtime, idempotent)

Runs on every app start. Skips if the demo tournament already exists.

Creates "Kup Srbije 2026 – Demo" with `UToku` status and a pre-built bracket for testing the bracket UI. Includes both fighting and kata categories, individual and team.

---

## Known Warnings

`PendingModelChangesWarning` is suppressed in `ApplicationDbContext`:

```csharp
.ConfigureWarnings(w => w.Ignore(PendingModelChangesWarning))
```

**Why:** `DemoZrebSeed` stores relative date strings (e.g., "today + 30 days") computed at runtime. EF detects a mismatch between the migration snapshot and runtime model because the seed data values differ. This is intentional and safe.

---

## Model Constraints

- `Korisnik.KorisnikIme` — unique index
- Decimal precision: fees and weights stored with 2 decimal places (`ZaokruziTezinuNaDveDecimale` migration)
- Cascade behavior: foreign keys use `Cascade`, `SetNull`, or `Restrict` as appropriate per relationship
