# ADR-001 — Specification-driven development

## Status

Proposed.

## Context

Strata needs requirements that remain useful across increments and a delivery process that gives coding agents a clear approved scope.

## Decision

Adopt GitHub Spec Kit with its Codex integration. Keep one living specification per capability. A capability can contain several independently verifiable user stories. Evolve the existing specification when behaviour changes and create a new specification for a distinct capability.

One agent implements each approved increment. A separate agent session reviews the diff and verification evidence independently. Humans approve the specification, technical design and significant architectural decisions. The [contribution workflow](../../CONTRIBUTING.md) defines the approval points and how to use the tools.

## Consequences

Retaining the behaviour contract makes later changes traceable and requires deliberate updates to keep it current. The bundled Spec Kit runner has built-in review gates before planning and task generation. Strata invokes the skills individually and obtains and records human approval in GitHub before planning and again before task generation. Strata also requires human approval of significant architectural decisions and independent agent review of the implementation. We keep the standard skills and templates, select an existing capability explicitly when updating it, and use GitHub issues and conventional Git branches to track increments. Plans and tasks support the current change. Keep durable design rationale in ADRs and delivery history in issues, pull requests and Git.
