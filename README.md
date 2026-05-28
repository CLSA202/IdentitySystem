# Enterprise Identity & Access Management System

A full-featured OpenID Connect / OAuth2-style identity provider built with ASP.NET Core 8, JWT authentication, role-based access control (RBAC), audit logging, and user lifecycle management.

## Prerequisites

- [.NET 8 SDK](https://dotnet.microsoft.com/download/dotnet/8)

## Installation & Running

```bash
# Restore dependencies
dotnet restore

# Run the application
dotnet run
```

The server listens on the port defined by the `ASPNETCORE_URLS` environment variable (default: `http://+:8080`).

## Environment Variables

| Variable | Description | Default |
|---|---|---|
| `ASPNETCORE_URLS` | Listening URL(s) | `http://+:8080` |
| `ASPNETCORE_ENVIRONMENT` | Runtime environment | `Production` |
| `Jwt__Key` | JWT signing secret | (set in appsettings.json) |

## API Endpoints

### Health Check
```
GET /health
→ 200 OK
```

### Register a User
```
POST /api/users/register
Body: { "username": "string", "email": "string", "password": "string" }
→ 201 Created
```

### Login
```
POST /api/auth/login
Body: { "email": "string", "password": "string" }
→ 200 OK: { "token": "JWT_TOKEN" }
→ 401 Unauthorized on bad credentials
```

### Get Current User (protected)
```
GET /api/users/me
Header: Authorization: Bearer {token}
→ 200 OK: user object
→ 401 Unauthorized without valid token
```

### List Roles (protected)
```
GET /api/roles
Header: Authorization: Bearer {token}
→ 200 OK: array of roles
→ 401 Unauthorized without valid token
```

## Architecture

- **ASP.NET Core 8** — Web framework
- **Entity Framework Core + SQLite** — Persistence (auto-migrated on startup)
- **BCrypt.Net** — Password hashing (work factor 11)
- **JWT Bearer** — Stateless authentication tokens (8h expiry)
- **RBAC** — Users assigned roles (Admin, User, ReadOnly) via join table
- **Audit Logging** — Every login and registration attempt persisted to DB

## Security Decisions

- Passwords hashed with BCrypt (never stored in plaintext)
- JWT signed with HMAC-SHA256; server validates issuer, audience, expiry, and signature
- `[Authorize]` middleware enforced on protected routes — client-supplied identity is never trusted
- Failed logins return 401 (never 200) with a generic error to prevent user enumeration
- Unique indexes on email and username prevent duplicate accounts
