# Dependency assessment verification

Verified on 10 December 2026 in disposable projects using .NET SDK 10.0.401 and NuGet License Utility 4.0.19. The assessed versions are listed in [ADR-005](adr/005-foundational-technology-stack.md).

| Check | Observed result |
| --- | --- |
| Runtime and test tooling | An empty ASP.NET Core project built. Two xUnit tests passed under Microsoft Testing Platform 2.5.3. They exercised FluentValidation rules, verified the EF Core PostgreSQL provider loaded, and confirmed the Testcontainers PostgreSQL module was present. |
| Accepted licence set | Locked restore and the [policy check](dependency-policy.md#check-automatically) succeeded. The licence report matched the resolved graph of 5 direct and 40 transitive NuGet packages. The report contained 33 MIT, 10 Apache-2.0 and 2 PostgreSQL entries. |
| Disallowed transitive licence | Removing `PostgreSQL` from a temporary allowlist made the scanner fail and report both the direct EF provider and the transitive Npgsql driver. |
| Missing licence metadata | A synthetic package with no declared licence made the scanner fail with a missing licence error. |
| MediatR terms | Checked the packaged Apache-2.0 declaration in 12.5.0 and the licence files shipped in 13.0.0 and 15.0.0. See [ADR-005](adr/005-foundational-technology-stack.md#decision) for the selection. |

These checks cover the assessed fixture graph. The Docker engine was unavailable for this run, so a live PostgreSQL test remains for [#15](https://github.com/AdamRiddick/strata/issues/15). Check the actual application graph, distribution images and notices at adoption, and wire the required check into [#16](https://github.com/AdamRiddick/strata/issues/16).
