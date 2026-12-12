# Project state

## Update, 2026-12-11: how close Release 1.0 is

Measured from GitHub's issue list and `master` at `82c5064f`.

| Milestone | Closed | Status |
|---|---|---|
| 1. Foundation | 6 of 6 | Done |
| 2 to 5. Parity rounds 1 to 4 | 34 of 34 (GitHub milestones: 3, 16, 13, 2) | Done, checked on the ARM64 PC and the x64 VM (#88, closed 2026-12-07) |
| 6. Follow-ups and final re-check | 11 of 12 | #64 to #74 closed (#65 closed 2026-12-12 by the owner's decision, without the clean-project re-run); the parent #12 open |
| 7. Release 1.0 | list approved by the owner 2026-12-11, OpenUPM added | Install fix merged (#130, cd8f6e9b); #120 done (#131, 1f73a27c); #119 done (#132, 61d75920); #105 done (#133, 7b8b158f); #106 done (#134, b410c13e); #135 done (#136, f453cffd); release mechanics #137: pull request #138 merged (a96213b4), packages at 1.0.0; the v1.0.0 tag and GitHub release wait for the owner's go-ahead |

**Every CoreUtils feature is rebuilt and merged.** What stands between master and a 1.0 release:

- **Installing works since #130 (merged 2026-12-11 as cd8f6e9b).** Before it, master installed from
  its git URL into an empty Unity 6000.3.15f1 project failed with 147 compile errors, and the folder
  copy with 4,338. The tests now live in `Packages/com.toolbox.tests`, which is never published.
- **Two open findings (2026-12-12):** #118 (rewritten check posted, waiting for the owner's check on master) and the wiki pages #116, which wait for the owner's read and push. Done: #105 (#133), #106 (#134), #117 (#128), #119 (#132), #120 (#131), #135 (#136).
- **#65 closed 2026-12-12 by the owner:** the manual checks were run on every pull request for two weeks, so no separate full re-run. The clean-project shortcut table was not done.
- **No release exists yet:** both packages are at version 0.1.0, there are no Git tags or GitHub
  releases, and the whole changelog sits under Unreleased.
- **Not on OpenUPM:** publishing there is part of 1.0 (owner, 2026-12-11), from the `v1.0.0` tag.

The 2026-12-03 measurement below is kept for its history.

## 2026-12-03

Measured on 2026-12-03 against [the roadmap](../2-roadmap/Roadmap.md), from GitHub's issue list and
`master` at `b7121077`.

**Headline: 72%.** 36 of the 50 planned issues are closed with their acceptance checked.

| Milestone | Closed | Status |
|---|---|---|
| 1. Foundation | 6 of 6 | Done |
| 2. Parity round 1 | 3 of 3 | Done |
| 3. Parity round 2 | 16 of 16 | Done, x64 VM check passed 2026-11-29 |
| 4. Parity round 3 | 11 of 11 | Done; x64 VM check passed 2026-12-03 after fixes #89 and #91 (docs/plans/round3-vm-check.md) |
| 5. Parity round 4 | 0 of 2 | Not started; unblocked (Asset Buckets and round 3 are done) |
| 6. Follow-ups and final re-check | 0 of 12 | Not started |
| 7. Installable release | not counted | Not defined |

## Milestone 4: Parity round 3

- **Built and merged:** #20 Asset Buckets (#78), #23 listener components (#81), #24 input components
  on the new Input System (#82), #25 UI bindings (#80), #26 state machine (#83), #27 motion and visual effects (#84), #39 editor title changer (#85),
  #28 lifecycle and scene components (#79), #34 Find Missing Scripts (#76), #43 Create C# Editor
  Script (#77), #31 Asset Usages (#87, with SQLite 3.54.1 for x64 and ARM64; Decisions.md).
- **Round 3 is complete** (2026-12-03). The ARM64 SQLite library has never loaded here, because
  the editor is x64 under emulation; issue #88 tracks testing everything in the native ARM64 editor.

## Milestone 5: Parity round 4

#21 (saving game variables) and #22 (option stack and variable initializer) are not started. Their
dependency, Asset Buckets, is merged. Note for #21: bad saved text throws `FormatException`, so the
loader must catch it per variable (see [game variables](../4-systems/game-variables.md)).

## Milestone 6: Follow-ups and final re-check

Superseded by the table at the top: as of 2026-12-12 only the parent #12 is open. #66 has a full list of 18 compile
warnings in its comments.

## Outside the roadmap's count

- #86 (show the scene name and the build target in the editor title) is a new feature asked for on 2026-12-01, beyond CoreUtils parity. It is not one of the 50 counted issues.
- #88 (test every feature in the native Windows ARM64 Unity editor) waits for a date the owner picks, after the final assignments due in a few weeks from 2026-12-03. It needs the ARM64 Unity Hub and editor installed. It is not one of the 50 counted issues.

## The one thing that is not what it looks like

**Round 2 reads as finished, and it is merged, tested twice and VM-checked. But its manual checks were
run during review, on the ARM64 machine, in the development project rather than a clean one.** Shortcut clashes were never checked in a clean
project, and several things are listed as unverified: a real `.cs` import through the asset change hub
(#13), a real application quit (#19), and the sound helpers `PlayOneShot` and `StopOneShot` (#15).
#65 was meant to close that gap; the owner closed it on 2026-12-12 without the clean-project pass, so those items stay unverified.

## Cross-cutting issues that belong to no milestone

- Compile warnings still appear on every recompile, all in older files: CS8604 in `Packages/com.toolbox.core/Editor/AssetBuckets/AssetBucketWatcher.cs(282,73)` and several in older test files (InspectorTestBase, CollectionUtilsTests, UnityUtilsTests). Issue #66 tracks Console warnings.

- **Whether `AppTracker` exists in a real game.** No package code creates it, so the quit flag may not
  turn on during a player quit. Not checked; see
  [singletons and app lifecycle](../4-systems/singletons-and-lifecycle.md).
- **Installation.** The `README.md` install section is empty, and there is no issue for it
  (milestone 7).
- **Manual-check formatting** for the early pull requests #8, #11 and #49 to #57 was being rewritten
  to the owner's later format. The master handoff lists it as unfinished.
