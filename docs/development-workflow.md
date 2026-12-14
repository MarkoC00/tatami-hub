# Development Workflow

## Prerequisites

- .NET 10 SDK or newer — `global.json` pins `10.0.300` with `rollForward: latestMajor`, so a newer SDK (e.g. 11.x, installed by Visual Studio updates) also builds the project. The app still targets `net10.0` and needs the .NET 10 runtime.
- Node.js (npm 10+)
- Angular CLI (`npm install -g @angular/cli`)
- dotnet-ef tool: `dotnet tool restore` (installs from `.config/dotnet-tools.json`)

---

## Running the Backend

```bash
cd Diplomski.Prezentacija
dotnet run
```

- HTTP: `http://localhost:5000`
- HTTPS: `https://localhost:5001`
- Swagger UI: `http://localhost:5000` (development only)
- Environment: `ASPNETCORE_ENVIRONMENT=Development` (set in `launchSettings.json`)

Build only:

```bash
dotnet build
```

---

## Running the Frontend

```bash
cd diplomski-frontend
npm install      # first time only
ng serve
```

- App: `http://localhost:4200`
- Proxy: none — Angular calls the backend directly at `http://localhost:5000`

---

## EF Core Migrations

Always specify both `--project` and `--startup-project`:

**Add a migration:**

Stop a running backend (and Visual Studio's build host) first — they lock `Diplomski.Prezentacija/bin/*.dll` and `migrations add` fails to build.

```bash
dotnet ef migrations add <NazivMigracije> \
  --project Diplomski.Infrastruktura \
  --startup-project Diplomski.Prezentacija
```

**Apply to database:**

```bash
dotnet ef database update \
  --project Diplomski.Infrastruktura \
  --startup-project Diplomski.Prezentacija
```

**Roll back one migration:**

```bash
dotnet ef database update <PreviousMigrationName> \
  --project Diplomski.Infrastruktura \
  --startup-project Diplomski.Prezentacija
```

Migrations folder: `Diplomski.Infrastruktura/Migrations/`

---

## Database Seeding

Three seed strategies run automatically on startup:

| Seed | Trigger | Content |
|------|---------|---------|
| `DataSeed` | Migration-time (in migration Up()) | 10 clubs, ~20–50 competitors each + 60 fixed competitors (IDs 1001–1060), 3 tournaments (2 upcoming + 1 UToku) |
| `SksSeed` | Runtime, idempotent (skips if Sezone not empty) | Full SKS 2025/2026 season: 18 age categories, 224 weight categories, 122 kata categories |
| `DemoZrebSeed` | Runtime, idempotent (skips if demo tournament exists) | Demo tournament "Kup Srbije 2026 – Demo" with UToku status and bracket for UI testing |

If the database is reset, all three re-seed on the next `dotnet run`.

---

## Default Credentials

These are seeded from `appsettings.json` and exist in every fresh database:

| Account | Username | Password | Role |
|---------|----------|----------|------|
| Administrator | `Marko` | `0909` | Admin |
| Demo club | `judoklub` | `judo1234` | Klub |

---

## Session Workflow

Typical development session:

1. Start the backend: `cd Diplomski.Prezentacija && dotnet run`
2. Start the frontend: `cd diplomski-frontend && ng serve`
3. Log in as `Marko` / `0909` (admin) or `judoklub` / `judo1234` (club)
4. Use Swagger at `http://localhost:5000` for direct API testing

---

## Testing

```bash
dotnet test
```

Runs from the solution root. The test project is `Diplomski.Tests`. See `docs/testing-guide.md` for details.
