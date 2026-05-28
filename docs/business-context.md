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

## Enrollment Design

A competitor may enroll into multiple categories per tournament.

Each enrollment creates a separate:

```text
TurnirTakmicar
```

row.

`TipPrijave` belongs to enrollment, not to tournament.

## Tournament Status Flow

Important statuses:

```text
NaCekanju
Aktivan
UToku
Odbijen
```

### UToku Rules

When `StatusTurnira.UToku` is set:

* draw becomes locked
* draw deletion is blocked
* admins may set winners through bracket UI

## SKS Category System

Categories are scoped by:

* season
* discipline
* age cohort
* gender
* competition type

The active season is used automatically when `SezonaId` is null.
