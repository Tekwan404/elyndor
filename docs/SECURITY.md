# Elyndor — Security

## Threat Model

Assume the client is compromised.

Players may:

- modify JavaScript;
- modify requests;
- replay requests;
- send requests manually;
- automate requests;
- send concurrent requests;
- modify local state.

---

# Never Trust Client

Never trust client values for:

- damage;
- XP;
- gold;
- item ID;
- item quantity;
- reward;
- character stats;
- battle result;
- purchase result.

---

# Telegram Authentication

Validate Telegram Mini App initData on the backend.

Do not use a client-provided Telegram user ID as authentication.

Validate:

- signature;
- authentication timestamp;
- expiration.

---

# Replay Protection

Sensitive actions must not be replayable.

Consider:

- idempotency keys;
- action identifiers;
- timestamps;
- server-side state validation.

---

# Rate Limiting

Apply rate limits to:

- combat;
- reward claims;
- inventory operations;
- economic operations;
- authentication.

---

# Economy Security

Every economic operation must be:

- atomic;
- validated;
- server-authoritative;
- concurrency-safe.

Never allow:

Gold < 0

or

ItemQuantity < 0

unless explicitly supported by game design.

---

# Logging

Log important security and economy events.

Examples:

- authentication failures;
- suspicious request frequency;
- duplicate reward attempts;
- invalid inventory operations;
- suspicious currency changes.

Never log secrets or sensitive Telegram authentication data.