# SpeedCube Timer API

[![Tests](https://github.com/pelayo-rodriguez/speedcube-timer-api/actions/workflows/test.yml/badge.svg)](https://github.com/pelayo-rodriguez/speedcube-timer-api/actions/workflows/test.yml)

A reduced version of the backend behind SpeedCube Timer, my speedcubing timer app for Android and iOS.

The real API syncs cubes, sessions and solve times between devices. This one keeps the domain and the
architecture, and leaves out sync, purchases and authentication, so it is a single user demo.

Built with .NET 10, following a hexagonal architecture with DDD.

## Status

Done:

- The domain: cubes, sessions and times as entities, with value objects for colors and validation rules.
- Penalties (+2 and DNF). A DNF given during inspection locks the penalty.
- WCA rules for fewest moves solutions, multi blind results and extra penalty seconds.
- Repository interfaces and a unit of work.
- Services and request/response contracts, with an `Optional<T>` type so PATCH can tell if a field is missing or if it is an explicit null.
- Persistence with EF Core and PostgreSQL.
- Error handling: domain errors are mapped to HTTP statuses and every error has the same JSON format.
- Minimal API endpoints and OpenAPI.
- Health check endpoint to check the database status.
- Unit tests and integration tests against a real PostgreSQL with Testcontainers.
- Dockerfile and docker compose.

Next:

- Upgrade to .NET 11.

## Projects

- `SpeedCubeTimerAPI.Domain`: entities, value objects, domain exceptions, and the repository and unit of work interfaces. No dependencies.
- `SpeedCubeTimerAPI`: the ASP.NET Core host: Minimal API endpoints, the error handler, OpenAPI and the health check.
- `SpeedCubeTimerAPI.Contracts`: request and response DTOs and `Optional<T>` for partial updates.
- `SpeedCubeTimerAPI.Service`: application services that load from the repositories, call the domain and save once per use case.
- `SpeedCubeTimerAPI.Repository`: Entity Framework Core and PostgreSQL implementation of the repository interfaces and the unit of work.
- `SpeedCubeTimerAPI.Tests`: xUnit v3 unit tests and HTTP integration tests against a throwaway PostgreSQL.

## Running it

Requires Docker.

```sh
cp .env.example .env    # set POSTGRES_PASSWORD
docker compose up --build
```

The API listens on `http://localhost:8080`. It runs in Development, so it applies the migrations on startup
and serves the API reference at `http://localhost:8080/scalar/v1`.

Routes, all under `/v1` except the health check:

```
GET|POST           /cubes
GET|PATCH|DELETE   /cubes/{id}
GET|POST           /cubes/{cubeId}/sessions
GET|PATCH|DELETE   /cubes/{cubeId}/sessions/{sessionId}
GET|POST           /sessions/{sessionId}/times
GET|DELETE         /times/{id}
PATCH              /times/{id}/penalty | /session | /comment | /result
GET                /health
```

Every error has the same JSON shape: `{ code, message, statusCode, details? }`, where `details` names the field
that failed. Not found is 404, a locked penalty is 409 and any other validation error is 400. Malformed JSON,
an unknown enum value or a number instead of its name are `400 BAD_REQUEST`, and a body that is not JSON is 415.

## Running the tests

Requires the .NET 10 SDK and Docker: the integration tests start PostgreSQL with Testcontainers.

```sh
dotnet test
```
