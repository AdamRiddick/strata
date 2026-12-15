# Authentication API contract

## Current user

The current-user operation serves the documented first-use journey and lets a returning caller confirm their Strata identity. `GET /users/me` is a candidate. The first eligible call durably records the association, so [#30](https://github.com/AdamRiddick/strata/issues/30) must settle whether that write is incidental to a safe read or requires an explicit state-changing method. Confirm method, route, versioning, Problem Details and OpenAPI conventions before product implementation. [HTTP safe methods](https://www.rfc-editor.org/rfc/rfc9110.html#section-9.2.1)

Send an OAuth 2.0 delegated access token as `Authorization: Bearer <access-token>`. The deployment grants a dedicated permission for the current-user read, proposed as `strata.user`. The provider-specific requested scope can include a resource prefix. The API checks the configured permission as an exact granted value.

| Response | Contract |
| --- | --- |
| `200 OK` | Returns JSON of the form `{"userId":"3f07bd44-d112-4d28-baa7-b3cb7c5a30dd"}`. The first eligible call establishes the mapping. Future eligible calls for the same pair return the original GUID. Use `Cache-Control: no-store`. |
| `401 Unauthorized` | For missing or invalid authentication, including ID or app-only tokens. Use a Bearer challenge, with `invalid_token` for an invalid token. |
| `403 Forbidden` | A verified delegated human user lacks the required API permission. Use the Bearer `insufficient_scope` error. |
| `503 Service Unavailable` | Identity resolution is temporarily unavailable. The request does not return an identity or proceed to protected work. A later eligible retry is safe. |

Authentication and API-permission denials reveal no token or claim details, create no identity, and disclose no protected data. Disable framework-generated bearer error descriptions and emit only the specified challenge fields. If the storage outcome is uncertain, a retry resolves any mapping that committed before the failure. An unexpected failure uses the standard server-error contract. Adopt the approved problem-details and API versioning conventions before publishing the OpenAPI contract. The current-user endpoint grants no organisation access. The existing process liveness endpoint remains unauthenticated. [Bearer challenge and error semantics](https://www.rfc-editor.org/rfc/rfc6750.html#section-3.1)
