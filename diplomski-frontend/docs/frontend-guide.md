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
│   ├── guards/             # auth.guard.ts, admin.guard.ts, klub.guard.ts
│   ├── interceptors/       # auth.interceptor.ts (JWT injection + error handling)
│   ├── models/             # auth.model.ts, klub.model.ts, takmicar.model.ts,
│   │                       # turnir.model.ts, sezona.model.ts,
│   │                       # mec-zrebanja.model.ts, turnir-takmicar.model.ts
│   ├── services/           # api.service.ts, auth.service.ts, klub.service.ts,
│   │                       # takmicar.service.ts, turnir.service.ts,
│   │                       # sezona.service.ts, toast.service.ts,
│   │                       # stampanje.service.ts
│   └── validators/         # srpski-validatori.ts (custom form validators)
├── shared/
│   ├── components/         # card/, loading/, alert/, navbar/, footer/, toast/
│   │                       # skeleton/, paginacija/, prazno-stanje/, potvrda-dialog/
│   └── directives/         # blur-validacija.directive.ts
├── features/
│   ├── auth/
│   │   ├── login/login.component.ts
│   │   └── register/register.component.ts
│   ├── home/home.component.ts
├── core/
│   ├── constants/          # auth-konstante.ts
│   └── services/           # ... + greska.service.ts
│   ├── turniri/
│   │   ├── pages/turniri-list/
│   │   ├── pages/turnir-detail/                      # orchestrator only
│   │   │   └── components/                           # turnir-info/, prijava-forma/,
│   │   │                                             # ekipe-prikaz/, zreb-prikaz/
│   │   ├── components/bracket/
│   │   └── utils/zreb-utils.ts                       # pure bracket functions
│   ├── klubovi/
│   │   ├── pages/klubovi-list/klubovi-list.component.ts
│   │   └── pages/klub-detail/klub-detail.component.ts
│   ├── moj-klub/
│   │   ├── moj-klub.component.ts           (tabs: klub | takmicari | turniri | prijavljeni | organizovani)
│   │   ├── components/takmicar-form/takmicar-form.component.ts
│   │   ├── components/turnir-form/turnir-form.component.ts
│   │   └── components/organizovani-turniri/organizovani-turniri.component.ts
│   ├── admin/
│   │   ├── admin.component.ts              (tabs: zahtevi | turniri | klubovi | sezone)
│   │   └── sezone/sezone-admin.component.ts
│   └── not-found/not-found.component.ts
├── layouts/
│   └── main-layout/main-layout.component.ts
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

| Service | Pattern | Notes |
|---------|---------|-------|
| `AuthService` | Angular Signals | Read auth state anywhere |
| `ToastService` | Angular Signals | Trigger toast notifications |
| `KlubService` | Angular Signals (`klubovi`, `ucitavanje`) | `ucitajSveKlubove()` to refresh |
| `TakmicarService` | Stateless HTTP | Direct Observable methods only |
| `TurnirService` | Angular Signals (`turniri`, `ucitavanje`) | `ucitajSveTurnire()` to refresh |
| `GreskaService` | — | `izvuciPoruku(err)` — centralised HTTP error extraction |
| `StampanjeService` | — | PDF export; html2canvas + jsPDF loaded dynamically |

**Rule:** All custom services use Angular Signals. `KlubService` and `TurnirService` expose `readonly` signals; components read them directly without subscribing.

**localStorage keys:** Constants live in `core/constants/auth-konstante.ts` — never hardcode the key strings.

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
- Admin-only winner selection emits `(pobednikIzabran)` output event; disabled when `[isAdmin]="false"`
- Both Borbe and Kate use bracket view when `mecevi` array is non-empty
- Flat draw list is fallback only for "Neraspoređeni" (unassigned) categories with no matches

## TurnirDetailComponent — Architecture

`TurnirDetailComponent` (`features/turniri/pages/turnir-detail/`) is now a **thin orchestrator** (~60 LOC). It fetches `turnir` and renders four sub-components:

