# Implementation Plan: User authentication

**Branch** `docs/user-authentication` | **Date** 2026-12-10 | **Status** ADR-008 reconciliation awaiting human approval. The prior plan and ADR-007 were approved on 2026-12-15.

**Input** [Approved specification at b71d893](https://github.com/AdamRiddick/strata/blob/b71d8936fcb6293a0e55f761e2befd472b7bc539/specs/001-user-authentication/spec.md) | **Approval** [Issue #26](https://github.com/AdamRiddick/strata/issues/26)

## Summary

Add one protected current-user operation, `POST /api/v1/users/me`, so a person can follow the documented provider-hosted registration journey and confirm the Strata identity resolved on first use. `Strata.Api` validates the access token and checks the endpoint's delegated permission before calling the Identity slice. The slice creates or resolves an immutable GUID using the verified issuer and subject. The hosted reference uses Microsoft Entra External ID. An independent Keycloak deployment demonstrates portability. The boundary and trade-offs are recorded in [ADR-007](../../docs/adr/007-delegated-user-authentication.md).

## Technical Context

| Area | Proposed design |
| --- | --- |
| Runtime and dependencies | .NET 10 and ASP.NET Core JWT bearer authentication. Follow ADR-005 for EF Core, Npgsql, PostgreSQL 18, xUnit v3 and Testcontainers. Verify current supported patches, locked restores and exact resolved licences before adoption under ADR-004. |
| Provider boundary | Bootstrap one HTTPS discovery authority, exact issuer, resource audience, authorised interactive client and delegated-token profile. Use the library for JWT parsing, discovery, signing-key refresh and validation. Accept only the configured signature algorithms and permitted lifetime window. Sources and profile decisions are in [research](research.md). |
| Request boundary | An invalid, untrusted or non-human token fails authentication before application work. A valid delegated token lacking the API permission fails authorisation. A successful request passes the verified pair to Identity. Later organisation operations still require Strata-owned organisation authorisation. |
| Storage | One Identity-owned PostgreSQL row includes the GUID and exact issuer and subject. Use EF Core migrations for the schema and parameterised Npgsql conflict handling for atomic resolution. See [data model](data-model.md). |
| Surface | The explicit POST creates or resolves the caller's identity. It returns `201` for creation or `200` for an existing association, with the same GUID on retry. The contract uses Problem Details and sanitised bearer challenges under ADR-008. `/health/live` remains public and unversioned. See the [authentication contract](contracts/authentication-api.md) and [OpenAPI](contracts/authentication-api.openapi.yaml). |
| Scope and performance | One human-user capability, one trusted issuer per deployment and one identity per user. Keep issuer discovery and key refresh cached by the authentication library. The steady-state database operation is one indexed read. Measure latency during acceptance and rollout, with no new throughput or latency target set by #26. |
| Runtime targets | The existing modular Linux service, hosted on Azure and independently deployable. Provider registration, discovery settings and database credentials are deployment inputs. Startup validates configuration, and an unauthenticated request can never establish an identity. |

## Constitution Check

| Principle | Design review |
| --- | --- |
| Vertical slices | The current-user route and identity resolution form one slice. The composition root owns middleware and provider-profile configuration. The Identity module owns its storage. |
| Approved specifications | The approved specification remains unchanged. Issue #26 records approval of the prior plan and ADR-007. Obtain and record human approval of this concrete API contract after independent review before implementation. A separate agent reviews the eventual implementation. |
| Security and reliability | Credential and API permission checks precede provisioning. API permissions convey no organisation access. Identity writes are atomic, and validation failures fail closed. Keep credentials, token material, issuer/subject pairs and user identifiers out of logs and metrics. |
| Quality gates | Verify the contract through the host and real PostgreSQL, then validate both provider journeys. Record applicable checks and gaps. The public contract follows accepted [ADR-008](../../docs/adr/008-public-api-conventions.md), which resolved [#30](https://github.com/AdamRiddick/strata/issues/30). The merged [PR #35](https://github.com/AdamRiddick/strata/pull/35) established the required **Strata quality** check on an up-to-date branch. Record independent implementation review and human approval on the pull request before merge. Automated delivery remains tracked in [#20](https://github.com/AdamRiddick/strata/issues/20). |
| Deployment availability | Use an additive migration and compatible rolling deployment. Measure continuity and rollback on existing paths and measure the new path once it is exposed on every instance. |
| Established tools | Reuse framework bearer authentication and authorisation and the agreed data and test stack. No bespoke OAuth server, token issuer or Strata sign-in UI. |
| Verifiable documentation | Link acceptance evidence to the issue, plan and ADR after checks run. Preserve the evidence catalogue's verification requirements. |

Post-design review found no requested exception to the constitution. Readiness for implementation and release depends on the applicable repository gates and verified provider environments.

## Project Structure

### Documentation (this feature)

- [Specification](spec.md) and [requirements checklist](checklists/requirements.md)
- [Research](research.md), [data model](data-model.md), [API contract](contracts/authentication-api.md), [OpenAPI](contracts/authentication-api.openapi.yaml) and [validation guide](quickstart.md)
- [ADR-007](../../docs/adr/007-delegated-user-authentication.md)

### Source Code (repository root)

- `src/Strata.Api` wires bearer authentication, the configured token profile, the human-user authorisation policy and the Identity endpoints.
- `src/Strata.Identity` owns the current-user slice and identity persistence. It does not reference the host or other modules. Adjacent capabilities can consume an authenticated Strata caller through explicit contracts as they are added.
- `tests/Strata.UnitTests` covers claim/profile decisions and module boundaries. `tests/Strata.IntegrationTests` exercises the host, access decisions and real PostgreSQL persistence using the test foundations on `main`.

## Verification and rollout

- Map [the validation guide](quickstart.md) to FR-001–008 and SC-001–004. Use a controlled signing authority in routine tests so signatures, issuer, audience, timing and authorisation are exercised through the production authentication pipeline. A conditional test handoff bypassing token validation cannot substitute for this coverage.
- Before exposing the hosted route, run real Entra and independent Keycloak acceptance, including the live alternate-scope `403` case on both profiles, repeat sign-in, email variation and discovery/key rotation. Verify same-audience app-only rejection as described in the validation guide. Record redacted outcomes. Alert on validation or provisioning error rates using bounded reason categories without credential or identity data.
- Apply the additive migration once through the approved deployment path. Verify it with old and new binaries against representative data. Roll out behind deployment routing so the new endpoint is exposed after all serving instances support it. Measure existing paths before, during and after rollout and the new path after exposure, using predeclared thresholds and representative requests. Exercise rollback by withdrawing exposure, reverting the binary and preserving identity rows. Reapplying the release must resolve the original GUIDs.
