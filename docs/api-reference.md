# API Reference

## API Style

- ASP.NET Core Minimal APIs (no MVC controllers)
- JWT Bearer authentication
- Manual DTO mapping — no AutoMapper
- Swagger UI at `http://localhost:5000` (development only)

## Authentication

All protected routes require `Authorization: Bearer <token>`.

`KlubId` is extracted from token claims for club-scoped operations.

**Roles:** `Admin`, `Klub`

---

## Endpoint Groups

### Auth — `/auth`

| Method | Route | Auth | Description |
|--------|-------|------|-------------|
| POST | `/auth/registracija` | None | Register new club user (auto-creates Klub) |
| POST | `/auth/prijava` | None | Login; returns JWT token |

**POST `/auth/prijava` response:**

```json
{
  "token": "...",
  "korisnikIme": "...",
  "uloga": "Klub",
  "klubId": 1
}
```

---

### Clubs — `/klubovi`

| Method | Route | Auth | Description |
|--------|-------|------|-------------|
| GET | `/klubovi` | None | List all clubs |
| GET | `/klubovi/{id}` | None | Get club by ID |
| POST | `/klubovi` | Admin | Create club |
| PUT | `/klubovi/{id}` | Admin or club owner | Update club |
| DELETE | `/klubovi/{id}` | Admin | Delete club |

---

### Competitors — `/takmicari`

| Method | Route | Auth | Description |
|--------|-------|------|-------------|
| GET | `/takmicari` | None | List all competitors (optional `?klubId=`) |
| GET | `/takmicari/{id}` | None | Get competitor by ID |
| POST | `/takmicari` | Authenticated | Add competitor (Klub can only add to own club) |
| PUT | `/takmicari/{id}` | Admin or club owner | Update competitor |
| DELETE | `/takmicari/{id}` | Admin or club owner | Delete competitor |

---

### Tournaments — `/turniri`

| Method | Route | Auth | Description |
|--------|-------|------|-------------|
| GET | `/turniri` | None | List tournaments, paged (`stranica`, `velicinaStranice` max 100 — larger values fall back to 20). Public sees Aktivan + UToku + Zavrsen; Admin sees all |
| GET | `/turniri/{id}` | None | Get tournament details (404 to non-admins unless Aktivan, UToku or Zavrsen); sets `imaZreb` via a cheap existence check |
| POST | `/turniri` | Authenticated | Create tournament (Klub → NaCekanju; Admin → Aktivan). Always gets a season: the active one (Admin may pass `SezonaId`). No active season → 400 |
| GET | `/turniri/{turnirId}/uzrasne-kategorije` | Authenticated | Age groups (`UzrasnaKategorijaDto[]`) of the tournament's season, or the active season if it has none. Used by clubs for team registration (`/sezone/{id}` is Admin-only) |
| PUT | `/turniri/{id}` | Admin or club owner | Update tournament |
| DELETE | `/turniri/{id}` | Admin or club owner | Delete tournament |
| PUT | `/turniri/{id}/status` | Admin | Change tournament status |
| POST | `/turniri/{id}/zreb` | Admin | Generate draw/bracket |
| GET | `/turniri/{id}/draw` | None | Get draw details |
| DELETE | `/turniri/{id}/draw` | Admin | Delete draw (blocked when UToku) |
| PUT | `/turniri/mecevi/{mecId}/pobednik` | Admin | Set match winner |

**PUT `/turniri/{id}/status` body:**

```json
{ "Status": "UToku" }
```

`StatusTurnira` values: `NaCekanju` | `Aktivan` | `Odbijen` | `UToku` | `Zavrsen`

**PUT `/turniri/mecevi/{mecId}/pobednik` body:**

```json
{ "PobednikId": 42 }
```

---

### Enrollments — `/turniri/{turnirId}`

