# TrueCode

A microservices-based finance application built with **.NET 8**. It provides user authentication and currency-favorites management behind a unified API Gateway.

---

## Architecture Overview

```
Client
  │
  ▼
┌──────────────────────────┐
│      API Gateway         │  YARP reverse proxy + JWT validation
│  TrueCode.ApiGateway     │
└──────┬───────────────────┘
       │
  ┌────┴────────────────┐
  ▼                     ▼
┌──────────────┐   ┌──────────────────────┐
│ UserService  │   │   FinanceService     │
│  (Auth API)  │   │  (Currency/Favorites)│
└──────┬───────┘   └──────────┬───────────┘
       │                      │
       ▼                      ▼
  PostgreSQL              PostgreSQL
  + Redis                 + Redis
       ▲                      ▲
       └──────────────────────┘
                  │
        ┌─────────┴────────────┐
        │   MigrationService   │  one-shot EF Core migrations worker
        └──────────────────────┘
                  │
        ┌─────────┴────────────┐
        │   CurrencyWorker     │  hourly CBR XML feed sync
        └──────────────────────┘
```

### Projects

| Project | Type | Responsibility |
|---|---|---|
| `TrueCode.ApiGateway` | ASP.NET Core | YARP reverse proxy; JWT validation at the edge |
| `TrueCode.UserService.Api` | ASP.NET Core Web API | Register / login / logout endpoints |
| `TrueCode.UserService.Application` | Class Library | CQRS commands: Register, Login, Logout |
| `TrueCode.UserService.Domain` | Class Library | `User` entity, domain exceptions, interfaces |
| `TrueCode.UserService.Infrastructure` | Class Library | EF Core (PostgreSQL), BCrypt hasher, JWT service, Redis blacklist |
| `TrueCode.FinanceService.Api` | ASP.NET Core Web API | Currency favorites endpoints (protected) |
| `TrueCode.FinanceService.Application` | Class Library | CQRS commands/queries: Add/Remove/Bulk favorites, Get currencies |
| `TrueCode.FinanceService.Domain` | Class Library | `Currency` & `UserFavorite` entities, repository interfaces |
| `TrueCode.FinanceService.Infrastructure` | Class Library | EF Core (PostgreSQL), Redis cache, repository implementations |
| `TrueCode.CurrencyWorker` | Worker Service | Fetches CBR XML feed every hour and upserts currencies into the DB |
| `TrueCode.MigrationService` | Worker Service | Runs EF Core migrations on startup then exits |
| `TrueCode.Shared` | Class Library | Shared settings (`JwtSettings`, `BcryptSettings`) and entities |

---

## Tech Stack

