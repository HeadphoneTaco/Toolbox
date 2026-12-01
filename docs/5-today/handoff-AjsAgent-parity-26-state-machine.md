# Handoff: AjsAgent/parity-26-state-machine

## What the work is for
CoreUtils parity (parent #12), round 3: rebuild the state machine (#26) in com.toolbox.core.

## Where it stands
Built by a builder in worktree .claude/worktrees/agent-ac27906cbb4d523a8 (now detached, branch released). Commit c2eb16da: Runtime/StateMachine (State, StateEvents, StateMachine, StateMachineEvents), Runtime/Utils/OnStateChangeEvents.cs, Editor/StateMachine (StateEditor, StateMachineEditor and StateMachineActions, the one-undo-step helper), 13 PlayMode and 9 EditMode tests. No shared files touched. Nine CoreUtils bugs fixed, each with a regression test (double subscription, StateEvents never unsubscribing, the edit-mode first press resetting to the default, and others; see the pull request).

Tests: the builder's own runs each needed a fix (EditMode run 1 had 3 failures, PlayMode run 1 had 1), so I ran each suite once more on c2eb16da. Clean on the final code: EditMode total 545, passed 544, skipped 1, twice (builder's run 2, my run 3); PlayMode 200 of 200, twice (builder's run 2, my run 3). Every result file names the builder's worktree; 0 `error CS` lines in my runs' logs. Result files: C:\Users\micha\AppData\Local\Temp\claude\r26.

I read the draft against the round 3 rules and the code. Step 6 was wrong: Next on the last state does nothing (Run stays active), and Previous with nothing active goes to the first state. Both match CoreUtils exactly, so I fixed the steps, not the code. I also added `git switch master` to the clean-up. Pushed; pull request #83 opened (MERGEABLE). #26 labelled needs review.

## The next step
Done. The owner merged #83 as 2593da6c (2026-12-01); #26 is closed with the AjsAgent completed this label and an evidence comment. The builder worktree was removed with the owner's yes (2026-12-01); the branch AjsAgent/parity-26-state-machine is kept.

## What is unverified
- The manual-check steps in an open editor: the inspector's look and button tints, wrapping at different widths.
- Undo of a button pressed in Play mode restores the active flags but not the machine's remembered current state.
- OnStateChangeEvents inside a real Animator Controller (the tests call its methods directly).

## The issue numbers
Parity parent #12. This branch: #26 via pull request #83, merged and closed. Also in review: #27 (#84).
