# 2026-12-006 Host DB and Mongo settings required via {{key_required}}
- Status: pending
- Created: 2026-12-22
- Done: -
- Commit: -

## Goal
appsettings.json carries {{key_required}} for host Postgres and Mongo so a missing vault key stops startup.

## Where
src/NovaCore.Accounts.API/appsettings.json

## Reuse check
Depends on building-blocks 2026-12-007.

## Notes
-

Not started: appsettings.json edit is trivial, but the exact keys (host Postgres, Mongo) must be confirmed against the vault key names after the account service loads them. Pending.
