# 2026-12-003 SSO: scope and tenant claims in the access token
- Status: open
- Created: 2026-12-20
- Done: -
- Commit: -

## Goal
Add claims `scope` (host or tenant), `tenant_id` and `app_id` (AppClaimTypes.TenantId and AppId already exist) to the issued token from the client settings (ClientSettings has TenantId, AppId).

## Where
JwtAccessTokenIssuer, LoginHandler, refresh flow.

## Reuse check
AppClaimTypes in BuildingBlock.SharedKernel; add the scope constant there (building block task).

## Notes
Direction: local-docs/platform/auth-consolidation.md. Frontends read these claims (foundation task).

## Findings before coding (2026-12-21)
- The refresh flow (RefreshTokenHandler) calls Issue(account, permissions) with no client context. Adding tenant_id/app_id/scope only at login would make a refreshed token lose them and look like a host token. The refresh token must record the client (ClientId, AppId, TenantId) first, then both paths issue the claims.
- LoginHandler already holds ClientSettings (AppId, ClientId, TenantId) so the login side is a small change once the refresh token stores them.
- Needs a column on refresh tokens (migration). Not started: confirm the schema first.
