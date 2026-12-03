# Project state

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

All open: #64, #65, #66, #67, #68 to #74, and the parent #12. #66 has a full list of 18 compile
warnings in its comments.

## Outside the roadmap's count

- #86 (show the scene name and the build target in the editor title) is a new feature asked for on 2026-12-01, beyond CoreUtils parity. It is not one of the 50 counted issues.
- #88 (test every feature in the native Windows ARM64 Unity editor) waits for a date the owner picks, after the final assignments due in a few weeks from 2026-12-03. It needs the ARM64 Unity Hub and editor installed. It is not one of the 50 counted issues.

## The one thing that is not what it looks like

**Round 2 reads as finished, and it is merged, tested twice and VM-checked. But its manual checks were
run during review, on the ARM64 machine, in the development project rather than a clean one.** Shortcut clashes were never checked in a clean
project, and several things are listed as unverified: a real `.cs` import through the asset change hub
(#13), a real application quit (#19), and the sound helpers `PlayOneShot` and `StopOneShot` (#15).
#65 exists to close that gap, and it stays open until the very end.

## Cross-cutting issues that belong to no milestone

- Compile warnings still appear on every recompile, all in older files: CS8604 in `Packages/com.toolbox.core/Editor/AssetBuckets/AssetBucketWatcher.cs(282,73)` and several in older test files (InspectorTestBase, CollectionUtilsTests, UnityUtilsTests). Issue #66 tracks Console warnings.

- **Whether `AppTracker` exists in a real game.** No package code creates it, so the quit flag may not
  turn on during a player quit. Not checked; see
  [singletons and app lifecycle](../4-systems/singletons-and-lifecycle.md).
- **Installation.** The `README.md` install section is empty, and there is no issue for it
  (milestone 7).
- **Manual-check formatting** for the early pull requests #8, #11 and #49 to #57 was being rewritten
  to the owner's later format. The master handoff lists it as unfinished.
