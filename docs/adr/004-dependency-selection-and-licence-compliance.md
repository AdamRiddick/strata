# ADR-004 — Dependency selection and licence compliance

## Status

Accepted.

## Context

[ADR-002](002-licensing-strategy.md) requires compatibility assessment for hosted SaaS and self-hosted distributions. Direct package references alone miss transitive changes, and permissive package metadata can still carry redistribution obligations.

## Decision

Adopt the [dependency and licence policy](../dependency-policy.md). Review additions and upgrades against maintenance, provenance and intended use. Use locked NuGet restores and the pinned NuGet License Utility to validate the resolved graph against the repository allowlist. Require human review of licence obligations, uncertain metadata and version-specific exceptions.

## Consequences

Repeatable restores and reports make dependency changes reviewable. The scanner covers NuGet and relies on package metadata, so reviewers must verify unclear terms and assess runtime images, bundled components and other tooling separately. The [required CI check](../../CONTRIBUTING.md#required-checks-on-main) enforces the licence policy on repository projects.
