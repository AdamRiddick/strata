# ADR-009 — MediatR dispatch and validation

## Status

Proposed. On acceptance, supersedes the feature dispatch decision in [ADR-005](005-foundational-technology-stack.md#decision).

## Context

Direct handler calls kept the initial slices simple. [#36](https://github.com/AdamRiddick/strata/issues/36) needs one way to validate feature requests before dispatching them to handlers, including for callers outside HTTP. An established pipeline avoids repeating that ordering in each slice or maintaining a bespoke mediator.

## Decision

- Pin [MediatR 12.5.0](https://www.nuget.org/packages/MediatR/12.5.0) under Apache-2.0 and retain [FluentValidation 12.2.0](https://www.nuget.org/packages/FluentValidation/12.2.0) from ADR-005. Keep command, query, request-handler and dispatcher contracts small and Strata-owned. Confine MediatR package references, request bridging, handler registration and its pipeline behaviour to the adapter and composition boundary. Only the adapter uses `ISender`. Endpoints, feature requests, handlers, validators and domain logic use no MediatR types. Preserve the module and organisation isolation rules in [ADR-006](006-modular-monolith-and-vertical-slices.md).
- Resolve and run applicable FluentValidation validators against the feature request in a reusable pre-handler behaviour. Use asynchronous validation and pass the caller's cancellation token through dispatch, validation and handling. Validation failures skip the handler and return transport-neutral errors. HTTP endpoints map these to a consistent 400 Problem Details response under [ADR-008](008-public-api-conventions.md), without exposing submitted values. Domain invariants remain enforced independently.
- Verify the boundary with architecture tests. Demonstrate valid dispatch, invalid requests stopping before the handler, cancellation and HTTP error mapping through the adapter. Extend an approved slice when available and use test fixtures for verification. Define contract names and adapter mechanics in the implementation plan.

## Consequences

Direct dispatch with explicit validation has fewer dependencies but leaves callers responsible for invoking validation. HTTP filters cover HTTP alone. MediatR provides the reusable pipeline at the cost of an adapter and registration. The proposal explicitly accepts the risk of delayed or unavailable fixes on the 12.5 release line, subject to the review and replacement criteria below and human approval. Strata-owned contracts make direct dispatch or another library viable later by changing the adapter, pipeline and registration while preserving feature code.

The [candidate package assessment](../dependency-assessment-verification.md#dispatch-and-validation-candidate) covers a disposable restore. Recheck the actual locked graph at adoption and preserve applicable Apache-2.0 and MIT licence and notice material in self-hosted distributions. Review licence, support and security quarterly and before changing versions or distribution scope under the [dependency and licence policy](../dependency-policy.md). Reassess or replace the adapter if a security fix is unavailable on the pinned line, supported .NET versions become incompatible, or maintenance costs outweigh the pipeline benefit. From [13.0.0](https://github.com/LuckyPennySoftware/MediatR/releases/tag/v13.0.0), MediatR moved to reciprocal or commercial terms. Keep upgrades explicit. A commercial agreement for managed SaaS requires a separate assessment of source redistribution and independent self-hosting rights before adoption.
