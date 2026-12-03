# ADR-0001: Add a modular monolith foundation beside the legacy solution

- **Status:** Accepted for foundation only
- **Date:** 2026-12-03
- **Decision owners:** Project owner; implementation recorded by Copilot CLI

## Context

The legacy solution contains .NET Framework 4.7.2/4.8 applications, WebForms, MVC, Web API,
ASMX, scheduled services and shared libraries. The Phase 0R record still identifies unavailable
private packages, unresolved secret rotation, unexecuted tests and unverified deployment and
hardware. The project owner explicitly authorized Phase 1 while accepting those blockers.

The remote legacy snapshot is incomplete: the Gateway project manifest and sensitive
configuration/settings files are excluded pending credential review and safe sanitization.
The local manifest was inspected only for structural project-reference metadata and was not
published. The remote snapshot cannot serve as a reproducible legacy build baseline.

## Decision

Create a separate SDK-style .NET 10 solution with modular-monolith boundaries for API hosting,
application workflows, domain rules and infrastructure. Keep `mynextep.sln` and all legacy
projects unchanged. Migrate behavior only after its contracts and regression tests are understood.

.NET 10 is selected as the initial target candidate: Microsoft Learn currently lists .NET 10 as
LTS supported until November 2028. SDK 11.0.100 and .NET 10.0.15 targeting/runtime packs are
installed in the implementation environment.

EF Core, authentication, payment services, database access and hardware adapters are deliberately
not added in this foundation. Their schemas, private dependencies, security contracts and device
requirements are not yet sufficiently verified.

## Consequences

- New work can build independently of the unbuildable legacy solution.
- No legacy behavior is yet migrated; the new layers are boundaries, not completed features.
- The liveness route returns only a fixed status and has no authentication. It is for local
  smoke verification only; the host is not production-ready and must not be exposed publicly.
- The legacy build/test and platform blockers remain open.

## Rollback

Remove the additive `src/RetailEase.V9` solution and its Phase 1 documentation. No production
database, legacy application source, deployment configuration or external service was changed.

## References

- Microsoft .NET releases and support: https://learn.microsoft.com/en-us/dotnet/core/releases-and-support
- Repository Phase 0R final readiness report: `docs/migration/phase-0r/PHASE-0R-FINAL-READINESS-REPORT.md`
