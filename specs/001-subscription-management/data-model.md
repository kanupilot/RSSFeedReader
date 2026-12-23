# Data Model

## Subscription

Represents one feed URL in the current backend process session.

| Field | Type | Required | Description |
|---|---|---|---|
| `id` | string | Yes | Stable opaque identifier for the in-memory subscription |
| `url` | string | Yes | Trimmed, displayable user-entered URL |
| `normalizedKey` | string | Internal | Trimmed URL compared using ordinal, case-insensitive matching |

### Validation Rules

- `url` must not be empty or whitespace-only after trimming.
- `normalizedKey` must be unique in the current in-memory collection.
- `url` is not required to be a syntactically valid absolute URI and is not fetched or validated for reachability.
- Surrounding whitespace is removed before storage and display.
- Subscriptions are not persisted and are lost when the backend process restarts.

### Lifecycle

1. A POST request carries the submitted URL.
2. The service trims it.
3. The service rejects it if empty.
4. The service computes the normalized key and rejects it if already present.
5. The service creates a new subscription with a generated opaque ID.
6. GET requests return the accepted subscriptions.

No update or delete state transitions are required.
