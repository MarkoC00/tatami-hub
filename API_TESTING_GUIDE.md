# Diplomski API - Testing Guide

## Server Status
✅ **Application is running successfully**
- **HTTPS:** https://localhost:5001
- **HTTP:** http://localhost:5000
- **Swagger UI:** https://localhost:5001 (or http://localhost:5000)

---

## Current Status

⚠️ **Note:** The endpoint files (KlubEndpoints.cs, TakmicarEndpoints.cs, TurnirEndpoints.cs, EnrollmentEndpoints.cs) are currently **empty**. No routes are registered yet.

The application loads successfully, but no API endpoints are available to test.

---

## Available DTOs

Based on the project structure, the following DTOs are available:

### 1. **KlubDto**
- Represents a "Klub" (Club) entity
- Location: `Diplomski.Aplikacija/DTOs/KlubDto.cs`
- Has corresponding validator: `KlubValidator`

### 2. **TakmicarDto**
- Represents a "Takmicar" (Competitor) entity
- Location: `Diplomski.Aplikacija/DTOs/TakmicarDto.cs`
- Has corresponding validator: `TakmicarValidator`

### 3. **TurnirDto**
- Represents a "Turnir" (Tournament) entity
- Location: `Diplomski.Aplikacija/DTOs/TurnirDto.cs`
- Has corresponding validator: `TurnirValidator`

---

## Expected Endpoint Structure (When Implemented)

Once the endpoints are implemented, you should have:

### Klub Endpoints
```
GET    /api/klubovi              - Get all clubs
GET    /api/klubovi/{id}         - Get club by ID
POST   /api/klubovi              - Create new club
PUT    /api/klubovi/{id}         - Update club
DELETE /api/klubovi/{id}         - Delete club
```

### Takmicar Endpoints
```
GET    /api/takmicari            - Get all competitors
GET    /api/takmicari/{id}       - Get competitor by ID
POST   /api/takmicari            - Create new competitor
PUT    /api/takmicari/{id}       - Update competitor
DELETE /api/takmicari/{id}       - Delete competitor
```

### Turnir Endpoints
```
GET    /api/turniri              - Get all tournaments
GET    /api/turniri/{id}         - Get tournament by ID
POST   /api/turniri              - Create new tournament
PUT    /api/turniri/{id}         - Update tournament
DELETE /api/turniri/{id}         - Delete tournament
```

### Enrollment Endpoints
```
GET    /api/enrollment           - Get enrollments
POST   /api/enrollment           - Create enrollment
DELETE /api/enrollment/{id}      - Remove enrollment
```

---

## How to Test

### Option 1: Using Swagger UI (Recommended)
1. Navigate to: **https://localhost:5001**
2. Once endpoints are implemented, they will appear in the Swagger documentation
3. Click on any endpoint to expand and test it directly

### Option 2: Using cURL

**Example - Create a Club:**
```bash
curl -X POST https://localhost:5001/api/klubovi \
  -H "Content-Type: application/json" \
  -d '{"naziv":"FK Voždovac","grad":"Beograd"}' \
  --insecure
```

### Option 3: Using Postman

1. Create a new Postman request
2. Set method to POST/GET/PUT/DELETE
3. Set URL to one of the endpoints above
4. Add request body (for POST/PUT) with valid JSON

---

## Next Steps

To complete the API development:

1. **Implement KlubEndpoints.cs** with CRUD operations
2. **Implement TakmicarEndpoints.cs** with CRUD operations
3. **Implement TurnirEndpoints.cs** with CRUD operations
4. **Implement EnrollmentEndpoints.cs** with enrollment operations
5. Once implemented, test each endpoint using Swagger UI or Postman

---

## Database

- **Type:** SQLite
- **Location:** `Diplomski.Prezentacija/diplomski.db`
- **Context:** `ApplicationDbContext` from `Diplomski.Infrastruktura`

---

## Validation

All entities use **FluentValidation** for input validation:
- `KlubValidator`
- `TakmicarValidator`
- `TurnirValidator`

Validation will be automatically applied when implementing the endpoints.

---

## Issues Found

**Current issue:** Endpoint files are empty
- **Status:** ⚠️ No endpoints registered
- **Action Required:** Implement the endpoint mapping functions
- **Reference:** `Program.cs` lines 52-55 call the mapping functions

**Resolution:** Implement the endpoint files with proper CRUD operations for each entity.
