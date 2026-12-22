# 2026-12-005 Tenant init event, shared permission topic and run history
- Status: pending
- Created: 2026-12-22
- Done: -
- Commit: -

## Goal
One shared Kafka topic consumed for every tenant (partitions grow later). Handlers run as background jobs: tenant-init seeds permissions/groups with upsert; permission add/remove events; success history stored in the accounts Mongo; skip when the last connection check is not ok; re-runnable.

## Where
account service Application/Infrastructure, Mongo history, DbMigrator

## Reuse check
Check permission catalog publish (existing) and BackgroundJobs blocks before writing.

## Notes
Pending: large design, needs the owner's review of topic/event names and idempotency key (eventId+tenantId+version) before building; depends on tenant 2026-12-005.

Needs: tenant 2026-12-005 (check flag), building-blocks BackgroundJobs + Messaging.Kafka (SASL release, 2026-12-004), Mongo for history. Not started.
