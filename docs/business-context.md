# Business Context

## Domain Language

Entity and property names are Serbian.

| Class                | Meaning            |
| -------------------- | ------------------ |
| `Klub`               | Sports club        |
| `Takmicar`           | Competitor         |
| `Turnir`             | Tournament         |
| `TurnirTakmicar`     | Enrollment         |
| `Zreb`               | Draw               |
| `MecZrebanja`        | Bracket match      |
| `Sezona`             | Competition season |
| `UzrasnaKategorija`  | Age cohort         |
| `TezinskaKategorija` | Weight category    |
| `KataKategorija`     | Kata category      |
| `ZrebKategorija`     | Category within a draw |
| `PrijavaZrebanja`    | Competitor entry in draw category |

## Important Enums

| Enum            | Meaning          |
| --------------- | ---------------- |
| `Pol`           | Gender           |
| `Pojas`         | Belt             |
| `TipPrijave`    | Enrollment type  |
| `Disciplina`    | Borbe / Kate     |
| `TipTakmicenja` | Tournament type  |
| `Klasa`         | A–E class        |
| `StatusTurnira` | Tournament state |
| `Uloga`         | User role: Admin / Klub |
| `TezinskaKlasa` | Weight tier: A / B |

## Takmičar (Competitor) Age

A competitor must be at least **3** and at most **80** years old on the day of entry; a birth date in the future is invalid. Enforced in the frontend (`opsegGodina(3, 80)`) and the backend (`TakmicarValidator`).

## Kotizacija (Entry Fees)

A tournament always stores four fee amounts — no currency selector: individual and team fees, each in RSD and in EUR (`KotizacijaPojedinacneRsd`, `KotizacijaEkipneRsd`, `KotizacijaPojedinacneEur`, `KotizacijaEkipneEur`). All are required and `>= 0`; a value of 0 is hidden on the tournament detail page (shown as e.g. `1500 RSD / 13 EUR`).

## Enrollment Design

A competitor may enroll into multiple categories per tournament.

Each enrollment creates a separate:

```text
TurnirTakmicar
```

row.

`TipPrijave` belongs to enrollment, not to tournament.

### Choosing the concrete category on enrollment

When a club checks an individual type it also picks the concrete category (`/dostupne-kategorije`, computed in `TurnirServisZrebanja.IzracunajDostupne`):

- **Pojedinačne Kate** — every individual (non-team) kata category of the competitor's age group whose classes include the belt class, **including APS**. The club may pick several (e.g. C class and APS); each becomes its own `TurnirTakmicar` row.
- **Pojedinačne Borbe** — exactly one weight category of the competitor's age group, gender and class. Allowed: every "-" category whose limit is ≥ the competitor's weight (29 kg → -30, -34, -38…). The "+" category is allowed only when no "-" category fits. Without a recorded weight all categories are offered. The one the automatic draw would pick is preselected (`Podrazumevana`).
- **Ekipno Kate** — the team kata category of the age group (SKS config has one per age group; no belt check). Exactly one; stored in `KataKategorijaId` of the team row.
- **Ekipno Borbe** — no categories to choose; the group (age group + gender) is only shown.
- The draw uses the chosen category; enrollments without a choice (older data) or whose category was deleted from the season config fall back to the automatic choice.

## Tournament Season

Every tournament belongs to an admin-created season (SKS category config). On creation it gets the **active** season (Admin may choose another); without an active season the tournament cannot be created. Tournaments created before this rule get the active season on app start (see `docs/database-notes.md`).

## Tournament Status Flow

```text
NaCekanju → submitted by Klub, awaiting admin review
Aktivan   → approved by admin (or created directly by admin); open for enrollment
UToku     → tournament in progress; draw locked
Zavrsen   → finalized; results preserved and publicly visible
Odbijen   → rejected by admin
```

Typical lifecycle: `NaCekanju → Aktivan → UToku → Zavrsen`

Public visibility (non-admin): `Aktivan`, `UToku` and `Zavrsen` tournaments are listed and can be opened; `NaCekanju` and `Odbijen` only by the admin (and the submitting club via `/moj-klub/turniri`).

> Frontend note (2026-12): the admin *Turniri* tab no longer offers draw generation/deletion or the `Aktivan → UToku` start button; the draw workflow is being redesigned. Backend endpoints and rules are unchanged.

### UToku Rules

When `StatusTurnira.UToku` is set:

- draw becomes locked
- draw deletion is blocked
- admins may set match winners through bracket UI

### Zavrsen Rules

When `StatusTurnira.Zavrsen` is set:

- bracket view remains visible (read-only; winner changes blocked)
- tournament and results visible to unauthenticated users
- transition only possible from UToku, set by admin after all finals have winners

### Status shown to users

The badge on lists and the detail page is computed on the frontend (`core/utils/status-turnira.ts`) from the stored status and dates, in this order: **Turnir završen** (status `Zavrsen` or all tournament days passed) → **U toku** (status `UToku`) → **Prijave od <datum>** (registration not open yet) → **Prijave aktivne** (registration deadline in the future) → **Prijave zatvorene**. The stored `Aktivan` status only means the tournament was approved by the admin.

## SKS Category System

Categories are scoped by:

* season
* discipline
* age cohort
* gender
* competition type

The active season is used automatically when `SezonaId` is null.
