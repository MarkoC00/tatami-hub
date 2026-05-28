# CLAUDE.md

This repository uses modular Claude documentation. Load only the relevant files for the current task.
## Tech Stack
-Frontend (Angular 21)
-Backend (.NET 10)
-Database SQLlite

## Commands 
 - dotnet build - build server
 - serves on (http://localhost:5000, https://localhost:5001) cd Diplomski.Prezentacija dotnet run - Run API
 - cd diplomski-frontend 
 -npm install 
 -npm start 
 -ng serve → http://localhost:4200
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

* `docs/frontend-guide.md`

  * Angular architecture
  * Frontend conventions
  * Auth patterns
  * SPA structure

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

  * Naming conventions
  * API patterns
  * Mapping rules
  * Repository/service conventions

## Context Loading Guidance

Load files selectively:

| Task               | Load                                       |
| ------------------ | ------------------------------------------ |
| New endpoint       | architecture + api-reference + style-guide |
| Tournament logic   | business-context + architecture            |
| Angular UI work    | frontend-guide + business-context          |
| EF migration       | database-notes + architecture              |
| Debug tests        | testing-guide                              |
| General onboarding | development-workflow + architecture        |

Prefer minimal context loading to reduce noise and improve response quality.
