# Phase 1 — WP-1.2 Target Technology Assessment

## Work package record

- **Date:** 2026-12-03
- **Responsible:** Copilot CLI
- **Authorization:** Project owner approved continued Phase 1 work with outstanding blockers
  accepted; this work package is an assessment only.
- **Baseline:** `d15544e0740106ec540b690dd975cb03a0697e03`
- **Scope:** assess target technologies requested by the master implementation prompt using
  local repository evidence and current official Microsoft documentation.
- **Changes:** documentation only. No package, application, database, identity, deployment, or
  production configuration changes.

## Executive assessment

The existing V9 solution targets `net10.0`; .NET 10 remains a supported LTS choice as of this
assessment. The installed SDK is 11.0.100, not a .NET 10 SDK. A .NET 10 runtime/targeting pack
is present, and V9 restore/build/tests have succeeded using the installed SDK, but a pinned,
repeatable build SDK still needs to be established.

The current V9 application is only a health endpoint plus empty Application, Domain, and
Infrastructure boundaries. It has no database provider, identity configuration, JWT scheme,
SignalR hub, worker, OpenAPI generation, distributed cache, container definition, or deployment
workflow. The only test project verifies the liveness response.

**Recommendation:** retain .NET 10 LTS as the provisional V9 target; use ASP.NET Core as the host;
evaluate EF Core 10 only after the database and transaction contracts are mapped; defer identity,
JWT/session, SignalR, cache provider, container, and deployment decisions until their consumers
and operating constraints are verified. No technology choice in this report clears a Phase 0R
blocker or authorizes legacy behavior migration.

## Local baseline evidence

- At baseline commit `d15544e`, the V9 solution had five projects: API, Application, Domain,
  Infrastructure, and `RetailEase.Api.Tests`.
- All V9 application projects target `net10.0`; the test project also targets `net10.0`.
- Installed SDK: `11.0.100`; installed .NET runtimes include `10.0.15` and `11.0.0`.
- No `global.json` is present.
- No GitHub Actions workflow or Dockerfile/Compose definition was found.
- No database, authentication, SignalR, cache, OpenAPI, worker, or deployment dependency is
  referenced by the V9 application projects.
- The new API test's packages restore from the configured public source; this does not verify
  access to legacy private NEXTEP packages.
- Phase 0 evidence records SQL Server/Azure SQL, EF6 and ADO.NET/Dapper usage; Web API 2, OWIN,
  SignalR 2, ASMX/WSE, scheduled services, external Okta/Duo MFA, and five legacy test projects.
  Their exact runtime contracts remain incompletely verified.

## Technology assessment

