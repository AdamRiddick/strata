# Strata Engineering Constitution

These principles are mandatory. The [contribution workflow](../../CONTRIBUTING.md) explains how to apply them.

## Core principles

1. **Deliver vertical slices.** Organise work by feature and deliver increments that can be verified through their normal entry points. Keep feature boundaries explicit. Public endpoints follow the [API conventions](../../docs/adr/008-public-api-conventions.md).
2. **Work from approved specifications.** Use living capability specifications to guide agent-led delivery. A human approves intent, technical design and significant architectural decisions. An independent agent reviews the implementation.
3. **Design for security and reliability.** Enforce organisation isolation across data and operations. Keep application-tenant scope explicit. Account for failure, recovery and safe handling of credentials and configuration data.
4. **Verify changes and enforce quality gates.** Add or update automated tests appropriate to the risk. Run the required checks and record the results. Stop on failing checks or unresolved review findings. Keep `main` releasable.
5. **Measure deployment availability.** Design production changes for zero-downtime deployment and safe rollback. Demonstrate availability with the measurements defined in the [evidence catalogue](../../EVIDENCE.md#maintaining-this-catalogue).
6. **Prefer established tools.** Reuse maintained libraries and platform capabilities when they meet the requirement. Assess dependency licences under [ADR-002](../../docs/adr/002-licensing-strategy.md). Introduce bespoke code or complexity only for a demonstrated need.
7. **Keep documentation concise and verifiable.** Update the authoritative specification, decisions and evidence with the change. Support claims with implementation and verification results.

## Governance

Changes to this constitution require explicit human approval in a pull request. Raise conflicts with a maintainer before proceeding.
