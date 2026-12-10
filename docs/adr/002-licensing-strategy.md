# ADR-002 — Licensing strategy

## Status

Proposed. The repository already carries the [Apache License 2.0](../../LICENSE).

## Context

Strata aims to encourage adoption and contribution while supporting commercial use. [ADR-003](003-saas-first-deployment.md) defines the SaaS-first deployment strategy and independent self-hosting.

## Decision

Use Apache 2.0 for Strata. Its permissive terms and contributor patent grant support commercial use, modification and redistribution subject to the licence conditions. Before adopting or upgrading a dependency, assess the exact version and its direct and transitive licences for compatibility with both the hosted service and self-hosted distributions. Record the assessment with the change and escalate unclear or incompatible terms before adoption.

## Consequences

Users and vendors can adapt and redistribute Strata or offer competing hosted services. Strata will compete on the quality of its managed service while preserving independent self-hosting. Distributions must carry applicable licence and attribution notices and meet any other obligations identified by the dependency assessment.
