# Handoff: AjsAgent/parity-13-import-events

## What the work is for
CoreUtils parity (parent #12): bring every remaining CoreUtils feature back in the two Unity 6 packages, com.toolbox.core and com.toolbox.tools, working as it did, with its known bugs fixed. The Foundation plan (#1) is done.

## Where it stands
The owner switched the main folder to AjsAgent/parity-13-import-events (pull request #51, head cfa5749) to run #51's manual check (script Assets/ManualChecks/Editor/AssetHubLogger.cs, steps 0 to 5). Nothing is committed on this branch from the main folder. After the check, the owner merges #51 and switches back with `git switch master`, then pulls.

## Round 2 overall
Round 1 is merged and closed (#15, #17, #47). Round 2: #49 (#19 Singleton, 0593dda) and #50 (#16 inspector attributes, 8b7ceb3) are merged after the owner's manual checks passed; #16 and #19 are closed. The main folder is on master at 8b7ceb3 and the open editor compiles with 0 errors. Old check scripts sit in _to_delete/ManualChecks-pr49 and -pr50 (untracked, outside Assets).

Open and merging cleanly, waiting for the owner's manual check and merge:
- #51 for #13 import events: EditMode 193/194 twice, PlayMode 32/32 twice. Manual check has one example script (compiled) and steps 0 to 5.
- #52 for #14 game variable values as text: EditMode 214/215 twice, PlayMode 32/32 twice. Manual check has one example script (compiled) and steps 0 to 5. Bad text now throws FormatException; the save system (#21) must catch it per variable.
- #53 for #18 the rest of the searchable popup: EditMode 220/221 twice, PlayMode 32/32 twice. Waiting on the owner: accept the AdvancedDropdown drops (separate popup window, tick rows, current-choice highlight, starting search text, Create from typed text) with a follow-up issue (suggested), or rebuild a custom popup.
- #54 for #29 animator helpers: EditMode 222/223 twice, PlayMode 63/63 twice; manual check has a compiled script and steps from step 0.
- #55 for #32 Asset Dragnet: EditMode 269/270 twice, PlayMode 44/44 twice; 13 manual window checks (menu Tools/Toolbox/Asset Dragnet).
Building (from 8b7ceb3): #33 Transcribe Components on AjsAgent/parity-33-transcribe, #35 Object Bookmarks on AjsAgent/parity-35-bookmarks.

The plan and all planning documents live on branch AjsAgent/foundation-plan, edited through the worktree .claude/worktrees/plan-docs. Commit notes there, not on master.

Working rules learned in this project: keep the main folder on master while builders work; for a manual check, switch it to the pull request's branch (release the branch from its builder worktree first with git switch --detach there) and move other checks' scripts out of Assets. Never commit or merge to master directly; the owner merges pull requests. gh is at "C:\Program Files\GitHub CLI\gh.exe". Builders run tests with the unity CLI on their own worktree path, never C:\GitHub\Toolbox. Each touched test suite passes twice before a pull request. Manual checks include the branch to switch to, the complete script, its file path and the exact Console line to expect (owner's request, 2026-11-27). Builder commits end with "Committed by Edens Agent". `unity recompile C:\GitHub\Toolbox --json` checks the open editor's compile state.

## The next step
Verify the #33 and #35 builders' results when they report. Get the owner's answer on #53's drops (open the follow-up issue if accepted). Then start the next round 2 issues two at a time: #33, #35, #36, #37, #38, #40, #41, #42 and #46. Close each issue after the owner merges its pull request (#51, #52 and #53 first). At the end of round 2 the owner runs the x64 VM check (section 4 of the plan page).

## What is unverified
- A real .cs import through the asset change hub: it reloads code and ends a test run (#13, #51).
- #19: a real application quit and the Application.quitting subscription (the owner's play check with reloading on and off passed).
- #15: the sound helpers PlayOneShot and StopOneShot have no direct test.
- Whether the x64 and ARM64 SQLite libraries load (#31, round 3); confirm the ARM64 file and source with the owner before any download.

## The issue numbers
Parity parent #12. Done: #15, #16, #17, #19, #47; #30 not planned. Round 2 in review: #13 (#51), #14 (#52). Round 2 in review: #18 (#53, drops decision pending). Round 2 in review also: #29 (#54), #32 (#55). Round 2 building: #33, #35. Round 2 to do: #36, #37, #38, #40, #41, #42, #46. Round 3: #20, #23, #24, #25, #26, #27, #28, #31, #34, #39, #43. Round 4: #21, #22. Foundation #1 to #6, all closed.
