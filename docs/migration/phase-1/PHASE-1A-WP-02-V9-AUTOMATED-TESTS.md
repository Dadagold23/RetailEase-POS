# Phase 1A — WP-02 V9 Automated Test Baseline

## Scope and guardrails

- **Date:** 2026-12-03
- **Baseline:** `b2c8bf2fd6f73631edda3af2acf9cfa009bc48e2`
- **Scope:** add and execute an isolated integration test for the existing V9 liveness endpoint.
- **Not in scope:** legacy project tests, business logic, authentication, persistence, database,
  configuration migration, MFA, deployment, or POS hardware.

No legacy project or database file was changed. The test project references only
`RetailEase.Api`; it does not reference any NEXTEP project or private package.

## Implementation

- Added `tests/RetailEase.Api.Tests`, targeting `net10.0`.
- Added one `WebApplicationFactory<Program>` integration test for `GET /health/live`.
- The test asserts HTTP 200, JSON content type, and the exact `status: Healthy` response contract.
- Exposed the generated API `Program` type as `public partial` to support the standard
  `WebApplicationFactory` test host.
- Added test dependencies in the test project only: ASP.NET Core MVC Testing, Microsoft.NET.Test.Sdk,
  xUnit, and the xUnit Visual Studio runner.
- Added the test project to `RetailEase.V9.slnx` and documented the test command in the V9 README.

## Verification

```powershell
dotnet restore .\src\RetailEase.V9\RetailEase.V9.slnx
dotnet test .\src\RetailEase.V9\RetailEase.V9.slnx --no-restore
dotnet build .\src\RetailEase.V9\RetailEase.V9.slnx --no-restore
dotnet format .\src\RetailEase.V9\RetailEase.V9.slnx --verify-no-changes --no-restore
```

Results:

- Restore succeeded.
- Test run discovered and executed **1** test: **1 passed, 0 failed, 0 skipped**.
- The test assembly was generated successfully.
- Build succeeded with **0 warnings and 0 errors**.
- Formatting verification succeeded.

## Limitations

This is a narrow host/route contract test, not a business, authorization, security, or resilience
test. It does not execute any of the five legacy test projects and does not resolve the missing
MFA/private dependencies, credentials, legacy build, Windows/Linux deployment, database, or
hardware blockers.

**Status:** isolated V9 liveness behavior is now automatically tested. The legacy baseline and
production readiness remain **NOT READY**.
