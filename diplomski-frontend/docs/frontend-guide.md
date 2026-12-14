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
│   └── directives/         # blur-validacija.directive.ts, auto-fokus.directive.ts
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

Default duration: 4000ms. Displayed by `ToastComponent` in the main layout. Clicking a toast closes it.

The third argument can also be options with a link; clicking such a toast navigates there (shows "Pregledaj →"):

```typescript
toastService.show('Imate 3 zahteva…', 'info', {
  trajanje: 10000,
  link: { putanja: '/admin', queryParams: { tab: 'zahtevi' } },
});
```

### Admin: pending tournament requests (`AdminObavestenjaService`)

Injected by `MainLayoutComponent`. When `auth.jeAdmin()` becomes true (login, or opening the site while logged in) it calls `GET /admin/turniri/zahtevi`, counts `NaCekanju` requests and, if there are any, shows the toast above linking to `/admin?tab=zahtevi`. Shown **once per login**: the last 16 chars of the token are stored in `localStorage['adminZahteviObavestenoZa']`, so a refresh does not repeat it but a new login does. Skipped when already on the Zahtevi tab or when the request fails.

---

## Custom Validators

Location: `core/validators/srpski-validatori.ts`

| Validator | Description |
|-----------|-------------|
| `pocetnoVelikoSlovo()` | First character must be uppercase (Cyrillic aware) |
| `samoSlova()` | Only letters and hyphens (Cyrillic: Š, Đ, Č, Ć, Ž) |
| `opsegGodina(min, max)` | Age in years within `[min, max]`. Returns `datumNevalidan` for a non-date, a year with more than 4 digits or a future date. The competitor form uses `opsegGodina(3, 80)` (same as backend `TakmicarValidator`) and sets `min`/`max` on the date input |
| `datumUBuducnosti()` | Date must be in the future |
| `krajPrijavePreTurnira()` | Registration deadline before tournament start |
| `pocetakPreKraja()` | Start date before end date |
| `maxDveDecimale()` | Max 2 decimal places (for weights/fees) |
| `pocetakPreTurnira()` | Start date before tournament date |

---

### Phone validation (`core/validators/telefon.validator.ts`)

