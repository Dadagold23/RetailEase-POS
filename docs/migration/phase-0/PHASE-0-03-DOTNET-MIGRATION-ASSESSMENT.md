# Phase 0 .NET Migration Assessment

## Verified runtime facts

- 14 projects target .NET Framework v4.7.2.
- 1 project targets .NET Framework v4.8.
- No SDK-style project was found in the solution inventory.
- The environment has .NET SDK 11.0.100 and runtimes 8, 10 and 11 installed.
- No `global.json` is present.
- The build environment lacks Visual Studio WebApplication targets required by legacy WebForms projects.

## Migration map

| Existing technology | Modern target | Strategy |
|---|---|---|
| .NET Framework | Modern supported .NET | SDK-style conversion after business/module boundaries are established |
| ASP.NET WebForms | ASP.NET Core MVC/Razor or rebuilt SPA | Rebuild presentation; preserve controllers/services and page behavior |
| MVC 5 | ASP.NET Core MVC | Controller/view migration with authorization and routing redesign |
| Web API 2 | ASP.NET Core minimal/controllers API | Contract-first migration and integration tests |
| OWIN | ASP.NET Core middleware | Replace startup/authentication pipeline |
| Entity Framework 6 | EF Core where suitable | Inventory mappings/behaviors; migrate incrementally behind repositories |
| ASMX | ASP.NET Core REST or SOAP adapter | Contract capture, adapter, then consumer migration |
| WSE 3.0 | Modern HTTPS REST or signed integration adapter | Security and protocol redesign |
| Windows Services | Worker Services/Systemd | Cross-platform worker migration |
| SignalR 2 | ASP.NET Core SignalR | Hub/protocol migration |
| Membership/Role providers | ASP.NET Core Identity or external IdP | Preserve roles but redesign provider integration |
| ReportViewer | Supported cross-platform reporting or Windows-only adapter | Case-by-case decision |

## Target candidate

.NET 10 is an initial candidate based on the supplied target and an installed runtime. No official lifecycle confirmation was performed as a separate web-backed verification in this run. The migration plan must verify the final supported LTS target against Microsoft official documentation immediately before implementation.

## Feasibility blockers

1. Missing Visual Studio WebApplication build targets.
2. Missing Shared MFA project.
3. Private package restore policy.
4. Legacy `packages.config` conversion.
5. WebForms and ASMX hosting dependencies.
6. Windows-specific printer, registry, COM and service assumptions.
7. Database and reporting coupling.

## Recommended build sequence

1. Establish a clean Visual Studio/MSBuild environment and restore all private packages.
2. Capture and repair the missing MFA source/reference.
3. Build each project separately and create a baseline.
4. Convert libraries incrementally to SDK-style.
5. Extract stable application services before presentation migration.
6. Introduce ASP.NET Core hosts only after authentication, configuration and contracts are baseline-tested.
