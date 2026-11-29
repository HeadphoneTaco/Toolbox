# Handoff: AjsAgent/parity-42-empty-folders

## What the work is for
CoreUtils parity (parent #12): bring every remaining CoreUtils feature back in the two Unity 6 packages, com.toolbox.core and com.toolbox.tools, working as it did, with its known bugs fixed. This branch is pull request #63 for #42, Delete Empty Folders (Tools > Toolbox), which deletes every folder under Assets that holds no real files.

## Where it stands
Set up for the owner's manual check. Current master (with #58 to #62) was merged into the branch in .claude/worktrees/check-63 as 1881eff, with no conflicts, and pushed. The whole project then passed twice: EditMode 480/481 (none failed), PlayMode 63/63, no compile errors; results are in _to_delete/test-results-63. The test copy is detached, so the branch is free for the owner's folder. The PR body has the new evidence and reworded steps: a warning that the command deletes every empty folder under Assets with no undo (checked: it calls AssetDatabase.DeleteAsset and records nothing for undo), the owner's already-empty Assets/Editor folder named in the expected output (found with find in the owner's folder; the total becomes 5), and a material named Keep instead of a scene as the file that keeps B1. The PR stays MERGEABLE.

Separately, the #46 builder (option 1: SplitNonEmpty, ContainsSafe, ReplaceAll with obsolete forwards) is running in its own worktree on AjsAgent/parity-46-string-names.

## The next step
The owner switches the main folder from AjsAgent/parity-41-lighting (merged) to AjsAgent/parity-42-empty-folders and runs #63's manual check from step 1. After the merge: close #42 with the label and an evidence comment, and ask the owner whether to remove check-63. When the #46 builder reports, review it, commit if needed, push and open its pull request.

## What is unverified
- The manual steps have not been run in an open editor yet.
- The exact position of the `Deleting Assets/Editor` line among the EmptyCheck lines (the step does not depend on it).

## The issue numbers
Parity parent #12. This branch: #42 via pull request #63. Being built: #46. Follow-ups: #64 to #74.
