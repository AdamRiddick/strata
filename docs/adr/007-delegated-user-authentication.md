# ADR-007 — Delegated user authentication

## Status

Accepted on 2026-12-15 with the [technical plan](../../specs/001-user-authentication/plan.md). Approval is recorded on [issue #26](https://github.com/AdamRiddick/strata/issues/26).

## Context

[Issue #26](https://github.com/AdamRiddick/strata/issues/26) requires self-service registration and a stable Strata user identity for protected APIs. [ADR-003](003-saas-first-deployment.md) requires independent self-hosting alongside the Azure-hosted service.

## Decision

Delegate registration, sign-in and credential lifecycle to the deployment's identity provider. Use OpenID Connect for user sign-in and OAuth 2.0 delegated access tokens for the human-user API. Use Microsoft Entra External ID as the hosted reference and support an independently configured compatible provider. Select one trusted issuer, API audience and token profile in deployment bootstrap configuration.

Validate access tokens using ASP.NET Core's bearer authentication and a provider profile that can establish delegated human identity before checking API permission. Resolve an immutable Strata GUID from the verified API token's issuer and subject. Strata owns user records and organisation authorisation.

We considered storing passwords in Strata, coupling the API to Microsoft-specific identity claims and operating a self-managed provider for the hosted reference. Delegation reduces credential-handling responsibility. Entra External ID gives the hosted service a managed customer identity provider, while a portable API and provider-specific configuration preserve independent operation.

## Consequences

Each deployment must configure and verify its issuer, audience, client and delegated token behaviour. The hosted reference depends on Entra for registration and sign-in. Supporting independent providers adds configuration and conformance testing. Issuer or resource registration changes can change the verified identity pair and require a separate migration decision. The human-user policy leaves future machine-to-machine authentication open.
