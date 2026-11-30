# Phase 0 Database and POS Business Logic Discovery

## Database evidence

- 93 SQL files are present.
- SQL directories include tables, stored procedures, views/functions-related scripts and RunOnce migrations.
- Configuration identifies SQL Server/Azure SQL-style connection strings.
- Database access is spread across ADO.NET-style `Database` utilities and Entity Framework 6 components.

## Verified POS-related areas

| Area | Evidence |
|---|---|
| Products/items | Menu/item code and synchronization projects |
| Categories/pricing | Menu management, price/formula package references and item classes |
| POS transactions | `NEXTEP.Gateway.Common.OrderProcess` and API complete-order tests |
| Refund/void/status | API order remote-void and order-history tests |
| Customers/accounts | Customer maintenance, guest-account and API tests |
| Inventory | Inventory-management WebForms and receive-inventory functionality |
| Users/roles | Membership and role providers |
| Branch/location | Location, device and location-menu services |
| Reporting | 246 RDLC files and reporting data designers |
| Synchronization | Dedicated synchronization project and 34 menu-sync-oriented tests |
| Licensing | Dedicated licensing utility project |
| Payments | Payment service references and payment button integration |

## Transaction and portability status

- SQL Server database behavior is confirmed by configuration and SQL scripts.
- Whether SQL Server remains required for Linux is not determined: SQL Server can run in containers/VMs, but all database-specific features and operational dependencies must be assessed.
- Transaction boundaries, deadlock handling and duplicate transaction prevention require focused source and stored-procedure review.
- Offline POS behavior is **unverified**.
- Synchronization conflict handling is partially evidenced but not runtime-validated.
- Backup/recovery procedures are not present or verified by this repository inventory.

## Database migration constraints

1. Do not change database engine in Phase 0.
2. Inventory schema objects and stored-procedure dependencies.
3. Capture transaction/locking behavior from source and SQL.
4. Define compatibility views/contracts before migration.
5. Add database integration tests around order, refund, inventory and synchronization.
