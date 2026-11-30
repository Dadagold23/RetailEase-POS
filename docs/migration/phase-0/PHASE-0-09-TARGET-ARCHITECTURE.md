# Phase 0 Target Architecture

## Recommendation

Start with a **modular monolith** for RetailEase POS V9. Microservices are not justified by current evidence and would add deployment, transaction and synchronization complexity.

## Proposed solution structure

```text
RetailEase.Presentation.Web
RetailEase.Presentation.Pos
RetailEase.Api
RetailEase.Application
RetailEase.Domain
RetailEase.Infrastructure.Sql
RetailEase.Infrastructure.Integrations
RetailEase.Infrastructure.Hardware
RetailEase.Worker
RetailEase.Licensing
RetailEase.Notifications
RetailEase.Tests
```

## Component boundaries

| Layer | Responsibility |
|---|---|
| Presentation | ASP.NET Core portal and rebuilt POS interface |
| API | REST contracts, validation and API versioning |
| Application | Sales, inventory, customer, reporting and synchronization workflows |
| Domain | POS entities, calculations and invariants |
| Infrastructure | EF Core/ADO.NET SQL access and configuration |
| Integrations | Payments, legacy SOAP adapters, notification providers |
| Hardware | Printer, scanner, drawer and POS device adapters |
| Worker | Scheduled jobs and synchronization |

## Legacy mapping

| Legacy | Target |
|---|---|
| Gateway WebForms | Core MVC/Razor or new POS UI |
| Gateway MVC | Core MVC |
| Gateway API | Core API |
| ASMX | REST API or time-bounded SOAP adapter |
| EF6 | EF Core or controlled data-access migration |
| OWIN/Membership | Core authentication and authorization |
| Common library | Domain/application modules |
| Synchronization | Application service plus worker |
| Scheduling | Worker service |
| Notification | Provider abstraction |
| Licensing | Isolated licensing module |

## Deployment architecture

- Container or native ASP.NET Core service on Windows and Linux.
- Reverse proxy options: IIS on Windows, Nginx on Linux.
- SQL Server/Azure SQL initially retained unless full database portability analysis proves another engine is suitable.
- Worker deployment isolated from web traffic.
- Centralized telemetry, secrets and configuration.
