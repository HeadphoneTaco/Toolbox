# Handoff: AjsAgent/parity-41-lighting

## What the work is for
CoreUtils parity (parent #12): bring every remaining CoreUtils feature back in the two Unity 6 packages, com.toolbox.core and com.toolbox.tools, working as it did, with its known bugs fixed. This branch is pull request #62 for #41, Copy and Paste Lighting Settings (Tools > Toolbox), which copies one scene's environment lighting, fog, skybox and lightmapping values into another scene.

## Where it stands
Set up for the owner's manual check. Current master (with #58 to #61) was merged into the branch in .claude/worktrees/check-62 as 4c7d6a4, with no conflicts, and pushed. The whole project then passed twice: EditMode 470/471 (none failed), PlayMode 63/63, no compile errors; results are in _to_delete/test-results-62. The test copy is detached, so the branch is free for the owner's folder. The PR body has the new evidence and reworded manual steps: exact R, G, B colour values (the ambient colour's HDR picker has no hex field, found in the owner's check), the Basic (URP) template named (checked: it is one of the owner's scene templates), the lighting settings naming made exact (checked: Unity's New Lighting Settings button calls ProjectWindowUtil.CreateAsset, so it creates the asset in the shown Project folder and starts a rename, with no save dialog), undo and redo through Undo History entries instead of Ctrl+Z with the Scene view focused, and a step 9 clean-up. The PR stays MERGEABLE. Dropped when the branch was built, as noted in the PR: halo texture and spot cookie (no public API), the sun reference (as in CoreUtils) and the baked lighting data reference.

## The next step
The owner switches the main folder from AjsAgent/parity-40-resaver (merged) to AjsAgent/parity-41-lighting and runs #62's manual check from step 1. After the merge: close #41 with the label and an evidence comment, and ask the owner whether to remove check-62.

## What is unverified
- The manual steps have not been run in an open editor yet.
- That a single undo in step 6b restores every pasted value (the automated test checks one undo step, but not every value the owner will look at).

## The issue numbers
Parity parent #12. This branch: #41 via pull request #62. Still in review: #42 (#63). Waiting on the owner: #46. Follow-ups: #64, #65, #66, #67 (name the source and target scenes in the Copy and Paste Lighting Settings menu items; owner's request, waits for #62).
