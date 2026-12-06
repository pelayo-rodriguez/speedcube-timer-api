# SpeedCube Timer API

[![Tests](https://github.com/pelayo-rodriguez/speedcube-timer-api/actions/workflows/test.yml/badge.svg)](https://github.com/pelayo-rodriguez/speedcube-timer-api/actions/workflows/test.yml)

A reduced version of the backend behind SpeedCube Timer, my speedcubing timer app for Android and iOS.

The real API syncs cubes, sessions and solve times between devices. This one keeps the domain and the
architecture, and leaves out sync, purchases and authentication, so it is a single user demo.

Built with .NET 10, following a hexagonal architecture with DDD.

## Status

Work in progress. Done so far:

- The domain: cubes, sessions and times as entities, with value objects for colors and validation rules.
- Penalties (+2 and DNF). A DNF given during inspection locks the penalty.
- WCA rules for fewest moves solutions, multi blind results and extra penalty seconds.
- Repository interfaces.
- Services and request/response contracts, with an `Optional<T>` type so PATCH can tell if a field is missing or if it is an explicit null.
- Persistence with EF Core and PostgreSQL.
- Error Handling: domain errors are mapped to HTTP statuses and every error with the same JSON format.
- Unit tests for the domain and the JSON contracts.

Next:

- Minimal API endpoints and OpenAPI.
- Integration tests with Testcontainers, Dockerfile and docker compose.

## Projects

- `SpeedCubeTimerAPI.Domain`: entities, value objects, domain exceptions and repository interfaces. No dependencies.
- `SpeedCubeTimerAPI`: the ASP.NET Core host.
- `SpeedCubeTimerAPI.Contracts`: request and response DTOs and `Optional<T>` for partial updates.
- `SpeedCubeTimerAPI.Service`: application services that load from the repositories, call the domain and save.
- `SpeedCubeTimerAPI.Repository`: EntityFramework Core and PostgreSQL implementation for the Repository interfaces.
- `SpeedCubeTimerAPI.Tests`: xUnit v3 tests.

## Running the tests

Requires the .NET 10 SDK.

```sh
dotnet test
```
