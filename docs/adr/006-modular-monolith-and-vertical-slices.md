# ADR-006 — Modular monolith and vertical slices

## Status

Proposed.

## Context

Strata needs clear feature ownership without taking on the operational and consistency costs of distributed services. The same application must run on Azure and in independent installations under [ADR-003](003-saas-first-deployment.md), using the portable stack in [ADR-005](005-foundational-technology-stack.md).

## Decision

Deploy one ASP.NET Core process. `Strata.Api` is the composition root. It wires modules and adapters using built-in dependency injection. Organise each module around capabilities and their vertical slices. Keep a slice's endpoint, validation, handler and persistence work together as those responsibilities arise. Keep module internals private. Cross-module calls use explicit public contracts. A module never references the host or another module's persistence internals.

```mermaid
flowchart LR
    subgraph Process["One Strata process"]
        Api["Strata.Api · HTTP host and composition"]
        Api -->|Project reference| Ops["Strata.Operations · liveness slice"]
        Api -.->|Future composition| Capabilities["Organisation-scoped capability modules"]
    end
    Azure["Azure deployment"] -->|Hosts and configures| Api
    Standalone["Independent self-hosting"] -->|Hosts and configures| Api
    Capabilities -.->|Future scoped access| Pg["PostgreSQL"]
```

**Organisation isolation.** The Strata customer organisation is the authorisation and data ownership boundary. Application tenants belong to an application's configuration scope within that organisation. Treat identifiers supplied in a request as selectors. Before a slice accesses organisation data, authorise the verified caller for the selected organisation and operation, and pass that resolved scope explicitly. Reject missing or unauthorised scope. Scope storage queries, writes, relationship lookups, cache keys and background work by organisation. Add tests that cover denied cross-organisation reads and writes when those capabilities land.

**Deployment boundary.** Azure infrastructure and service-specific integrations belong in deployment configuration or adapters selected by the host. Capability modules depend on portable APIs and their own contracts. Independent hosting supplies its own configuration, credentials and PostgreSQL. Azure resource provisioning belongs in [#19](https://github.com/AdamRiddick/strata/issues/19).

## Consequences

One process simplifies deployment and avoids network calls between slices. Module contracts and isolation tests are needed to preserve boundaries as the codebase grows. The scaffold exercises the project dependency and a process-only liveness slice. Organisation authorisation, persistence and Azure adapters will be implemented with the features that need them.
