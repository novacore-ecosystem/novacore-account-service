# Kubernetes deployment

Kustomize manifests for the API and the database migrator. PostgreSQL, Redis, Kafka, Vault and an NGINX ingress controller must already exist. Needs Kubernetes 1.30 or later.

```
base/api          Deployment, Services, NetworkPolicy
base/migrator     Job that migrates and seeds
overlays/<env>/   vault (where secrets are), api, migrator
```

## Before the first deployment

1. Create the first EF Core migration and commit it (see the root README). Without it the migrator creates no schema.
2. Replace the example hosts, Vault address and image names in `overlays/<env>`.
3. Build and push both images with an immutable tag.

## Vault secrets

Paths `nova-core/<env>/backend/common` then `nova-core/<env>/backend/account-service` (KV v2 mount `nova-core`, set as `Vault__Paths__0` and `Vault__Paths__1`); the later path wins. Keys use `__` for nesting. A Vault value overrides an environment variable of the same name.

The reference is `appsettings.json` of the API and the migrator: every `{{name}}` value must be supplied, otherwise startup stops and lists the missing keys.

| Key | Value |
|---|---|
| `ConnectionStrings__DefaultConnection` | PostgreSQL of this service |
| `Redis__ConnectionString` | Redis (refresh tokens, cache) |
| `ConnectionStrings__MongoDB` | Mongo shared by services, holds the outbox and inbox |
| `Kafka__BootstrapServers` | Brokers |
| `Notifications__Enabled` | `true` publishes verification codes as events for delivery; `false` writes a fixed code to the log, never use it in production |
| `Jwt__SecretKey`, `Jwt__Issuer`, `Jwt__Audience` | Access tokens (key of 32+ characters) |
| `Encryption__Keys__v1` | Base64 32-byte key (`openssl rand -base64 32`) protecting MFA secrets. To rotate, add `v2` and set `Encryption__ActiveKeyId` |
| `ServiceAccess__ApiKey` | Key of service-to-service gRPC calls |
| `Logging__Seq__Url`, `Tracing__Endpoint` | Log and trace collectors |
| `Seeders__...` | Seeded data of the migrator (see its `appsettings.json`) |

## Deploy

Once per environment (the namespace and the Vault token are never committed):

```bash
kubectl create namespace nova-dev
kubectl -n nova-dev create secret generic account-service-vault-token --from-literal=token="$VAULT_TOKEN"
kubectl -n nova-dev create secret tls account-service-tls --cert=tls.crt --key=tls.key
kubectl label namespace <consumer-namespace> novacore.io/account-consumer=true
```

Every release, migrator first:

```bash
kubectl -n nova-dev delete job account-migrator --ignore-not-found
kubectl apply -k deploy/k8s/overlays/dev/migrator
kubectl -n nova-dev wait --for=condition=complete job/account-migrator --timeout=10m
kubectl apply -k deploy/k8s/overlays/dev/api
kubectl -n nova-dev rollout status deployment/account-service
```

If `wait` fails, read `kubectl -n nova-dev logs job/account-migrator` and do not roll out the API.

## Calling gRPC

Address: `http://account-service.<namespace>.svc.cluster.local:5002`. A gRPC connection stays on one pod, so to spread load use `dns:///account-service-grpc.<namespace>.svc.cluster.local:5002` with round-robin balancing in the client.

## Known limits

- gRPC is plaintext inside the cluster. Add a service mesh or TLS before crossing an untrusted network.
- Port 5002 also answers the REST routes; the NetworkPolicy restricts who reaches it. NetworkPolicy needs a CNI that enforces it.
- Outgoing traffic is not restricted, because dependency addresses differ per cluster.
- The Vault token is a long-lived Secret; renew and rotate it. Vault Kubernetes authentication is not supported yet.
- With several replicas an integration event can be published more than once; consumers must tolerate duplicates.
- The sign-in rate limit is counted per pod.
