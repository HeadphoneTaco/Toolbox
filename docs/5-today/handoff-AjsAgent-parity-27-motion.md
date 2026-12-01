# Handoff: AjsAgent/parity-27-motion

## What the work is for
CoreUtils parity (parent #12), round 3: rebuild the motion and visual effect components (#27) in com.toolbox.core.

## Where it stands
Built by a builder in worktree .claude/worktrees/agent-ae977d76c77412d60 (now detached, branch released). The builder first stopped early, thinking a background test run would be cut off at 60 seconds; I sent it back and it finished. Branch head 77de92fa (7 commits, the last adding Play-mode Look At Target tests; the first is titled "untested work in progress"). Runtime/Motion holds 13 components plus an internal MaterialColors helper; Editor/Motion holds the LookAtTarget inspector in UI Toolkit; tests in Tests/Runtime/Motion and Tests/Editor/Motion. No shared files touched.

Bugs fixed from CoreUtils, which I confirmed in the originals: RotateWithTarget's `using UnityEditor` outside the editor guard (broke player builds); PulseMaterial cloning every material through `r.materials` and never destroying them; ColorOffset cloning a material per target every frame; AlwaysOnTop's `new Material` never destroyed and its old Delay wait; unbracketed `&&`/`||` in DistributeChildren's HasChanged. PulseMaterial and ColorOffset now tint through property blocks, so the material asset is never edited.

Tests: the last code fix (abb472a5) came after the builder's second EditMode run, so I ran each suite once more on ddada2bc. Clean on the final code: EditMode total 545, passed 544, skipped 1, twice (builder's helper-compile run, my run e4); PlayMode 203 of 203, twice (builder's run 2, my run p3). Every result file names the builder's worktree; 0 `error CS` lines. Result files: the session scratchpad folder r27.

I checked the draft's expected values against the code: the grid line (-0.50, 0.00, -1.00) to (-0.50, 0.00, 1.00) is right (2 columns, 3 rows used), the look-away angle 0.0 is right, the button label and undo name "Look At Target" match. I fixed the "4 rows" wording, dropped a material count step 2 asked to note but nothing used, reworded clean-up and added `git switch master`. Pushed; pull request #84 opened (MERGEABLE). #27 labelled needs review. The builder's worktree also has an unstaged change to Assets/ManualChecks.meta and 4 ProjectSettings files; none are committed.

## Decisions for the owner (in the draft)
- Settled 2026-12-01: LookAtTarget with an empty target does nothing, as in CoreUtils (owner's choice, Decisions.md). Fallback removed in 06a324b4; EditMode 544/545 twice and PlayMode 203/203 twice on that head; PR body updated.
- DistributeChildren and DistributeChildrenInGrid still move children from OnValidate without an undo record; left as is.
- The RotateRigidbody regression test may not prove its fix.

## The next step
Done. The owner merged #84 as f34966eb (2026-12-01); #27 is closed with the AjsAgent completed this label and an evidence comment. Left: moving the long comment block in Runtime/Motion/ColorOffset.cs (lines 7 to 13) to a docs page, as the plugin's comment hook asked (needs its own branch and pull request). The builder worktree was removed with the owner's yes (2026-12-01); the branch AjsAgent/parity-27-motion is kept.

## What is unverified
- The manual-check steps in an open editor, including the pulse under URP with the Sprites/Default shader the helper uses.
- AlwaysOnTop in a real canvas.

## The issue numbers
Parity parent #12. This branch: #27 via pull request #84, merged and closed. #26 (#83) is merged and closed too.
