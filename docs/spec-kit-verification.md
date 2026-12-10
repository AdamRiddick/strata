# Spec Kit verification

Verified Spec Kit v1.5.0 with Codex CLI on macOS on 10 December 2026. Follow the [contributor setup and update workflow](../CONTRIBUTING.md) to repeat the check.

| Check | Result |
| --- | --- |
| Initialise and load the project | The pinned CLI detected Codex. Integration status reported no missing or modified managed files from a fresh copy of the tracked setup. The bundled Bash scripts passed syntax checks. |
| Create a capability | `$speckit-specify` created one disposable catalogue specification with two user stories and acceptance scenarios. |
| Evolve it in place | Added a third story to the same `spec.md` and verified that the original stories survived and no second specification appeared. `$speckit-plan` used the explicit `SPECIFY_FEATURE_DIRECTORY` override and loaded the Strata constitution. `$speckit-tasks` resolved the same capability using the local feature pointer. |
| Load repository instructions | A fresh Codex session identified the escalation and quality-control rules from `AGENTS.md` without reading files on demand. |

The check used disposable documentation only. End-to-end delivery, required CI checks and deployment are tracked separately in [#16](https://github.com/AdamRiddick/strata/issues/16), [#20](https://github.com/AdamRiddick/strata/issues/20) and [#23](https://github.com/AdamRiddick/strata/issues/23).
