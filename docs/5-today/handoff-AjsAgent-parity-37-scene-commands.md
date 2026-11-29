# Handoff: AjsAgent/parity-37-scene-commands

## What the work is for
CoreUtils parity (parent #12): bring every remaining CoreUtils feature back in the two Unity 6 packages, com.toolbox.core and com.toolbox.tools, working as it did, with its known bugs fixed. This branch is pull request #60 for #37, the scene editing commands (Group, Ungroup, Zero, Sort Siblings, Apply, Revert, Reset Child Transform Overrides, Select Source Prefab, Really Break Prefab Instance, Save Project Shortcut) under Tools > Toolbox.

## Where it stands
Set up for the owner's manual check. Current master (with #58 and #59) was merged into the branch in .claude/worktrees/check-60 as 9373c13, with no conflicts, and pushed. The whole project then passed twice: EditMode 448/449 (none failed), PlayMode 63/63, no compile errors. The evidence is added to the PR body, which still reports MERGEABLE. The test copy check-60 is detached, so the branch is free for the owner's folder. The main folder is still on AjsAgent/parity-38-screenshot; git switch stops on .claude/house-rules-loop.json, which only the owner may handle. Known shortcut clashes, noted in the PR: Ctrl+G, Ctrl+Shift+G (Unity's Create Empty Parent) and Ctrl+Shift+A (Add Component); the steps say to use the menu when the shortcut opens something else.

## The next step
The owner switches the main folder to AjsAgent/parity-37-scene-commands and runs #60's manual check from step 1 (the helper script Pr37CheckSetup.cs is in the PR body). After the merge: close #37 with the label and an evidence comment. Ask the owner whether to remove check-60.

## What is unverified
- The manual check has not been run in an open editor yet.
- Whether the three clashing shortcuts work at all from the keyboard in the owner's layout.

## The issue numbers
Parity parent #12. This branch: #37 via pull request #60. Still in review: #40 (#61), #41 (#62), #42 (#63). Waiting on the owner: #46. Follow-up: #64.
