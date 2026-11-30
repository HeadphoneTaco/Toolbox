# Handoff: AjsAgent/parity-23-listeners

## What the work is for
CoreUtils parity (parent #12), round 3: rebuild the event and variable listener components (#23) in com.toolbox.core.

## Where it stands
Built by a builder in worktree .claude/worktrees/agent-a8fcb1c8771baa356 (now detached, branch released). Commit 9bb69f2f: 15 components in Runtime/Listeners, the TriggerSound inspector in UI Toolkit in Editor/Listeners, 27 PlayMode tests (Tests/Runtime/Listeners/ListenerTests.cs) and 1 EditMode test. No shared files touched. I read the four result files myself; each names the builder's worktree: EditMode total 536, passed 535, skipped 1, twice; PlayMode 151 of 151, twice; 0 `error CS` lines. The builder's worktree also holds 4 ProjectSettings files Unity rewrote during the runs; they are not part of the work.

I read the draft against docs/plans/round3-builder-rules.md and checked three expected results against the code: the warning text `TriggerSound has no clip to play.` (TriggerSound.cs:153), the cube hidden at Play start (EnableOnBool applies the value in Awake), and the Test button shown only in Play mode. I changed two wordings to match #80's checks: step 1a now says "File > New Scene, pick the Basic template, and click Create", and clean-up now discards the scene with Don't Save and then deletes the two check files. Pushed; pull request #81 opened (MERGEABLE, no CI checks, first line "Refs #23 (part of #12)", no footer). #23 labelled needs review.

## The next step
The owner's manual check of #81. Ask the owner about one design choice: most listeners subscribe from Awake to OnDestroy instead of OnEnable to OnDisable, so a hidden object still hears the event that shows it again. Before the check: merge origin/master into the branch if master moved, then run EditMode and PlayMode twice. After the merge: close #23 with the AjsAgent completed this label and an evidence comment, and ask about removing the builder worktree.

## What is unverified
- The manual-check steps in an open editor.
- The TriggerSound Test button click in Play mode, real audio output, real physics triggers for SendGameEventOnEnter, and OnGameEventSetAnimator on a real controller.

## The issue numbers
Parity parent #12. This branch: #23 via pull request #81. Also in review: #24 (#82).
