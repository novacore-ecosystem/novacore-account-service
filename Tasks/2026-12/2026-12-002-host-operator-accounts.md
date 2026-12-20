# 2026-12-002 SSO: operator role and ops permissions in the host database
- Status: in-progress
- Created: 2026-12-20
- Done: -
- Commit: -

## Goal
An operator is an ordinary account in the host database. Seed a static `operator` role in the host database; root assigns operators and grants extra permissions per operator. Permission catalog gains the platform-wide ops keys (dead letters, logs, metrics) published by the services that expose them.

## Where
DbMigrator Seeders/Roles (SeedSystemRoles), permission catalog history file, README and access-control doc.

## Reuse check
Roles, static flag and root-only guard already exist (IPrivilegeGuard). No new table.

## Notes
Direction: local-docs/platform/auth-consolidation.md. Operators get control-plane permissions only; tenant data stays out (see the building block guard task).

## Progress (2026-12-20)
- Done: static `operator` role seeded; `OperatorPermissionPolicy` decides its grants (tenant:*, app:*, *-dead-letter:*); grants synced by the catalog write service and the role seeder; unit tests; access-control doc.
- Left: separate host database (task 2026-12-004), logs and metrics permission keys, a root-only flow to create the first operator account from the console.
