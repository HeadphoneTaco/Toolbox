# Handoff: AjsAgent/foundation-plan

## What the work is for
Planning documents for the Toolbox packages: the Foundation plan (#1, done) and CoreUtils parity (#12), which brings back every remaining CoreUtils feature with its bugs fixed.

## Where it stands
This branch holds the plan pages, pull request copies, the parity issue texts and generator scripts (docs/plans/parity-issues/), the build ledgers (docs/qa/), and, at the owner's request, the daily and handoff notes (docs/5-today/) and the decisions log (docs/6-decisions/). The parity plan is approved with choices A to G. Round 1: #17 (progress bars) merged in #44 and closed after the owner's live check; #15 (utility libraries) merged in #45 (4a82514) and closed (8 CoreUtils bugs fixed; ledger K3 logs the string-helper naming default). #30 is closed as not planned. A progress summary page for the owner's colleague is in docs/progress/toolbox-progress.html, also published as a private Artifact (version 3: feedback questions removed, next step shown as plain text). The owner's local master was last pulled at 944c504; this branch is edited through the worktree .claude/worktrees/plan-docs.

## The next step
Paused at the owner's request (2026-11-27). The colleague has reviewed the progress page and asked about native libraries and the round order; the owner makes the final decision on resuming. Round 1 is merged (#44, #45) and both issues are closed. The owner's round 1 x64 VM check is done: EditMode 191/191 and PlayMode 32/32 in the editor; a "Run in player" PlayMode run failed only the reset-on-Play test, whose editor-only setup cannot run in a player, now issue #47. #47 is fixed in pull request #48 (editor PlayMode 32/32 twice; the player run could not be repeated here). Round 2 starts in a new chat; see handoff-master.md.

## What is unverified
- #15: sound helpers PlayOneShot and StopOneShot have no direct test, and compile warnings could not be listed.
- Whether the x64 and ARM64 SQLite libraries load (#31, round 3) and Unity's title hook shows the details (#39, round 3).

## The issue numbers
Parity parent #12. Done: #15, #17 (closed), #30 (not planned). New: #46 (string helper name clashes, round 2; #39 now waits for it and moved to round 3). In review: #47 (pull request #48). Waiting: #13, #14, #16, #18 to #29, #31 to #43. Foundation #1 to #6, all closed.
