# Diplomski API - Quick Test Reference

## Quick Commands

### PowerShell Test
```powershell
.\test-api.ps1
```

### cURL Test - Database Status
```bash
curl --insecure https://localhost:5001/api/diagnostics/database-status | jq .
```

### cURL Test - Seed Status
```bash
curl --insecure https://localhost:5001/api/test-data/seed-status | jq .
```

### cURL Test - Get Klubovi
```bash
curl --insecure https://localhost:5001/api/test-data/klubovi | jq .
```

### Swagger UI
```
Open: https://localhost:5001
```

---

## Test Endpoints

| Endpoint | Purpose |
|----------|---------|
| `/api/diagnostics/database-status` | Database health check |
| `/api/diagnostics/klubovi-count` | Count Klubovi |
| `/api/diagnostics/takmicari-count` | Count Takmicari |
| `/api/diagnostics/turniri-count` | Count Turniri |
| `/api/test-data/klubovi` | Get all Klubovi |
| `/api/test-data/takmicari` | Get all Takmicari |
| `/api/test-data/turniri` | Get all Turniri |
| `/api/test-data/seed-status` | Get seed summary |

---

## Expected Output

```json
{
  "isConnected": true,
  "kluboviCount": 10,
  "takmicarCount": 25,
  "turniriCount": 5,
  "timestamp": "2025-06-01T12:34:56Z"
}
```

**Status:** Ready for Testing ✅
