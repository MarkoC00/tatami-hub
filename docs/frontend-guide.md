# Frontend Guide

## Stack

- **Angular 21** — standalone components, no NgModules
- **Angular Material 21** — UI component library
- **RxJS 7** — for entity service state
- **Angular Signals** — for auth state and notifications
- **Vitest 4** — unit testing
- **TypeScript 5.9** strict mode

---

## Project Structure

```text
diplomski-frontend/src/app/
├── core/
│   ├── guards/         # authGuard, adminGuard, klubGuard
│   ├── interceptors/   # authInterceptor (JWT + error handling)
│   ├── services/       # ApiService, AuthService, KlubService, TakmicarService, TurnirService, SezonaService, ToastService
│   └── validators/     # srpski-validatori.ts (custom form validators)
├── shared/
│   └── components/     # Card, Loading, Alert, Navbar, Footer, Toast
├── features/
│   ├── auth/           # LoginComponent, RegisterComponent
│   ├── home/           # HomeComponent (stats + recent tournaments)
│   ├── turniri/        # TurniriListComponent, TurnirDetailComponent, BracketComponent
│   ├── klubovi/        # KlubowiListComponent, KlubDetailComponent
│   ├── moj-klub/       # MojKlubComponent (club admin: competitors, tournaments)
│   ├── admin/          # AdminComponent (requests, draws, clubs, seasons)
│   └── not-found/      # NotFoundComponent (wildcard 404)
├── layouts/
│   └── main-layout/    # MainLayoutComponent (navbar + footer wrapper)
├── app.routes.ts
├── app.config.ts
└── app.ts
```

---

## Routing

```text
/login               → LoginComponent (no layout)
/registracija        → RegisterComponent (no layout, lazy-loaded)
/                    → MainLayout (wraps all below)
  /                  → HomeComponent
  /turniri           → TurniriListComponent
  /turniri/:id       → TurnirDetailComponent (lazy-loaded)
  /klubovi           → KlubowiListComponent (lazy-loaded)
  /klubovi/:id       → KlubDetailComponent (lazy-loaded)
  /moj-klub          → MojKlubComponent (lazy-loaded, klubGuard)
  /admin             → AdminComponent (lazy-loaded, adminGuard)
  /**                → NotFoundComponent
```

All feature routes use `loadComponent()` for lazy loading.

---

## Guards

| Guard | File | Allows | Redirects to |
|-------|------|--------|--------------|
| `authGuard` | `core/guards/auth.guard.ts` | Any authenticated user | `/login` |
| `adminGuard` | `core/guards/admin.guard.ts` | Admin role only | `/` or `/login` |
| `klubGuard` | `core/guards/klub.guard.ts` | Klub role or Admin | `/` or `/login` |

---

## Auth Service

`AuthService` (`core/services/auth.service.ts`) uses Angular **Signals**:

```typescript
// Computed signals
jePrijavljen   // boolean — any authenticated user
jeAdmin        // boolean — Admin role
isKlub         // boolean — Klub role (also true for Admin)
korisnikIme    // string
klubId         // number | null
```

Token and user info persisted in `localStorage` under keys:
`diplomski_token`, `diplomski_korisnik_ime`, `diplomski_uloga`, `diplomski_klub_id`

---

## HTTP Interceptor

`authInterceptor` (`core/interceptors/auth.interceptor.ts`):

- Injects `Authorization: Bearer <token>` header on every request
- **401** → logout + redirect to `/login` (skips auth endpoints to avoid loops)
- **403** → toast error "Nemate dozvolu za ovu akciju."
- **5xx** → toast error "Greška na serveru. Pokušajte ponovo."

---

## State Management

| Service | Pattern | When to use |
|---------|---------|-------------|
| `AuthService` | Angular Signals | Read auth state anywhere |
| `ToastService` | Angular Signals | Trigger toast notifications |
| `KlubService` | RxJS BehaviorSubject | Club list / selected club |
| `TakmicarService` | RxJS BehaviorSubject | Competitor list / selected competitor |
| `TurnirService` | RxJS BehaviorSubject | Tournament list / selected tournament |

**Rule:** Use Signals for new services. Do not mix Signals and BehaviorSubject within one service.

---

## Toast Notifications

```typescript
// Inject ToastService and call:
toastService.show('Message', 'success' | 'error' | 'info', durationMs?)
```

Default duration: 4000ms. Displayed by `ToastComponent` in the main layout.

---

## Custom Validators

Location: `core/validators/srpski-validatori.ts`

| Validator | Description |
|-----------|-------------|
| `pocetnoVelikoSlovo()` | First character must be uppercase (Cyrillic aware) |
| `samoSlova()` | Only letters and hyphens (Cyrillic: Š, Đ, Č, Ć, Ž) |
| `telefon()` | Phone number format |
| `opsegGodina(min, max)` | Birth year within range |
| `datumUBuducnosti()` | Date must be in the future |
| `krajPrijavePreTurnira()` | Registration deadline before tournament start |
| `pocetakPreKraja()` | Start date before end date |
| `maxDveDecimale()` | Max 2 decimal places (for weights/fees) |
| `pocetakPreTurnira()` | Start date before tournament date |

---

## Bracket Component

`BracketComponent` (`features/turniri/components/bracket/`):

- Renders tournament draw with single-leg or two-leg support
- Finals, semi-finals, and 3rd-place matches handled automatically
- BYE slots displayed visually
- Admin-only winner selection emits `(pobednikIzabran)` output event
- Category type detected from `ZrebKategorija.Naziv` prefix:
  - `Borbe •` / `Ekipno borbe •` → bracket view
  - `Kate •` / `Ekipno kate •` → flat draw list

---

## Styling

Custom CSS property system in `src/assets/styles/`:

- `theme.css` — color scheme (dark, `--primary-red: #C41E3A`), spacing, typography tokens
- `breakpoints.css` — mobile-first responsive breakpoints
- `utilities.css` — helper classes

Always use CSS custom properties instead of hardcoded values. Angular Material is available but the custom theme takes visual precedence.

---

## API Base URL

Hardcoded to `http://localhost:5000` in:

- `core/services/api.service.ts`
- `core/services/auth.service.ts`

There are no Angular `environment.ts` files; update both constants if the backend URL changes.
