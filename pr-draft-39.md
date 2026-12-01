Refs #39 (part of #12)

## What this adds

The editor title changer, rebuilt in `Packages/com.toolbox.tools` (editor only, `Editor/TitleChanger/`). With "Override Window Name" on, the editor's main window title reads `<project folder> - Unity <version>`. With "Include VC Info" also on, it ends with ` - <version control info>`. Both switches are per machine and live under `Edit > Project Settings > Toolbox`, "This machine only".

## Parity inventory (keep / change / drop)

CoreUtils source: `UnityEditorTitleChanger` (Windows only) and its page on the CoreUtils settings window.

| CoreUtils item | Decision | Reason |
|---|---|---|
| Title format `<folder> - Unity <version>` and ` - <vc info>` | keep | Same text, built by `TitleText.Build`. |
| Setting "Override Window Name" | keep | Same name and tooltip idea. |
| Setting "Include VC Info", disabled while the first is off | keep | Same behaviour. |
| Settings stored in `EditorPrefs` | change | Now a `ScriptableSingleton` in the user preferences folder (`Toolbox/ToolboxTitleChanger.asset`), shown through `ToolboxSettingsProvider.RegisterMachineSection`. Still per machine. |
| Settings page on the CoreUtils settings window | change | Now a UI Toolkit section on the Toolbox Project Settings page. |
| Changing the title with `user32` `EnumDesktopWindows`, `GetWindowText`, `SetWindowText` | change | Replaced by Unity's `EditorApplication.updateMainWindowTitle` plus `EditorApplication.UpdateMainWindowTitle()` when a setting changes. Works on every platform (including Windows ARM64), survives Unity rewriting the title on a scene change, and no longer calls `SetWindowText` every editor frame. Turning the override off gives back Unity's own title. |
| Windows-only (`#if UNITY_EDITOR_WIN`) | change | Follows from the line above: the feature now works on all platforms. |
| Version control info from Unity's plugin (`Provider.GetActivePlugin`, Perforce workspace field, else plugin name) | keep | Same logic. |
| `[no version control]` for a project with no plugin | change | When Unity has no plugin and the project folder holds a git repository, the current git branch is shown, read from `.git/HEAD` (a worktree's `.git` file is followed; a detached HEAD shows the 7 character commit id). No git process is started. `[no version control]` is still shown when there is no repository. For the owner to confirm. |
| `GetProjectFolderName` "client" folder skipping | keep | A folder whose name contains "client" is kept with the folder above it (`Game/client`). Two defects fixed, see below. |
| Menu items, shortcuts | none | CoreUtils had none. |
| Public type `UnityEditorTitleChanger` | change | Now internal; nothing else used it. |

Drops: none.

## Bugs fixed from CoreUtils

- A project path where the same folder name appears twice (a project at `.../Game/Game`) gave `Game/Game`, because `IndexOf` found the first matching piece. Test: `ProjectFolderName_RepeatedFolderName_IsNotJoinedFromTheFirstMatch`.
- `Application.dataPath.Replace("/Assets", "")` removed `/Assets` anywhere in the path (`.../Assets/Game/Assets` lost the wrong part). Only the last `Assets` folder is removed now. Test: `ProjectRootFromDataPath_OnlyStripsTheLastAssetsFolder`.
- `SetWindowText` was called every editor frame while overridden. Now Unity asks for the title only when it needs one.

## Evidence

- EditMode run 1 (builder, on 3279c595): total=568 passed=567 failed=0 skipped=1 (the known skipped dropdown test).
- EditMode run 2 (coordinator, on the final head 9c548fd2): total=568 passed=567 failed=0 skipped=1; all 14 new title changer tests passed. The only change between the two runs is the TitleChanger folder's .meta file, filled in by Unity, with the same GUID.
- PlayMode run 1 (coordinator, on 9c548fd2): total=218 passed=218 failed=0.
- PlayMode run 2 (coordinator, on 9c548fd2): total=218 passed=218 failed=0.
- `error CS` lines: 0 in the logs of the three coordinator runs; the builder's run kept no log, but it compiled and ran every test.

## Not covered by tests

- The real title bar text (the window title cannot be read in a test): covered by the manual check.
- Settings surviving an editor restart.
- Unity's version control plugin path (Perforce workspace, plugin name): code kept from CoreUtils, no plugin is available here.
- Not checked in an open editor: shortcut clashes (none, there are no shortcuts).

## Manual checks

0. Switch to this branch.

   a. In the project folder (the folder that holds `Assets`, `Packages` and `ProjectSettings`), run `git switch AjsAgent/parity-39-title-changer`.

   b. Move any other pull request's check scripts out of `Assets`.

   c. Return to Unity and let it recompile.

1. Check that the title is Unity's own while the override is off.

   a. Look at the title bar of the main Unity window and note its text.

   b. Choose `Edit > Project Settings`, then select `Toolbox` in the left list.

   c. Under "This machine only", find "Override Window Name" and "Include VC Info". Expect both off, with "Include VC Info" greyed out and not clickable.

2. Turn the override on.

   a. Click the "Override Window Name" checkbox.

   b. Expect the title bar to read exactly `Toolbox - Unity 6000.3.15f1`. `Toolbox` is the name of the project folder, the one that holds `Assets`.

   c. Expect "Include VC Info" to be clickable now.

3. Turn the version control info on.

   a. Click the "Include VC Info" checkbox.

   b. Expect the title bar to read `Toolbox - Unity 6000.3.15f1 - AjsAgent/parity-39-title-changer`. The last part is the branch the project folder is on: this project has no Unity version control plugin (Version Control mode is Visible Meta Files), so the title changer reads the git branch instead.

4. Check the title survives a scene change.

   a. Choose `File > New Scene`, pick the Basic template, and click Create. If Unity asks to save the changes to the open scene, choose Don't Save.

   b. Expect the title bar to still read `Toolbox - Unity 6000.3.15f1 - AjsAgent/parity-39-title-changer`, not Unity's own title.

   c. Choose `File > New Scene` again, and when Unity asks to save the changes to the open scene, choose Don't Save.

5. Turn the version control info off.

   a. Click the "Include VC Info" checkbox.

   b. Expect the title bar to read `Toolbox - Unity 6000.3.15f1`.

6. Turn the override off.

   a. Click the "Override Window Name" checkbox.

   b. Expect the title bar to return to exactly the text you noted in step 1.

   c. Expect "Include VC Info" to be greyed out again.

7. Clean up.

   a. Nothing in the project was changed. The two switches are per machine; leave both off.

   b. In the project folder, run `git switch master`.
