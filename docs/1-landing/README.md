# Toolbox: where everything is

Toolbox is a rebuild of the CoreUtils Unity package (MIT, `fantabulous-tech/coreutils`) for
Unity 6000.3. It ships as two packages in `HeadphoneTaco/Toolbox`. Every feature is ported as a
GitHub issue, built on its own `AjsAgent/` branch, checked by the owner by hand and merged by
pull request.

## The moving parts

| Part | Where | What it is |
|---|---|---|
| Core package | `Packages/com.toolbox.core` | Runtime systems (events, variables, buckets, singletons, waits, UI bindings, lifecycle components) and their editor support |
| Tools package | `Packages/com.toolbox.tools` | Editor windows and commands under Tools > Toolbox; depends on Core |
| Tests | `Packages/com.toolbox.tests/Core/{Editor,Runtime}`, `Packages/com.toolbox.tests/Tools/{Editor,Runtime}` | EditMode and PlayMode suites, run twice before every pull request; a development-only package, never published (moved out of the two packages by pull request #130; until it merges, master still has `Packages/*/Tests`) |
| CoreUtils source | `coreutils-COPY/` (untracked, main folder only) | The original being ported, read-only reference |
| Unity project | `Assets/`, `ProjectSettings/` | The host project the packages are developed in |
| Notes and plans | branch `AjsAgent/foundation-plan`, worktree `.claude/worktrees/plan-docs` | Everything under `docs/` |

## The documentation tiers

| Tier | File | Answers |
|---|---|---|
| 1 | [docs/1-landing/README.md](README.md) | What this is and where everything is (this page) |
| 2 | [docs/2-roadmap/Roadmap.md](../2-roadmap/Roadmap.md) | What 0 to 100% means, milestone by milestone |
| 3 | [docs/3-state/ProjectState.md](../3-state/ProjectState.md) | Where it stands now against the roadmap |
| 4 | [docs/4-systems/](../4-systems/README.md) | How each runtime-critical system works |
| 5 | [docs/5-today/Today.md](../5-today/Today.md) | What each session did; `handoff-*.md` per branch |
| 6 | [docs/6-decisions/Decisions.md](../6-decisions/Decisions.md) | Why each decision was made |

## Systems

| System | Owns |
|---|---|
| [Game events](../4-systems/game-events.md) | Signals as assets, and a clean start every Play session |
| [Game variables](../4-systems/game-variables.md) | Shared values, change notices, text conversion |
| [Asset change hub](../4-systems/asset-change-hub.md) | The one feed of editor asset changes |
| [Asset buckets](../4-systems/asset-buckets.md) | Named asset lists that fill themselves from folders |
| [Singletons and app lifecycle](../4-systems/singletons-and-lifecycle.md) | One instance per manager; the quit flag |
| [Wait helpers](../4-systems/wait-helpers.md) | Cancellable waits on `Awaitable` |
| [Toolbox settings](../4-systems/toolbox-settings.md) | Shared and per-machine settings |

## Everything else worth reaching

- **Plans:** `docs/plans/foundation-plan.html`, `docs/plans/parity-build-plan.html` (the four rounds),
  `docs/plans/round3-builder-rules.md` (the rules every round 3 builder follows) and
  `docs/plans/parity-issues/` (the issue texts).
- **The CoreUtils walkthrough:** `docs/coreutils-walkthrough.html`, which describes how each CoreUtils
  system works, with file and line references.
- **Progress and QA records:** `docs/progress/` and `docs/qa/`.
- **The changelog:** `CHANGELOG.md` at the root of this worktree.

## Conventions

- Claims cite `file:line` on `master`; this notes branch has no `Packages/` folder, so open the files
  in the main folder or on GitHub.
- Update the tier that changed. A reversed decision gets a new dated entry in Decisions.md, and the
  old entry's Status line points at it.
- A document that is no longer true moves to `docs/archive/` with a reason; it is never deleted.
- Every rebuilt tool's menu goes under Tools > Toolbox; components keep Unity's default Add Component
  placement.
- Every tier, and `CHANGELOG.md`, is committed on the notes branch `AjsAgent/foundation-plan`
  (owner's decision, 2026-11-30, Decisions.md).