| Method | Route | Auth | Description |
|--------|-------|------|-------------|
| GET | `/turniri/{turnirId}/prijave` | None | List competitor enrollments for tournament |
| GET | `/turniri/{turnirId}/ucesnici` | None | Participant summary (total competitors and clubs) |
| POST | `/turniri/{turnirId}/prijava` | Authenticated | Enroll competitor in tournament categories |
| GET | `/turniri/{turnirId}/eligibilne-kategorije?takmicarId=` | Authenticated | `TipPrijave[]` the competitor may enroll in (SKS rules) |
| GET | `/turniri/{turnirId}/dostupne-kategorije?takmicarId=` | Authenticated | Concrete kata and weight categories the competitor may choose (`DostupneKategorijeDto`) |
| DELETE | `/prijave/{id}` | Authenticated (club owner or Admin) | Remove one enrollment row |

**POST `/turniri/{turnirId}/prijava` body:**

```json
{
  "TakmicarId": 1,
  "TipoviPrijave": ["PojedinacneBorbe", "PojedinacneKate"],
  "KataKategorijeIds": [11, 12],
  "TezinskaKategorijaId": 22,
  "EkipnaKataKategorijaId": 31
}
```

`TipPrijave` values: `PojedinacneKate`, `PojedinacneBorbe`, `EkipnoKate`, `EkipnoBorbe`

- `KataKategorijeIds` (optional, with `PojedinacneKate`): one or more kata categories (e.g. C class and APS). Must be non-empty and every id must be in `dostupne-kategorije` → `kate`, otherwise 400. One `TurnirTakmicar` row is created per category not yet enrolled.
- `TezinskaKategorijaId` (optional, with `PojedinacneBorbe`): exactly one weight category from `dostupne-kategorije` → `borbe`, otherwise 400. Only one individual kumite enrollment per competitor.
- `EkipnaKataKategorijaId` (optional, with `EkipnoKate`): one team kata category from `dostupne-kategorije` → `ekipnoKate`, otherwise 400. Stored in `TurnirTakmicar.KataKategorijaId` of the `EkipnoKate` row.
- `EkipnoBorbe` has no category choice (group = age group + gender).
- All omitted → legacy behaviour: the draw picks the category automatically.

**GET `/turniri/{turnirId}/prijave`** items also carry `kataKategorijaId`, `tezinskaKategorijaId` and `kategorijaOznaka` (e.g. `"C"`, `"APS"`, `"-34"`; null for legacy rows and team enrollments).

**GET `/turniri/{turnirId}/dostupne-kategorije` response:**

```json
{
  "kate":  [ { "id": 11, "oznaka": "C", "naziv": "Kate • Deca • C", "apsolutno": false },
             { "id": 12, "oznaka": "APS", "naziv": "Kate • Deca • APS", "apsolutno": true } ],
  "borbe": [ { "id": 21, "oznaka": "-30", "naziv": "Borbe • Deca • M • -30", "podrazumevana": true },
             { "id": 22, "oznaka": "-34", "naziv": "Borbe • Deca • M • -34", "podrazumevana": false } ],
  "ekipnoKate":  [ { "id": 31, "oznaka": "Ekipno", "naziv": "Ekipno kate • Deca", "apsolutno": false } ],
  "ekipnoBorbe": [ { "oznaka": "Deca • M", "naziv": "Ekipno borbe • Deca • M" } ]
}
```

---

### My Club — `/moj-klub`

| Method | Route | Auth | Description |
|--------|-------|------|-------------|
| GET | `/moj-klub/turniri` | Klub | Club's own tournament requests |
| GET | `/moj-klub/prijavljeni-turniri` | Klub | Tournaments club has enrolled competitors in |
| GET | `/moj-klub/organizovani-turniri` | Klub | Tournaments this user created (organizer role) |

---

### Admin — `/admin`

| Method | Route | Auth | Description |
|--------|-------|------|-------------|
| GET | `/admin/turniri/zahtevi` | Admin | List pending/rejected tournament requests |
| POST | `/admin/turniri/{id}/odobri` | Admin | Approve tournament (sets Aktivan) |
| POST | `/admin/turniri/{id}/odbij` | Admin | Reject tournament (sets Odbijen) |

---

### SKS Seasons — `/sezone`

