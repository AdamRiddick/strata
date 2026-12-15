# Tasks: User authentication

**Input** [Approved specification](spec.md), [reconciled plan](plan.md) and [ADR-007](../../docs/adr/007-delegated-user-authentication.md)

**Supporting design** [Research](research.md), [data model](data-model.md), [API contract](contracts/authentication-api.md), [OpenAPI](contracts/authentication-api.openapi.yaml) and [validation guide](quickstart.md)

**Implementation gate** [ADR-008](../../docs/adr/008-public-api-conventions.md) resolved #30. Begin implementation after independent review and recorded human approval of the reconciled #26 contract and plan.

**Format** `[P]` marks tasks that can run independently after their prerequisites. `[US1]`, `[US2]` and `[US3]` identify the user stories in the specification. Test expectations come from the approved acceptance scenarios.

## Phase 1 — Setup

- [ ] T001 Confirm independent re-review and record human approval of the ADR-008 reconciliation in `specs/001-user-authentication/contracts/authentication-api.md`, `specs/001-user-authentication/contracts/authentication-api.openapi.yaml` and `specs/001-user-authentication/plan.md` on issue #26.
- [ ] T002 Bring the implementation branch up to date with `main` under the contribution workflow and verify the baseline using `CONTRIBUTING.md`, `.github/workflows/ci.yml` and `Strata.slnx`.
- [ ] T003 Add `src/Strata.Identity/Strata.Identity.csproj` to `Strata.slnx`, wire the host reference in `src/Strata.Api/Strata.Api.csproj`, and verify required package versions, lockfiles and licences under `docs/dependency-policy.md`.

## Phase 2 — Foundations

