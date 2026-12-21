# Data Model: MVP RSS Reader

## Subscription

The MVP has one entity: a subscription representing a feed URL supplied by the user.

| Field | Type | Required | Description |
|-------|------|----------|-------------|
| URL | Text | Yes | The feed URL submitted by the user |

### Validation Rules

- The MVP does not validate URL syntax or feed format.
- A submitted value is accepted as a subscription URL.
- The MVP does not require de-duplication.
- The MVP does not define trimming behavior for surrounding whitespace.

### Lifecycle

1. The user submits a URL.
2. The URL is added to the process-local subscription collection.
3. The current collection is returned to the frontend.
4. The collection is discarded when the backend process stops or restarts.

### Relationships

No relationships are needed. The MVP has no feed items, users, folders, categories, or persistence records.

### State

The collection is session-scoped to the backend process. It starts empty and grows as URLs are submitted.
