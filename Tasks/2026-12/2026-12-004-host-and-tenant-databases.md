# 2026-12-004 SSO: host and tenant databases
- Status: in-progress
- Created: 2026-12-20
- Done: -
- Commit: -

## Goal
Same pattern as the other services: Optional tenant mode. No tenant resolved = host database (connection string from env, operators and root live there). A resolved tenant = the tenant database (same schema), then the normal flow. Tenant mode is off by default (`MultiTenancy:Enabled=false` serves the host only).

## Where
Persistence (AddTenantDbContext), Infrastructure (Tenancy: settings, tenant store, runner), API (AddTenantResolution, middleware when enabled), DbMigrator (run per host and per tenant), appsettings.

## Reuse check
Copy the shape of nova-content-service (Infrastructure/Tenancy, Persistence, API). Block packages MultiTenancy 0.3.0, Ef 0.2.1, Grpc 0.1.0, Web 0.2.0.

## Notes
Direction: local-docs/platform/auth-consolidation.md. No schema change: host and tenant databases share one schema.

## Progress 2026-12-21
Done: packages, AddTenantDbContext, AddTenancy (Optional/HostOnly), ClientKeyTenantContributor (X-Tenant-Client-Key -> ClientSettings.TenantId), conditional UseTenantResolution, appsettings. Left: DbMigrator per host and tenant, run against a real tenant service.

## Progress 2026-12-22
DbMigrator now migrates the host and every active tenant database (OnBefore loops `ITenantRunner.ListAsync`, runs `ITenantDatabaseInitializer.MigrateAsync` per tenant; tenancy disabled = host only). `MultiTenancy` and `Encryption:DistributionKey` sections added to its appsettings (set `MultiTenancy__Enabled=true`, `TenantServiceAddress`, `ServiceKey`, `Encryption__DistributionKey` by env). Build and unit tests pass (176). Seeders still run on the host database only; a new tenant gets its roles and permission catalog through the tenant-init event (task 005). LEFT: run it once against a real tenant service and tenant databases.
