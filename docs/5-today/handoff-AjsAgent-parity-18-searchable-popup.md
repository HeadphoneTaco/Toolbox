# Handoff: AjsAgent/parity-18-searchable-popup

## What the work is for
CoreUtils parity (parent #12): bring every remaining CoreUtils feature back in the two Unity 6 packages, com.toolbox.core and com.toolbox.tools, working as it did, with its known bugs fixed. The Foundation plan (#1) is done.

## Where it stands
The main folder is on AjsAgent/parity-18-searchable-popup (pull request #53, head 1c75f5b) only so the owner can run #53's manual check. The two check scripts (Assets/ManualChecks/PopupEnumCheck.cs and Assets/ManualChecks/Editor/SearchablePopupCheckWindow.cs) are in place, match the pull request text, and the open editor compiles with 0 errors. The owner's first run failed at step 5 (`bow` could be created although `Weapons/Bow` exists). That matches CoreUtils; the owner chose to keep it (Decisions.md), and step 5 now types `potion` instead. The owner reruns from step 5. Merging #53 accepts its listed drops (separate popup window, tick rows, current-choice highlight, starting search text, Create from typed text). Nothing is committed on this branch from the main folder. After the check, the owner merges #53 and switches back with `git switch master`, then pulls.

## Round 2 overall
Round 1 is merged and closed (#15, #17, #47). Round 2: #49 (#19 Singleton, 0593dda), #50 (#16 inspector attributes, 8b7ceb3) #51 (#13 import events, 93e7d17) and #52 (#14 values as text, a922761) are merged; #13, #14, #16 and #19 are closed. The main folder is on master at a922761, matching GitHub. Old check scripts sit in _to_delete/ManualChecks-pr49 to -pr52 (untracked). The owner's folder also has uncommitted deletions of the template's Readme, TutorialInfo and InputSystem_Actions files; they are the owner's and are left alone.

Open and merging cleanly, waiting for the owner's manual check and merge:
- #53 for #18 the rest of the searchable popup: EditMode 220/221 twice, PlayMode 32/32 twice. Waiting on the owner: accept the AdvancedDropdown drops (separate popup window, tick rows, current-choice highlight, starting search text, Create from typed text) with a follow-up issue (suggested), or rebuild a custom popup.
- #54 for #29 animator helpers: EditMode 222/223 twice, PlayMode 63/63 twice; manual check has a compiled script and steps from step 0.
- #55 for #32 Asset Dragnet: EditMode 269/270 twice, PlayMode 44/44 twice; 13 manual window checks (menu Tools/Toolbox/Asset Dragnet).
- #56 for #33 Transcribe Components: EditMode 249/250 twice, PlayMode 44/44 twice. Menu moved to Tools/Toolbox/Transcribe Components (4436f9d; reran EditMode 249/250 and PlayMode 44/44 twice). Dropped: re-pairing one row by hand (no issue filed yet).
- #57 for #35 Object Bookmarks: EditMode 250/251 twice, PlayMode 44/44 twice; menu Tools/Toolbox/Object Bookmarks; bookmarks stay in EditorPrefs under the CoreUtils keys. AssetChangeHubTests.Create_SendsOneNoticeWithTheFile failed once there on an unrelated Assistant-package log line (possibly flaky).
Owner decided (2026-11-28): every rebuilt tool's menu goes under Tools/Toolbox (Decisions.md). #56 was moved from Tools/CoreUtils (4436f9d); the #36 and #37 builders were told.
PAUSED by the owner (2026-11-28) to finish the open pull requests before running out of usage: the #36 (Replace Prefab) and #37 (scene editing commands) builders were stopped part-way. Their unfinished work is uncommitted in .claude/worktrees/agent-ae829a848fbac541e (#36) and agent-ac10e61b8b6a87fe9 (#37); both issues still say "in progress". Restart them only when the owner says so (they must use Tools/Toolbox menus).

The plan and all planning documents live on branch AjsAgent/foundation-plan, edited through the worktree .claude/worktrees/plan-docs. Commit notes there, not on master.

Working rules learned in this project: keep the main folder on master while builders work; for a manual check, switch it to the pull request's branch (release the branch from its builder worktree first with git switch --detach there) and move other checks' scripts out of Assets. Never commit or merge to master directly; the owner merges pull requests. gh is at "C:\Program Files\GitHub CLI\gh.exe". Builders run tests with the unity CLI on their own worktree path, never C:\GitHub\Toolbox. Each touched test suite passes twice before a pull request. Every rebuilt tool's menu goes under Tools/Toolbox. Manual checks include the branch to switch to, the complete script, its file path and the exact Console line to expect (owner's request, 2026-11-27). Builder commits end with "Committed by Edens Agent". `unity recompile C:\GitHub\Toolbox --json` checks the open editor's compile state.

## The next step
Building is paused. Help the owner finish the open pull requests (#53 to #57) one at a time: set up each manual check, close each issue after its merge. Get the owner's answer on #53's drops (open the follow-up issue if accepted). Then start the next round 2 issues two at a time: #33, #35, #36, #37, #38, #40, #41, #42 and #46. Close each issue after the owner merges its pull request (#51, #52 and #53 first). At the end of round 2 the owner runs the x64 VM check (section 4 of the plan page).

## What is unverified
- A real .cs import through the asset change hub: it reloads code and ends a test run (#13).
- #19: a real application quit and the Application.quitting subscription (the owner's play check with reloading on and off passed).
- #15: the sound helpers PlayOneShot and StopOneShot have no direct test.
- Whether the x64 and ARM64 SQLite libraries load (#31, round 3); confirm the ARM64 file and source with the owner before any download.

## The issue numbers
Parity parent #12. Done: #13, #14, #15, #16, #17, #19, #47; #30 not planned. Note for #21: bad saved text now throws FormatException; catch it per variable. Round 2 in review: #18 (#53, drops decision pending). Round 2 in review also: #29 (#54), #32 (#55), #33 (#56), #35 (#57). Round 2 paused mid-build: #36, #37. Round 2 to do: #38, #40, #41, #42, #46. Round 3: #20, #23, #24, #25, #26, #27, #28, #31, #34, #39, #43. Round 4: #21, #22. Foundation #1 to #6, all closed.
