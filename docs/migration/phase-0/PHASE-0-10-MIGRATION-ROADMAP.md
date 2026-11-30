# Phase 0 Migration Roadmap

## Ordered sequence

| Phase | Objective | Primary dependency | Acceptance gate |
|---|---|---|---|
| 0 | Discovery | Repository/build/database evidence | Phase 0 accepted |
| 1 | Security remediation | Cred ownership and secret rotation | No exposed active secrets |
| 2 | Baseline/build stabilization | VS/MSBuild/private package/MFA resolution | Clean baseline build |
| 3 | Rebranding foundation | Approved product identifiers | Compatibility aliases documented |
| 4 | Dependency modernization | Private package/source decisions | Supported dependency baseline |
| 5 | Modern host foundation | Core host, auth, config and logging | Core host runs on Windows/Linux |
| 6 | Data access migration | SQL contract/test inventory | Transaction and schema parity |
| 7 | Business service migration | Domain tests and API contracts | Critical POS workflows pass |
| 8 | Presentation migration | UI/UX inventory | Web/POS workflows approved |
| 9 | Hardware/integration migration | Device and integration inventory | Certified device/integration adapters |
| 10 | Cross-platform deployment | CI/CD and infrastructure | Windows/Linux deployment evidence |
| 11 | Regression/security/performance | Test gates | Release gates pass |
| 12 | Release | Operational readiness | RetailEase POS V9 sign-off |

## Migration dependencies

- Secret remediation precedes public exposure and test automation.
- MFA source/ownership precedes authentication migration.
- Build baseline precedes package conversion.
- Database contract capture precedes EF/Core or data-access migration.
- POS domain test coverage precedes UI migration.
- Hardware discovery precedes Linux deployment claims.
- Integration migration precedes end-to-end regression.

## Rollback approach

Preserve the legacy application until each modern module passes contract, security and operational acceptance. Prefer routing and adapter-level rollback over destructive database changes.
