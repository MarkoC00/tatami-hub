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
| GET | `/turniri` | None | List tournaments (public sees only Aktivan; Admin sees all) |
| GET | `/turniri/{id}` | None | Get tournament details |
| POST | `/turniri` | Authenticated | Create tournament (Klub → NaCekanju; Admin → Aktivan) |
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

**POST `/turniri/{turnirId}/prijava` body:**

```json
{
  "TakmicarId": 1,
  "TipoviPrijave": ["PojedinacneBorbe", "PojedinacneKate"]
}
```

`TipPrijave` values: `PojedinacneKate`, `PojedinacneBorbe`, `EkipnoKate`, `EkipnoBorbe`

---

### My Club — `/moj-klub`

| Method | Route | Auth | Description |
|--------|-------|------|-------------|
| GET | `/moj-klub/turniri` | Klub | Club's own tournament requests |
| GET | `/moj-klub/prijavljeni-turniri` | Klub | Tournaments club has enrolled competitors in |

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
