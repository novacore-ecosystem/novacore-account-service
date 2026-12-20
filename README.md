# novacore-account-service

User identity, authentication and account lifecycle for NovaCore: users, roles and permissions, login and tokens, profile and password flows, and the admin user management API.

## Place in NovaCore
**Serves:** sign-in and token issuing for every NovaCore app; the user, role and permission administration used by `nova-account`; profile and password flows for all users.
**Does not own:** which tenants exist and which apps and root permission scope they have (tenant service), audit storage (audit service), delivery of emails and notifications (notification service).
**Used by:** the API gateway (token validation), all frontends, other services that need user lookups.

## Layout
`src/NovaCore.Accounts.{Domain,Application,Persistence,Infrastructure,API,DbMigrator}`, tests in `tests/NovaCore.Accounts.UnitTests`.

## Run locally
1. Start PostgreSQL, MongoDB and Kafka (or point `appsettings.Development.secret.json` at a remote host).
2. `dotnet run --project src/NovaCore.Accounts.DbMigrator` (schema and seed data)
3. `dotnet run --project src/NovaCore.Accounts.API`

Secrets are read from Vault (`Vault` section) or from the git-ignored `appsettings.Development.secret.json`. Tests: `dotnet test`.

## Seed data

Data that is not a setting (ids, e-mails, passwords, catalogs) lives next to the processor that reads it: `Seeders/<Group>/Processors/<Processor>/Seeds/{key}.seed.json`. The tracked file keeps the shape with every value empty. Put the real values in `{key}.secret.seed.json` in the same `Seeds` folder (git-ignored, never published); when it exists it replaces the plain file. A processor with many entries may keep several small files. Enabled seeders fail with a message when their values are empty. Each processor is a small program: the processor class at the folder root, `Seeds/` for the json files, `Models/` for the types they are read into.

## Tasks
Open and done work is tracked in `Tasks/README.md`.
