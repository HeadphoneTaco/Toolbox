# Roadmap

The goal (decided 2026-11-27, "Goal is full CoreUtils parity" in Decisions.md) is to bring every
CoreUtils feature back in two Unity 6000.3 packages, `com.toolbox.core` and `com.toolbox.tools`.
Each feature should work as it did in CoreUtils, with its known bugs fixed and in the house code style.

**What 0 to 100% means.** The percentage is the share of planned GitHub issues that are closed with
their acceptance checked. Each issue counts once, parent issues included. 50 issues are planned:
6 in milestone 1, 32 across the four parity rounds (milestones 2 to 5; #30 was dropped as not planned
and is not counted), and 12 in milestone 6. Milestone 7 has no issues yet, so it is not in the count;
it says so below.

**Every issue's acceptance**, unless its milestone adds more: it behaves like the CoreUtils original;
the package's EditMode and PlayMode tests pass twice in Unity 6000.3.15f1; the owner's manual check in
the pull request passes; and the owner merges the pull request.

## Milestone 1: Foundation (6 issues, #1 to #6)

The two package skeletons, the asset change hub, game events and variables, the shared editor
helpers, and the async wait helpers that replace `Delay`.

**Contains:** #1 (parent), #2, #3, #4, #5, #6.
**Acceptance:** each step's pull request is merged with tests passing twice, and the plan is recorded
as complete ("Foundation plan complete", 2026-11-27, Decisions.md).

## Milestone 2: Parity round 1 (3 issues)

The pieces with no dependencies: the utility and extension libraries and the progress bars. The
reset-on-Play test fix was added during the round.

**Contains:** #15, #17, #47.
**Acceptance:** the shared acceptance above, for each issue.

## Milestone 3: Parity round 2 (16 issues)

Everything that needs only round 1: import events, value text, inspector attributes, searchable popup,
Singleton, animator helpers and the editor tools (Asset Dragnet, Transcribe Components, Bookmarks,
Replace Prefab, scene commands, Screenshot, Asset Resaver, Lighting copy and paste, Delete Empty
Folders, string helper renames).

**Contains:** #13, #14, #16, #18, #19, #29, #32, #33, #35, #36, #37, #38, #40, #41, #42, #46.
**Acceptance:** the shared acceptance for each issue, plus the owner's x64 VM check at the end of the
round (section 4 of `docs/plans/parity-build-plan.html`).

## Milestone 4: Parity round 3 (11 issues)

The pieces that also need round 2: Asset Buckets, the listener components, the input components on
the new Input System, the UI bindings, the state machine, motion and visual effects, lifecycle and
scene components, Asset Usages, Find Missing Scripts, the editor title changer and Create C# Editor
Script.

**Contains:** #20, #23, #24, #25, #26, #27, #28, #31, #34, #39, #43.
**Acceptance:** the shared acceptance for each issue. #31 also needs the ARM64 and x64 SQLite libraries
to load, with the ARM64 file and its source confirmed by the owner first (plan choice B). Whether
round 3 ends with an x64 VM check as round 2 did is not recorded.

## Milestone 5: Parity round 4 (2 issues)

The pieces that need Asset Buckets: saving game variables, and the option stack with the variable
initializer.

**Contains:** #21, #22.
**Acceptance:** the shared acceptance for each issue.

## Milestone 6: Follow-ups and final re-check (12 issues)

The fixes and wording changes found during the owner's checks, and a full re-run of every manual check
once the rebuild is complete.

**Contains:** #64 (drag a folder onto the screenshot Save Folder field), #65 (re-run every manual check,
with shortcuts checked in a clean project), #66 (Console warnings), #67 (scene names in the lighting
menu items), #68 to #74 (menu wording), and the parity parent #12, which closes last.
**Acceptance:** each issue closed with evidence, and #65's full re-run passes in a clean project.

## Milestone 7: Installable release (no issues yet)

The top-level `README.md` lists four ways to install the packages (OpenUPM, the Package Manager window,
editing `manifest.json`, copying the folder), all marked "UNDER CONSTRUCTION".

**Contains:** TODO. No issue exists, and what this milestone needs has not been decided.
**Acceptance:** TODO, for the same reason.
