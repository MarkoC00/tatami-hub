# CLAUDE.md

This repository uses modular Claude documentation. Load only the relevant files for the current task.
## Tech Stack

- Frontend: Angular 21 (standalone components, no NgModules)
- Backend: .NET 10 (ASP.NET Core Minimal APIs)
- Database: SQLite (EF Core 10)

## Commands

**Backend**

```bash
dotnet build
cd Diplomski.Prezentacija && dotnet run
# API: http://localhost:5000 / https://localhost:5001
```

**Frontend**

```bash
cd diplomski-frontend
npm install
ng serve
# App: http://localhost:4200
```
## Documentation Map

### Core Architecture

* `docs/architecture.md`

  * Clean Architecture layers
  * Backend structure
  * Design patterns
  * Tournament draw system overview

### API & Backend

* `docs/api-reference.md`

  * Endpoint conventions
  * Authentication
  * Tournament/draw endpoints
  * SKS endpoints
  * DTO and mapping expectations

### Business Rules

* `docs/business-context.md`

  * Serbian domain terminology
  * Tournament rules
  * Enrollment logic
  * Category system
  * Status transitions

### Development Workflow

* `docs/development-workflow.md`

  * Build/run commands
  * EF migrations
  * Session workflow
  * Local environment setup

### Frontend

* `diplomski-frontend/CLAUDE.md` — frontend documentation index (loads `diplomski-frontend/docs/`)

### Database

* `docs/database-notes.md`

  * SQLite details
  * Seed behavior
  * Migration caveats
  * Runtime SKS seeding

### Testing

* `docs/testing-guide.md`

  * Test projects
  * Integration setup
  * Known failures/issues

### Coding Conventions

* `docs/style-guide.md`

  * Backend naming conventions
  * API patterns
  * Mapping rules
  * Repository/service conventions

## Context Loading Guidance

Load files selectively:

| Task               | Load                                       |
| ------------------ | ------------------------------------------ |
| New endpoint       | architecture + api-reference + style-guide |
| Tournament logic   | business-context + architecture            |
| Angular UI work    | diplomski-frontend/CLAUDE.md + business-context |
| EF migration       | database-notes + architecture              |
| Debug tests        | testing-guide                              |
| General onboarding | development-workflow + architecture        |

Prefer minimal context loading to reduce noise and improve response quality.

## Docs Maintenance Rule

After any code change, update the corresponding doc before finishing:

| Changed | Update |
|---------|--------|
| Endpoint added/modified/removed | `docs/api-reference.md` |
| New DTO or DTO field change | `docs/api-reference.md` (DTO Field Reference section) |
| New Angular component, service, model, or route | `diplomski-frontend/docs/frontend-guide.md` |
| New domain entity, enum value, or service method | `docs/architecture.md` |
| Tournament status or enrollment rule change | `docs/business-context.md` |
| Seed data or migration change | `docs/database-notes.md` + `docs/development-workflow.md` |
| Project memory task completed | Remove entry from `~/.claude/projects/.../memory/MEMORY.md` immediately |
