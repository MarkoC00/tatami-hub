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
│   └── components/         # card/, loading/, alert/, navbar/, footer/, toast/
├── features/
│   ├── auth/
│   │   ├── login/login.component.ts
│   │   └── register/register.component.ts
│   ├── home/home.component.ts
│   ├── turniri/
│   │   ├── pages/turniri-list/turniri-list.component.ts
│   │   ├── pages/turnir-detail/turnir-detail.component.ts
│   │   └── components/bracket/bracket.component.ts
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

| Service | Pattern | When to use |
|---------|---------|-------------|
| `AuthService` | Angular Signals | Read auth state anywhere |
| `ToastService` | Angular Signals | Trigger toast notifications |
| `KlubService` | RxJS BehaviorSubject | Club list / selected club |
| `TakmicarService` | RxJS BehaviorSubject | Competitor list / selected competitor |
| `TurnirService` | RxJS BehaviorSubject | Tournament list / selected tournament |
| `StampanjeService` | — | PDF export of bracket zones (html2canvas + jsPDF) |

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
- Admin-only winner selection emits `(pobednikIzabran)` output event; disabled when `[isAdmin]="false"`
- Both Borbe and Kate use bracket view when `mecevi` array is non-empty
- Flat draw list is fallback only for "Neraspoređeni" (unassigned) categories with no matches

## TurnirDetailComponent — Key Methods

`TurnirDetailComponent` (`features/turniri/pages/turnir-detail/`):

| Method / Getter | Purpose |
|----------------|---------|
| `ucitajZreb()` | Fetch draw; auto-called on load when status is UToku or Zavrsen |
| `onPobednikIzabran(event, kategorijaId)` | Admin selects a match winner; cascades via service |
| `sviFinaliImaoPobednika()` | Returns true when every category final has a winner |
| `zavrsiTurnir()` | Sets status to Zavrsen via PUT /turniri/{id}/status |
| `get rezultatiKategorija` | Extracts 1st/2nd/3rd place per category from loaded draw |
| `stampajRaspored()` | PDF export of selected bracket zone |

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
