# ADR-008 — Public API conventions

## Status

Accepted.

## Context

Strata needs a predictable API for its UI, SDKs and direct clients. Endpoints should follow user or system needs and preserve the organisation boundary in [ADR-006](006-modular-monolith-and-vertical-slices.md). These conventions cover client-facing product operations. Operational probes such as `/health/live` sit outside the versioned product contract.

## Decision

- **Routes and methods.** Tie each endpoint to an identified need. Use resource-oriented routes and [HTTP semantics](https://www.rfc-editor.org/rfc/rfc9110.html). Use GET for safe reads. A durable business change such as establishing a Strata user association requires an explicit state-changing method, even on first use. Use POST for creation or operations such as publishing a new immutable revision. Prefer PATCH for partial updates. Justify PUT or any other full replacement in the capability design.
- **Scope and access.** Keep requests stateless. Authenticate callers and authorise the operation on the selected resource. Put the organisation and resource identifiers in organisation-scoped routes, for example `/api/v1/organisations/{organisationId}/applications/{applicationId}`. Treat route identifiers as selectors and verify membership, permission and resource ownership on every request. An application tenant selector is scoped to its parent application and organisation. Document and justify any intentionally anonymous endpoint.
- **Partial updates.** Use [JSON Merge Patch](https://www.rfc-editor.org/rfc/rfc7396) (`application/merge-patch+json`) for ordinary object resources where null can mean member removal. Require an object patch. Within each merged object, omitted members keep their existing values, explicit null removes a member, and supplied arrays replace the entire array. For configuration drafts where null is a value, use [JSON Patch](https://www.rfc-editor.org/rfc/rfc6902) (`application/json-patch+json`) when partial editing is required. Apply operations in order. An add or replace can store null, remove deletes a value, and array insertions and removals shift indices. Permit a patch that replaces the document root only when the capability design explicitly justifies full replacement.
- **Patch authorisation.** For either format, authorise each read and write before applying it, including every field added, changed or removed by replacing or deleting a parent object or array. For JSON Patch, this includes reads by test, copy and move and removal at the move source. Reject the entire patch if any effect is unauthorised. Validate the complete result before committing it atomically.
- **Concurrent writes.** Where lost updates matter, return a strong ETag for the editable representation and require `If-Match` with a specific version. Check the precondition atomically with the write. Use [428](https://www.rfc-editor.org/rfc/rfc6585#section-3) for a missing required precondition and [412](https://www.rfc-editor.org/rfc/rfc9110.html#section-15.5.13) for a stale validator.
- **Contracts and errors.** Define each public operation in [OpenAPI](https://spec.openapis.org/oas/latest.html), including security requirements, media types, status codes and error shapes. Use [RFC 9457 Problem Details](https://www.rfc-editor.org/rfc/rfc9457) (`application/problem+json`) for API error bodies. Use stable problem types for errors clients must distinguish and keep sensitive values and internal details out of responses.
- **Versioning.** Put the public API major version in the path, starting at `/api/v1`. Keep changes within a major version backwards compatible. Check changes against published contracts and client expectations. Introduce a new major version for changes that would break existing clients. Document migration and announce a supported overlap and retirement date before retiring an older version.

## Consequences

Path versions are visible in URLs and simpler to route and document than header or media-type versions. Running multiple major versions increases the support cost. Merge Patch keeps common updates simple. JSON Patch preserves meaningful nulls at the cost of operation and path validation. Decide concrete endpoints and verify access, patch semantics, conditional writes and contract compatibility as the affected capabilities are delivered.
