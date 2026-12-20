# 2026-12-003 SSO: tenant claim in the access token
- Status: done
- Created: 2026-12-20
- Done: 2026-12-21
- Commit: see git log (tenant id claim)

## Goal
The issued token carries `tenant_id` (AppClaimTypes.TenantId) of the tenant the request ran in, so every other service switches to that tenant database. A host login (no tenant) carries none. Apps and services only read permissions; nothing else changes in the token.

## Where
JwtAccessTokenIssuer reads ICurrentTenant; LoginHandler and RefreshTokenHandler need no new input.

## Reuse check
ICurrentTenant and the claim contributor of BuildingBlock.MultiTenancy.Web already resolve the tenant from the claim in the other services.

## Notes
Direction: local-docs/platform/auth-consolidation.md (revised 2026-12-21: no `scope` claim, no schema change).
- Refresh needs no stored client: the refresh request is resolved to the same tenant by header or subdomain like the login.
- Depends on task 2026-12-004 (tenant resolution inside this service).
