# Diplomski API — Uputstvo za Pokretanje

## Preduslovi

- [.NET 10 SDK](https://dotnet.microsoft.com/download)
- [Node.js 22+](https://nodejs.org/) i npm
- [PostgreSQL 16+](https://www.postgresql.org/download/) (pgAdmin opciono)

---

## 1. Kreiranje baze podataka

Otvoriti pgAdmin ili `psql` i izvršiti:

```sql
CREATE DATABASE diplomski;
```

---

## 2. Konfigurisanje User Secrets (backend)

User secrets se koriste za osetljive podatke koji se ne komituju u git.

U terminalu, iz root direktorijuma projekta, izvršiti:

```bash
cd Diplomski.Prezentacija

dotnet user-secrets set "ConnectionStrings:DefaultConnection" "Host=localhost;Database=diplomski;Username=postgres;Password=postgres"
dotnet user-secrets set "Jwt:Kljuc" "diplomski-tajni-kljuc-koji-mora-biti-dugacak-bar-32-znaka"
dotnet user-secrets set "Admin:KorisnikIme" "Marko"
dotnet user-secrets set "Admin:Lozinka" "0909"
```

> **Napomena:** `JudoKlubBeograda` kredencijali su opcioni. Ako se ne postave, seed za taj korisnik se preskače.
> Ako ih želiš, dodaj i:
> ```bash
> dotnet user-secrets set "JudoKlubBeograda:KorisnikIme" "judo"
> dotnet user-secrets set "JudoKlubBeograda:Lozinka" "lozinka"
> ```
> U tom slučaju, Klub sa `Id = 1` mora prethodno da postoji u bazi.

Proveriti postavljene secrets:

```bash
dotnet user-secrets list
```

---

## 3. Pokretanje backend-a

```bash
cd Diplomski.Prezentacija
dotnet run
```

Pri prvom pokretanju, aplikacija automatski:
- Primenjuje EF Core migracije (kreira tabele u PostgreSQL bazi)
- Kreira Admin korisnika
- Popunjava SKS kategorijski sistem

Backend je dostupan na:
- `http://localhost:5000` — Swagger UI (API dokumentacija)
- `https://localhost:5001` — HTTPS

---

## 4. Pokretanje frontend-a

U novom terminalu:

```bash
cd diplomski-frontend
npm install
ng serve
```

Frontend je dostupan na: `http://localhost:4200`

---

## 5. Provera da aplikacija radi

Otvoriti u browser-u: `http://localhost:5000/zdravlje`

Trebalo bi da vrati:
```json
{ "status": "ok", "db": "connected" }
```

---

## Struktura projekta

```
DiplomskiApi/
├── Diplomski.Domen/           # Entiteti i interfejsi domena
├── Diplomski.Aplikacija/      # Servisi i DTOs
├── Diplomski.Infrastruktura/  # EF Core, repozitorijumi, migracije
├── Diplomski.Prezentacija/    # ASP.NET Core Minimal API (entry point)
│   └── appsettings.json       # Konfiguracija (bez osetljivih podataka)
└── diplomski-frontend/        # Angular 21 frontend
```

## Tech Stack

- Backend: .NET 10, ASP.NET Core Minimal APIs, EF Core 10
- Baza: PostgreSQL 16 (Npgsql)
- Frontend: Angular 21, Angular Material
- Auth: JWT Bearer tokens
