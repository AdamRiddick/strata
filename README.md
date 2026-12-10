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
- Independently self-hostable.
- Cloud-friendly with no required cloud provider.

## MVP scope

The MVP will focus on safe tenant-aware configuration for self-hosted deployments. Managed hosting and multi-region operation are outside the proposed MVP scope. We plan to use Strata in our own applications to validate configuration delivery and operational workflows before a broader release.

## Development status

Strata is in early development. The capabilities above describe the intended product direction. Application implementation is still ahead.

## Engineering

Strata is taking a specification-driven, AI-assisted approach to engineering with human architectural oversight. Automated quality controls are planned.

See the [engineering evidence catalogue](EVIDENCE.md) for engineering practices and their supporting evidence.

## Licence

Licensed under the [Apache License 2.0](LICENSE).
