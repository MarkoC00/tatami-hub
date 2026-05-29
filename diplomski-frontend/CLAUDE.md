# CLAUDE.md — diplomski-frontend

This directory uses modular Claude documentation. Load only the relevant files for the current task.

All custom identifiers (methods, fields, variables, component names) are in **Serbian**; Angular/framework names stay in English.

## Tech Stack

- Angular 21 (standalone components, no NgModules)
- Angular Material 21
- RxJS 7 — entity service state
- Angular Signals — auth state and notifications
- Vitest 4, TypeScript 5.9 strict

## Commands

```bash
npm install
ng serve
# App: http://localhost:4200
```

## Documentation Map

### Angular Architecture

* `docs/frontend-guide.md`

  * Project structure, routing, guards
  * Auth service (Signals), HTTP interceptor
  * State management patterns
  * Bracket component, validators, styling, API base URL

### Coding Conventions

* `docs/style-guide.md`

  * Component and state management patterns
  * Naming rules, form conventions
  * Styling conventions, HTTP conventions

### Design Specs

* `docs/specs/`

  * Feature design decisions and architecture specs

## Context Loading Guidance

Load files selectively:

| Task                          | Load                                   |
| ----------------------------- | -------------------------------------- |
| New component or route        | frontend-guide + style-guide           |
| New service or state          | frontend-guide                         |
| UI/styling work               | frontend-guide + style-guide           |
| New feature spec              | docs/specs/                            |
| Angular UI + domain context   | frontend-guide + ../docs/business-context.md |

Prefer minimal context loading to reduce noise and improve response quality.

## Docs Maintenance Rule

After any code change, update the corresponding doc before finishing:

| Changed | Update |
|---------|--------|
| New component, service, model, or route | `docs/frontend-guide.md` |
| Style or convention change | `docs/style-guide.md` |
| New feature design decision | `docs/specs/<date>-<feature>.md` |

## Quick Reference

### State & Services

- Services use `BehaviorSubject` for shared state.
- `ToastService` uses Angular Signals — do **not** use `BehaviorSubject` for it.
- Auth state: `AuthService` with `signal<>`. `jeAdmin()` is a computed Signal — call as `auth.jeAdmin()`, **not** `auth.isAdmin()`.

### Guards & Interceptors

- Guards: `authGuard`, `adminGuard`, `klubGuard`.
- HTTP errors handled globally in `authInterceptor` (401 → logout, 403/500 → toast).

### Layout

- `MainLayoutComponent` wraps all authenticated pages. Auth pages (`/login`, `/registracija`) are outside the layout.

### Key Components

- Bracket UI: `BracketComponent` at `features/turniri/components/bracket/`. Admin sets winners via `(pobednikIzabran)` output; pass `[isAdmin]="auth.jeAdmin()"`.
- Admin panel: `AdminComponent` (`features/admin/`) — tabs for requests, tournaments, clubs, and `SezoneAdminComponent` (`features/admin/sezone/`) for SKS config.
- Tournament form: `TurnirFormComponent` (`features/moj-klub/components/turnir-form/`) includes `tipTakmicenja` selector.
