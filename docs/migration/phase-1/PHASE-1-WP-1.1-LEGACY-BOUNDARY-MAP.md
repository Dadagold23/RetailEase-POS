# Phase 1 — WP-1.1 Legacy Boundary Map

## Purpose and evidence

This is a structural mapping of the 15 legacy projects inventoried in Phase 0 to candidate
RetailEase V9 boundaries. It records project responsibilities and project-reference edges only;
it does not assert that business behavior, data contracts, or security semantics have been
verified or migrated.

Evidence sources:

- `docs/migration/phase-0/PHASE-0-01-REPOSITORY-INVENTORY.md`
- `docs/migration/phase-0/PHASE-0-06-DATABASE-AND-POS-BUSINESS-LOGIC.md`
- Local legacy `.csproj` project-reference metadata, inspected without copying configuration
  values into this report.

## Candidate mapping

| Legacy project | Candidate V9 boundary | Disposition |
|---|---|---|
| `NEXTEP.Gateway` | Presentation / POS and administration | Keep separate from the API host; inventory and preserve WebForms/MVC workflows before replacing any UI. |
| `NEXTEP.Gateway.API` | API | Candidate endpoint adapter; authentication, authorization, and API contracts remain unverified. |
| `NEXTEP.Gateway.Common` | Application, Domain, and Infrastructure | Must be decomposed by behavior and dependency; it is not a one-to-one module. Do not copy the legacy assembly boundary. |
| `NEXTEP.Gateway.Notification` | Application notification port plus Infrastructure provider adapters | Separate workflow intent from provider-specific delivery after behavior and provider contracts are captured. |
| `NEXTEP.Gateway.Synchronization` | Application workflows plus Worker | Preserve synchronization semantics and retry/conflict behavior before moving execution to a worker. |
| `NEXTEP.Gateway.SchedulingServices` | Worker | Candidate for scheduled job hosting; schedule ownership and operational behavior need verification. |
| `NEXTEP.Gateway.WebServices` | API or time-bounded SOAP compatibility adapter | Preserve existing clients and contracts until consumer inventory supports retirement. |
| `NEXTEP.Gateway.Public` | Presentation | Public-facing workflows; exact V9 host and authentication boundary remain undecided. |
| `NEXTEP.Licensing.Common.WebServiceUtility` | Isolated Licensing module and Infrastructure adapter | Certificate-backed behavior and licensing contract require security-owner review. |
| `NEXTEP.Gateway.Mocking` | Test support | Reuse only after its test dependencies and licensing are verified. |
| `NEXTEP.Gateway.Tests` | Presentation/Application tests | Test migration follows restored dependencies and characterized behavior. |
| `NEXTEP.Gateway.Common.Tests` | Application/Domain/Infrastructure tests | Split tests by the target behavior they verify, not by the legacy assembly name. |
| `NEXTEP.Gateway.API.Tests` | API/contract tests | Preserve authentication and API compatibility assertions; current test execution is blocked. |
| `NEXTEP.Gateway.Synchronization.Tests` | Application/Worker tests | Preserve synchronization scenarios and add runtime integration evidence before cutover. |
| `NEXTEP.Gateway.Notification.Tests` | Application/Infrastructure integration tests | Retain provider-independent behavior separately from provider integration tests. |

`NEXTEP.Common.MFA` is not one of the 15 available projects. It remains a missing dependency;
do not create a placeholder or bypass its authentication responsibilities.

## Observed project-reference graph

The local project manifests show these edges:

```text
Gateway -> Common, MFA (missing), Licensing
Gateway.API -> Common
Gateway.Common -> Notification, Licensing
Gateway.Public -> Common
Gateway.WebServices -> Common
Gateway.SchedulingServices -> Common
Gateway.Synchronization -> Common
Gateway.Tests -> Common, Gateway
Gateway.Common.Tests -> Common, Gateway
Gateway.API.Tests -> Gateway.API, Common
Gateway.Synchronization.Tests -> Common, Synchronization
Gateway.Notification.Tests -> Common, Notification
Gateway.Mocking -> (no project references recorded)
Gateway.Notification -> (no project references recorded)
Licensing.Common.WebServiceUtility -> (no project references recorded)
```

These are project references only; package, assembly, runtime, configuration, and database
dependencies are not represented by this graph.

## Boundary decisions

- Keep the initial V9 API/Application/Domain/Infrastructure solution as the additive host
  foundation. Do not create target modules solely to mirror legacy project names.
- Do not move database access or business rules until source-level ownership, transaction
  boundaries, and regression cases are identified.
- Treat hardware, payments, licensing, authentication/MFA, and SOAP compatibility as explicit
  adapters with independent acceptance evidence; none are implemented by this mapping.
- Keep all five legacy test projects as migration evidence. No legacy tests are claimed as run.

## Repository integrity and unresolved source files

The remote legacy snapshot is not a reproducible build baseline. The Gateway project manifest
and sensitive configuration/settings files are absent remotely. The Gateway manifest is
explicitly excluded from tracking pending credential review and safe sanitization; it was
inspected locally only for structural project-reference metadata. This report does not include
its configuration contents or credential values.

**Required owner action:** the repository/security owners must approve and review a sanitized
manifest and safe configuration templates before those files are published. Until then, retain
the exclusion and record the legacy source snapshot as incomplete. Do not remove the ignore rule
or publish the local files as-is.

## Status

This map is an architecture input, not a Phase 1 feature implementation or a readiness approval.
The new V9 foundation has no migrated POS workflows. MFA, private dependencies, credential
rotation, test execution, platform deployment, and POS hardware remain unresolved.
