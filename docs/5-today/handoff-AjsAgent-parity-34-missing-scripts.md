# Handoff: AjsAgent/parity-34-missing-scripts

## What the work is for
CoreUtils parity (parent #12), round 3: bring every remaining CoreUtils feature back in the Unity 6 packages, working as it did, with its known bugs fixed. This branch is pull request #76 for #34, the Find Missing Scripts window (Tools > Toolbox), which finds missing scripts in the open scenes or in every prefab, counts them and removes them.

## Where it stands
Built by a builder (commit b2e034e, 15 files under Packages/com.toolbox.tools: Editor/MissingScripts with plain finder and remover classes and a UI Toolkit window, and 12 tests). I checked its result files, which name its worktree: EditMode 493/494 twice (1 skipped is the known dropdown test), PlayMode 63/63 twice, all 12 new tests passed. Bugs fixed from CoreUtils, each with a test: prefab removal never saved, scene removal had no undo, the display path lost a child named like its root, null roots and non-prefab paths crashed, a cancelled scan showed partial counts as complete. Dropped: the In Selection mode, the per-line Clear button (duplicated Clear Object), auto-refresh on every Update (now a Refresh button). The pull request body follows the owner's manual-check rules and includes a helper script that creates a demo scene and prefab with 3 missing scripts on 2 objects; the builder compiled it in its worktree. Pushed, #76 opened, #34 labelled needs review, the branch released from the builder's worktree (.claude/worktrees/agent-a45312382d7a69393, still on disk).

## The next step
The owner checks #76 (switch the main folder to AjsAgent/parity-34-missing-scripts). After the merge: close #34 with the label and an evidence comment; ask the owner whether to remove the builder's worktree. The #20 builder (Asset Buckets) is still running.

## What is unverified
- The window itself (buttons, list, progress bar) has no automated test and has not been opened.
- That removing from prefabs leaves no Undo History entry (step 6c checks it).

## The issue numbers
Parity parent #12. This branch: #34 via pull request #76. Being built: #20. Waiting on the owner's SQLite confirmation: #31.
