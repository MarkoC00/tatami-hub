# Testing Guide

## Test Project

**Project:** `Diplomski.Tests`
**Framework:** xUnit 2.5.3
**Mocking:** Moq 4.20.69
**In-memory DB:** Microsoft.EntityFrameworkCore.InMemory
**Integration host:** Microsoft.AspNetCore.Mvc.Testing + TestHost

Run all tests:

```bash
dotnet test
```

Run `dotnet test` to see current pass count. `TurnirDrawServiceTests.cs` is the authoritative test for bracket generation correctness.

---

## Test Files

### Repository Tests (`Repos/`)

Use EF Core InMemory database (not SQLite). Each test creates a fresh context.

| File | Coverage |
|------|----------|
| `KlubRepozitorijumTests.cs` | Club CRUD operations |
| `TakmicarRepozitorijumTests.cs` | Competitor CRUD operations |
| `TurnirRepozitorijumTests.cs` | Tournament CRUD operations |
| `TurnirTakmicarRepozitorijumTests.cs` | Enrollment join-table operations |
| `KataKategorijaRepozitorijumTests.cs` | Kata category CRUD |

### Mapping Tests (`Mapiranje/`)

Test entity ↔ DTO mapping correctness.

| File | Coverage |
|------|----------|
| `KlubMapiranjeTests.cs` | Klub ↔ KlubDto |
| `TakmicarMapiranjeTests.cs` | Takmicar ↔ TakmicarDto |
| `TurnirMapiranjeTests.cs` | Turnir ↔ TurnirDto |

### Service Tests (`Services/`)

Use Moq to mock repositories.

| File | Coverage |
|------|----------|
| `TurnirServiceTests.cs` | Enrollment date validation (MozeLiTakmicarDaSePrijavi) |
| `TurnirDrawServiceTests.cs` | Bracket generation logic |
| `DostupneKategorijeTests.cs` | Kata/weight category choice on enrollment (APS, "-" vs "+" rule, team kata/borbe options) and the draw using the chosen category |

### Integration Tests (`Integration/`)

| File | Coverage |
|------|----------|
| `IntegrationTests.cs` | HTTP-level endpoint tests using TestServer |
| `CustomWebApplicationFactory.cs` | Configures in-memory database for integration host |

---

## Known Issues

### `IntegrationTests.GetKlubovi_ReturnsOk`

This test has a pre-existing conflict that causes it to fail intermittently. It is not a regression — the issue predates the SKS category system changes. All other 14 tests pass reliably.

Do not mark this test as fixed unless the underlying integration setup conflict is resolved.

---

- Frontend: if every suite fails with `Vitest failed to find the runner` (at `angular:test-bed-init`), the persistent Angular build cache is stale. Run `CI=true npx ng test --watch=false` (CI disables the persistent cache) or delete `diplomski-frontend/.angular/cache`.

## Tips

- Repository tests use EF InMemory, not SQLite. This means SQLite-specific behaviors (foreign key enforcement, case-sensitive `LIKE`) are not tested at the repo layer.
- Integration tests use `CustomWebApplicationFactory` which substitutes the real SQLite database with an in-memory database.
- For draw logic correctness, rely on `TurnirDrawServiceTests.cs` which covers bracket generation edge cases (BYEs, legs, winner propagation).
