# Frontend – Angular 21

All custom identifiers (methods, fields, variables) are in **Serbian**; Angular/framework names stay in English.

## State & Services
- Services use `BehaviorSubject` for shared state.
- `ToastService` uses Angular Signals — do **not** use `BehaviorSubject` for it.
- Auth state: `AuthService` with `signal<>`. `jeAdmin()` is a computed Signal — call as `auth.jeAdmin()`, **not** `auth.isAdmin()`.

## Guards & Interceptors
- Guards: `authGuard`, `adminGuard`, `klubGuard`.
- HTTP errors handled globally in `authInterceptor` (401 → logout, 403/500 → toast).

## Layout
- `MainLayoutComponent` wraps all authenticated pages. Auth pages (`/login`, `/registracija`) are outside the layout.

## Key Components
- Bracket UI: `BracketComponent` at `features/turniri/components/bracket/`. Admin sets winners via `(pobednikIzabran)` output; pass `[isAdmin]="auth.jeAdmin()"`.
- Admin panel: `AdminComponent` (`features/admin/`) — tabs for requests, tournaments, clubs, and `SezoneAdminComponent` (`features/admin/sezone/`) for SKS config.
- Tournament form: `TurnirFormComponent` (`features/moj-klub/components/turnir-form/`) includes `tipTakmicenja` selector.
