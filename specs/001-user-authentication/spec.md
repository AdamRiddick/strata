# Feature Specification: User authentication

**Feature Branch** `docs/user-authentication`

**Created** 2026-12-10

**Status** Draft, awaiting independent review and human approval

**Input** [GitHub issue #26 — User authentication](https://github.com/AdamRiddick/strata/issues/26)

## Clarifications

### Session 2026-12-10

- Q: Where do users start registration and sign-in? → A: The Strata documentation leads users through the provider-hosted journey to a protected API call. A Strata sign-in or registration page is outside this increment.
- Q: Which credentials qualify on human-user endpoints? → A: A validated delegated access token for a human user with the required API permission. Application-only tokens are rejected on these endpoints. Machine-to-machine authentication is outside this increment.
- Q: When is the external identity associated with a Strata user? → A: The API establishes the association on first use after credential and API permission checks, using one verified issuer and subject pair and an immutable internal GUID.
- Q: How is issuer isolation verified? → A: The identity mapping distinguishes pairs from different issuers. Each deployment's protected API accepts only its configured issuer.
- Q: What outcomes are required for concurrent or interrupted first use? → A: All competing valid requests during normal operation resolve one user. A failure before provisioning completes leaves no partial state, and a valid retry after recovery resolves one user.

## User Scenarios & Testing *(mandatory)*

### User Story 1 - Register and sign in (Priority: P1)

As a new Strata user, I can follow the deployment's documentation to register and sign in with its identity provider, then use a protected Strata API without asking a Strata administrator to create an account for me.

**Why this priority**

Self-service registration gives a user a Strata identity they can use for later organisation onboarding.

**Independent Test**

Run the documented journey from registration to first protected API use and repeat sign-in on the Entra External ID hosted reference and on a self-hosted deployment with a compatible non-Entra provider.

**Acceptance Scenarios**

1. **Given** a person with no account for the deployment, **when** they start with Strata's documentation, complete provider-hosted registration and sign-in, and follow the instructions to call a protected API with a permitted delegated access token, **then** that call provisions and resolves one Strata user with a unique internal GUID.
2. **Given** a new user, **when** they complete provider registration and sign-in but make no protected API call, **then** Strata has no user record for that identity.
3. **Given** a person who cancels or fails registration or sign-in, **when** they attempt a protected API call without valid authentication, **then** Strata denies the request and creates no user.
4. **Given** a client delivered as part of this capability consumes an OpenID Connect sign-in response, **when** validation of that response fails, **then** the client does not treat the user as signed in and the response creates no Strata user.

### User Story 2 - Return as the same user (Priority: P2)

As a returning user, I keep the same Strata identity across sign-ins, including after a change to my email address at the provider.

**Why this priority**

A stable identity lets later organisation memberships stay attached to the same person.

**Independent Test**

Sign in again after the first API call and verify that the next eligible call resolves the original Strata GUID. Exercise issuer isolation at the identity-mapping boundary and first-use concurrency and failure at the API boundary.

**Acceptance Scenarios**

1. **Given** a Strata user established after provider registration and first eligible API use, **when** the same person signs in again and makes another eligible call in the same deployment, **then** the API resolves the same verified external identity and internal GUID even if their email changed or is absent. Verify this on Entra External ID and a compatible non-Entra provider.
2. **Given** verified identity pairs at the identity-mapping boundary, **when** they have the same issuer with different subjects, or the same subject with different issuers, **then** they map to distinct users even when the email matches.
3. **Given** no Strata record exists for a verified external identity and the deployment is operating normally, **when** two or more eligible first-use requests arrive concurrently, **then** every request resolves the same GUID without a provisioning error or retry by the caller, and exactly one complete user and identity association exist.
4. **Given** no Strata record exists for a verified external identity, **when** provisioning fails before completion, **then** the request fails without running the protected operation and leaves neither a partial user nor an orphaned association. Once service recovers, an eligible retry establishes exactly one complete user and association.
5. **Given** provisioning completed but the caller did not receive a response, **when** the caller retries with an eligible request, **then** the API resolves the original GUID and no duplicate user or association appears.

### User Story 3 - Use a protected API (Priority: P3)

As a signed-in user, I can call a protected human-user API when my access token establishes my identity and carries the permission required for that operation.

**Why this priority**

Protected operations need a verified caller and API permission before any applicable organisation-level access decision.

**Independent Test**

Exercise the same protected human-user operation with eligible credentials, invalid credentials and valid delegated credentials that lack the required API permission.

**Acceptance Scenarios**

1. **Given** a valid delegated access token for a verified human user from the configured issuer, intended for the Strata API and carrying the required API permission, **when** the user calls a protected human-user operation, **then** Strata resolves the user and applies any organisation authorisation required for that operation.
2. **Given** an absent credential, an ID token, a tampered token, an expired or not-yet-valid token, a token for another audience, an application-only token even with the correct issuer and audience, a token without a verifiable human identity, or a token with a missing or unusable issuer or subject, **when** it is presented to a protected human-user API, **then** Strata returns HTTP 401 without creating a user or identity association, executing the operation or exposing protected data.
3. **Given** an otherwise acceptable delegated human-user access token from any other issuer, **when** it is presented to a deployment configured to trust a different issuer, **then** Strata returns HTTP 401 with the same protections as for other invalid credentials.
4. **Given** an otherwise valid delegated human-user access token with insufficient API permission, **when** the user calls the protected operation, **then** Strata returns HTTP 403 without creating a user or identity association, executing the operation or exposing protected data.
5. **Given** an authenticated human user whose token carries the required API permission but who lacks access to the requested organisation, **when** the user calls an operation requiring that access, **then** Strata denies the operation and discloses no protected organisation data.

### Edge Cases

- An email match never creates a link between external identities.
- If an outage prevents provider registration or sign-in, no Strata user is created by that journey. If the API cannot validate a credential, it denies the request.
- Process-only liveness remains available without authentication.

## Requirements *(mandatory)*

### Functional Requirements

- **FR-001** — Strata MUST document how a new user starts provider-hosted self-registration and OpenID Connect sign-in and continues to an authenticated call to a protected human-user API. The provider owns credential collection and password management. If a delivered client consumes an OpenID Connect sign-in response, it MUST validate that response before treating the person as signed in.
- **FR-002** — Protected human-user APIs MUST require an authentic, currently valid OAuth 2.0 delegated access token for the Strata API from the deployment's configured issuer. The API MUST verify that the token represents a human user with a trustworthy issuer and a non-empty, stable subject scoped to that issuer. An ID token, an application-only token, or a token whose human identity or verified pair cannot be established fails authentication. The API MUST separately verify the permission required for the requested operation.
- **FR-003** — The protected API MUST be the sole authority that establishes the Strata identity association. It MUST derive one canonical issuer and subject pair from the verified delegated user identity established during API authentication. Provider registration and sign-in alone MUST leave Strata user state unchanged. On the first call that passes authentication and the API permission check, Strata MUST create or resolve one user with an immutable internal GUID, following the shared identifier convention in [#28](https://github.com/AdamRiddick/strata/issues/28).
- **FR-004** — Strata MUST resolve the same verified pair to the same GUID on repeat API use, including after a fresh sign-in. Distinct pairs MUST remain distinct at the identity-mapping boundary even when one component matches. Email changes or absence MUST preserve the association. Strata MUST NOT use email to match or merge users.
- **FR-005** — Protected human-user APIs MUST deny missing or invalid authentication with HTTP 401 and valid delegated authentication with insufficient API permission with HTTP 403. These denials MUST occur before user or association creation, protected operation execution or protected-data disclosure. The permission on an access token MUST NOT grant organisation access.
- **FR-006** — Strata MUST own its user records and organisation memberships. Authentication MUST NOT create organisations, grant memberships or confer organisation permissions. Any organisation access required by an operation MUST be authorised separately.
- **FR-007** — The hosted reference deployment MUST use Microsoft Entra External ID. An independently configured self-hosted deployment MUST support the same journeys with a compatible non-Entra OpenID Connect and OAuth 2.0 provider, without an Azure or hosted Strata account. Each deployment MUST trust only one configured issuer for human-user authentication and supply provider settings as deployment bootstrap configuration.
- **FR-008** — Under normal operation, all concurrent eligible first-use requests for the same verified pair MUST resolve the same GUID without a provisioning error. Provisioning MUST leave either one complete user and association or neither. After recovery from a failed attempt, an eligible retry MUST establish one complete user and association. If the first attempt completed, a retry MUST resolve the existing GUID.

### Key Entities

- **Strata user** — A person known to Strata, identified by an immutable internal GUID.
- **External identity** — The canonical verified issuer and subject pair associated with a Strata user. This increment supports one external identity per user.

## Success Criteria *(mandatory)*

### Measurable Outcomes

- **SC-001** — Both the Entra External ID hosted reference and the independent non-Entra self-hosted acceptance run demonstrate that a new user can start with the documentation, self-register, sign in and make a first protected API call resolving one Strata user without administrator intervention. A fresh sign-in and eligible API call in each deployment resolve the same user.
- **SC-002** — Every eligible request in a concurrent first-use acceptance run resolves the same user without a provisioning error. A failed provisioning attempt leaves no partial records, and retry after either a failed attempt or a completed attempt whose response was lost leaves exactly one complete user and association. Distinct identity pairs remain distinct.
- **SC-003** — Every invalid credential and insufficient API permission case in the acceptance suite returns its specified denial before user creation, protected-data disclosure or execution. Eligible credentials resolve the expected user.
- **SC-004** — Registration, sign-in and identity provisioning create zero organisation memberships and grant zero organisation permissions.

## Assumptions

- The first increment is API-first. The provider hosts registration, sign-in and credential recovery. A Strata-owned UI and machine-to-machine authentication are outside this increment. The restriction on application-only tokens applies to human-user endpoints.
- Account migration between providers, multiple external identity linking, enterprise SSO, SCIM and direct SAML integration are outside this increment. Organisation registration and membership are tracked separately in [#28](https://github.com/AdamRiddick/strata/issues/28) and [#32](https://github.com/AdamRiddick/strata/issues/32).
- After independent review and specification approval, planning must determine the protocol mechanics, provider and client registrations, how each supported provider establishes the verified pair, and the persistence and recovery design. Planning must produce the minimal ADR required by #26 covering delegated authentication, OpenID Connect and OAuth 2.0, Entra External ID as the hosted reference, provider independence, alternatives and trade-offs. The technical design and ADR require human approval before implementation tasks are derived.
