# Validation guide — User authentication

This guide describes checks to run on the implemented increment. The provider profiles and application behaviour still require verification.

## Prerequisites

- Use the branch containing the approved implementation, a patched SDK in the `global.json` feature band and a Docker-compatible engine for PostgreSQL 18 integration tests.
- Prepare an isolated Entra external test tenant and a separate Keycloak realm. Follow the provider setup in [research](research.md). Use test accounts, test registrations and distinct resource audiences. Apply the Identity migration to the disposable database through the approved migration path.
- Configure the API using the deployment's HTTPS discovery authority, exact issuer, API audience, authorised interactive client and delegated permission. Keep any local credentials out of source control and request traces.

## Run automated checks

From the repository root, use the standard contributor commands.

```sh
dotnet restore Strata.slnx --locked-mode -p:Configuration=Release
dotnet build Strata.slnx --no-restore --configuration Release
dotnet format Strata.slnx --verify-no-changes --no-restore
dotnet test --solution Strata.slnx --no-build --configuration Release
```

### API and persistence checks

- Exercise the application host with a controlled discovery issuer and real signature validation. Verify `401` for missing credentials, ID and app-only tokens, tampering, wrong client, expired and future credentials, wrong audience or issuer, a trailing-slash audience variant, a mismatched metadata issuer, unusable subjects and absent delegated evidence. Verify `403` for valid delegated identity missing the required scope. Check RFC 9457 bodies, no-store caching and challenge headers for safe error fields and assert that denied calls create no identity or association and execute no protected work.
- At the identity-mapping boundary, use PostgreSQL and preverified pairs to confirm that the same subject from different issuers and different subjects from the same issuer yield distinct GUIDs even with matching email. This is separate from API rejection of an unconfigured issuer. Check that changing or omitting email on an otherwise equivalent verified identity leaves the GUID stable.
- Use simultaneous requests on independent connections. Require one `201`, `200` for every other eligible concurrent caller, the same GUID for all callers and exactly one durable row. Inject a failure after an attempted write and before commit, then confirm rollback left no row and a valid retry creates one. Discard a successful response after commit and confirm a retry returns `200` with the original GUID. Assert that protected work waits for commit.
- Verify that liveness remains public and that provisioning creates no organisation membership or permission. The current-user operation exposes no organisation data.

## Run the documented provider journey

1. Start the built host using the configured acceptance environment. For a local run use `dotnet run --project src/Strata.Api --no-build --configuration Release`. Send API requests carrying credentials to its configured HTTPS address or a TLS test proxy.
2. Use a supported Bruno Desktop release with the callback state validation fix introduced in 4.0.0. On the same workstation start the version-pinned local helper with `npx @usebruno/oauth2-callback-server@1.0.1 --port 8090`. Confirm it reports `http://127.0.0.1:8090/callback`. Register that exact URI on each isolated interactive test client. For Entra use the application manifest to register an HTTP IP-literal loopback redirect for the native public client. In Bruno select system browser and authorisation code with PKCE S256, then set the callback, provider endpoints, public client ID and `openid` and delegated API scopes. Leave the state field blank so Bruno generates fresh state. Bruno acquires a bearer token for API validation. It does not establish a Strata or OpenID Connect client session from an ID token. Keep tokens out of exported collections, logs and screenshots. [Bruno callback guide](https://blog.usebruno.com/oauth2-callback-url-and-system-browser-support-in-bruno) · [Pinned callback helper](https://www.npmjs.com/package/@usebruno/oauth2-callback-server/v/1.0.1) · [Bruno state fix](https://github.com/usebruno/bruno/security/advisories/GHSA-g747-7v24-2w4v) · [Entra redirect guidance](https://learn.microsoft.com/en-us/entra/identity-platform/reply-url#prefer-127001-over-localhost).
3. On each of Entra External ID and Keycloak, start in the provider's browser flow and register a new test person. Confirm provider sign-in alone leaves no Strata row. Send a bodyless `POST /api/v1/users/me` with the acquired bearer token. Expect `201`, `Location: /api/v1/users/me`, one GUID and no organisation grants. Sign in afresh and expect `200` with the same GUID. Follow the [current-user contract](contracts/authentication-api.md). Repeat for that same account with a changed email claim and with no email claim. Vary the claim through the provider's supported test-account or claim configuration without changing the issuer, API registration or account. Confirm the difference locally on the newly issued access token and record only whether the GUID stayed the same.
4. On each provider, obtain an actual delegated token carrying the isolated alternate scope and no required scope using the configuration in [research](research.md). Keep the expected audience and interactive client. Expect `403` and no identity write. On Keycloak test a real same-audience service-account token and confirm the interactive public client cannot obtain a client-credentials token. On Entra use a real same-audience application-only token if the isolated tenant has the M2M add-on. Otherwise record the issuance limitation and run the same-audience `401` case with the signed fixture. Keep actual provider results and fixture results distinguishable.
5. Exercise the discovery and signing-key rotation check through a controlled metadata refresh. Retain only redacted outcomes. Stop the callback helper and clear local test tokens when done.

The provider journey covers FR-001–007, SC-001, SC-003 and SC-004. The API and persistence checks cover FR-002–006, FR-008 and SC-002–004. Link the redacted provider outcomes, automated results and rollout or rollback measurements to the issue and evidence record after verification.
