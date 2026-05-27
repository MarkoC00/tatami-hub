# Diplomski API - Comprehensive Testing & Analysis

## Database Seed Data Investigation

This document provides detailed testing instructions to verify the seed data and API functionality.

---

## Part 1: Testing Database Connectivity & Seed Data

### Step 1: Check Database Status

**Endpoint:** `GET /api/diagnostics/database-status`

**cURL Command:**
```bash
curl -X GET https://localhost:5001/api/diagnostics/database-status \
  --insecure \
  -H "Content-Type: application/json"
```

**Expected Response (if seed data exists):**
```json
{
  "isConnected": true,
  "kluboviCount": 10,
  "takmicarCount": 25,
  "turniriCount": 5,
  "timestamp": "2025-06-01T12:34:56Z"
}
```

---

### Step 2: Retrieve All Seed Data

#### Get All Klubovi
**Endpoint:** `GET /api/test-data/klubovi`

**cURL Command:**
```bash
curl -X GET https://localhost:5001/api/test-data/klubovi \
  --insecure \
  -H "Content-Type: application/json"
```

#### Get All Takmicari
**Endpoint:** `GET /api/test-data/takmicari`

**cURL Command:**
```bash
curl -X GET https://localhost:5001/api/test-data/takmicari \
  --insecure \
  -H "Content-Type: application/json"
```

#### Get All Turniri
**Endpoint:** `GET /api/test-data/turniri`

**cURL Command:**
```bash
curl -X GET https://localhost:5001/api/test-data/turniri \
  --insecure \
  -H "Content-Type: application/json"
```

#### Get Seed Status Summary
**Endpoint:** `GET /api/test-data/seed-status`

**cURL Command:**
```bash
curl -X GET https://localhost:5001/api/test-data/seed-status \
  --insecure \
  -H "Content-Type: application/json"
```

---

## Part 2: Database Schema Analysis

Based on the project structure, the database contains the following entities:

### Entities Identified:

1. **Klub** (Club)
   - Location: `Diplomski.Domen/Entiteti/Klub.cs`
   - DTO: `Diplomski.Aplikacija/DTOs/KlubDto.cs`
   - Repository: `Diplomski.Infrastruktura/Repos/KlubRepozitorijum.cs`
   - Validator: `Diplomski.Aplikacija/Validacija/KlubValidator.cs`
   - Mapper: `Diplomski.Prezentacija/Mapiranje/KlubMapiranje.cs`

2. **Takmicar** (Competitor)
   - Location: `Diplomski.Domen/Entiteti/Takmicar.cs`
   - DTO: `Diplomski.Aplikacija/DTOs/TakmicarDto.cs`
   - Repository: `Diplomski.Infrastruktura/Repos/TakmicarRepozitorijum.cs`
   - Validator: `Diplomski.Aplikacija/Validacija/TakmicarValidator.cs`
   - Mapper: `Diplomski.Prezentacija/Mapiranje/TakmicarMapiranje.cs`

3. **Turnir** (Tournament)
   - Location: `Diplomski.Domen/Entiteti/Turnir.cs`
   - DTO: `Diplomski.Aplikacija/DTOs/TurnirDto.cs`
   - Repository: `Diplomski.Infrastruktura/Repos/TurnirRepozitorijum.cs`
   - Validator: `Diplomski.Aplikacija/Validacija/TurnirValidator.cs`
   - Mapper: `Diplomski.Prezentacija/Mapiranje/TurnirMapiranje.cs`

4. **TurnirTakmicar** (Tournament-Competitor Join)
   - Location: `Diplomski.Domen/Entiteti/TurnirTakmicar.cs`
   - Repository: `Diplomski.Infrastruktura/Repos/TurnirTakmicarRepozitorijum.cs`

### Enumerations Found:

1. **Pol** (Gender)
   - Location: `Diplomski.Domen/Entiteti/Enums/Pol.cs`
   - Possible Values: Muško/Žensko (Male/Female)

2. **Pojas** (Belt/Weight Class)
   - Location: `Diplomski.Domen/Entiteti/Enums/Pojas.cs`

3. **TipPrijave** (Application Type)
   - Location: `Diplomski.Domen/Entiteti/Enums/TipPrijave.cs`

---

## Part 3: Migration & Seed Data

### Migrations Found:

1. **InitialCreate** - `20260526133507_InitialCreate.cs`
   - Creates base database schema

2. **SeedData** - `20260527053203_SeedData.cs`
   - Populates test/seed data

### Seed Data Class:
- Location: `Diplomski.Infrastruktura/Podaci/DataSeed.cs`

---

## Part 4: Testing Workflow

### Test Sequence:

```
1. Verify Application is Running
   └─ Check if server responds at https://localhost:5001

2. Check Database Connection
   └─ GET /api/diagnostics/database-status
   └─ Verify: IsConnected = true

3. Verify Seed Data Existence
   └─ GET /api/test-data/seed-status
   └─ Verify: IsSeeded = true
   └─ Note: The counts of each entity

4. Retrieve Individual Entity Data
   ├─ GET /api/test-data/klubovi
   ├─ GET /api/test-data/takmicari
   └─ GET /api/test-data/turniri

5. Analyze Data Structure
   └─ Review response JSON to understand entity relationships
```

---

## Part 5: Using Swagger UI

1. Navigate to: **https://localhost:5001**
2. Look for these endpoint groups:
   - **Diagnostics** - Database health checks
   - **Test Data** - Seed data retrieval
   - **Klubovi** (when implemented) - Club management
   - **Takmicari** (when implemented) - Competitor management
   - **Turniri** (when implemented) - Tournament management

---

## Part 6: Expected Seed Data

Based on the migration and seed patterns, expect to find:

**Klubovi (Clubs):** 
- Multiple sports clubs with information like name, city, contact details

**Takmicari (Competitors):**
- Athletes with details like name, gender, belt level, contact info
- Relationship to clubs (FK)

**Turniri (Tournaments):**
- Tournament information with dates, locations, statuses
- Possible relationships to multiple competitors

**TurnirTakmicar (Enrollments):**
- Junction table linking competitors to tournaments
- May include enrollment type/status

---

## Part 7: Database File Location

- **File Path:** `C:\Users\MarkoC\source\repos\DiplomskiApi\Diplomski.Prezentacija\diplomski.db`
- **Database Type:** SQLite
- **Access:** Can be opened with DB Browser for SQLite or Visual Studio SQL Server Object Explorer

---

## Troubleshooting

### If endpoints return 404:
- Ensure application is running on `https://localhost:5001`
- Check that the Kestrel configuration is correct (ports 5000/5001)
- Rebuild solution if changes to endpoints weren't compiled

### If database is empty:
- Verify migrations have been applied:
  ```bash
  dotnet ef database update --project Diplomski.Infrastruktura --startup-project Diplomski.Prezentacija
  ```

### If seed data not loading:
- Check migration file `20260527053203_SeedData.cs`
- Verify DataSeed.cs contains seed configuration
- Manually seed the database if needed

---

## Next Steps

After testing seed data:

1. **Implement CRUD Endpoints** for each entity (Klub, Takmicar, Turnir)
2. **Test Full CRUD Operations** (Create, Read, Update, Delete)
3. **Validate Data Integrity** using the validators
4. **Test Entity Relationships** (FK constraints, navigation properties)
5. **Performance Testing** on large datasets
