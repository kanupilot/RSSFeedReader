# Subscription API Contract

## GET /api/subscriptions

Returns all subscriptions stored during the current backend process session.

**Response 200**

```json
[
  {
    "id": "generated-id",
    "url": "https://example.com/feed.xml"
  }
]
```

An empty array is valid when no subscriptions exist.

## POST /api/subscriptions

Adds one subscription.

**Request**

```json
{
  "url": "https://example.com/feed.xml"
}
```

**Response 201**

```json
{
  "id": "generated-id",
  "url": "https://example.com/feed.xml"
}
```

**Response 400 - Empty**

```json
{
  "error": "Enter a feed URL."
}
```

**Response 400 - Duplicate**

```json
{
  "error": "That subscription is already in the list."
}
```

## Contract Rules

- JSON property names use camelCase.
- The POST URL is trimmed before storage and response.
- Duplicate comparisons are case-insensitive and ignore only surrounding whitespace.
- No feed is fetched or parsed.
- The API does not provide update or delete operations.
