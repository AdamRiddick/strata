# Dependency and licence policy

This policy implements [ADR-002](adr/002-licensing-strategy.md) and the proposed controls in [ADR-004](adr/004-dependency-selection-and-licence-compliance.md).

## Select and review

- Prefer existing platform capabilities and maintained dependencies. In the pull request, record the need and alternatives, the source and exact version, the maintenance and patch history, compatibility with the supported stack, and the impact on operations and self-hosting. For an upgrade, review release notes and resolved dependency changes.
- Check the resolved direct and transitive graph, including build and test tooling. Assess licences against the intended use in hosted SaaS and against what Strata redistributes for self-hosting. Include base images and their bundled components in release review. Record the applicable SPDX expression or licence text, evidence from the exact release, and any required attribution, notices or source obligations.
- Use the [licence allowlist](../.config/allowed-dependency-licences.json) for automated NuGet screening. A passing check is evidence about package metadata. The reviewer must still verify applicable obligations and the chosen terms for any dual-licensed component. Unknown, conflicting, reciprocal or commercial terms require explicit review before adoption. Reject dependencies whose obligations Strata or its downstream distributors cannot meet.
- Declare explicit package versions and commit NuGet lock files for build and test entry points. Review lock-file changes and refresh affected dependencies when upstream support or security requirements change.

## Check automatically

Use the pinned [NuGet License Utility](../.config/dotnet-tools.json) and `jq` with the resolved assets from a locked restore. Run the following from the repository root for each project and configuration used to build, test or publish. Use the same restore settings as the corresponding build, including any target framework or runtime identifier that changes package resolution.

```sh
(
  set -eu
  project=path/to/project.csproj
  export Configuration=Release
  jq -e 'type == "array" and length > 0 and all(.[]; type == "string" and length > 0)' \
    .config/allowed-dependency-licences.json >/dev/null
  dotnet tool restore
  dotnet restore "$project" --locked-mode
  assets_file=$(dotnet msbuild "$project" -getProperty:ProjectAssetsFile)
  report_dir=$(mktemp -d "${TMPDIR:-/tmp}/strata-licences.XXXXXXXX")
  jq -e '.targets | select(type == "object" and length > 0)' "$assets_file" \
    > "$report_dir/dependency-graph.json"
  dotnet tool run nuget-license -i "$project" --include-transitive \
    --allowed-license-types .config/allowed-dependency-licences.json \
    --output JsonPretty --file-output "$report_dir/dependency-licences.json"
  jq -e --slurpfile graph "$report_dir/dependency-graph.json" '
    def resolved:
      [$graph[0][] | to_entries[] | select(.value.type == "package")
        | .key | split("/") | [(.[0] | ascii_downcase), .[1]]] | unique;
    def scanned:
      [.[] | [(.PackageId | ascii_downcase), .PackageVersion]] | unique;
    type == "array"
    and all(.[]; ((.ValidationErrors // []) | length == 0) and
      (.License | type == "string" and length > 0))
    and ((resolved - scanned) | length == 0)
  ' "$report_dir/dependency-licences.json" >/dev/null
  printf 'Licence reports: %s\n' "$report_dir"
)
```

The check prints a fresh report directory only after every step succeeds. It rejects errors in the licence report even when the scanner exits successfully and checks coverage for the package IDs and versions in all restored targets, including runtime-specific targets. Keep both reports from each successful run with the PR evidence. [CI issue #16](https://github.com/AdamRiddick/strata/issues/16) will make this check mandatory. A failed restore or scan, missing report or package, unknown licence or unapproved licence blocks the change. Inventory non-NuGet dependencies separately. See the [fixture verification](dependency-assessment-verification.md) for the checks already run.

## Handle exceptions

A maintainer must approve any exception before adoption. Record the package ID and exact version, approved usage and distribution scope, authoritative licence evidence, reason and alternatives, obligations, owner, and expiry or review date in the PR. Link that record from the dependency change and reassess it on version, scope or terms changes.

Correct inaccurate scanner metadata only with authoritative evidence and an exact package/version override. Keep other policy exceptions [out of the default allowlist](../.config/allowed-dependency-licences.json). Before allowing an approved exception through CI, require a check that matches its exact version and scope and rejects expired approvals. Package-wide ignores and suppressed failures cannot satisfy the gate.
