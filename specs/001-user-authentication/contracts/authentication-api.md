# Authentication API contract

**Status** Awaiting human approval of the ADR-008 reconciliation.

## Establish the current user

`POST /api/v1/users/me` establishes the Strata identity for the authenticated caller or resolves their existing identity. It is the first protected call in the documented registration journey. Creating the association is a durable business change, so the client requests it explicitly with POST. The operation derives the identity from the verified bearer token and takes no request body, caller-selected identifier or organisation context. Retrying for the same issuer and subject is safe because the identity pair is unique. The operation grants no organisation access. [ADR-008](../../../docs/adr/008-public-api-conventions.md) · [HTTP POST semantics](https://www.rfc-editor.org/rfc/rfc9110.html#section-9.3.3)

Send a delegated OAuth 2.0 access token as `Authorization: Bearer <access-token>`. The API checks the exact configured permission, proposed as `strata.user`, after validating the token and human-user profile. The scope a client requests can carry a provider-specific resource prefix. The [OpenAPI contract](authentication-api.openapi.yaml) defines the request security and responses.

| Response | Contract |
| --- | --- |
| `201 Created` | The request created and committed the association. Return JSON such as `{"userId":"3f07bd44-d112-4d28-baa7-b3cb7c5a30dd"}` and `Location: /api/v1/users/me` to identify the caller-relative resource. This increment exposes no GET operation for it. |
| `200 OK` | The association already exists. Return the same JSON shape with its existing GUID. This covers a repeat call, a concurrent caller that did not create the association, and a retry after a committed response was lost. |
| `401 Unauthorized` | Authentication is missing or invalid. Send `WWW-Authenticate: Bearer` when missing, or `WWW-Authenticate: Bearer error="invalid_token"` when invalid. |
| `403 Forbidden` | A verified delegated user lacks the required API permission. Send `WWW-Authenticate: Bearer error="insufficient_scope"`. |
| `503 Service Unavailable` | Identity resolution is temporarily unavailable. Return no GUID. If the storage outcome is uncertain, a valid retry resolves any mapping that committed before the failure. |
| `500 Internal Server Error` | An unexpected server error occurred. Return no GUID or diagnostic details. |

All listed responses use `Cache-Control: no-store`. Errors use RFC 9457 `application/problem+json` with `type: about:blank`, the standard status title and the matching numeric status. The HTTP status and bearer challenge carry the client-visible distinctions. Suppress framework-generated bearer descriptions and omit sensitive details from both headers and bodies. Authentication and permission denials create no association and disclose no protected data. `/health/live` remains unauthenticated and outside this versioned contract. [Problem Details](https://www.rfc-editor.org/rfc/rfc9457.html#section-4.2.1) · [Bearer challenges](https://www.rfc-editor.org/rfc/rfc6750.html#section-3.1)