Used by every phone input: tournament form (`kontaktTelefon`), club registration and the Moj klub "Izmeni podatke" form (`brojTelefona`). The backend `KlubValidator` applies the same rules via `BalkanskiTelefon` (C#), so both sides accept and reject the same numbers:

- `balkanskiTelefon()`: validator for Balkan numbers (+381/382/383/385/386/387/389/355/359/40, or domestic `0` + 8–9 digits). Spaces and `- / ( )` are allowed. Error shape: `{ telefon: { poruka } }`.
- `porukaTelefona(control, porukaObavezno?)`: returns the message to show under the field, or `null`. Shown while typing (`dirty`), not only after blur.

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
| `EkipaFormComponent` | `features/turniri/components/ekipa-form/` | Step-by-step team registration (age group → gender for kumite → 3 members → name). Dark-theme styled, global `.btn-primary` / `.btn-secondary`; step pill shows the ordinal step (`redniKorak` / `koraciPrikaz` — kata skips the gender step, so 3 steps) |
| `EkipePrikazComponent` | `.../components/ekipe-prikaz/` | Team registration + team list. Age groups come from `SezonaService.uzmiUzrasneZaTurnir()` → `/turniri/{id}/uzrasne-kategorije` (works for clubs; buttons stay disabled until they load) |
| `ZrebPrikazComponent` | `.../components/zreb-prikaz/` | Bracket display, winner controls, PDF print, results. Rendered by `TurnirDetailComponent` **only when `turnir.imaZreb`** — no section, request or logic for tournaments without a draw; a `null` draw response still clears the loader |

Each sub-component fetches its own data; parent only passes `[turnir]="turnir"` as signal input.

## ZrebUtils

Pure bracket utility functions live in `features/turniri/utils/zreb-utils.ts`:
`imaDveNoge`, `meceviNoge`, `rundeZaNoge`, `meceviRunde`, `paroviMeceva`, `nadjiFinale`, `nadjiTreceMestoGrand`, `nadjiTreceMestoJednaNoga`.

These are unit-tested in `zreb-utils.spec.ts`.

## SKS Category Inline Editing (`SezoneAdminComponent`)

Admin console → Sezone tab → card "Kategorije — <sezona>". Every cell in the Uzrasne / Težinske / Kata tables is editable in place:

- Click a cell → it becomes an input/select/checkbox (`zapocniIzmenu`). Enter or leaving the cell confirms (`zavrsiIzmenu`), Escape restores the saved value.
- Edits are kept as row copies in `izmeneUzrasne` / `izmeneTezinske` / `izmeneKata` (`Map<id, row>`). A changed cell stays an input (gold edge); an invalid one gets a red edge and tooltip (`greskaPolja`).
- When anything changed, a bar at the bottom of the card shows the count plus **Poništi izmene** / **Sačuvaj izmene**. Changes from all three tabs are saved together.
- Save sends the **whole row** via the existing `PUT /uzrasne|tezinske|kata/{id}` (the backend overwrites every field, including `Redosled`), in parallel with `forkJoin`. Rows that fail stay in edit mode; the config is then reloaded.
- Kata `oznaka` is not editable: the backend derives it from APS + klase. Uzrasna `disciplina` is not editable.
- Switching season with unsaved edits asks for confirmation (`promeniSezonu`).

## Tournament Status Badge (`core/utils/status-turnira.ts`)

The single place that decides which status badge a tournament shows. Used by Home, Turniri list, Admin → Turniri, Moj klub → Prijavljeni and the tournament detail header. Components expose `readonly prikazStatusa = prikazStatusaTurnira;` and render:

```html
@let st = prikazStatusa(turnir);
<span [class]="st.klasa">{{ st.oznaka }}</span>
```

| Order | Kind (`vrsta`) | Text | Rule | CSS (global, `theme.css`) |
|---|---|---|---|---|
| 1 | `zavrsen` | Turnir završen | status `Zavrsen`, or all tournament days (`datumOdrzavanja` + `duzinaTrajanja`) have passed | `.status-turnira-zavrsen` (white) |
| 2 | `uToku` | U toku | status `UToku` | `.status-turnira-uToku` (blue) |
| 3 | `uskoro` | Prijave od dd.MM.yyyy. | `datumPocetkaPrijave` in the future | `.status-turnira-uskoro` (orange) |
| 4 | `aktivne` | Prijave aktivne | `datumZavrsetkaPrijave` (date + time) in the future | `.status-turnira-aktivne` (green) |
| 5 | `zatvorene` | Prijave zatvorene | otherwise | `.status-turnira-zatvorene` (grey) |

**Tournament list** (`/turniri`, `TurniriListComponent`) is sorted with `sortirajTurnireZaListu` (same file): 1) *Prijave zatvorene* and *U toku* (registration closed, tournament not finished — can be started), 2) *Prijave aktivne*, 3) *Prijave od …*, 4) *Turnir završen*; groups 1–3 nearest tournament date first, finished ones most recent first. Search is applied first, then sorting, then the existing client-side pagination (20 per page).

`TurnirService.ucitajSveTurnire()` loads **all** tournaments: page 1 with `velicinaStranice=100` (the API maximum), then the remaining pages in parallel (`forkJoin`). Previously it asked for 1000 at once, which the API silently reduced to 20.

**Home sections** use the same rules (max 4 cards each, centered): *Nadolazeći turniri* = approved tournaments whose status is `aktivne` or `zatvorene`, topped up with the nearest `uskoro` (Prijave od …) ones when there are fewer than 4, shown nearest tournament date first; *Završeni turniri* = status `zavrsen`, most recent first.

## Club Search (`core/utils/pretraga-klubova.ts`)

`filtrirajKlubove(klubovi, termin)` is the single club-search implementation, used by the admin **Klubovi** tab (`AdminComponent.filtriraniKlubovi`) and the public `/klubovi` page (`KlubowiListComponent.filtriraniKlubovi`). Rules:

- Searches `naziv`, `grad`, `drzava`, `email`, `brojTelefona`, `trener`.
- Case- and diacritic-insensitive (shared helpers in `core/utils/normalizacija-teksta.ts`: `normalizujTekst`, `reciPretrage`, `varijanteTeksta`, `recUPoljima`); `đ` matches both `dj` and `d`.
- Multiple words: every word must match some field.
- Phone: digits only, `+381`/`00381` treated as `0` (`normalizujTelefon`).
- Empty term returns all clubs.

