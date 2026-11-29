# Handoff: AjsAgent/parity-37-scene-commands

## What the work is for
CoreUtils parity (parent #12): bring every remaining CoreUtils feature back in the two Unity 6 packages, com.toolbox.core and com.toolbox.tools, working as it did, with its known bugs fixed. This branch is pull request #60 for #37, the scene editing commands (Group, Ungroup, Zero, Sort Siblings, Apply, Revert, Reset Child Transform Overrides, Select Source Prefab, Really Break Prefab Instance, Save Project Shortcut) under Tools > Toolbox.

## Where it stands
Set up for the owner's manual check. Current master (with #58 and #59) was merged into the branch in .claude/worktrees/check-60 as 9373c13, with no conflicts, and pushed. The whole project then passed twice: EditMode 448/449 (none failed), PlayMode 63/63, no compile errors. The evidence is added to the PR body, which still reports MERGEABLE. The test copy check-60 is detached, so the branch is free for the owner's folder. The owner has switched the main folder to this branch. The owner's check hit the Ctrl+G clash (AI Assistant's Assets/Generate, ShaderGraph Node Group). Owner's choice: Group Selected moved to Ctrl+Alt+Shift+G and Ungroup Selected to Alt+Shift+G (eded237, logged in Decisions.md); the Shortcut Manager in the owner's editor binds each to its command alone. Runs after the change in .claude/worktrees/check-60b: EditMode 448/449 twice, PlayMode 63/63 twice, no compile errors. PR body updated (menu table, shortcut section, steps 3 and 4). Ctrl+Shift+A still clashes with Add Component (step 8 says to use the menu). Also added: step 2d to 2f describe the Pr37Check prefab (checked against the owner's scene), the general undo paragraph is removed at the owner's request. The owner asked for #65: re-run every manual check after the rebuild, with shortcuts checked in a clean project. Test copies check-60 and check-60b were removed with the owner's approval; their result files are in _to_delete/test-results-60. .claude/worktrees/ is now in .git/info/exclude (local only), so Fork stops reporting nested checkouts.

## The next step
The owner switches the main folder to AjsAgent/parity-37-scene-commands and runs #60's manual check from step 1 (the helper script Pr37CheckSetup.cs is in the PR body). After the merge: close #37 with the label and an evidence comment.

## What is unverified
- The manual check has not been run in an open editor yet.
- Whether the three clashing shortcuts work at all from the keyboard in the owner's layout.

## The issue numbers
Parity parent #12. This branch: #37 via pull request #60. Still in review: #40 (#61), #41 (#62), #42 (#63). Waiting on the owner: #46. Select Source Prefab was dropped at the owner's request (0b7e2a6, Decisions.md); Really Break Prefab Instance was dropped too (28b1752, Decisions.md): EditMode 445/446 twice, PlayMode 63/63 twice, editor 0 errors; Save Project Shortcut was dropped as well (839cd25, Decisions.md): EditMode 444/445 twice, PlayMode 63/63 twice, editor 0 errors; the manual steps now end with 10 Reset Child Transform Overrides and 11 Clean up. Test copy .claude/worktrees/check-60c holds these runs; its results are in _to_delete/test-results-60. Follow-ups: #64, #65, #66 (investigate the Console warnings: three nullable warnings in Asset Dragnet, one in PrefabInstanceReplacerTests, and an Account API warning likely from the AI Assistant package).
