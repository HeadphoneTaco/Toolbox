# Handoff: AjsAgent/parity-35-bookmarks

## What the work is for
CoreUtils parity (parent #12): bring every remaining CoreUtils feature back in the two Unity 6 packages, com.toolbox.core and com.toolbox.tools, working as it did, with its known bugs fixed. The Foundation plan (#1) is done.

## Where it stands
The owner switched the main folder to AjsAgent/parity-35-bookmarks (pull request #57, head 5e27222) to run #57's manual check (the steps said "blue box"; Unity's info box is grey with a "!" speech-bubble icon, so steps 1, 3 and 13 were reworded; steps 4, 7 and 12 also wrongly said folders and missing assets show no arrow: folders get an arrow that opens File Explorer and a missing asset's arrow is greyed, as in CoreUtils); it needs no script, and the open editor compiles with 0 errors. Step 7 found the bookmark rows had no tooltip: Unity's displayTooltipWhenElided overwrote it. Fixed in 9438123 (pushed to the #57 branch, pulled into the main folder, editor 0 errors); EditMode after the fix: 250/251 twice, no compile errors; added to the #57 evidence. Reopening the window then logged three DPI warnings (setting displayTooltipWhenElided before the row is on a panel); fixed in ea7d7a6 by setting it on AttachToPanelEvent, pulled into the main folder (editor 0 errors); EditMode after it: 250/251 twice, no compile errors. The owner reopens the window to confirm no warnings. Nothing is committed on this branch from the main folder. After the check, the owner merges #57 and switches back with `git switch master`, then pulls.

## Round 2 overall
Round 1 is merged and closed (#15, #17, #47). Round 2: #49 (#19 Singleton, 0593dda), #50 (#16 inspector attributes, 8b7ceb3), #51 (#13 import events, 93e7d17), #52 (#14 values as text, a922761) #53 (#18 searchable popup, 18d4602) #54 (#29 animator helpers, 77c1dc4) and #56 (#33 Transcribe Components, b8888e5) are merged; #13, #14, #16, #18, #19, #29 and #33 are closed. Master is at b8888e5. The owner switched the main folder to AjsAgent/parity-35-bookmarks for the #57 check (no script needed); the leftover Assets/ManualChecks/TranscribeCheck.cs from #56 compiles there (0 errors). Old check scripts sit in _to_delete/ManualChecks-pr49 to -pr54 (untracked). The owner's folder also has uncommitted deletions of the template's Readme, TutorialInfo and InputSystem_Actions files; they are the owner's and are left alone.

Open and merging cleanly, waiting for the owner's manual check and merge:
- #55 for #32 Asset Dragnet: EditMode 269/270 twice, PlayMode 44/44 twice; 13 manual window checks (menu Tools/Toolbox/Asset Dragnet).
- #57 for #35 Object Bookmarks: EditMode 250/251 twice, PlayMode 44/44 twice; menu Tools/Toolbox/Object Bookmarks; bookmarks stay in EditorPrefs under the CoreUtils keys. AssetChangeHubTests.Create_SendsOneNoticeWithTheFile failed once there on an unrelated Assistant-package log line (possibly flaky).
Owner decided (2026-11-28): every rebuilt tool's menu goes under Tools/Toolbox (Decisions.md). #56 was moved from Tools/CoreUtils (4436f9d); the #36 and #37 builders were told.
Building resumed by the owner (2026-11-28).
- #58 for #36 Replace and Append Prefab Instance: merged master b8888e5 cleanly; EditMode 371/372 twice, PlayMode 63/63 twice; menus moved to Tools/Toolbox (shortcuts kept); no script needed for the check.
Resumed by the owner after a second pause (2026-11-28).
- #59 for #38 Instant Screenshot: EditMode 364/365 twice, PlayMode 63/63 twice (after several failing runs of its own new render-texture test); menu Tools/Toolbox/Instant High-Res Screenshot Window; default size now 2560x1440 instead of screen x4; new saved settings.
- #37 scene editing commands: the builder's commits were refused by the hook (it could not follow the worktree), so I committed and pushed its code and tests (AjsAgent/parity-37-scene-commands at 20dd306). Its runs: Tools EditMode 108/108 twice, Tools PlayMode 1/1 twice, Core EditMode 278/279 twice, Core PlayMode 62/62 twice. PR #60 is open (mergeable, no local paths). Shortcut clashes it found: Ctrl+G, Ctrl+Shift+G, Ctrl+Shift+A (unchanged).
- #61 for #40 Asset Resaver: EditMode 369/370 twice, PlayMode 63/63 twice; menu Tools/Toolbox/Resave Assets...; settings on Project Settings > Toolbox. Dropped (owner to note): the Perforce-only steps (switching VCS mode around the run, p4 reconcile); with git it only checks read-only files.
- #62 for #41 Copy and Paste Lighting Settings: EditMode 363/364 twice, PlayMode 63/63 twice; menus moved from Window/Rendering to Tools/Toolbox; public API with two reflected members (both still exist). Dropped: halo texture and spot cookie (no public API), sun reference (as CoreUtils), baked lighting data reference.
- #63 for #42 Delete Empty Folders: EditMode 363/364 twice, PlayMode 63/63 twice; menu Tools/Toolbox/Delete Empty Folders; no confirmation and no trash, as in CoreUtils; hidden folders are never deleted.
No builders are running. Cleanup (2026-11-28, owner approved): every builder worktree is removed (only .claude/worktrees/plan-docs remains) and the local builder and merged branches are deleted; open pull request branches, master, foundation-plan and coreutils-walkthrough are kept locally, and nothing on GitHub was touched. Drive C went from 7.6 GB to 72.6 GB free. A future builder gets a fresh worktree; to change an open pull request, check its branch out in a new worktree.
#46 (string name clashes) needs the owner's choice of option 1, 2 or 3 before building; asked 2026-11-28, suggestion option 1.

The plan and all planning documents live on branch AjsAgent/foundation-plan, edited through the worktree .claude/worktrees/plan-docs. Commit notes there, not on master.

Working rules learned in this project: keep the main folder on master while builders work; for a manual check, switch it to the pull request's branch (release the branch from its builder worktree first with git switch --detach there) and move other checks' scripts out of Assets. Never commit or merge to master directly; the owner merges pull requests. gh is at "C:\Program Files\GitHub CLI\gh.exe". Builders run tests with the unity CLI on their own worktree path, never C:\GitHub\Toolbox. Each touched test suite passes twice before a pull request. Every rebuilt tool's menu goes under Tools/Toolbox. A Ctrl+Z step says how many presses (Hierarchy selection changes are undo steps too). Manual checks include the branch to switch to, the complete script, its file path and the exact Console line to expect (owner's request, 2026-11-27). Builder commits end with "Committed by Edens Agent". `unity recompile C:\GitHub\Toolbox --json` checks the open editor's compile state.

## The next step
Build #46 once the owner picks an option when they report. Help the owner finish #55, #57, #58, #59, #60, #61, #62 and #63 (set up each manual check, close each issue after its merge). Then the rest of round 2 two at a time: #38, #40, #41, #42 and #46, all with Tools/Toolbox menus. At the end of round 2 the owner runs the x64 VM check (section 4 of the plan page).

## What is unverified
- A real .cs import through the asset change hub: it reloads code and ends a test run (#13).
- #19: a real application quit and the Application.quitting subscription (the owner's play check with reloading on and off passed).
- #15: the sound helpers PlayOneShot and StopOneShot have no direct test.
- Whether the x64 and ARM64 SQLite libraries load (#31, round 3); confirm the ARM64 file and source with the owner before any download.

## The issue numbers
Parity parent #12. Done: #13, #14, #15, #16, #17, #18, #19, #29, #33, #47; #30 not planned. Note for #21: bad saved text now throws FormatException; catch it per variable. Round 2 in review: #32 (#55), #35 (#57), #36 (#58), #38 (#59), #37 (#60), #40 (#61), #41 (#62), #42 (#63). Round 2 waiting on the owner: #46. Round 3: #20, #23, #24, #25, #26, #27, #28, #31, #34, #39, #43. Round 4: #21, #22. Foundation #1 to #6, all closed.
