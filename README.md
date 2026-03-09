# BankFlow API

BankFlow is a controller-based .NET 9 banking API for financial operations.

## Architecture

```mermaid
flowchart LR
  Client[HTTP Client] --> Api[BankFlow.Api]
  Api --> App[BankFlow.Application]
  App --> Domain[BankFlow.Domain]
  Api --> Infra[BankFlow.Infrastructure]
  Infra --> Pg[(PostgreSQL)]
  Infra --> Redis[(Redis)]
```

## Stack

- ASP.NET Core Web API (.NET 9)
- Clean Architecture + CQRS (MediatR)
- PostgreSQL (transactional data)
- Redis (response caching)
- JWT Bearer auth + policy authorization
- FluentValidation + ProblemDetails
- OpenTelemetry + Serilog
- xUnit (unit + integration)

## Run with Docker

Prerequisites:

- Docker Desktop

Start all services (API, PostgreSQL, Redis):

```bash
docker compose up --build
```

API base URL:

- `http://localhost:8080`

Swagger UI (Development-only in code by default):

- If you want Swagger from Docker, set `ASPNETCORE_ENVIRONMENT=Development` for the API service in `docker-compose.yml`.

Stop and remove containers:

```bash
docker compose down
```

## Local run (without Docker)

```bash
dotnet restore BankFlow.sln
dotnet build BankFlow.sln
dotnet run --project src/BankFlow.Api
```

## Tests

```bash
dotnet test BankFlow.sln
```

## End-to-End Demo Requests

- VS Code REST Client script: `src/BankFlow.Api/requests.http`
- Quick smoke checks: `src/BankFlow.Api/BankFlow.Api.http`

The main request script includes:

- login and JWT capture
- customer and account creation
- transfer + idempotency replay
- transfer/account lookup
- transactions and audit logs paging

## Postman

- Collection: `docs/postman/BankFlow.postman_collection.json`
- Import into Postman and run requests in order.

## Engineering Highlights

- Implemented atomic transfer workflow with ledger balancing and audit traceability.
- Added role-based authorization with explicit security policy coverage (`401/403` integration tests).
- Introduced idempotent transfer creation to prevent double charging on retries.
- Added observability baseline (Serilog request logs + OpenTelemetry traces + cache hit/miss signals).
- Established CI quality gates with build, tests, and coverage threshold enforcement.

## Notes

- Database and seed users are initialized on startup.
- Default seed credentials for local/testing:
  - `manager / P@ssword123!`
  - `teller / P@ssword123!`
  - `auditor / P@ssword123!`
