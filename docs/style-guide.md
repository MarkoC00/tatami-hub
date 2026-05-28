# Style Guide

## Backend Conventions

### APIs

* Use Minimal APIs only
* Register endpoints via extension methods
* Keep endpoint handlers thin
* Business logic belongs in services

### Services

* Place in:
  `Diplomski.Aplikacija/Servisi/`

* Prefer async methods

* Keep orchestration/business logic here

### Repositories

* Interfaces in `Aplikacija`
* Implementations in `Infrastruktura`
* Avoid business logic in repositories

### Mapping

Use manual mappers only.

Do not introduce AutoMapper.

### Validation

Use FluentValidation for request validation.

Avoid inline validation inside endpoints.

## Naming

Serbian domain terminology must remain consistent.

Do not translate entity names into English in code.

## Frontend Conventions

### Components

- Standalone components only — no NgModules
- Lazy-loaded feature routes via `loadComponent()`
- Shared UI lives in `src/app/shared/components/`
- Feature components live in `src/app/features/<feature>/`

### State Management

- Use Angular **Signals** for new services (auth, toast, and any new service)
- Existing entity services (Klub, Takmicar, Turnir) use RxJS `BehaviorSubject` — keep consistent within the file; don't mix patterns in one service
- No NgRx or centralized store

### Naming

- Serbian names for component `@Output()` emitters and service method names
- Examples: `sacuvano`, `otkazano`, `pobednikIzabran`

### Forms

- Use Reactive Forms (`FormBuilder`, `FormGroup`)
- Custom validators are in `src/app/core/validators/srpski-validatori.ts`
- Do not duplicate validator logic inline

### Styling

- Use CSS custom properties from `src/assets/styles/theme.css`
- Dark theme with `--primary-red` (`#C41E3A`) accent
- Responsive breakpoints from `src/assets/styles/breakpoints.css`
- Utility classes from `src/assets/styles/utilities.css`
- Angular Material available but custom CSS takes precedence

### HTTP

- All API calls go through `ApiService` (`core/services/api.service.ts`)
- Auth token injection and error handling are handled by `authInterceptor`
- API base URL: `http://localhost:5000` (defined in `ApiService` and `AuthService`)
