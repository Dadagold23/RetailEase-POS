# Phase 0 Implementation Estimate

## Estimation basis

Estimates cannot be expressed as reliable calendar durations from repository evidence alone. The baseline is 15 projects, 1,423 C# files, 93 SQL files, 185 JavaScript files, legacy private dependencies and 285 test attributes. Build, source-control, database and hardware baselines are unresolved.

## Work classification

| Area | Complexity | Priority | Specialist need |
|---|---|---|---|
| Secret remediation | Medium | Critical | Security/cloud credentials |
| MFA resolution | Medium to high | Critical | Legal/package/security owner |
| Build/private package stabilization | High | Critical | Visual Studio/NuGet specialist |
| Database compatibility | High | Critical | SQL Server migration specialist |
| POS domain migration | High | Critical | POS domain developer/analyst |
| WebForms/UI migration | High | High | Front-end and UX |
| API/SOAP migration | High | High | API/integration engineer |
| Authentication migration | High | Critical | Identity/security specialist |
| Cross-platform deployment | High | High | DevOps/Linux |
| Hardware abstraction | High | Critical | POS hardware specialist |
| Reporting migration | High | High | Reporting/SQL specialist |
| Test automation | High | Critical | QA automation |
| Rebranding | Medium | Medium | Product/legal/DevOps |

## Milestone dependencies

1. Governance and credential remediation.
2. Buildable baseline.
3. Database and POS business contract baseline.
4. Security and authentication foundation.
5. Core modular host.
6. Incremental module migration.
7. Cross-platform and hardware certification.
8. Regression and release readiness.

## Assumptions and exclusions

- SQL Server remains an initial migration target unless a separate analysis requires a change.
- No database engine replacement is included.
- No hardware purchase or certification is included.
- No source-code migration or implementation is included in this estimate.
- Final duration requires owner-approved scope and staff capacity.
