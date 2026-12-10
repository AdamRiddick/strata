# Strata

A developer-first, open-source platform for tenant-aware SaaS configuration management.

## Purpose

Strata is for developers and operators of multi-tenant SaaS applications. It aims to let operators safely manage customer-specific configuration without developer intervention, direct database modifications or application deployments.

## Planned capabilities

- Application, environment and tenant management.
- Typed, validated configuration.
- Configuration inheritance and tenant-specific overrides.
- Controlled publication and immutable revisions.
- Configuration history, complete auditability and rollback.
- Secure APIs and developer SDKs.
- Resilient configuration retrieval and caching.
- Operational configuration management interface.

## Principles

- Developer-first.
- Safe by default.
- Tenant-aware.
- Operationally resilient.
- SaaS-first, with independent self-hosting as a supported alternative.
- Cloud-portable core, with hosting-specific integrations at the deployment boundary.

## MVP scope

Strata will run primarily as a managed SaaS on Azure. Independent self-hosting will be supported without requiring Azure or the hosted service. Strata will use its own hosted platform to manage configuration for its services.

A Strata customer is an **organisation** with an isolated workspace for its applications, environments and configuration. **Application tenants** are the organisation's own customers or accounts that receive tenant-specific configuration. Organisation-level multi-tenancy is part of the MVP from the outset.

### Configuration workflow

1. An operator sets up one application, one environment and two application tenants in their organisation. They define a typed default, validate it and publish revision 1. The application reads the default for both tenants through the API.
2. The operator adds an override for one tenant, validates it and publishes revision 2. The application reads the new override for that tenant and the original default for the other, without a redeploy.
3. The operator rolls back by publishing revision 3 with revision 1's values. API reads for both tenants return the original default, verifying that the previous behaviour is restored. All three revisions remain immutable in history.

Billing, subscription management and multi-region deployments are outside the MVP. See [ADR-003](docs/adr/003-saas-first-deployment.md) for the deployment decision and trade-offs.

## Development status

Strata is in early development. The capabilities above describe the intended product direction. Application implementation is still ahead.

## Engineering

Strata is taking a specification-driven, AI-assisted approach to engineering with human architectural oversight. Automated quality controls are planned.

The [contribution workflow](CONTRIBUTING.md) explains how to propose and deliver changes. See the [engineering evidence catalogue](EVIDENCE.md) for engineering practices and their supporting evidence.

## Licence

Licensed under the [Apache License 2.0](LICENSE).
