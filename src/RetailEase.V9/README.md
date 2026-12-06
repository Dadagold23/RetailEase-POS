# RetailEase POS V9 foundation

This solution is an additive .NET 10 starting point alongside the legacy `mynextep.sln`.
It does not replace or migrate legacy business logic.

## Projects

- `RetailEase.Api`: ASP.NET Core host with a static liveness endpoint.
- `RetailEase.Application`: application-layer boundary; no workflows migrated yet.
- `RetailEase.Domain`: domain boundary; no domain rules migrated yet.
- `RetailEase.Infrastructure`: infrastructure boundary; no database or provider integration configured.
- `tests/RetailEase.Api.Tests`: API integration tests; currently verifies liveness only.

## Build and run

```powershell
dotnet restore .\src\RetailEase.V9\RetailEase.V9.slnx
dotnet build .\src\RetailEase.V9\RetailEase.V9.slnx --no-restore
dotnet test .\src\RetailEase.V9\RetailEase.V9.slnx --no-restore
dotnet run --project .\src\RetailEase.V9\RetailEase.Api\RetailEase.Api.csproj --urls http://127.0.0.1:5187
```

The host responds to `GET /health/live` with a static health status. It has no authentication,
business APIs, persistence, licensing, or POS-device integration and must not be treated as a
production service. API responses include conservative content-type, framing, referrer, and cache
headers. HSTS is intentionally not configured until HTTPS termination and proxy behavior are
verified. With the host running, execute the smoke test using:

```powershell
.\src\RetailEase.V9\tests\SmokeTest.ps1
```