- **Runtime:** .NET 8
- **Web framework:** ASP.NET Core (Minimal API bootstrap + MVC Controllers)
- **CQRS / Mediator:** [MediatR](https://github.com/jbogard/MediatR)
- **ORM:** Entity Framework Core 8 with Npgsql (PostgreSQL)
- **Caching / Token blacklist:** Redis via `StackExchange.Redis` (`IDistributedCache`)
- **Authentication:** JWT Bearer (HMAC-SHA256), token revocation via Redis JTI blacklist
- **Password hashing:** BCrypt
- **Reverse proxy:** [YARP](https://microsoft.github.io/reverse-proxy/)
- **Currency data:** Central Bank of Russia (CBR) XML daily feed
- **Testing:** NUnit 4, Moq, FluentAssertions

---

## Prerequisites

| Tool | Version |
|---|---|
| .NET SDK | 8.x |
| PostgreSQL | 13+ |
| Redis | 6+ |

---

## Getting Started

### 1. Database & Redis

Make sure PostgreSQL and Redis are running locally (defaults: `localhost:5432` and `localhost:6379`).

### 2. Configuration

Each service reads from its own `appsettings.json`. The default values work for local development. Override secrets via environment variables or user-secrets in production.

**Common settings (all services):**

```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Host=localhost;Port=5432;Database=truecode;Username=postgres;Password=postgres",
    "Redis": "localhost:6379"
  },
  "JwtSettings": {
    "Secret": "super-secret-key-change-in-production-32chars!!",
    "Issuer": "TrueCode.UserService",
    "Audience": "TrueCode.Clients",
    "ExpirationMinutes": 1440
  }
}
```

> **⚠️ Security:** Replace `JwtSettings:Secret` with a strong random value before deploying.

### 3. Run Migrations

```powershell
dotnet run --project src\MigrationService\TrueCode.MigrationService
```

The worker applies EF Core migrations and exits automatically.

### 4. Start the Services

Start each service in a separate terminal (or configure as multiple startup projects in Visual Studio):

```powershell
# API Gateway  (http://localhost:9553, https://localhost:9552)
dotnet run --project src\ApiGateway\TrueCode.ApiGateway

# User Service  (default: http://localhost:9557)
dotnet run --project src\UserService\TrueCode.UserService.Api

# Finance Service  (http://localhost:9555, https://localhost:9554)
dotnet run --project src\FinanceService\TrueCode.FinanceService.Api

# Currency Worker  (background, polls every hour)
dotnet run --project src\CurrencyWorker\TrueCode.CurrencyWorker
```

### 5. Explore with Swagger

Each API exposes Swagger UI at `/swagger`:

- UserService: `https://localhost:9556/swagger`
- FinanceService: `https://localhost:9554/swagger`

---

## API Reference

All endpoints are also reachable through the API Gateway at `http://localhost:9553`.

### UserService — `/api/auth`

| Method | Path | Auth | Description |
|---|---|---|---|
| `POST` | `/api/auth/register` | None | Create a new account |
| `POST` | `/api/auth/login` | None | Login and receive a JWT |
| `POST` | `/api/auth/logout` | Bearer | Revoke the current token |

**Register / Login response:**
```json
{
  "token": "<jwt>",
  "expiresAt": "2025-01-01T00:00:00Z"
}
```

### FinanceService — `/api/currency`

All endpoints require a valid `Authorization: Bearer <token>` header.

| Method | Path | Description |
|---|---|---|
| `GET` | `/api/currency/favorites` | Get the user's favorite currencies with current rates |
| `POST` | `/api/currency/favorites` | Add a single currency by ID |
| `DELETE` | `/api/currency/favorites/{currencyId}` | Remove a single currency by ID |
| `POST` | `/api/currency/favorites/bulk` | Add multiple currencies (`[1, 2, 3]`) |
| `DELETE` | `/api/currency/favorites/bulk` | Remove multiple currencies (`[1, 2, 3]`) |

---

## Project Structure

```
TrueCode/
├── src/
│   ├── ApiGateway/
│   │   └── TrueCode.ApiGateway/
│   ├── CurrencyWorker/
│   │   └── TrueCode.CurrencyWorker/
│   ├── FinanceService/
│   │   ├── TrueCode.FinanceService.Api/
│   │   ├── TrueCode.FinanceService.Application/
│   │   ├── TrueCode.FinanceService.Domain/
│   │   └── TrueCode.FinanceService.Infrastructure/
│   ├── MigrationService/
│   │   └── TrueCode.MigrationService/
│   ├── Shared/
│   │   └── TrueCode.Shared/
│   └── UserService/
│       ├── TrueCode.UserService.Api/
│       ├── TrueCode.UserService.Application/
│       ├── TrueCode.UserService.Domain/
│       └── TrueCode.UserService.Infrastructure/
└── tests/
    ├── TrueCode.UserService.Tests/
    └── TrueCode.FinanceService.Tests/
```

---

## Running Tests

```powershell
dotnet test
```

Test projects use **NUnit 4**, **Moq**, and **FluentAssertions**.

---

## Design Patterns

- **Clean Architecture** — each service is split into Domain / Application / Infrastructure / API layers with strict dependency direction.
- **CQRS via MediatR** — all operations are expressed as commands or queries dispatched through `IMediator`.
- **Repository pattern** — data access is abstracted behind domain interfaces; EF Core implementations live in Infrastructure.
- **Token blacklisting** — on logout the JWT's `jti` claim is stored in Redis; the `OnTokenValidated` event rejects blacklisted tokens without a database round-trip.