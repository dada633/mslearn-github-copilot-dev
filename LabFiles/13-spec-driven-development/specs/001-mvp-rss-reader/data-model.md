# Data Model: MVP RSS Reader

## Subscription

The MVP has one entity: a subscription representing a feed URL supplied by the user.

| Field | Type | Required | Description |
|-------|------|----------|-------------|
| URL | Text | Yes | The feed URL submitted by the user |

### Validation Rules

- The MVP requires a non-empty absolute HTTP or HTTPS URL.
- The MVP validates URL syntax only; it does not verify that the URL serves an RSS or Atom feed.
- Surrounding whitespace is trimmed before validation and storage.
- The MVP does not require de-duplication.

### Lifecycle

1. The user submits a URL.
2. The MVP trims and validates the URL as an absolute HTTP or HTTPS URI.
3. If validation fails, the URL is rejected and the collection is unchanged.
4. If validation succeeds, the URL is added to the process-local subscription collection.
5. The current collection is returned to the frontend.
6. The collection is discarded when the backend process stops or restarts.

### Relationships

No relationships are needed. The MVP has no feed items, users, folders, categories, or persistence records.

### State

The collection is session-scoped to the backend process. It starts empty and grows as URLs are submitted.
