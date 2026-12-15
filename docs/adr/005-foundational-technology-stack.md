# ADR-005 — Foundational technology stack

## Status

Accepted.

## Context

Strata needs a maintained, portable stack for vertical slices, transactional configuration publication and realistic database tests. The stack must serve both the managed Azure deployment and independent self-hosting under [ADR-003](003-saas-first-deployment.md) and meet the [dependency and licence policy](../dependency-policy.md).

## Decision

Use the following baseline. Versions are the candidates assessed on 10 December 2026. Check current supported patches and the resolved graph again when adopting them in the application.

| Area | Selection and assessment |
| --- | --- |
| Runtime and web | **.NET 10 LTS and ASP.NET Core 10.** Supported baseline for the selected EF Core and Npgsql line with built-in dependency injection and portable hosting. The source projects use MIT; verify the notices in the actual runtime distribution and base image. [.NET support policy](https://dotnet.microsoft.com/en-us/platform/support/policy) · [.NET runtime licence](https://github.com/dotnet/runtime/blob/main/LICENSE.TXT) · [ASP.NET Core licence](https://github.com/dotnet/aspnetcore/blob/main/LICENSE.txt) |
| Feature dispatch | **Use direct calls to feature handlers via built-in DI.** Defer MediatR and a bespoke mediator until a concrete dispatch requirement justifies the complexity. MediatR 12.5.0 declares Apache-2.0. From 13.0.0, the package switched to RPL-1.5 or the vendor’s commercial agreement, including the assessed 15.0.0 release. Pinning 12.5.0 would leave the project on an older release line. Any future adoption needs an exact-version maintenance and licence review for hosted and redistributed uses. [12.5.0 package](https://www.nuget.org/packages/MediatR/12.5.0) · [13.0.0 release](https://github.com/LuckyPennySoftware/MediatR/releases/tag/v13.0.0) · [15.0.0 licence](https://github.com/LuckyPennySoftware/MediatR/blob/v15.0.0/LICENSE.md) |
| Validation | **FluentValidation 12.2.0**, Apache-2.0. Use explicit validators for request and configuration input. Keep domain invariants in the domain model and introduce each validator with the feature that needs it. [Package metadata](https://www.nuget.org/packages/FluentValidation/12.2.0) |
| Persistence | **EF Core 10.0.16** (MIT), **Npgsql EF provider and driver 10.0.4** (PostgreSQL licence), and **PostgreSQL 18** (PostgreSQL licence). EF Core provides mapping and migrations, while PostgreSQL provides transactions and constraints. PostgreSQL 18 is supported upstream and on Azure, so both deployments can use the same major without Azure-specific database features. [EF Core package](https://www.nuget.org/packages/Microsoft.EntityFrameworkCore/10.0.16) · [Provider package](https://www.nuget.org/packages/Npgsql.EntityFrameworkCore.PostgreSQL/10.0.4) · [PostgreSQL licence](https://www.postgresql.org/about/licence/) · [Upstream support](https://www.postgresql.org/support/versioning/) · [Azure support](https://learn.microsoft.com/en-us/azure/postgresql/flexible-server/concepts-version-policy) |
| Testing | **xUnit.net v3** (the `xunit.v3` package at 4.0.4, Apache-2.0) with its built-in **Microsoft Testing Platform v2** runner (MIT), plus **Testcontainers.PostgreSql 4.17.0** (MIT) for integration tests against PostgreSQL 18. Use the same database major as the application. Keep the test libraries out of runtime artefacts. [xUnit runner support](https://xunit.net/docs/getting-started/v3/microsoft-testing-platform) · [PostgreSQL test module](https://www.nuget.org/packages/Testcontainers.PostgreSql/4.17.0) |

## Consequences

The feature dispatch decision is superseded by [ADR-009](009-mediatr-dispatch-and-validation.md). The other selections still apply.

Direct handlers keep the initial slices simple. Add cross-cutting behaviour through framework features when needed. Keep EF Core, its provider and the server on compatible supported releases. Review generated migrations and verify organisation isolation in the architecture and test foundation work. Container-backed tests need a Docker-compatible runtime. The [assessment record](../dependency-assessment-verification.md) distinguishes the verified package graph and smoke tests from application integration and CI enforcement.