| Area | Evidence and compatibility | Recommendation | Status |
|---|---|---|---|
| Modern .NET / ASP.NET Core | Microsoft lists .NET 10 as active LTS through November 14, 2028 and .NET 11 as active STS through the same date. The new host already targets `net10.0`. ASP.NET Core is the target for new web/API hosting, not a drop-in port of WebForms, MVC 5, or Web API 2. | Keep .NET 10 LTS as the provisional V9 target. Pin an approved .NET 10 SDK for reproducibility before establishing CI. Continue to patch to the latest supported servicing release. | Provisionally selected for the additive foundation; build tooling still needs pinning. |
| Entity Framework Core | EF Core 10 targets .NET 10 and is listed as supported through November 10, 2028. EF Core is not API-compatible with EF6. SQL Server-specific behavior, stored procedures, transaction boundaries, and mappings have not been fully characterized. | Evaluate EF Core 10 for suitable new bounded persistence; compare with explicit ADO.NET/Dapper for existing stored procedures and parity-sensitive paths. Do not add a provider or change schema until WP-1.3 maps the database and tests. | Candidate only; defer implementation. |
| ASP.NET Core Identity / external identity | ASP.NET Core Identity supports local user/profile/role/claim management and external login. It is not the same product as an external identity platform and does not itself resolve this system's missing MFA library. Existing consumers use Okta/Duo-related flows whose source and owner approval remain unresolved. | Do not select local Identity as a replacement by default. Identity owner must decide whether to retain/federate with the existing provider or approve another supported design. Preserve MFA and authorization requirements; no fallback. | Blocked on MFA recovery/replacement and owner decision. |
| JWT and sessions | ASP.NET Core supports authentication schemes such as cookies and JWT bearer. Configuring authentication alone does not require authentication on every endpoint; authorization policy must be explicitly applied. Existing JWT issuers, audiences, claims, clients, refresh/revocation, cookie, and MFA behaviors require contract review. | Inventory browser, mobile, service, and external clients before choosing cookie/JWT/OIDC flows. Do not add signing keys, token storage, or auth middleware until issuer/audience/claims and MFA are approved and testable. | Defer; security-critical contracts unresolved. |
| REST APIs | Existing Web API 2 endpoints and clients require contract capture. The V9 host currently uses one minimal endpoint for liveness only. | Use ASP.NET Core controllers as a candidate for migrated business APIs where routing, filters, validation, and compatibility conventions matter; keep minimal endpoints for small infrastructure routes. Select only after API inventory and versioning requirements are defined. | Candidate; no business API contract approved. |
| SignalR | Legacy dependency inventory reports SignalR 2.2.2. ASP.NET Core SignalR is a separate implementation/protocol migration with supported transports and clients; compatibility cannot be assumed from package-name similarity. | Retain only if source/client inventory confirms required real-time workflows. Map hub methods, authentication, reconnect behavior, scale-out, and client SDKs; build contract tests before replacing. | Conditional; consumers and protocol behavior need verification. |
| Background processing | Phase 0 identified scheduling and synchronization projects. ASP.NET Core supports hosted services in web hosts and Worker Service processes. Job durability, retries, idempotency, transaction boundaries, and shutdown behavior are not yet established. | Prefer an independently deployable Worker Service for durable scheduling/synchronization once queue, retry, idempotency, and operations requirements are mapped. Do not move critical jobs into the API process as a shortcut. | Candidate architecture; no worker implemented. |
| OpenAPI | ASP.NET Core 10 provides `Microsoft.AspNetCore.OpenApi` document generation. The current health-only API has no published API contract or OpenAPI package. | Add OpenAPI generation when the first versioned business API contract is approved. Restrict document exposure to approved development/CI or authenticated operational contexts; choose a UI separately if needed. | Defer until API contracts exist. |
| Structured logging | .NET provides `ILogger` structured logging abstractions and providers. The new host retains framework defaults and has no production sink, retention, correlation, or redaction policy. | Use structured `ILogger<T>` events in V9 code; define correlation, retention, access, and secret/PII redaction with the operations/security owners before selecting exporters or a vendor. | Foundation capability available; production observability design pending. |
| Distributed caching | `IDistributedCache` supports multiple backends, but no V9 cache use case, measured bottleneck, deployment topology, or invalidation policy exists. POS financial records must remain in the authoritative database. | Do not add caching now. Introduce a distributed cache only for a demonstrated cross-instance workload with explicit freshness, invalidation, failure, and data-classification requirements. Select the backend after topology is known. | Not justified by current evidence. |
| Containers | ASP.NET Core supports Docker-based Linux and Windows container scenarios. The repository has no container definitions. Containerization does not establish hardware-driver compatibility or Linux POS readiness. | Evaluate containers first for stateless API/worker components. Keep device-facing POS deployment conditional on actual printer/scanner/drawer/payment-terminal driver tests and operational support. | Candidate packaging option; not selected or tested. |
| Automated deployment | No `.github/workflows`, root Azure Pipelines/GitLab CI manifests, Jenkinsfile, CircleCI, Buildkite, or Bitbucket pipeline definition was found in the repository checks. Private legacy packages, secrets, Windows/Linux environments, and release gates are unresolved. | Establish CI before deployment: restore, build, tests, formatting/static checks, dependency and secret scanning, and artifact provenance. Keep deployment jobs disabled until environment owners approve credentials, runners, promotion, rollback, and platform-specific acceptance. GitHub Actions is a repository-compatible candidate, not an approved production choice. | Not implemented; platform and owner decisions required. |

