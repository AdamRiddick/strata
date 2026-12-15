# Engineering Evidence Catalogue

This catalogue tracks the software engineering, architecture and operational practices that Strata intends to demonstrate as it develops.

Adopt practices when they address a product or engineering requirement.

## Repository foundation

The [initial commit](https://github.com/AdamRiddick/strata/commit/8f785fa4ddec9dc238e42a090d3aa9a4f3f49325) on `main` contains the original README and the [Apache License 2.0](LICENSE). The [current README](README.md) describes the product vision and planned scope.

## Evidence status

- **Planned** — Identified as a relevant engineering practice.
- **Demonstrated** — Supported by implementation and appropriate verification.
- **Not justified** — Evaluated but not considered appropriate.

## Architecture

| Practice | Status | Evidence |
|---|---|---|
| Modular monolith | Planned | [Architecture decision](docs/adr/006-modular-monolith-and-vertical-slices.md), [buildable scaffold](Strata.slnx) |
| Vertical slice architecture | Planned | [Liveness slice](src/Strata.Operations/Liveness/LivenessEndpoint.cs), [smoke check](CONTRIBUTING.md#build-and-smoke-test) |
| Domain-driven design | Planned | — |
| SOLID principles | Planned | — |
| Dependency inversion | Planned | — |
| Dependency injection | Planned | — |
| CQRS | Planned | — |
| Mediator pattern | Demonstrated | [Dispatch adapter](src/Strata.Dispatch.MediatR/MediatRDispatcher.cs), [dispatch and registration tests](tests/Strata.UnitTests/Dispatch/DispatchTests.cs), [actual package assessment](docs/dependency-assessment-verification.md#dispatch-and-validation-adoption) |
| Pipeline behaviours | Demonstrated | [Validation behaviour](src/Strata.Dispatch.MediatR/ValidationBehaviour.cs), [handler short-circuit tests](tests/Strata.UnitTests/Dispatch/DispatchTests.cs) |
| Composition over inheritance | Planned | — |
| Architecture fitness functions | Planned | — |
| Architectural decision records | Planned | — |

## Application engineering

| Practice | Status | Evidence |
|---|---|---|
| Request validation | Demonstrated | [Command and query validation](tests/Strata.UnitTests/Dispatch/DispatchTests.cs), [HTTP test fixture](tests/Strata.UnitTests/Dispatch/DispatchHttpTests.cs) |
| Domain invariants | Planned | — |
| Schema validation | Planned | — |
| Standardised error handling | Planned | [Public API conventions](docs/adr/008-public-api-conventions.md) |
| API versioning | Planned | [Public API conventions](docs/adr/008-public-api-conventions.md) |
| OpenAPI contracts | Planned | [Public API conventions](docs/adr/008-public-api-conventions.md) |
| Asynchronous programming | Planned | — |
| Cancellation propagation | Demonstrated | [Dispatch cancellation](tests/Strata.UnitTests/Dispatch/DispatchTests.cs), [server-observed request abort](tests/Strata.UnitTests/Dispatch/DispatchHttpTests.cs) |
| Strongly typed configuration | Planned | — |
| Pagination and filtering | Planned | — |
| Conditional HTTP requests | Planned | [Public API conventions](docs/adr/008-public-api-conventions.md) |
| Idempotency | Planned | — |
| Rate limiting | Planned | — |
| Backwards compatibility | Planned | — |
| Dynamic configuration | Planned | — |

## Data and persistence

| Practice | Status | Evidence |
|---|---|---|
| Relational data modelling | Planned | — |
| Object-relational mapping | Planned | — |
| Database migrations | Planned | — |
| Backwards-compatible database migrations | Planned | — |
| Expand-and-contract migrations | Planned | — |
| Transaction management | Planned | — |
| Optimistic concurrency | Planned | — |
| Immutable revisions | Planned | — |
| Audit trails | Planned | — |
| Referential integrity | Planned | — |
| Indexing and query optimisation | Planned | — |
| Schema evolution | Planned | — |
| Application-tenant data isolation | Planned | — |
| Tenant data lifecycle management (including retention and deletion) | Planned | — |

## Distributed systems and resilience

| Practice | Status | Evidence |
|---|---|---|
| Eventual consistency | Planned | — |
| Retry policies | Planned | — |
| Exponential backoff and jitter | Planned | — |
| Circuit breaking | Planned | — |
| Cache invalidation | Planned | — |
| Cache eviction | Planned | — |
| Cache-aside | Planned | — |
| Last-known-good configuration | Planned | — |
| Snapshot consistency | Planned | — |
| Graceful degradation | Planned | — |
| Fail-open and fail-closed policies | Planned | — |
| Concurrency management | Planned | — |
| Request coalescing | Planned | — |
| Graceful shutdown | Planned | — |

## Security

| Practice | Status | Evidence |
|---|---|---|
| Secure by design | Planned | — |
| Threat modelling | Planned | — |
| OpenID Connect | Planned | — |
| Machine authentication | Planned | — |
| Policy-based authorisation | Planned | — |
| Role-based access control | Planned | — |
| Least privilege | Planned | — |
| Application-tenant isolation | Planned | — |
| Secrets management | Planned | — |
| Encryption in transit | Planned | — |
| Encryption at rest | Planned | — |
| Credential rotation | Planned | — |
| Audit integrity | Planned | — |
| Dependency vulnerability scanning | Demonstrated | [NuGet audit in CI](.github/workflows/ci.yml) |
| Secret scanning | Demonstrated | [Repository secret scanning and push protection](CONTRIBUTING.md#required-checks-on-main) |
| Static application security testing | Planned | — |
| Dynamic application security testing | Planned | — |
| Software bill of materials | Planned | — |
| Software supply chain security | Planned | — |
| Dependency licence compliance | Planned | [Policy and automated check](docs/dependency-policy.md), [fixture results](docs/dependency-assessment-verification.md) |

## Testing and quality assurance

| Practice | Status | Evidence |
|---|---|---|
| Unit testing | Demonstrated | [Liveness behaviour test](tests/Strata.UnitTests/Operations/LivenessEndpointTests.cs), [test command](CONTRIBUTING.md#format-and-test) |
| Test doubles and mocking | Planned | — |
| Integration testing | Demonstrated | [PostgreSQL transaction test](tests/Strata.IntegrationTests/Persistence/PostgreSqlTransactionTests.cs), [test command](CONTRIBUTING.md#format-and-test) |
| API testing | Planned | — |
| Behaviour-driven acceptance criteria | Planned | — |
| Acceptance testing | Planned | — |
| Contract testing | Planned | — |
| End-to-end testing | Planned | — |
| Architecture testing | Demonstrated | [Assembly and NuGet dependency checks](tests/Strata.UnitTests/Architecture/DependencyBoundaryTests.cs), [test command](CONTRIBUTING.md#format-and-test) |
| Performance testing | Planned | — |
| Microbenchmarking | Planned | — |
| Mutation testing | Planned | — |
| Property-based testing | Planned | — |
| Resilience testing | Planned | — |
| Regression testing | Planned | — |
| Static code analysis | Demonstrated | [Build analysers](Directory.Build.props), [format rules](.editorconfig), [verification commands](CONTRIBUTING.md#format-and-test) |
| Code coverage | Planned | — |
| Accessibility testing | Planned | — |

## DevOps and infrastructure

| Practice | Status | Evidence |
|---|---|---|
| Continuous integration | Demonstrated | [CI workflow](.github/workflows/ci.yml) |
| Continuous delivery | Planned | — |
| Infrastructure as code | Planned | — |
| Containerisation | Planned | — |
| Reproducible development environments | Planned | — |
| Infrastructure validation | Planned | — |
| Infrastructure security scanning | Planned | — |
| Immutable deployment artefacts | Planned | — |
| Semantic versioning | Planned | — |
| Automated releases | Planned | — |
| Package distribution | Planned | — |
| Container distribution | Planned | — |
| Automated dependency management | Planned | — |
| Branch protection | Demonstrated | [Protect main ruleset](https://github.com/AdamRiddick/strata/rules/29195886), [merge policy](CONTRIBUTING.md#required-checks-on-main) |
| Automated quality gates | Demonstrated | [Required check](CONTRIBUTING.md#required-checks-on-main), [CI workflow](.github/workflows/ci.yml), [passing run](https://github.com/AdamRiddick/strata/actions/runs/48613047643), [formatting failure that blocked the PR](https://github.com/AdamRiddick/strata/actions/runs/48612792394) |
| Deployment smoke testing | Planned | — |
| Deployment health gates | Planned | — |
| Rolling deployments | Planned | — |
| Connection draining | Planned | — |
| Zero-downtime deployments | Planned | — |
| Automated availability verification during deployments | Planned | — |
| Deployment rollback | Planned | — |
| Environment isolation | Planned | — |
| Workload identity federation | Planned | — |

## Observability and operations

| Practice | Status | Evidence |
|---|---|---|
| Structured logging | Planned | — |
| Distributed tracing | Planned | — |
| Application metrics | Planned | — |
| Correlation identifiers | Planned | — |
| Tenant-aware observability | Planned | — |
| Health checks | Planned | — |
| Readiness and liveness probes | Planned | — |
| Operational dashboards | Planned | — |
| Service level indicators | Planned | — |
| Service level objectives | Planned | — |
| Operational alerting | Planned | — |
| Backup and restoration | Planned | — |
| Disaster recovery | Planned | — |
| Operational runbooks | Planned | — |
| Incident management | Planned | — |
| Capacity planning | Planned | — |
| Operational cost management | Planned | — |

## SaaS engineering

| Practice | Status | Evidence |
|---|---|---|
| Organisation-level multi-tenancy | Planned | — |
| Organisation onboarding | Planned | — |
| Organisation isolation | Planned | [Organisation boundary](docs/adr/006-modular-monolith-and-vertical-slices.md#decision) |
| Resource quotas | Planned | — |
| Noisy neighbour mitigation | Planned | — |

## Agentic engineering and governance

| Practice | Status | Evidence |
|---|---|---|
| AI-assisted product discovery | Planned | — |
| Agentic software engineering | Planned | — |
| Specification-driven development | Planned | [Workflow decision](docs/adr/001-specification-driven-development.md) |
| Spec Kit with Codex | Demonstrated | [Integration configuration](.specify/integration.json), [workflow verification](docs/spec-kit-verification.md) |
| Engineering constitution | Demonstrated | [Constitution](.specify/memory/constitution.md), [loaded during planning](docs/spec-kit-verification.md) |
| Persistent agent instructions | Demonstrated | [Agent instructions](AGENTS.md), [Codex verification](docs/spec-kit-verification.md) |
| Requirements engineering | Planned | — |
| Requirements traceability | Planned | — |
| Human-in-the-loop governance | Planned | [Independent review and human decisions](CONTRIBUTING.md#independent-review-and-human-decisions), [end-to-end verification](https://github.com/AdamRiddick/strata/issues/23) |
| Independent AI code review | Planned | — |
| Incremental vertical slice delivery | Planned | — |
| Technical debt management | Planned | — |
| Documentation as code | Planned | — |
| Engineering evidence management | Planned | — |
| Dogfooding | Planned | — |

## Design patterns

| Practice | Status | Evidence |
|---|---|---|
| Strategy | Planned | — |
| Adapter | Planned | — |
| Decorator | Planned | — |
| Factory | Planned | — |
| Repository | Planned | — |
| Value object | Planned | — |
| Aggregate | Planned | — |
| Specification | Planned | — |
| Result | Planned | — |
| Unit of work | Planned | — |

## Maintaining this catalogue

Evidence must link directly to relevant ADRs, specifications, source code, tests or operational artefacts.

A practice should only be marked as demonstrated once its implementation and verification are available.

For zero-downtime deployments, link measured results from automated API probes under representative load before, during and after a rollout. Record probe coverage, request failures and latency against thresholds defined before the run. Evidence must show zero deployment-induced request failures or interruptions on the measured paths.

Update the relevant rows as part of the change that supplies the evidence. For a practice marked **Not justified**, link to the decision and its rationale. Add or reassess practices as Strata evolves.
