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
**Acceptance:** each issue closed with evidence. #65's full re-run was dropped by the owner on 2026-12-12 (Decisions.md).

## Milestone 7: Release 1.0 (owner approved 2026-12-11, with OpenUPM added)

Release 1.0 means someone outside this repository can install both packages into an empty Unity 6000.3
project from the README, by Git or from OpenUPM, and everything they get has passed its checks. The
owner approved this list on 2026-12-11 and added OpenUPM (Decisions.md, 2026-12-11).

**Contains:**
1. Done 2026-12-11 (merged as cd8f6e9b). Installable from the README: pull request #130 (issue #129, branch `AjsAgent/feat-install-instructions`)
   (Core declares its Input System and Unity UI dependencies; the tests move out of both packages into
   the unpublished `Packages/com.toolbox.tests`, owner's decision 2026-12-11; README install steps). Measured 2026-12-11: master installed from its git URL into an empty
   6000.3.15f1 project fails with 147 compile errors; the branch installs with 0.
2. The open findings from #88's checks: #105 (done, #133), #106 (done, #134), #117 (done, #128), #118, #119 (done, #132), #120 (done, #131), and the wiki pages #116. Added 2026-12-12 with the owner's yes: #135 (Asset Resaver saves an open scene after Don't Save), found in #132.
3. Closed 2026-12-12 by the owner's decision: #65 (every manual check re-run in a clean project, with the shortcut table). The owner ran the manual checks on every pull request for the past two weeks; the clean-project shortcut table was not done (Decisions.md, 2026-12-12).
4. Release mechanics: both `package.json` files at 1.0.0 (Tools' dependency on Core raised to match),
   `CHANGELOG.md`'s Unreleased section renamed 1.0.0, a `v1.0.0` Git tag and a GitHub release, and the
   README's `#v1.0.0` pin example.
5. Published on OpenUPM: both packages (`com.toolbox.core` and `com.toolbox.tools`) listed on
   openupm.com from the `v1.0.0` tag, and the README's OpenUPM option written with the exact
   `openupm add` command and the scoped-registry lines for `manifest.json`. Submitting the packages
   to OpenUPM is the owner's step, because it is done under the owner's name; the README part is built
   here. How OpenUPM takes submissions today is checked on its site when this item starts, not assumed.
6. The parity parent #12 closes.

**Acceptance:** every item above closed with evidence, and a final install of the `v1.0.0` tag into an
empty project compiles with 0 errors and 0 warnings, and so does an install of both packages from
OpenUPM's registry.
