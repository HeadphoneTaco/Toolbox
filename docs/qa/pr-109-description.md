Refs #107

## What this changes

The Asset Usages and Asset Resaver settings files, `ProjectSettings/ToolboxAssetUsages.asset` and `ProjectSettings/ToolboxAssetResaver.asset`, are now committed, so a fresh clone starts with the same shared settings. Both hold the default values.

The Toolbox settings page (**Edit > Project Settings > Toolbox**) is unchanged: its "Shared" and "This machine only" headings stay as they were. An earlier commit on this branch added an explanation line under each heading. The owner found the lines awkward on the page, so a later commit takes them out again, and the explanations go in the project wiki's Editor Tools page under "Toolbox Settings" instead.

## Tests

The package code on this branch is the same as master's; only the two settings files differ.

Run twice on this branch's last commit on the ARM64 PC (Unity 6000.3.15f1, batch mode):

- EditMode: 682 tests, 681 passed, 0 failed, 1 skipped (the dropdown-window test that skips itself in batch mode), both runs. That matches master.
- PlayMode: 237 of 237 passed, both runs.

## Manual checks

0. **Move two untracked files aside first.** Your project folder has untracked copies of `ProjectSettings/ToolboxAssetUsages.asset` and `ProjectSettings/ToolboxAssetResaver.asset`, which this branch now tracks, so git refuses to switch branches while they are there. Move both files into the `_to_delete` folder at the project root (File Explorer is fine). If you already switched to this branch, skip this step and pull the branch instead.
1. Switch the project to the branch `AjsAgent/fix-107-settings-sections` and open it in Unity 6000.3.15f1.
2. Choose **Edit > Project Settings**, then pick **Toolbox** in the list on the left.
   - a. The page shows the bold headings **Shared** and **This machine only**, with no explanation line under either.
   - b. Under **Shared**, the Asset Usages switches are both off, and the Asset Resaver shows skipped extensions `.unity, .cs, .dll, .shader, .cginc`, ignored namespaces `UnityEngine, UnityEditor, UnityEngine.UI` and 1000 assets per save.
3. Close Unity, then look at the changed files in your git tool. `ProjectSettings/ToolboxAssetUsages.asset` and `ProjectSettings/ToolboxAssetResaver.asset` are not listed as changed.

Report "passed", or the step letter that failed and what you saw instead.

Opened by Edens Agent
