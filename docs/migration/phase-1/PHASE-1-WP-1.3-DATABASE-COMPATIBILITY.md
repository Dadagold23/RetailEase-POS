# Phase 1 — WP-1.3 Database Compatibility Assessment

## Work package record

- **Date:** 2026-12-03
- **Responsible:** Copilot CLI
- **Authorization:** Project owner approved continued Phase 1 work. This work package is a
  read-only database/source assessment.
- **Baseline:** `ce7a469f212c9db554a3c06bb249ca10160ec595`
- **Scope:** inventory available SQL scripts and source-level database access, identify known
  schema/transaction/synchronization constraints, and define evidence required before migration.
- **Changes:** documentation only. No SQL, application, database, or connection configuration
  was modified.

## Decision

**ACCEPTED WITH DOCUMENTED EXCEPTIONS for the available source inventory. Full schema
compatibility and migration readiness remain BLOCKED.**

The repository contains SQL Server-specific scripts and several distinct database access paths,
but the 93 checked-in SQL files are not a complete schema baseline. Core referenced tables and
procedures are absent from this script set, and no authorized live database schema or test
database was examined. Do not select or implement EF Core mappings, alter schema, change database
engine, or run these scripts against production based on this report.

## Baseline and evidence

- Repository baseline: `ce7a469f212c9db554a3c06bb249ca10160ec595`; worktree was clean before
  inspection.
- `docs/migration/phase-0/PHASE-0-06-DATABASE-AND-POS-BUSINESS-LOGIC.md` identifies SQL
  Server/Azure SQL, EF6, ADO.NET/Dapper, order, inventory, customer, synchronization, payment,
  licensing, and reporting dependencies.
- Static review covered the 93 files under `Database/`, selected central data-access and
  transaction source files, and the Phase 0 database discovery report.
- No connection string values or credentials were printed, no database connection was attempted,
  and no SQL was executed.

## Available SQL asset inventory

| Repository directory | RunOnce scripts | Stored procedure scripts | Table scripts | Type scripts | Total |
|---|---:|---:|---:|---:|---:|
| `Database/mynextep` | 1 | 22 | 6 | 0 | 29 |
| `Database/Orders` | 3 | 46 | 14 | 1 | 64 |
| **Total** | **4** | **68** | **20** | **1** | **93** |

Static inspection of these files detected:

- 16 normalized identifiers in `CREATE TABLE` statements.
- 60 distinct identifiers in `CREATE [OR ALTER] PROCEDURE` statements.
- 3 user-defined type identifiers: `PosidList`, `ThirdPartyMenuSyncRunResultType`, and
  `udt_ReasonCodesImport_table`.
- 6 explicit foreign-key declarations.
- No `CREATE VIEW`, `CREATE FUNCTION`, `CREATE TRIGGER`, or standalone `CREATE INDEX` statements
  detected by the static scan. Some table scripts define clustered primary keys inline.
- SQL Server-specific constructs include `GO`, `IDENTITY`, `uniqueidentifier`, table-valued
  parameters, `xml`/XQuery, `GETDATE()`, `dbo.sysobjects`/`OBJECT_ID`, dynamic SQL, and query
  hints including `NOLOCK`.

These are source-file counts, not counts of live database objects. The files include incremental
`ALTER TABLE` and `RunOnce` scripts, repeated/altered procedure definitions, and references to
objects whose create scripts are not present. Static matching is not a SQL parser and does not
establish that every object or dependency has been found.

## Explicit relationships found in available DDL

| Child object | Foreign-key target |
|---|---|
| `dbo.CustomerNotificationLocations.CustomerNotificationId` | `dbo.CustomerNotifications.NotificationId` |
| `dbo.CustomerNotificationLocations.LocationId` | `dbo.Locations.LocationId` |
| `dbo.LocationSurveys.LocationId` | `dbo.Location.LocationId` |
| `dbo.UserRefreshToken.UserId` | `dbo.Users.UserId` |
| `dbo.ThirdPartyMenuSyncRun.ThirdPartyMenuSyncSettingsId` | `dbo.ThirdPartyMenuSyncSettings.ThirdPartyMenuSyncSettingsId` |
| `dbo.ThirdPartyMenuSyncRunResults.ThirdPartyMenuSyncRunId` | `dbo.ThirdPartyMenuSyncRun.ThirdPartyMenuSyncRunId` |

The available scripts do not define every referenced parent table; for example, create scripts
for `Users`, `CustomerNotifications`, `Locations`, and `Location` were not found in this
inventory. `Location` and `Locations` are distinct identifiers and must not be conflated.

## Data-access and application boundaries observed

- `NEXTEP.Gateway.Common.Utilities.Database` creates `System.Data.SqlClient.SqlConnection`
  instances for both the central MyNEXTEP database and company-specific transaction databases.
  It reads configuration-derived connection strings and obtains the company
  `TransactionDatabase` setting. Menu access can select a database based on the
  `IsMyMenusMigrated` setting. Legacy user/password material is loaded through generated
  settings and a decryption helper; no values were inspected or reproduced.
