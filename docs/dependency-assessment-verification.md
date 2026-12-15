# Dependency assessment verification

Verified on 10 December 2026 in disposable projects using .NET SDK 10.0.401 and [NuGet License Utility 4.0.19](https://www.nuget.org/packages/nuget-license/4.0.19), an Apache-2.0 tool for local checks and planned CI enforcement. The assessed versions are listed in [ADR-005](adr/005-foundational-technology-stack.md).

| Check | Observed result |
| --- | --- |
| Runtime and test tooling | An empty ASP.NET Core project built. Two xUnit tests passed under Microsoft Testing Platform 2.5.3. They exercised FluentValidation rules, verified the EF Core PostgreSQL provider loaded, and confirmed the Testcontainers PostgreSQL module was present. |
| Accepted licence set | Locked restore and the [policy check](dependency-policy.md#check-automatically) succeeded. The licence report matched the resolved graph of 5 direct and 40 transitive NuGet packages. The report contained 33 MIT, 10 Apache-2.0 and 2 PostgreSQL entries. |
| Fresh reports and failure handling | Two successful runs produced separate directories with complete reports. A forced locked-restore failure stopped before creating a report directory. A failing scan exited without printing a successful report location. The check rejected an empty allowlist and simulated scanner successes with reported errors or a missing runtime-specific package. |
| Disallowed transitive licence | Removing `PostgreSQL` from a temporary allowlist made the scanner fail and report both the direct EF provider and the transitive Npgsql driver. |
| Missing licence metadata | A synthetic package with no declared licence made the scanner fail with a missing licence error. |
| MediatR terms | Checked the packaged Apache-2.0 declaration in 12.5.0 and the licence files shipped in 13.0.0 and 15.0.0. See [ADR-005](adr/005-foundational-technology-stack.md#decision) for the selection. |
| Live PostgreSQL | Two smoke tests passed on Colima. One connected from macOS to the running PostgreSQL 18.7 container and the other provisioned a separate `postgres:18` instance through Testcontainers. Both used EF Core and Npgsql to query a temporary table, roll back an insert and confirm the row was gone. |

These checks cover the assessed fixture graph and live database connectivity. Application integration tests are tracked in [#15](https://github.com/AdamRiddick/strata/issues/15). The [required CI check](../CONTRIBUTING.md#required-checks-on-main) verifies the repository's current NuGet graph. Check distribution images and notices at adoption.

## Dispatch and validation candidate

On 15 December 2026, a disposable `net10.0` project on SDK 10.0.405 restored exact references to [MediatR 12.5.0](https://www.nuget.org/packages/MediatR/12.5.0) and [FluentValidation 12.2.0](https://www.nuget.org/packages/FluentValidation/12.2.0) from NuGet.org. The lock file also resolved MediatR.Contracts 2.0.1 and Microsoft.Extensions.DependencyInjection.Abstractions 8.0.0. Exact package manifests declared Apache-2.0 for the first three packages and MIT for the DI abstractions.

Locked restore with `NuGetAuditMode=all` and warnings as errors passed, as did the [licence check](dependency-policy.md#check-automatically). NuGet.org reported no known vulnerabilities in that four-package graph.

## Dispatch and validation adoption

The [adapter lock file](../src/Strata.Dispatch.MediatR/packages.lock.json) resolves the same four packages. The [ASP.NET Core host lock file](../src/Strata.Api/packages.lock.json) resolves the three Apache-2.0 packages and uses the framework's DI abstractions. The locked solution restore with NuGet Audit and warnings as errors passed, and the licence check passed for all six projects. The [implementation PR](https://github.com/AdamRiddick/strata/pull/39) records the verification runs.
