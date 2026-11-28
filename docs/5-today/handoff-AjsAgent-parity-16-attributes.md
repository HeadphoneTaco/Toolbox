# Handoff: AjsAgent/parity-16-attributes

## What the work is for
CoreUtils parity (parent #12): bring every remaining CoreUtils feature back in the two Unity 6 packages, com.toolbox.core and com.toolbox.tools, working as it did, with its known bugs fixed. The Foundation plan (#1) is done.

## Where it stands
The main folder is on AjsAgent/parity-16-attributes (pull request #50, head 645e951) only so the owner can run #50's manual check in the open editor, which compiles with 0 errors there. The owner reached step 6: the list rows and the greyed-out field look right; new rows start with an empty Name (Unity does not run C# field initializers for Inspector-added rows), and step 6 in #50 now says so. Steps 6 (drag) and 7 (narrow Inspector) remain. Nothing is committed on this branch from the main folder. After the check, the owner merges #50 and switches back with `git switch master`, then pulls.

## Round 2 overall
Round 1 is merged and closed (#15, #17, #47). Round 2 started 2026-11-27. #49 (#19 Singleton) merged as 0593dda after the owner's manual check passed; #19 closed. The open round 2 pull requests all merge cleanly and wait for the owner:
- #50 for #16 inspector attributes and editor base helpers: EditMode 217/218 twice, PlayMode 34/34 twice. Its manual check now has four example scripts (compiled in batch and in the open editor) and steps 0 to 7.
- #51 for #13 import events: EditMode 193/194 twice, PlayMode 32/32 twice.
- #52 for #14 game variable values as text: EditMode 214/215 twice (the builder's run, then mine), PlayMode 32/32 twice. Bad text now throws FormatException instead of quietly becoming 0 or false; the save system (#21) must catch it per variable.
- #53 for #18 the rest of the searchable popup: EditMode 220/221 twice, PlayMode 32/32 twice; manual-check scripts compile. Waiting on the owner: accept the drops forced by AdvancedDropdown (separate popup window, tick rows, current-choice highlight, starting search text, Create from typed text) with a follow-up issue (suggested), or rebuild a custom popup.

The plan and all planning documents live on branch AjsAgent/foundation-plan, edited through the worktree .claude/worktrees/plan-docs: the plan page docs/plans/parity-build-plan.html, the issue texts docs/plans/parity-issues/, the ledgers docs/qa/, these notes docs/5-today/ and the decisions log docs/6-decisions/Decisions.md. Commit notes there, not on master.

Working rules learned in this project: keep the main folder on master while builders work; for a manual check, switch it to the pull request's branch (release the branch from its builder worktree first with git switch --detach there). The main folder is on AjsAgent/parity-16-attributes for the #50 check, with the four scripts in Assets/ManualChecks; the #49 scripts were moved to _to_delete/ManualChecks-pr49 (untracked). Never commit or merge to master directly; the owner merges pull requests. gh is at "C:\Program Files\GitHub CLI\gh.exe". Builders run tests with the unity CLI on their own worktree path, never C:\GitHub\Toolbox. Each touched test suite passes twice before a pull request. Manual checks that need a script include the branch to switch to, the complete script, its file path and the exact Console line to expect (owner's request, 2026-11-27). Builder commits end with "Committed by Edens Agent" (the hook refuses Co-Authored-By).

## The next step
Get the owner's answer on #53's drops (open the follow-up issue if accepted), then start the next round 2 issues two at a time: #29, #32, #33, #35, #36, #37, #38, #40, #41, #42 and #46. Close each issue after the owner merges its pull request (#50 to #53 first). At the end of round 2 the owner runs the x64 VM check (section 4 of the plan page).

## What is unverified
- A real .cs import through the asset change hub: it reloads code and ends a test run (#13, #51).
- #19: a real application quit and the Application.quitting subscription (the owner's play check with reloading on and off passed).
- #16: how the drawers and reorderable lists look and behave in a real Inspector (manual checks in #50).
- #15: the sound helpers PlayOneShot and StopOneShot have no direct test.
- Whether the x64 and ARM64 SQLite libraries load (#31, round 3); confirm the ARM64 file and source with the owner before any download.

## The issue numbers
Parity parent #12. Done: #15, #17, #19, #47; #30 not planned. Round 2 in review: #13 (#51), #14 (#52), #16 (#50). Round 2 in review: #18 (#53, drops decision pending). Round 2 to do: #29, #32, #33, #35, #36, #37, #38, #40, #41, #42, #46. Round 3: #20, #23, #24, #25, #26, #27, #28, #31, #34, #39, #43. Round 4: #21, #22. Foundation #1 to #6, all closed.
