# ADR-0001: Initial database selection

- Status: Accepted for initial implementation
- Date: 2026-12-24

## Context
Dealora manages vendors, offers, orders, payment attempts, vouchers, redemptions, commissions and settlements. These entities have relationships, consistency requirements and transactional workflows.

## Options
| Criterion | SQL Server | PostgreSQL | Cosmos DB |
|---|---|---|---|
| Relational constraints and joins | Excellent | Excellent | Document model; denormalization required |
| Multi-record transactions | Strong | Strong | Transaction scope constrained by logical partition |
| .NET / EF Core | Mature provider | Mature provider | Separate document-oriented model |
| Operational profile | Strong Microsoft ecosystem fit | Open-source, portable | Globally distributed document workloads |
| Initial marketplace fit | Excellent | Excellent | Weak as sole transactional store |

## Decision
Start with SQL Server as system of record, matching the selected .NET stack and providing mature EF Core migrations, constraints and transactions. Keep provider-specific persistence in Infrastructure. PostgreSQL remains a valid alternative if hosting cost, portability or operations favor it. EF Core migrations are provider-specific; PostgreSQL requires its own generated and tested migration set. Do not adopt Cosmos DB as primary storage now; revisit only for a proven document-oriented workload.

## Consequences
- Initial provider: Microsoft.EntityFrameworkCore.SqlServer.
- Schema changes are versioned with EF Core migrations.
- Production secrets are supplied through environment/secret stores.
- Revisit this ADR before production deployment when hosting, licensing and operational constraints are known.
