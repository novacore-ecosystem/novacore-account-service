# 2026-12-004 SSO: host and tenant database resolution
- Status: open
- Created: 2026-12-20
- Done: -
- Commit: -

## Goal
Accounts of a tenant live in that tenant database; operators live in the host database. Sign-in without a client key (or with the Root client key) uses the host database; with a tenant client key it uses the tenant database.

## Where
Persistence DependencyInjection (TenantDbOptions.HostConnectionString is wired to DefaultConnection only), DbMigrator per tenant, ClientSettingsReader.

## Reuse check
BuildingBlock.MultiTenancy.Ef (TenantConnectionResolver, TenantDbOptions) is used by the other services.

## Notes
Direction: local-docs/platform/auth-consolidation.md. Large change; needs the tenant service connection catalog. Database design must be confirmed before coding.