- The same helper wraps Dapper `Query`, `QuerySingle`, and `Execute` calls as stored-procedure
  operations. `NEXTEP.Gateway.Common.Utilities.SqlHelper` and
  `NEXTEP.Gateway.Common.OrderProcess.SQLUtility` provide additional ADO.NET paths.
- The V9 foundation has no database provider or persistence project implementation. Selection
  between EF Core, `Microsoft.Data.SqlClient`, Dapper, or another provider remains open; validate
  SQL authentication, encryption/TLS, provider support, and connection behavior in a test
  environment before replacing the legacy `System.Data.SqlClient` paths.
- `NEXTEP.Gateway.Common.OrderProcess.OrderProcess` uses an explicit `SqlTransaction`, starts an
  `OrderProcess_LockOrderProcess` stored procedure, commits, then calls
  `OrderProcess_EndSave` through another connection. Neither named procedure has a matching
  script in the 93-file SQL inventory. Its commit exception path logs and continues to the
  separate end-save call; this needs focused behavioral review and regression tests before
  migration. No behavior was changed.
- `GatewayMembershipProvider` has separate SQL transaction commit/rollback paths. This is
  authentication-related and remains blocked on MFA and security-owner evidence.
- The legacy `RefreshToken` API source and `UserRefreshToken` table/procedures establish a
  persistence dependency for refresh tokens. Token lifecycle, uniqueness, revocation, and
  retention behavior are not fully established by the available scripts.
- `SyncMessages` records message text/type and received/processed timestamps. The available
  `Sync_GetSyncMessage` and `Sync_UpdateSyncMessageDateProcessed` scripts retrieve a message by
  ID and mark it processed. They do not establish end-to-end retry, lease, deduplication,
  conflict-resolution, or offline behavior.
- `ThirdPartyMenuSyncSettings`, `ThirdPartyMenuSyncRun`, and
  `ThirdPartyMenuSyncRunResults` persist integration settings and run/result details. A
  table-valued parameter is used to save result rows.
- `SQLUtility` sets `CommandTimeout` to zero on some calls. Effective timeout policy and failure
  behavior require operational and source review.
- `CalculateTotals_GetXMLs` constructs and executes dynamic SQL/XQuery. Security review and
  parameterization/contract characterization are required before reimplementation; no exploit
  testing or modification was performed.

## Compatibility, history, and migration constraints

1. The authoritative database remains SQL Server/Azure SQL for the initial compatibility
   baseline. A Linux-capable .NET runtime does not prove that the database, provider, network,
   authentication, or operational setup is portable.
2. Keep SQL Server data types, stored-procedure result shapes, XML behavior, transaction scopes,
   locking and precision semantics unchanged until mapped and tested.
3. Treat the two script roots (`mynextep` and `Orders`) as evidence of multiple database
   responsibilities. Confirm actual database boundaries and ownership with the database owner;
   folder names alone are not proof of deployed topology.
4. Preserve historical survey responses, order/transaction records, synchronization messages,
   publish logs, third-party synchronization runs/results, refresh-token lifecycle, and related
   reports. Retention, archive, and backfill rules are not established by this repository scan.
5. The available `RunOnce` scripts are not evidence of a complete migration ledger, ordered
   deployment system, or tested rollback process. No reverse scripts or backup/restore evidence
   were established.
6. Before choosing EF Core or changing persistence, obtain an authorized full schema/object
   export, map object-to-consumer contracts, and build a disposable database integration
   baseline. Keep raw SQL/stored-procedure adapters where required for parity.
7. Any future schema work must be separately authorized, versioned, reviewed, tested on a
   production-like copy, and paired with a recovery/rollback plan. No production DDL or data
   operation is authorized by this assessment.

## Verification and impact

- **SQL validation:** static file inventory/search only; SQL scripts were not parsed by SQL Server
  or executed.
- **Database tests:** none run; no authorized test database/schema was available for this work
  package.
- **Legacy tests:** none run; existing private dependency/test-assembly blockers remain.
- **V9 tests:** the isolated API liveness test does not exercise persistence or SQL behavior.
- **Files modified:** this report only.
- **Database impact:** none.
- **Security impact:** no credentials/configuration were read for values or changed. Static
  findings requiring further security review are explicitly recorded above.

## Required follow-up evidence and owners

- **Database owner:** authoritative schema export, object definitions, database topology, backup
  and restore evidence, supported SQL Server versions, and non-production test database.
- **Application/domain owners:** object-to-consumer map for sales, refunds, inventory, guest
  accounts, menu publishing, synchronization, notifications, licensing, and reporting.
- **QA owner:** transaction, locking, idempotency, numeric precision, XML, and stored-procedure
  characterization tests, including failure/recovery cases.
- **Security owner:** review of dynamic SQL/XQuery, token storage lifecycle, and privileged
  connection configuration.
- **Build/release owner:** repeatable, ordered database delivery and rollback/recovery mechanism.

**Acceptance:** **ACCEPTED WITH DOCUMENTED EXCEPTIONS** for the available SQL/source inventory.
Full schema compatibility, transaction parity, historical data handling, and database migration
readiness remain **BLOCKED**. Production readiness remains **NOT READY**.
