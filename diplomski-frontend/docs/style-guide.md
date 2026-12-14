# Style Guide — Frontend

## Components

- Standalone components only — no NgModules
- Lazy-loaded feature routes via `loadComponent()`
- Shared UI lives in `src/app/shared/components/`
- Feature components live in `src/app/features/<feature>/`

## State Management

- Use Angular **Signals** for new services (auth, toast, and any new service)
- Existing entity services (Klub, Takmicar, Turnir) use RxJS `BehaviorSubject` — keep consistent within the file; don't mix patterns in one service
- No NgRx or centralized store
- `OnPush` components: any view state changed **after an HTTP response** (loading flags, error messages) must be a `signal` — or the handler must call `cdr.markForCheck()`. A plain field assignment in `subscribe` does not re-render until the next user event (e.g. login error appeared only after an extra click). Existing components with plain fields (Admin, Moj klub, Sezone, klub-detail, prijava-forma, ekipe-prikaz, organizovani-turniri) call `markForCheck()` in every `next`/`error` handler that changes a field — keep that when adding handlers.

## Naming

- Serbian names for component `@Output()` emitters and service method names
- Examples: `sacuvano`, `otkazano`, `pobednikIzabran`

## Forms

- Use Reactive Forms (`FormBuilder`, `FormGroup`)
- Custom validators are in `src/app/core/validators/srpski-validatori.ts`
- Do not duplicate validator logic inline

## Styling

- Use CSS custom properties from `src/assets/styles/theme.css`
- Dark theme with `--primary-red` (`#C41E3A`) accent
- Responsive breakpoints from `src/assets/styles/breakpoints.css`
- Utility classes from `src/assets/styles/utilities.css`
- Angular Material available but custom CSS takes precedence

## HTTP

- All API calls go through `ApiService` (`core/services/api.service.ts`)
- Auth token injection and error handling are handled by `authInterceptor`
- API base URL: `http://localhost:5000` (defined in `ApiService` and `AuthService`)
