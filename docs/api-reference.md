# API Reference

## API Style

* ASP.NET Core Minimal APIs
* JWT Bearer authentication
* No MVC controllers
* Manual DTO mapping

## Swagger

Development URL:

```text
http://localhost:5000
```

## Authentication

JWT Bearer auth is used.

`KlubId` is extracted from `ClaimsPrincipal`.

## Important Endpoints

### Tournament Draw

Generate draw:

```http
POST /turniri/{id}/zreb
```

Fetch draw:

```http
GET /turniri/{id}/draw
```

Delete draw:

```http
DELETE /turniri/{id}/draw
```

### Match Management

Set winner:

```http
PUT /turniri/mecevi/{mecId}/pobednik
```

Body:

```json
{
  "PobednikId": 1
}
```

### Tournament Status

```http
PUT /turniri/{id}/status
```

Body:

```json
{
  "Status": "UToku"
}
```

### Enrollment

```http
POST /turniri/{id}/prijava
```

Body:

```json
{
  "TakmicarId": 1,
  "TipoviPrijave": []
}
```

### SKS Configuration

Full CRUD under:

```text
/sezone
```

See:

```text
MapSksEndpoints
```