Admin UI: the input sits under the "Svi klubovi" heading, has an ✕ clear button (Esc also clears), shows `filtrirani / ukupno` in the count badge while searching, and shows "Nema klubova za „…“." when nothing matches.

Admin **Turniri** tab (`AdminComponent.aktivniTurniri`): approved and in-progress tournaments sorted by `datumOdrzavanja` descending (furthest in the future first). The tab is a read-only overview: draw generation/deletion, draw status badges and the *Pokreni turnir* button were removed from it (the draw workflow is being redesigned and will live elsewhere). `TurnirService.generisiZreb` / `obrisiZreb` remain in the service for that.

## Admin Requests — "Informacije" (expandable card)

On `/admin?tab=zahtevi`, each request card (both **Na čekanju** and **Odbijeni**) has a blue `Informacije` button (global `.btn-info` in `theme.css`) below the action buttons. It toggles `AdminComponent.prosireniZahtevi` (`prebaciInformacije(id)` / `jeProsiren(id)`; several cards can be open at once) and expands the card with a shared `<ng-template #detaljiZahteva>` showing: Osnovno (naziv, tip takmičenja, status), Termin (datum, trajanje, početak/kraj prijava), Lokacija, Organizator (mailto/tel links), Kotizacija and full Opis. Data comes from the existing `getZahtevi()` response — no extra request. Fee text uses the shared `core/utils/kotizacija.ts` (`prikazKotizacije`), also used by `TurnirInfoComponent`.

Admin **Klubovi** tab uses the same pattern: a blue `Informacije` button under `Obriši klub` toggles `prosireniKlubovi` (`prebaciInformacijeKluba(id)` / `jeKlubProsiren(id)`) and shows Osnovno (naziv, trener), Lokacija (adresa, poštanski broj, grad, država), Kontakt (mailto/tel) and *Prijavljeni turniri* — `turniriKluba(klubId)` merges loaded tournaments and requests by `podnosilacKlubId`, newest date first, each with its status badge.

## Tournament Request Form — Organizer Prefill

`TurnirFormComponent` takes `[klub]` (the logged-in club, passed from `MojKlubComponent`). For a **new** request it fills the organizer fields from the club: `organizator` ← `trener` (only if the club has one), `email` ← `email`, `kontaktTelefon` ← `brojTelefona`, `organizatorKlub` (Kotizacija section) ← `naziv`. Only empty, untouched fields are filled (an `effect` handles a club that loads after the form opens); all fields stay editable. Editing an existing tournament never prefills.

## Competitor Form — Enter Key

`TakmicarFormComponent` (modal in Moj klub → Takmičari) handles `(keydown.enter)` on the form (`naEnter`): Enter anywhere in the form (inputs, date, selects) calls the same `potvrdi()` as the submit button and `preventDefault()`s the browser's implicit submit (no double save). Enter on a button (Otkaži) keeps its own action. The `Ime` field gets `appAutoFokus` so keyboard focus moves into the modal on open, and the modal's ✕ is `type="button"`.

## Competitor Search (`core/utils/pretraga-takmicara.ts`)

`filtrirajTakmicare(takmicari, termin)` searches by `ime` and `prezime`: first name only, last name only or both in any order, partial words allowed, every word must match, same diacritic rules as club search. Used by:

- `MojKlubComponent` — tab Takmičari (`pretragaTakmicara` + getter `filtriraniTakmicari`), input between the panel header and the cards, shown only when the club has competitors; "Nema takmičara za „…“." when nothing matches.
- `PrijavaFormaComponent.filtriraniTakmicari()` — competitor picker in the tournament registration form. The list is always shown under the search input while no competitor is selected: empty term = all club competitors, otherwise the search results; at most 20 (`maxPrikazanih`), with a "Prikazano 20 od N" hint when more match. The list and the picker inputs are styled in `prijava-forma.component.css`. Below, *Prijavljeni takmičari (n)* shows **one card per competitor** (`grupisanePrijave()`, n = distinct competitors) with all their categories as chips in the middle (order: Ind. Kate, Ind. Borbe, Ekip. Kate, Ekip. Borbe); each chip has its own × that removes only that enrollment. Chips show the chosen category, e.g. *Ind. Kate · C*, *Ind. Borbe · -34* (`oznakaPrijave()`).
- Concrete category choice (`dostupne-kategorije.model.ts`, `TurnirService.uzmiDostupneKategorije`): selecting a competitor loads `eligibilne-kategorije` and `dostupne-kategorije` together (`forkJoin`; a failed `dostupne` call falls back to automatic categories). Checking a type shows its options **beside it** in the same row (`.kategorija-red` → `fieldset.podkategorije`, wraps below on narrow screens): *Pojedinačne Kate* → class checkboxes (multi-select, `izabraneKate`; already-enrolled ones are disabled with "prijavljen", a single free option is auto-selected; the type checkbox stays enabled while a class is still free); *Pojedinačne Borbe* → weight radios (one, `izabranaTezinska`, the `podrazumevana` one preselected); *Ekipno Kate* → team kata radio (`izabranaEkipnaKata`, first preselected); *Ekipno Borbe* → the group (age group · gender) as a checked, disabled checkbox. If `dostupne-kategorije` fails, a hint says so (`greskaDostupnih`) and enrollment proceeds without a choice. *Prijavi takmičara* is enabled only when the required choices are made (`mozePrijaviti()`); the choice is sent as `kataKategorijeIds` / `tezinskaKategorijaId`.

Shared search-input styles live in `assets/styles/theme.css`: `.pretraga-polje` (wrapper), `.pretraga-input`, `.pretraga-ocisti` (✕ button). Used by the admin Klubovi tab and Moj klub Takmičari tab.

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
| `AutoFokusDirective` | `[appAutoFokus]` | Focuses the element as soon as it is rendered (inputs that open on click) |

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
| `admin-obavestenja.service.spec.ts` | Pending-requests toast for admin (once per login) |
| `toast.component.spec.ts` | Toast click: link navigation vs. close |
| `status-turnira.spec.ts` | Tournament status badge rules |
| `pretraga-klubova.spec.ts` | Club search (fields, diacritics, multi-word, phone formats) |
| `pretraga-takmicara.spec.ts` | Competitor search by first/last name |
| `turnir-form.component.spec.ts` | Organizer prefill from the logged-in club |
| `takmicar-form.component.spec.ts` | Enter = Sačuvaj, Otkaži unaffected, invalid form, autofocus |
| `login.component.spec.ts` | Login error and button state render immediately after a failed response (OnPush + signals); password error shown once |
| `prijava-forma-auto.spec.ts` | Registration picker end-to-end: click competitor → eligible categories render and can be checked |
| `prijava-forma-grupe.spec.ts` | Enrolled competitors grouped into one card with all categories |
| `prijava-forma-podkategorije.spec.ts` | Options beside the checked type: kata class checkboxes, weight radios, team kata/borbe, enrolled class disabled, load-error hint, chip label with category |
| `ekipa-form.spec.ts` | Team form step counter (kata 3 steps, kumite 4) and site button styles |
| `ekipe-prikaz.spec.ts` | Team section loads age groups via the tournament endpoint (not admin `/sezone`) and enables the register buttons |
| `prijava-forma-lista.spec.ts` | Registration picker: all competitors without a term, max 20, search unchanged |
| `turnir-detail.component.spec.ts` | Draw section only when `imaZreb`; empty draw response clears the loader |
| `turnir.service.spec.ts` | `ucitajSveTurnire` loads all API pages (100 each) |
| `admin-osvezavanje.spec.ts` | Admin requests list / error render immediately after the HTTP response (OnPush + `markForCheck`) |
| `kotizacija.spec.ts` | Fee display text (RSD / EUR) |
| `admin-informacije.spec.ts` | Admin request/club card expand/collapse, club tournaments, type and duration labels |
| `normalizacija-teksta.spec.ts` | Shared text normalization for searches |
| `sezone-admin.component.spec.ts` | Inline category editing: edit/cancel/Escape, save payload, partial failure, validation |
| `telefon.validator.spec.ts` | Balkan phone validator and `porukaTelefona()` |
| `auth.guard.spec.ts` | `authGuard` |
| `admin.guard.spec.ts` | `adminGuard` |
| `klub.guard.spec.ts` | `klubGuard` |
| `zreb-utils.spec.ts` | All bracket utility functions |
| `stampanje.service.spec.ts` | PDF service DOM lifecycle |
| `app.spec.ts` | App bootstraps |