- [ ] T004 [P] Implement HTTPS discovery, strict configured issuer and audience, issuer-matched metadata refresh, signed token validation and the Entra External ID and Keycloak human-user profiles in `src/Strata.Api/Authentication/HumanUserAuthentication.cs`. Follow `specs/001-user-authentication/research.md` and preserve the verified issuer and subject without claim renaming.
- [ ] T005 [P] Create the Identity entity and PostgreSQL mapping in `src/Strata.Identity/Persistence/IdentityUser.cs` and `src/Strata.Identity/Persistence/IdentityDbContext.cs`. Apply each canonical field constraint from [Identity user.user_id](data-model.md#identity-user), [Identity user.issuer](data-model.md#identity-user) and [Identity user.subject](data-model.md#identity-user), plus the exact issuer–subject uniqueness rule in the same data model.
- [ ] T006 Create the additive Identity schema migration in `src/Strata.Identity/Persistence/Migrations/InitialIdentity.cs` after T005 and verify that the previous binary remains compatible with the migrated schema.
- [ ] T007 Register the configured human-user scheme, separate exact-scope policy and sanitised bearer challenges in `src/Strata.Api/Program.cs` and `src/Strata.Api/Authentication/HumanUserPolicy.cs` after T004. Keep `/health/live` public.

## Phase 3 — User Story 1 — Register and sign in (P1)

**Goal** A new user can follow the documented provider-hosted journey to a protected API response containing their Strata GUID.

**Independent test** Starting with an empty Identity store, complete the documented flow on both providers. Verify that provider sign-in alone leaves no row, and the first eligible API call produces one row and returns its GUID.

- [ ] T008 [P] [US1] Add host acceptance tests for bodyless POST, first-use `201` with `Location`, repeat `200` with the same GUID, and failed or cancelled sign-in without provisioning in `tests/Strata.IntegrationTests/Identity/CurrentUserFirstUseTests.cs`.
- [ ] T009 [P] [US1] Document the provider-hosted journey, isolated registrations, delegated scope, patched browser callback and access-token-only use in `docs/authentication.md`, using `specs/001-user-authentication/quickstart.md`.
- [ ] T010 [US1] Implement durable create-or-resolve in `src/Strata.Identity/Persistence/IdentityUserStore.cs` after T006. Use the pair-specific insert and separate READ COMMITTED writer lookup from `specs/001-user-authentication/data-model.md`.
- [ ] T011 [US1] Map `POST /api/v1/users/me` in `src/Strata.Identity/CurrentUser/CurrentUserEndpoint.cs` and `src/Strata.Api/Program.cs` after T007 and T010. Resolve Identity only after both checks pass, return the GUID with `201` and `Location` for creation or `200` for resolution, and enforce the no-store and Problem Details contract.
- [ ] T012 [US1] Run the first-use journey against the real Entra External ID and Keycloak test deployments using `specs/001-user-authentication/quickstart.md` and record redacted summaries in `EVIDENCE.md`.

## Phase 4 — User Story 2 — Return as the same user (P2)

**Goal** Repeat sign-in, concurrent first use and eligible retries always preserve the correct identity association.

**Independent test** Exercise the mapping boundary and protected operation against PostgreSQL, then repeat sign-in on each real provider. Check distinct issuer–subject pairs, email changes and absence, all successful concurrent callers, rollback after an attempted write, and retry after a lost committed response.

- [ ] T013 [P] [US2] Verify repeat resolution and distinct verified pairs for same issuer or same subject, including matching, changed and missing email, in `tests/Strata.IntegrationTests/Identity/IdentityUserStoreTests.cs`.
- [ ] T014 [P] [US2] Verify concurrent first-use requests on separate connections, failure after write and before commit, and retry after response loss in `tests/Strata.IntegrationTests/Identity/IdentityProvisioningRecoveryTests.cs`. Assert exactly one `201` on concurrent first use, `200` for the other eligible callers and the same durable GUID. A retry after response loss returns `200` and never creates a duplicate.
- [ ] T015 [US2] Run real fresh-sign-in, changed-email and absent-email scenarios on both providers from `specs/001-user-authentication/quickstart.md` and record redacted outcome checks in `EVIDENCE.md`.

## Phase 5 — User Story 3 — Use a protected API (P3)

**Goal** Human-user endpoints distinguish invalid authentication from insufficient API scope while keeping organisation access separate.

**Independent test** Use signed fixtures through the host and live alternate-scope delegated tokens for both providers. Confirm the expected challenge and status, zero identity writes and protected work on denied calls, and no organisation grants from authentication.

- [ ] T016 [P] [US3] Verify signed missing or invalid credential cases through the host in `tests/Strata.IntegrationTests/Identity/HumanUserAuthenticationTests.cs`, including ID and app-only tokens, bad signature, time, issuer, audience or client, unusable subject, ambiguous claims and metadata issuer mismatch.
- [ ] T017 [P] [US3] Verify exact scope matching, valid delegated insufficient-scope `403`, sanitised challenges, Problem Details matching the HTTP status, absence of denied writes and lack of organisation grants in `tests/Strata.IntegrationTests/Identity/HumanUserPermissionTests.cs`.
- [ ] T018 [US3] Run the real alternate-scope `403` checks on both providers and the machine-token rejection checks in `specs/001-user-authentication/quickstart.md`. Use the documented signed fixture if the Entra test tenant lacks M2M access and record the evidence distinction in `EVIDENCE.md`.

## Phase 6 — Verification and rollout

- [ ] T019 Verify the implemented operation against `specs/001-user-authentication/contracts/authentication-api.openapi.yaml`, preserve public liveness and verify redaction and provider signing-key refresh with `specs/001-user-authentication/contracts/authentication-api.md` and `specs/001-user-authentication/quickstart.md`.
- [ ] T020 Run required `Strata.slnx` quality checks and verify the **Strata quality** result in `.github/workflows/ci.yml`. Link test and dependency evidence and any remaining gaps in `EVIDENCE.md`.
- [ ] T021 Exercise the additive migration, mixed-version compatibility, route exposure, availability measurements and binary rollback retaining identity rows, as defined in `specs/001-user-authentication/plan.md`. Use the approved delivery path and record results in `EVIDENCE.md`.
- [ ] T022 Record implementation verification and independent review on the pull request, and obtain recorded human merge approval under `CONTRIBUTING.md` with supporting links from `EVIDENCE.md`.

## Dependencies and execution order

- T001 gates product code. Complete setup before foundations. T004 and T005 touch separate modules. T006 follows T005, and T007 follows T004.
- US1 supplies the shared endpoint and persistence used in live US2 and US3 validation. Completeness of the human-user policy is foundational to US1. US3 verifies it rather than postponing credential rejection until a later increment.
- Run the tests for each story against the approved contract. Tests that exercise different aspects of the same host can be authored independently after the contract and shared test setup are available.
- Complete all three stories before release verification. Keep automated delivery work tracked under #20 and use the approved delivery path.

## Parallel examples

- US1 can draft the API first-use tests and provider documentation independently after the contract is settled.
- US2 can author mapping and recovery tests in separate files after the storage boundary is available.
- US3 can author token-validation and permission tests independently against the defined host boundary.

## Implementation strategy

Validate US1 as the first end-to-end slice. Exercise US2 and US3 independently against it before the #26 release. Release only after the required verification and review gates are satisfied.
