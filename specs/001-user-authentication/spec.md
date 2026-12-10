# Feature Specification: User authentication

**Feature Branch** `docs/user-authentication`

**Created** 2026-12-10

**Status** Draft, awaiting requirements clarification and human approval

**Input** [GitHub issue #26 — User authentication](https://github.com/AdamRiddick/strata/issues/26)

## User Scenarios & Testing *(mandatory)*

### User Story 1 - Register and sign in (Priority: P1)

As a new Strata user, I can register with the deployment's identity provider and sign in without asking a Strata administrator to create an account for me.

**Why this priority**

Self-service registration gives a user a Strata identity they can use for later organisation onboarding.

**Independent Test**

Start with an unregistered user and a configured provider. Complete registration and sign-in, then verify that the first successful authenticated use resolves to one Strata user.

**Acceptance Scenarios**

1. **Given** a new user, **when** they complete the provider's self-service registration and make a valid authenticated request to Strata, **then** Strata recognises them with a unique internal user identifier.
2. **Given** a user who cancels or fails the provider's registration or sign-in, **when** they attempt to access a protected Strata operation, **then** access is denied and no Strata user is created.

### User Story 2 - Return as the same user (Priority: P2)

As a returning user, I keep the same Strata identity across sign-ins, including after a change to my email address at the provider.

**Why this priority**

A stable identity lets later organisation memberships stay attached to the same person.

**Independent Test**

Repeat authenticated use with the same issuer and subject after changing the email, then authenticate as a distinct subject with the same email.

**Acceptance Scenarios**

1. **Given** an existing Strata user, **when** a verified identity with the same issuer and subject returns, **then** Strata resolves the same internal user identifier even if the email changed or is absent.
2. **Given** two verified identities with different subjects or issuers, **when** Strata resolves those identities, **then** it keeps them distinct even if an email or subject value is shared.
3. **Given** simultaneous first requests for the same verified identity, **when** Strata resolves those requests, **then** successful requests resolve to the same internal identifier and only one user is created.

### User Story 3 - Use a protected API (Priority: P3)

As a signed-in user, I can present valid credentials to a protected Strata API and receive a consistent rejection if authentication fails.

**Why this priority**

Protected operations need a verified caller before any organisation-level access decision.

**Independent Test**

Exercise the same protected operation with a valid credential and with missing, expired, altered, wrongly targeted and untrusted credentials.

**Acceptance Scenarios**

1. **Given** a valid access token intended for the Strata API and issued for a user by the deployment's trusted provider, **when** the user calls a protected operation, **then** Strata resolves the user and proceeds to any applicable authorisation check.
2. **Given** a missing or invalid credential, **when** someone calls a protected operation, **then** Strata returns HTTP 401 without disclosing protected data, executing the operation or creating a user.
3. **Given** a validly authenticated user with no access to an organisation, **when** an operation requires that access, **then** authentication alone grants no organisation membership or permission.

### Edge Cases

- A sign-in identity token presented to the protected API is rejected as an API credential.
- A verified identity requires both issuer and subject. An email match never creates a link between identities.
- A provider outage that prevents registration or sign-in gives the user no Strata identity until first successful authenticated use. A request whose credentials cannot be validated is denied.
- A failed first-use registration leaves no partial Strata user. A later successful attempt can establish the identity.
- Process-only liveness remains available without authentication.

## Requirements *(mandatory)*

### Functional Requirements

- **FR-001** — Users MUST be able to self-register and sign in through the deployment's configured OpenID Connect provider. The provider owns credential collection and password management.
- **FR-002** — Strata MUST use OAuth 2.0 access tokens for protected API access. For this capability it MUST verify that the credential is authentic, current, from the configured issuer, intended for the Strata API, and represents a user with a usable issuer and subject.
- **FR-003** — On first successful authenticated use, Strata MUST establish a user with an immutable internal GUID and uniquely associate it with the verified issuer and subject. Repeated and concurrent requests for that pair MUST resolve to the same GUID.
- **FR-004** — Strata MUST keep different issuer and subject pairs distinct and preserve the identity association when email changes or is absent. Email MUST NOT be used to match or merge users.
- **FR-005** — Protected APIs MUST return HTTP 401 for missing or invalid authentication. A rejected request MUST neither execute the protected operation nor expose protected data or create a user.
- **FR-006** — Strata MUST own its user records and organisation memberships. Authentication MUST NOT create organisations, grant membership or confer organisation permissions.
- **FR-007** — The hosted reference deployment MUST use Microsoft Entra External ID. A self-hosted deployment MUST be able to complete the same journeys with an independently configured compatible OpenID Connect and OAuth 2.0 provider, without an Azure or hosted Strata account. Provider configuration MUST be supplied as deployment bootstrap configuration.

### Key Entities

- **Strata user** — A person known to Strata, identified by an immutable internal GUID.
- **External identity** — The verified issuer and subject pair associated with a Strata user. The first increment supports one external identity per user.

## Success Criteria *(mandatory)*

### Measurable Outcomes

- **SC-001** — In both hosted-reference and independent self-hosted acceptance runs, a new user completes self-registration and sign-in without a Strata administrator creating their account.
- **SC-002** — In every repeat and concurrent first-use acceptance case for the same external identity, successful requests resolve the same Strata user. Distinct external identities with the same email remain distinct.
- **SC-003** — Every missing or invalid credential case in the acceptance suite is denied before protected data is disclosed or a protected operation runs. Valid credentials resolve the expected user.
- **SC-004** — Registration and sign-in create zero organisation memberships and grant zero organisation permissions.

## Assumptions

- The first increment assumes one trusted provider per deployment. The provider's own flows handle registration, sign-in, credential recovery and any provider session controls.
- Strata creates its own user record at the first successfully authenticated use. Account migration between providers, multiple external identity linking, enterprise SSO, SCIM and direct SAML integration are outside this increment. Organisation registration and membership are tracked separately in [#28](https://github.com/AdamRiddick/strata/issues/28) and [#32](https://github.com/AdamRiddick/strata/issues/32).
- [NEEDS CLARIFICATION: Is a documented route to provider-hosted registration and sign-in sufficient for #26, or must Strata include its own page with sign-in and registration links?]
- After specification approval, planning must produce the minimal ADR required by #26. It will capture delegated authentication, OpenID Connect and OAuth 2.0, Entra External ID as the hosted reference, provider independence, alternatives and trade-offs. The technical design and ADR require human approval before implementation tasks are derived.
