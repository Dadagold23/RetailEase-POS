# Phase 0 Repository Inventory

## Repository facts

| Item | Verified result |
|---|---|
| Root | `C:\Users\mirro\source\repos\RetailEase` |
| Git metadata | Not present |
| Main solution | `mynextep.sln` |
| Solution C# projects | 15 |
| C# source files | 1,423 |
| SQL files | 93 |
| JavaScript files | 185 |
| ASPX files | 172 |
| ASMX files | 26 |
| CSHTML files | 62 |
| Test projects | 5 |
| Test attributes | 285 |

## Projects

| Project | Type | Framework | Primary responsibility | Migration complexity |
|---|---|---|---|---|
| `NEXTEP.Gateway` | ASP.NET WebForms/MVC site | net472 | Main portal, menu management, inventory, account and reporting UI | High |
| `NEXTEP.Gateway.Common` | Shared library | net472 | Domain/API utilities, database access, providers, licensing and order processing | High |
| `NEXTEP.Gateway.API` | ASP.NET Web API | net472 | REST/mobile API, authentication, order and item operations | High |
| `NEXTEP.Gateway.Synchronization` | Library/service | net472 | Menu, item and third-party synchronization | High |
| `NEXTEP.Gateway.WebServices` | ASMX/web services | net472 | Legacy SOAP integration endpoints | High |
| `NEXTEP.Gateway.SchedulingServices` | ASP.NET service/worker | net472 | Scheduled notifications and archive operations | Medium |
| `NEXTEP.Gateway.Public` | ASP.NET WebForms site | net472 | Public-facing pages | Medium |
| `NEXTEP.Gateway.Notification` | Library | net472 | Notification payload and provider logic | Medium |
| `NEXTEP.Licensing.Common.WebServiceUtility` | Library | net48 | Licensing and certificate-backed web utility | High |
| `NEXTEP.Gateway.Mocking` | Test support | net472 | Mocking/support types | Medium |
| `NEXTEP.Gateway.Tests` | MSTest project | net472 | Gateway Web/menu tests | Medium |
| `NEXTEP.Gateway.Common.Tests` | MSTest project | net472 | Common/API tests | Medium |
| `NEXTEP.Gateway.API.Tests` | MSTest project | net472 | API and JWT tests | Medium |
| `NEXTEP.Gateway.Synchronization.Tests` | MSTest project | net472 | Synchronization tests | Medium |
| `NEXTEP.Gateway.Notification.Tests` | MSTest project | net472 | Notification tests | Low |

## Internal project dependencies

- Gateway depends on Common, Licensing and the missing MFA project.
- Common depends on Notification and Licensing.
- API depends on Common.
- Synchronization depends on Common.
- Scheduling, Public and WebServices depend on Common.
- Test projects reference Gateway/Common/API/Synchronization/Notification where applicable.
- No circular project-reference cycle was found in the inspected `.csproj` files.

## Missing MFA project

`NEXTEP.Gateway.NEXTEP.Gateway.csproj` has a project reference to `..\..\Shared\NEXTEP.Common.MFA\NEXTEP.Common.MFA.csproj`.

- The directory/project is absent from the repository.
- Package entries exist for `NEXTEP.Common.MFA` versions 1.0.0 and 1.0.2.
- Assembly references exist in Gateway, Common and API.
- A restore/build reports the project as missing.
- The component's source, ownership and MFA purpose are unresolved and cannot be safely replaced under Phase 0 rules.

## Entry and hosting surfaces

- `src/NEXTEP.Gateway/Global.asax.cs`
- `src/NEXTEP.Gateway.API/Global.asax`
- `src/NEXTEP.Gateway.WebServices/Global.asax.cs`
- `src/NEXTEP.Gateway.Synchronization/Global.asax`
- `src/NEXTEP.Gateway.SchedulingServices/Global.asax`
- `src/NEXTEP.Gateway.Public/Default.aspx`

## Discovered structural concerns

- Mixed presentation and business responsibilities are tightly coupled in WebForms code-behind.
- Legacy database access and reporting projects are present alongside modern MVC/API surfaces.
- Private package packages.config entries use local repository-relative paths and cannot be restored without source/package availability.
- The solution inventory matches the supplied count, but source, SQL and JavaScript counts are verified independently.
