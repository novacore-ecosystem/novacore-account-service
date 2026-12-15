# novacore-account-service
Centralized account management service for NovaCore, combining user identity, authentication, and account lifecycle management.

## Seed data

Data that is not a setting (ids, e-mails, passwords, catalogs) lives next to the processor that reads it: `Seeders/<Group>/Processors/<Processor>/Seeds/{key}.seed.json`. The tracked file keeps the shape with every value empty. Put the real values in `{key}.secret.seed.json` in the same `Seeds` folder (git-ignored, never published); when it exists it replaces the plain file. A processor with many entries may keep several small files. Enabled seeders fail with a message when their values are empty. Each processor is a small program: the processor class at the folder root, `Seeds/` for the json files, `Models/` for the types they are read into.
