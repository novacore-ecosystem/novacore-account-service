# 2026-12-005 Tenant init event, shared permission topic and run history
- Status: in-progress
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

Progress 2026-12-22: DONE = catalog changes now fan out to the host and every active tenant (ITenantRunner, per-tenant isolation, failure of one tenant is logged and skipped, host failure retries); 172 tests pass in WSL. Finding: the account DbMigrator does not loop tenants yet (host only), so tenant databases still need their own migrate+seed loop (same pattern as the chat DbMigrator Program).
LEFT (pending, needs the owner): (1) new integration event for tenant init and its topic must live in BuildingBlock.Contract, which needs a block release first (building-blocks 2026-12-001); (2) Mongo history of executed events (key eventId+tenantId) and the init handler that copies the host catalog + seeds system roles into a tenant database; (3) tenant side: console Init DB button publishes the event only when the last connection check Succeeded (tenant 2026-12-005 stores that flag, but TenantConfiguration in the gRPC contract does not carry it yet). Open question: init copies the HOST permission catalog as the source of truth - confirm.
