# Phase 0 Quality Assurance Strategy

## Test layers

| Layer | Required coverage |
|---|---|
| Unit | Sales totals, discounts, tax, refunds, inventory and domain rules |
| Integration | API, database, synchronization and notification providers |
| API | Contract, authentication, authorization and error behavior |
| Database | Stored procedures, transactions, rollback, concurrency and recovery |
| Security | Secret scan, SAST, DAST, authentication/authorization and dependency audit |
| Cross-platform | Same builds and workflows on Windows and Linux |
| Performance/load | Sales, reporting and synchronization peaks |
| Deployment | Installation, restart, backup and rollback |
| Hardware | Printer, scanner, drawer, display and payment-device certification |

## Acceptance gates

### Functional
- Financial calculations match legacy baselines.
- Inventory movements are accurate and reversible.
- Refund/void and duplicate prevention are proven.
- Synchronization conflicts are observable and recoverable.

### Security
- No active critical/high unresolved findings.
- Authorization enforced at every externally reachable route.
- No secrets in source or logs.
- TLS and secure configuration are verified.

### Platform
- Windows and Linux hosts pass automated deployment tests.
- Host restart and worker recovery are verified.
- Hardware adapters are certified on supported devices.

### Reliability
- Database backup and restore are executed.
- Failed transactions do not silently corrupt data.
- Synchronization failures have retries, dead-letter handling and observability.
