# Contributing to Strata

The [constitution](.specify/memory/constitution.md) sets mandatory principles. [Open issues and milestones](https://github.com/AdamRiddick/strata/issues/1) track delivery. [ADR-001](docs/adr/001-specification-driven-development.md) records the rationale for Spec Kit and living specifications.

## Build and smoke test

Use a current patched .NET 10 SDK in the feature band selected by [global.json](global.json). The [architecture ADR](docs/adr/006-modular-monolith-and-vertical-slices.md) shows the project and deployment boundaries.

```sh
dotnet restore Strata.slnx --locked-mode -p:Configuration=Release
dotnet build Strata.slnx --no-restore --configuration Release
dotnet run --project src/Strata.Api --no-build --configuration Release --urls http://127.0.0.1:5080
```

In a second terminal run `curl -fsS http://127.0.0.1:5080/health/live`. It should return `Healthy`. Liveness checks only whether the process serves HTTP.

## Format and test

Use [.editorconfig](.editorconfig) for formatting. [Directory.Build.props](Directory.Build.props) enables the SDK analysers and treats warnings as build errors. After the locked Release restore and build, run the formatting check and test suite.

```sh
dotnet format Strata.slnx --verify-no-changes --no-restore
dotnet test --solution Strata.slnx --no-build --configuration Release
```

Keep unit tests grouped by feature and put dependency checks in the unit project's `Architecture` folder. Test observable behaviour and name each test for the outcome it verifies. Run the unit and architecture tests on their own with `dotnet test --project tests/Strata.UnitTests/Strata.UnitTests.csproj --no-build --configuration Release`.

Integration tests start disposable PostgreSQL 18 containers on available ports. Start a Docker-compatible engine and confirm that `docker info` reaches it before running the full suite.

## Required checks on main

The [Protect main ruleset](https://github.com/AdamRiddick/strata/rules/29195886) requires the branch to be up to date and the **Strata quality** check to pass in GitHub Actions. It requires a pull request, resolved review threads and linear history, with no bypass actors. The [CI workflow](.github/workflows/ci.yml) audits direct and transitive NuGet dependencies, checks formatting, builds with analysers, runs the full test suite and checks licences. It uploads the logs and licence reports as `strata-verification`. Repository secret scanning and push protection also run through GitHub's native controls.

Record the [implementation review and human approval](#independent-review-and-human-decisions) on the pull request before merging. GitHub's approval count is zero because the repository has a single maintainer with write access and GitHub excludes the pull request author from required approvals. Auto-merge is disabled. The maintainer controls the merge after reviewing the evidence and satisfying the ruleset.

## Spec Kit setup

Install [uv](https://docs.astral.sh/uv/getting-started/installation/), Python 3.11 or later, Git and the [Codex CLI](https://github.com/openai/codex). Use Bash for the checked-in scripts.

```sh
uv tool install specify-cli --from git+https://github.com/github/spec-kit.git@v1.5.0
specify version
specify integration status
```

If `specify` is outside your PATH, run `uv tool update-shell` and open a new shell. A clone already contains the official Codex skills and shared files under their upstream [MIT licence](.specify/LICENSE.spec-kit). Start Codex at the repository root and invoke the `$speckit-…` skills individually so the approval and review steps stay explicit. For first-time bootstrapping only, the original command was `specify init --here --force --non-interactive --integration codex --script sh`. For upgrades, use the [upstream upgrade process](https://github.github.com/spec-kit/upgrade.html) and review the generated changes.

## Engineering lifecycle

| Stage | Required work |
| --- | --- |
| Discover → Refine | A human owns priorities and milestones. Agents can research needs, propose stories, identify risks and refine acceptance criteria. Capture the outcome and constraints in a [capability issue](#capability-issues-and-specifications). |
| Specify → Review → Approve | For a new capability, use `$speckit-specify` to create `spec.md`. For an existing capability, update its living specification in place. Include user stories and verifiable acceptance scenarios. Have an independent agent review the contract against the issue and affected behaviour. Present the findings and corrections and record the human decision to proceed before planning. |
| Plan → Review → Approve | Use `$speckit-plan` to develop `plan.md` and any necessary design artefacts. Identify tests, security and organisation isolation risks, deployment and rollback requirements, and significant decisions. Have an independent agent review these against the approved specification and applicable ADRs, including testability and delivery risks. Present the findings and corrections and record human approval of the design and any new or amended ADRs before deriving tasks or implementing. |
| Tasks → Implement | Use `$speckit-tasks` to derive `tasks.md` from the approved scope. Check for contradictions across the artefacts. A single agent implements the increment with `$speckit-implement` or normal repository tools, including appropriate tests and documentation. Escalate changes to approved intent or design for renewed approval. |
| Verify → Review → Approve | Run applicable automated tests and checks and record the commands, results and gaps in the pull request. Have an independent agent review the diff against the issue's acceptance criteria, approved specification and design, constitution and verification evidence. Present the findings, corrections and verification results and record the human decision to proceed before merging. |
| Merge → Deploy → Observe | A human merges through the pull request after approval and passing required checks. Use the approved delivery path, verify rollout health and rollback readiness, and observe service behaviour against the release criteria. Record results and follow up on regressions. |

`$speckit-clarify`, `$speckit-checklist`, `$speckit-analyze` and `$speckit-converge` are optional aids for clarifying requirements and checking consistency or completeness.

### Independent review and human decisions

At each review stage, use an agent session separate from the authoring or implementation session. The reviewer validates the artefacts against applicable requirements, standards and evidence and leaves the artefacts untouched. Report prioritised, actionable findings with references to the affected artefacts, any verification limits and a recommendation to proceed or revise.

The author addresses findings, sends materially changed artefacts for independent re-review and reruns affected checks. Record findings, their resolution and the human decision in the linked issue or pull request. The human can rely on the agent's validation, request changes or explicitly accept residual risk, including when the reviewer recommends revision. Record the rationale for accepting material findings. The human owns the approval decision. Automated checks, security requirements and repository protections remain mandatory.

## Capability issues and specifications

Use the [Capability issue template](.github/ISSUE_TEMPLATE/capability.md) for one independently deliverable outcome. Give the issue a descriptive title without milestone prefixes or additional numbering, and assign it to the appropriate native GitHub milestone.

After discovery and refinement, provide the issue and any linked specification to Spec Kit in Codex. Keep the issue focused on the objective, expected outcome and constraints. The capability spec holds detailed user stories and acceptance criteria. Keep the technical plan and implementation tasks in the corresponding Spec Kit artefacts.

For a new capability, start a fresh Codex session with `SPECIFY_FEATURE_DIRECTORY` unset (`env -u SPECIFY_FEATURE_DIRECTORY codex` in Bash). Let `$speckit-specify` choose a new directory. It seeds `spec.md` from the template and can overwrite an existing spec if pointed at its directory.

For an existing capability, edit the affected stories, requirements and acceptance scenarios in its `spec.md`. Set `feature_directory` in the checkout-local `.specify/feature.json`, or launch Codex with `SPECIFY_FEATURE_DIRECTORY=specs/001-example codex` using the actual path. The environment variable overrides the saved pointer, and switching Git branches leaves both settings in place. Before planning, generating tasks or implementing, run `.specify/scripts/bash/check-prerequisites.sh --paths-only` in the session and confirm `FEATURE_DIR` matches the approved capability.

Link each originating GitHub issue from `spec.md`. Once the spec exists, link back to it in the issue’s **Specification** section. For a new spec, link to the draft during review and update the issue to point to the spec on `main` after merge.

Keep the current plan and task list alongside the capability spec. Update or regenerate them for the approved increment and check them against the revised specification. Earlier versions remain in Git. Core Spec Kit reports inconsistencies but leaves reconciliation to the contributor. See [upstream guidance on evolving specs](https://github.github.com/spec-kit/how-to/evolving-specs.html).

## Branches, decisions and evidence

- Start a short-lived branch from current `main` for a bounded change. Use a descriptive branch name such as `docs/spec-kit-foundation`. Open a pull request against `main` that links the issues, approved artefacts and verification results. Preserve approvals and review findings in GitHub.
- Reference partial work with `Refs #123`. For each issue the PR completes, use `Closes #123` in the description. The human approver verifies the issue’s acceptance criteria and required checks before merging into `main`, which closes the linked issue.
- Write significant decisions in `docs/adr/` with status, context, decision and consequences. Check existing files and reserved IDs in the backlog. Use **Proposed** until a human approves, then **Accepted**. Link superseding decisions and keep earlier records.
- Follow the [dependency and licence policy](docs/dependency-policy.md) when adding or upgrading dependencies. Review changes for cross-organisation access, unsafe configuration handling and other risks applicable to the change. Add appropriate unit, integration or acceptance tests and include regression tests for defects where feasible.
- Update [EVIDENCE.md](EVIDENCE.md#maintaining-this-catalogue) when there is new evidence. Link the implementation and verification and use the catalogue's status definitions.

## Defects and failed checks

Log defects with expected behaviour, actual behaviour and reproduction evidence. If the approved contract still holds, fix the defect and verify the affected behaviour. If intent or significant design changes, return to the relevant approval step. Escalate conflicting requirements, security concerns or scope changes to a maintainer. Use a private reporting channel for sensitive details.

When a [required check](#required-checks-on-main) fails, use the workflow logs and artefacts to diagnose it, correct the cause and rerun the check before merging. Automated deployment is planned in [#20](https://github.com/AdamRiddick/strata/issues/20). If a rollout fails, stop progression, follow the approved recovery or rollback plan, verify service health and record the incident. Escalate failures you cannot resolve within scope.