## Decisions and constraints

1. Retain the current .NET 10 target for the isolated V9 foundation while confirming a pinned SDK
   and patch policy.
2. Do not add EF Core, Identity, JWT, SignalR, caching, worker, OpenAPI, container, or deployment
   dependencies solely to make the skeleton appear complete.
3. Keep SQL Server/Azure SQL and current data semantics unchanged until WP-1.3 documents schemas,
   procedures, transactions, synchronization, and rollback.
4. Do not migrate authentication until authorized MFA source or an owner-approved replacement
   design is available and testable.
5. Treat all technology rows marked candidate/defer as recommendations, not owner-approved
   production decisions.
6. Preserve Windows/Linux and hardware verification as separate deployment acceptance gates.

## Work package report

**Files inspected:** V9 solution/project files and test project; Phase 0 dependency compatibility,
.NET migration, and target architecture reports; Phase 1A foundation/test reports; repository
workflow/container/SDK-pin inventory; official Microsoft support and technology documentation.

**Files changed:** this report only.

**Dependencies affected:** none.

**Database impact:** none.

**Security impact:** no authentication, credential, or secret configuration changed. Identity,
MFA, token, and production logging decisions remain deferred.

**Verification:** repository evidence and official documentation reviewed; no build/test rerun
was required because no code or dependency changed in WP-1.2.

**Acceptance:** **ACCEPTED WITH DOCUMENTED EXCEPTIONS** as a technology assessment only. This
does not authorize WP-1.3 schema changes, security remediation implementation, business-logic
migration, deployment, or production use.

## Outstanding dependencies / owner decisions

- Identity/security owner: MFA source or approved replacement design; authentication and token
  contract decisions.
- Database/domain owners: schema, transaction, procedure, synchronization, and rollback evidence
  for WP-1.3.
- Build/release owner: approved SDK pin, private-feed strategy, CI runners, and deployment controls.
- Windows/Linux infrastructure owners: supported OS/runtime matrices, service hosting, and
  rollout/rollback requirements.
- POS hardware owner: peripheral requirements and test devices before container/Linux decisions.

**Overall readiness remains NOT READY for production and legacy integration.**

## Sources

Official documentation accessed 2026-12-03:

- [.NET and .NET Core Support Policy](https://dotnet.microsoft.com/en-us/platform/support/policy/dotnet-core)
- [EF Core releases and planning](https://learn.microsoft.com/en-us/ef/core/what-is-new/)
- [ASP.NET Core authentication overview](https://learn.microsoft.com/en-us/aspnet/core/security/authentication/?view=aspnetcore-10.0)
- [Introduction to ASP.NET Core Identity](https://learn.microsoft.com/en-us/aspnet/core/security/authentication/identity?view=aspnetcore-10.0)
- [ASP.NET Core SignalR overview](https://learn.microsoft.com/en-us/aspnet/core/signalr/introduction?view=aspnetcore-10.0)
- [Background tasks with hosted services](https://learn.microsoft.com/en-us/aspnet/core/fundamentals/host/hosted-services?view=aspnetcore-10.0)
- [Generate OpenAPI documents](https://learn.microsoft.com/en-us/aspnet/core/fundamentals/openapi/aspnetcore-openapi?view=aspnetcore-10.0)
- [Logging in .NET](https://learn.microsoft.com/en-us/dotnet/core/extensions/logging/overview)
- [Distributed caching in ASP.NET Core](https://learn.microsoft.com/en-us/aspnet/core/performance/caching/distributed?view=aspnetcore-10.0)
- [Run an ASP.NET Core app in Docker containers](https://learn.microsoft.com/en-us/aspnet/core/host-and-deploy/docker/building-net-docker-images?view=aspnetcore-10.0)
