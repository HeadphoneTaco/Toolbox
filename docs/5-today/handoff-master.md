# Handoff: master

## What the work is for
CoreUtils parity (parent #12): bring every remaining CoreUtils feature back in the two Unity 6 packages, com.toolbox.core and com.toolbox.tools, working as it did, with its known bugs fixed. The Foundation plan (#1) is done.

## Where it stands
Round 1 of 4 is merged into master (4a82514) and closed: #17 progress bars (PR #44) and #15 helper libraries (PR #45). The owner's round 1 x64 VM check passed in the editor (EditMode 191/191, PlayMode 32/32); a "Run in player" run failed only the reset-on-Play test, fixed by #47 in pull request #48. #30 is closed as not planned.

The plan and all planning documents live on branch AjsAgent/foundation-plan, edited through the worktree .claude/worktrees/plan-docs: the plan page docs/plans/parity-build-plan.html (four rounds, one pull request per issue, owner choices A to G), the issue texts and dependency map docs/plans/parity-issues/ (make_issues.py DEPS), the ledgers docs/qa/, these notes docs/5-today/ and the decisions log docs/6-decisions/Decisions.md. Commit notes there, not on master.

Working rules learned in this project: keep the main folder on master while builders work (the house-rules edit lock follows the main folder's branch; if it closes, the owner types "Continue from: AjsAgent/foundation-plan"; the resulting change to .claude/house-rules-loop.json on master stays uncommitted). Never commit or merge to master directly; the owner merges pull requests and pulls master. gh is at "C:\Program Files\GitHub CLI\gh.exe". Builders run tests with the unity CLI on their own worktree path, never C:\GitHub\Toolbox (the owner's open editor). Each touched test suite passes twice before a pull request; manual checks go in the pull request with exact steps.

## The next step
The owner merges pull request #48 (#47) and pulls master; after that, close #47 and ask the owner to re-run "Run in player" on the x64 VM (expected: the reset test skipped, all else passing). Then round 2 starts in a new chat: 16 issues, two builders at a time, one pull request each. Start with #16 (inspector attributes) and #19 (Singleton), which round 3 depends on; the rest of round 2 is #13, #14, #18, #29, #32, #33, #35, #36, #37, #38, #40, #41, #42 and #46. Close each issue after the owner merges its pull request. At the end of round 2 the owner runs the x64 VM check (steps in section 4 of the plan page).

## What is unverified
- The immediate send for a real .cs import in the asset change hub (tested only through the batcher).
- #15: the sound helpers PlayOneShot and StopOneShot have no direct test.
- Whether the x64 and ARM64 SQLite libraries load (#31, round 3); the ARM64 file and its source must be confirmed with the owner before any download.

## The issue numbers
Parity parent #12. Done: #15, #17; #30 not planned. In review: #47 (pull request #48). Round 2: #13, #14, #16, #18, #19, #29, #32, #33, #35, #36, #37, #38, #40, #41, #42, #46. Round 3: #20, #23, #24, #25, #26, #27, #28, #31, #34, #39, #43. Round 4: #21, #22. Foundation #1 to #6, all closed.
