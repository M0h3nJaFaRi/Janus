# M0 S5 — Redis for idempotency (local)

Idempotent commands (`Idempotency-Key` header) persist completed responses in Redis DB **1** (`Infrastructure:Redis:Idempotency:Database`).

## Local (docker)

```bash
docker run -d --name janus-redis -p 6379:6379 redis:7-alpine
```

Without Redis, the API still runs; idempotency deduplication requires Redis (or the in-memory store used in integration tests).

Keys use the `idempotency:` prefix with TTL from `Cqrs:Idempotency:DefaultTtl` (default 24h).