All SKS endpoints require Admin role.

**Seasons**

| Method | Route | Description |
|--------|-------|-------------|
| GET | `/sezone` | List all seasons |
| GET | `/sezone/{id}` | Get season with full category config |

`PUT /turniri/{id}`: Admin's `SezonaId` is applied only when non-null — the edit form does not send it, so the existing season is kept.
| POST | `/sezone` | Create season |
| PUT | `/sezone/{id}` | Update season |
| DELETE | `/sezone/{id}` | Delete season |

**Age Categories (Uzrasne)**

| Method | Route | Description |
|--------|-------|-------------|
| POST | `/sezone/{sezonaId}/uzrasne` | Add age category to season |
| PUT | `/uzrasne/{id}` | Update age category |
| DELETE | `/uzrasne/{id}` | Delete age category |

**Weight Categories (Tezinske)**

| Method | Route | Description |
|--------|-------|-------------|
| POST | `/sezone/{sezonaId}/tezinske` | Add weight category |
| PUT | `/tezinske/{id}` | Update weight category |
| DELETE | `/tezinske/{id}` | Delete weight category |

**Kata Categories**

| Method | Route | Description |
|--------|-------|-------------|
| POST | `/sezone/{sezonaId}/kata` | Add kata category |
| PUT | `/kata/{id}` | Update kata category |
| DELETE | `/kata/{id}` | Delete kata category |

---

### Teams — `/ekipe`, `/turniri/{id}/ekipe*`

Team (Ekipa) = 3 competitors registered as a unit for `EkipnoKate` or `EkipnoBorbe`.
- **Kata team:** allowed gender mixes 3M, 3F, 2M+1F, 2F+1M; team gender = majority.
- **Kumite team:** all members same gender; admin/club picks gender up front.
- All members must be from the same club and same age category (`UzrasnaKategorija.GodisteMin/Max`).

| Method | Route | Auth | Description |
|--------|-------|------|-------------|
| GET | `/turniri/{turnirId}/ekipe` | Any | List teams for tournament |
| POST | `/turniri/{turnirId}/ekipe/kata` | Klub/Admin | Register kata team |
| POST | `/turniri/{turnirId}/ekipe/kumite` | Klub/Admin | Register kumite team |
| POST | `/turniri/{turnirId}/zreb-ekipa` | Any | Generate non-persistent team draw (returns `EkipniZrebDto`) |
| PUT | `/ekipe/{id}` | Owning Klub/Admin | Replace team roster + name + age category |
| DELETE | `/ekipe/{id}` | Owning Klub/Admin | Delete team |

`EkipaKreiranjeDto`: `Naziv`, `UzrasnaKategorijaId`, `Pol?` (required for kumite, ignored for kata — server derives), `TakmicarIds[3]`.

---

### Statistics — `/statistike`

| Method | Route | Auth | Description |
|--------|-------|------|-------------|
| GET | `/statistike` | None | Aggregate stats: active tournaments, total clubs, total competitors |

---

## DTO & Mapping Notes

- DTOs live in `Diplomski.Aplikacija/DTOs/`
- Mappers implement `IMapiranje<TEntity, TDto>` with `UDto()` and `UEntitet()` methods
- Mapper location: `Diplomski.Prezentacija/Mapiranje/`
- FluentValidation validators in `Diplomski.Aplikacija/Validacija/`
- Request validation errors return HTTP 400 with FluentValidation problem details

---

## DTO Field Reference

