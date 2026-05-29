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
| `Valuta`        | Currency: EUR / RSD / USD |

## Enrollment Design

A competitor may enroll into multiple categories per tournament.

Each enrollment creates a separate:

```text
TurnirTakmicar
```

row.

`TipPrijave` belongs to enrollment, not to tournament.

## Tournament Status Flow

```text
NaCekanju → submitted by Klub, awaiting admin review
Aktivan   → approved by admin (or created directly by admin); open for enrollment
UToku     → tournament in progress; draw locked
Zavrsen   → finalized; results preserved and publicly visible
Odbijen   → rejected by admin
```

Typical lifecycle: `NaCekanju → Aktivan → UToku → Zavrsen`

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

## SKS Category System

Categories are scoped by:

* season
* discipline
* age cohort
* gender
* competition type

The active season is used automatically when `SezonaId` is null.
