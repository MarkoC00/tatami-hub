# Style Guide

## Backend Conventions

### APIs

* Use Minimal APIs only
* Register endpoints via extension methods
* Keep endpoint handlers thin
* Business logic belongs in services

### Services

* Place in:
  `Diplomski.Aplikacija/Servisi/`

* Prefer async methods

* Keep orchestration/business logic here

### Repositories

* Interfaces in `Aplikacija`
* Implementations in `Infrastruktura`
* Avoid business logic in repositories

### Mapping

Use manual mappers only.

Do not introduce AutoMapper.

### Validation

Use FluentValidation for request validation.

Avoid inline validation inside endpoints.

## Naming

Serbian domain terminology must remain consistent.

Do not translate entity names into English in code.

## Frontend

Frontend-specific conventions belong in:

```text
docs/frontend-guide.md
```