| DTO | Key Fields |
|-----|------------|
| `RegistracijaDto` | KorisnikIme, Lozinka, KlubNaziv, Grad, Drzava, Adresa, PostanskiBroj, BrojTelefona, Email?, Trener? |
| `PrijavaDto` | KorisnikIme, Lozinka |
| `TokenOdgovorDto` | Token, KorisnikIme, Uloga, KlubId? |
| `TurnirDto` | Id, Naziv, Opis?, Grad, Drzava, Adresa?, MestoOdrzavanja, DatumPocetkaPrijave, DatumZavrsetkaPrijave, DatumOdrzavanja, DuzinaTrajanja, Organizator, OrganizatorKlub?, Email, KontaktTelefon, KotizacijaPojedinacneRsd, KotizacijaEkipneRsd, KotizacijaPojedinacneEur, KotizacijaEkipneEur, BrojPrijavljenih, Status, PodnosilacKlubId?, SezonaId?, TipTakmicenja, ImaZreb (read-only: `true` only from `GET /turniri/{id}` when a draw exists; `false` elsewhere, ignored on save) |
| `TurnirPrijavaDto` | TakmicarId, TipoviPrijave (List\<TipPrijave\>), KataKategorijeIds (List\<int\>?), TezinskaKategorijaId (int?), EkipnaKataKategorijaId (int?) |
| `DostupneKategorijeDto` | Kate (List\<KataOpcijaDto\>: Id, Oznaka, Naziv, Apsolutno), Borbe (List\<BorbeOpcijaDto\>: Id, Oznaka, Naziv, Podrazumevana), EkipnoKate (List\<KataOpcijaDto\>), EkipnoBorbe (List\<EkipneBorbeOpcijaDto\>: Oznaka, Naziv) |
| `KlubDto` | Id, Naziv, Grad, Drzava, Adresa, PostanskiBroj, Email?, BrojTelefona, Trener? |
| `TakmicarDto` | Id, KlubId, Ime, Prezime, DatumRodjenja, Pol, Tezina, Pojas, KlubNaziv? |
| `SezonaDto` | Id, Naziv, Aktivna |
| `SezonaKonfiguracijaDto` | Sezona, UzrasneKategorije[], TezinskeKategorije[], KataKategorije[] |
| `UzrasnaKategorijaDto` | Id, SezonaId, Naziv, Disciplina, GodisteMin?, GodisteMax?, Redosled |
| `TezinskaKategorijaDto` | Id, SezonaId, UzrasnaKategorijaId, Pol, TipTakmicenja, Klasa?, Oznaka, GranicaDo?, Redosled |
| `KataKategorijaDto` | Id, SezonaId, UzrasnaKategorijaId, TipTakmicenja, Apsolutno, Ekipno, Oznaka, Redosled, Klase[] |
| `ZrebDto` | Pozicija, TakmicarId, Ime?, Prezime?, Klub?, Grad? |
| `MecTakmicarDto` | PrijavaId, TakmicarId, Ime, Prezime, Klub?, Grad?, Pozicija |
| `MecZrebanjaDto` | Id, Noga?, Runda, BrojMecaURundi, Takmicar1?, Takmicar1JeBye, Takmicar2?, Takmicar2JeBye, Pobednik?, JeTreceMesto, JeFinale |
| `RezultatiZrebaDto` | TurnirId, Napravljeno, Kategorije[] |
| `ZrebKategorijaDto` | Id, Naziv, Prijave[], Mecevi[]? |
| `EkipaDto` | Id, Naziv, KlubId, KlubNaziv?, TurnirId, TipPrijave, Pol, UzrasnaKategorijaId, UzrasnaKategorijaNaziv?, Clanovi[] |
| `EkipaClanDto` | TakmicarId, Ime, Prezime, Pol |
| `EkipaKreiranjeDto` | Naziv, UzrasnaKategorijaId, Pol? (kumite only), TakmicarIds[3] |
| `EkipniZrebDto` | TurnirId, Generisano, Kategorije[] (each: Naziv, TipPrijave, Pol, UzrasnaKategorijaId, Ekipe[], Mecevi[]) |

**Phone validation:** `KlubDto.BrojTelefona` is checked with `BalkanskiTelefon.Proveri()` (`Diplomski.Aplikacija/Validacija/BalkanskiTelefon.cs`, used via the `BalkanskiTelefonBroj()` rule extension). It accepts Balkan numbers with a country code (+381/382/383/385/386/387/389/355/359/40, or `00` prefix) or a domestic number (`0` + 8–9 digits); spaces and `- / ( )` are allowed. These are the same rules as the frontend `telefon.validator.ts`.
