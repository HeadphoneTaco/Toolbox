# Handoff: AjsAgent/parity-40-resaver

## What the work is for
CoreUtils parity (parent #12): bring every remaining CoreUtils feature back in the two Unity 6 packages, com.toolbox.core and com.toolbox.tools, working as it did, with its known bugs fixed. This branch is pull request #61 for #40, the Asset Resaver window (Tools > Toolbox > Resave Assets...), which rewrites selected assets, or the whole project, in Unity's current format.

## Where it stands
Set up for the owner's manual check. Current master (with #58, #59 and #60) was merged into the branch in .claude/worktrees/check-61 as 9b9cce8, with no conflicts, and pushed. The whole project then passed twice: EditMode 460/461 (none failed), PlayMode 63/63, no compile errors; results are in _to_delete/test-results-61. The test copy is detached, so the branch is free for the owner's folder. The PR body has the new evidence and reworded manual steps: each step names its window and what to select, step 4 checks the rewrite by reopening One.mat in Notepad instead of using git (the hook would not let me test the git staging steps), and step 9 deletes the settings file step 7 creates. Step 6 now sets and clears Read-only in the file's Properties window (the owner's File Explorer would not open PowerShell from the address bar), so the check needs no terminal. The PR stays MERGEABLE. The Perforce-only steps of CoreUtils (switching version control mode, p4 reconcile) were dropped when the branch was built, as noted in the PR.

## The next step
The owner switches the main folder from AjsAgent/parity-37-scene-commands (merged) to AjsAgent/parity-40-resaver and runs #61's manual check from step 1. After the merge: close #40 with the label and an evidence comment, and ask the owner whether to remove check-61.

## What is unverified
- Steps 2 to 9 have not been run in an open editor yet.
- That Unity's Project window menu item is named "Show in Explorer" on the owner's machine (it is on Windows in Unity 6, from memory, not checked here).

## The issue numbers
Parity parent #12. This branch: #40 via pull request #61. Still in review: #41 (#62), #42 (#63). Waiting on the owner: #46. Follow-ups: #64, #65, #66.
