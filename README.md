# FlashDrop API

A limited-inventory flash-sale platform, built as a learning project focused on **concurrency, thread safety, caching, and building APIs that survive real traffic contention**.

Full project write-up (business case, domain model, build order): see [`/docs`](./docs).

## Why this project exists

It's built specifically to force hard problems: many concurrent requests racing over the same limited stock, cache invalidation under write pressure, async messaging with retries and idempotency, and SQL-level locking and deadlocks reproduced and fixed on purpose. See [Learning goals](#learning-goals) below.

## Tech stack

In use:

- .NET 10, ASP.NET Core Web API
- SQL Server / EF Core 9
- AutoMapper, FluentValidation
- Swagger UI
- xUnit, Moq, WebApplicationFactory

Planned:

- Redis (cache-aside) and RabbitMQ (outbox pattern, retries, DLQ): connections are configured, but nothing uses them yet
- JWT auth
- Serilog
- NBomber or k6 for load testing

## Getting started

```bash
git clone https://github.com/moja-utoma/flashdrop-api.git
cd flashdrop-api
dotnet restore
dotnet tool install --global dotnet-ef --version "9.*"
dotnet ef database update -p Flashdrop.Infrastructure -s Flashdrop.API
dotnet run --project Flashdrop.API
```

Swagger UI is at http://localhost:5137/swagger once running. In Development, an empty database is filled with sample users, products and sales at startup.

### Prerequisites
- .NET 10 SDK
- SQL Server. The default connection string in `Flashdrop.API/appsettings.Development.json` expects a local instance with Windows authentication.
- Docker, for Redis and RabbitMQ (optional until the app uses them)

`docker compose up -d` starts Redis and RabbitMQ. It does not include SQL Server.

## Project status

Products and sales CRUD is done. Next in the [build order](./docs/flashsale-project-spec.md#4-suggested-build-order): JWT auth and roles.

## Learning goals

| Area | Status |
|---|---|
| Web API lifecycle & middleware | 🔲 |
| Auth (JWT, roles, OAuth2/OIDC) | 🔲 |
| Concurrency & thread safety | 🔲 |
| SQL window functions | 🔲 |
| SQL transactions & locking | 🔲 |
| Redis caching | 🔲 |
| Queues / messaging (RabbitMQ) | 🔲 |
| Design patterns | 🔲 |
| C# advanced types | 🔲 |

## Architecture notes

Clean Architecture: `Flashdrop.Domain`, `Flashdrop.Application`, `Flashdrop.Infrastructure` and `Flashdrop.API`, with dependencies pointing towards Domain.

- [Domain model](./docs/flashsale-domain-model.md): the full entity design, and why the concurrency token and the outbox are there
- [Project spec](./docs/flashsale-project-spec.md): business rules, API surface and build order
- [Commit message convention](./docs/commit-message-convention.md)

## Running tests

```bash
dotnet test
```

The tests need no database or Docker. Load tests come later, with the `/reserve` endpoint.