| Sub-component | Path | Responsibility |
|--------------|------|----------------|
| `TurnirInfoComponent` | `.../components/turnir-info/` | Header, info cards, ucesnici list |
| `PrijavaFormaComponent` | `.../components/prijava-forma/` | Enrollment form + eligibility check |
| `EkipePrikazComponent` | `.../components/ekipe-prikaz/` | Team registration + team list |
| `ZrebPrikazComponent` | `.../components/zreb-prikaz/` | Bracket display, winner controls, PDF print, results |

Each sub-component fetches its own data; parent only passes `[turnir]="turnir"` as signal input.

## ZrebUtils

Pure bracket utility functions live in `features/turniri/utils/zreb-utils.ts`:
`imaDveNoge`, `meceviNoge`, `rundeZaNoge`, `meceviRunde`, `paroviMeceva`, `nadjiFinale`, `nadjiTreceMestoGrand`, `nadjiTreceMestoJednaNoga`.

These are unit-tested in `zreb-utils.spec.ts`.

## Shared Components

| Component | Selector | Purpose |
|-----------|----------|---------|
| `SkeletonComponent` | `app-skeleton` | Animated skeleton loading placeholder |
| `PaginacijaComponent` | `app-paginacija` | Client-side pagination (page size 20 default) |
| `PraznoStanjeComponent` | `app-prazno-stanje` | Empty-state with optional CTA link |
| `PotvrdaDialogComponent` | — | CDK Dialog confirm modal (focus-trapped, Esc-aware) |

## Shared Directives

| Directive | Selector | Purpose |
|-----------|----------|---------|
| `BlurValidacijaDirective` | `form[blurValidacija]` | Marks touched on focusout, enabling per-field blur validation |

---

## Styling

Custom CSS property system in `src/assets/styles/`:

- `theme.css` — color scheme (dark, `--primary-red: #C41E3A`), spacing, typography tokens
- `breakpoints.css` — mobile-first responsive breakpoints
- `utilities.css` — helper classes

Always use CSS custom properties instead of hardcoded values. Angular Material is available but the custom theme takes visual precedence.

---

## API Base URL

Configured via Angular environment files:

- `src/environments/environment.ts` — dev (`http://localhost:5000`)
- `src/environments/environment.prod.ts` — prod (`https://api.example.com` — replace before deploy)

`angular.json` `configurations.production.fileReplacements` swaps `environment.ts` → `environment.prod.ts` on `ng build --configuration production`.

## Change Detection

All 25 components use `ChangeDetectionStrategy.OnPush`. Entity services expose Angular Signals; components using one-off HTTP observables call `this.cdr.markForCheck()` in `next:` callbacks.

## Tab Deep-Linking

`MojKlubComponent` (tabs: `klub | takmicari | turniri | prijavljeni | organizovani`) and `AdminComponent` (tabs: `zahtevi | turniri | klubovi | sezone`) persist the active tab to `?tab=` query param. Use `router.navigate([], { queryParams: { tab }, queryParamsHandling: 'merge' })` to change tabs.

## Print / PDF

- **Native print:** `src/assets/styles/print.css` with `@media print` rules — hides nav and non-bracket UI.
- **PDF via jsPDF:** `StampanjeService.stampaj()` uses dynamically imported `html2canvas` + `jsPDF` (zero impact on initial bundle).

## Tests

7 spec files, 59 tests — all passing via `ng test`:

| File | Coverage area |
|------|---------------|
| `validators.spec.ts` | All custom form validators |
| `auth.guard.spec.ts` | `authGuard` |
| `admin.guard.spec.ts` | `adminGuard` |
| `klub.guard.spec.ts` | `klubGuard` |
| `zreb-utils.spec.ts` | All bracket utility functions |
| `stampanje.service.spec.ts` | PDF service DOM lifecycle |
| `app.spec.ts` | App bootstraps |
