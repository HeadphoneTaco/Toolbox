Refs #86 (part of #12)

## What this adds

Two new per-machine switches under Project Settings > Toolbox > "This machine only" > Editor Title: **Include Scene Name** and **Include Build Target**. They are saved like Include VC Info and greyed out while Override Window Name is off.

The scene name and the build target come straight from the `ApplicationTitleDescriptor` that Unity passes to `EditorApplication.updateMainWindowTitle` (`activeSceneName`, `targetName`), so they match what Unity shows. The changer's existing parts and wording are kept. The new parts go in Unity's order (the owner's decision on #86): project name, scene name, build target, "Unity <version>", then the VC branch. An empty scene name or target adds nothing, so there is no double " - ".

Three more switches came from the owner during the check: **Include Project Name**, **Include Unity Version** and **Include Graphics API**. The first two drop their part of the title. Both start on, so a settings file saved before they existed keeps its title (measured: the owner's older file reads both as on). With every part switched off, the title bar is now blank, as the owner asked, instead of falling back to Unity's own title.

Include Graphics API (also on by default) controls Unity's tag at the end of the title, such as `<DX12>`. Unity adds that tag in native code after the title hook runs: the hook's title in the owner's editor was `Toolbox - Unity 6000.3.15f1` while the window showed `Toolbox - Unity 6000.3.15f1 <DX12>`, and `ApplicationTitleDescriptor` has no field for it. So switching it off rewrites the window title through Windows (`SetWindowTextW` on the editor's main window). It is **Windows only** (the owner's choice); on other platforms the switch is greyed out with a tooltip saying so. Unity also skips rewriting the window when its own title text is unchanged, which would stop the tag coming back, so every settings change refreshes the title twice, the first time with a throwaway trailing space.

The switches are listed in title order: Project Name, Scene Name, Build Target, Unity Version, VC Info, Graphics API. Include VC Info moved from first to fifth to match.

The title also refreshes on scene change (`activeSceneChangedInEditMode`, `sceneOpened`) and build target change (`IActiveBuildTargetChanged`, which Unity calls by itself); the scene handlers are removed before an assembly reload.

## What changed

- `TitleText.Build` takes six extra parameters (defaults keep the old behaviour) and joins only the wanted, non-empty parts; still a pure function. It returns an empty string when every part is off.
- `TitleChangerSettings` gains `IncludeSceneName`, `IncludeBuildTarget`, `IncludeProjectName`, `IncludeUnityVersion` and `IncludeGraphicsApi` (the last three default to on).
- `TitleChangerSettingsSection` adds the five toggles, built by one helper, in title order.
- `UnityEditorTitleChanger` passes the descriptor values in, subscribes the scene refresh events, always writes the built title (blank included), and when the graphics tag is off rewrites the Windows title after Unity's own write and checks it once a second. `ForceRefresh` is the two-pass refresh the settings page uses.
- `WindowsTitleBar` (new) reads and sets the main window title through `user32.dll`; it does nothing off Windows or in batch mode.
- `TitleChangerBuildTargetListener` (new) refreshes the title on a build target change through Unity's `IActiveBuildTargetChanged` callback.
- Nothing dropped.

## Evidence

Runs on `9a4bfe4d` (branch at master `d99a0c18` plus this commit), each one alone on the machine:

- EditMode run 1: `total=669 passed=668 failed=0 skipped=1`
- EditMode run 2: `total=669 passed=668 failed=0 skipped=1`
- PlayMode run 1: `total=237 passed=237 failed=0`
- PlayMode run 2: `total=237 passed=237 failed=0`

The skipped test is `AssetDropdownSelectionTests.PickingThroughTheRealDropdownWindowReportsThatEntry`, skipped on purpose. The 12 new tests are the 8 combinations of the three switches, 3 empty-value cases and 1 settings round trip. An earlier PlayMode run, made while another Unity test run was going on the same machine, had 2 failures in Core storage tests this change does not touch (`SaveLoadVariablesPlayTests.Awake_LoadsSavedValues`, `StoragePlayTests.BadSavedText_WarnsAndStillLoadsTheOthers`); both use the shared `ToolboxTests` save folder, and they passed in both runs above.

After master `4816a48a` (Sort Siblings depth, #102) was merged into this branch as `fe67ae7d`, all four suites were run again on `fe67ae7d`, one at a time:

- EditMode run 1: `total=675 passed=674 failed=0 skipped=1`
- EditMode run 2: `total=675 passed=674 failed=0 skipped=1`
- PlayMode run 1: `total=237 passed=237 failed=0`
- PlayMode run 2: `total=237 passed=237 failed=0`

The 6 extra EditMode tests come from master's Sort Siblings change; the skipped test is the same one as above.

### Fix from the manual check

The owner's check passed for the title, scene change and build target change, but recompiling showed three CS0618 warnings: `EditorUserBuildSettings.activeBuildTargetChanged` is obsolete in Unity 6.3. `4e91923f` replaces it with a small `IActiveBuildTargetChanged` class. In the owner's editor: recompile 0 errors, 0 warnings; `TypeCache` lists `TitleChangerBuildTargetListener` among the build target listeners.

Runs on `4e91923f`, one at a time:

- EditMode run 1: `total=675 passed=674 failed=0 skipped=1`
- EditMode run 2: `total=675 passed=674 failed=0 skipped=1`
- PlayMode run 1: `total=237 passed=237 failed=0`
- PlayMode run 2: `total=237 passed=237 failed=0`

### The three extra switches (`0ab38593`, `c78d4016`)

In the owner's editor after each commit: recompile 0 errors, 0 warnings. The live window title, read through Windows after changing the settings in memory (not saved) and running the settings page's refresh:

| Settings | Window title |
|---|---|
| Graphics API off | `Toolbox` |
| Graphics API back on | `Toolbox <DX12>` |
| Every part off, Graphics API off | (blank) |
| Every part off, Graphics API on | ` <DX12>` |
| Graphics API off, then the title text changes through a plain refresh | `Toolbox - Unity 6000.3.15f1` (the tag stays hidden) |

7 new tests: the 4 combinations of Project Name and Unity Version, a title that is only the Unity version, every part off giving an empty title, and a settings round trip for the three new switches.

Runs on `c78d4016`, one at a time:

- EditMode run 1: `total=682 passed=681 failed=0 skipped=1`
- EditMode run 2: `total=682 passed=681 failed=0 skipped=1`
- PlayMode run 1: `total=237 passed=237 failed=0`
- PlayMode run 2: `total=237 passed=237 failed=0`

(`0ab38593`, the Project Name and Unity Version commit, had EditMode 681/682 twice and PlayMode 237/237 once before the Graphics API work started on top of it.)

## Not covered by tests

The Windows title rewrite (test runs have no main window, so only the live check above and the manual check show it). The real window title, and whether Unity already calls the title hook on scene and target changes (the refresh requests are there regardless). Only the manual check shows these.

## Manual checks

Helper scripts: none.

The expected titles use the project folder `Toolbox`, the Windows, Mac, Linux build target, the version text exactly as the title changer writes it (`Unity 6000.3.15f1`), and this branch's name, `AjsAgent/fix-86-title-scene-target`, for Include VC Info. Both scenes are saved first, so their names are known; an unsaved scene's name is whatever Unity itself shows for it.

0. Switch to this branch.

   a. In the project folder (the folder that holds `Assets`, `Packages` and `ProjectSettings`), run `git switch AjsAgent/fix-86-title-scene-target`.

   b. Move other pull requests' check scripts out of `Assets`.

   c. Return to Unity and let it recompile.

1. Make two scenes with known names.

   a. Choose `File > New Scene`, pick the Basic template, and click Create. Choose `File > Save As` and save it in `Assets` as `TitleCheckB`.

   b. Choose `File > New Scene`, pick the Basic template, and click Create. Choose `File > Save As` and save it in `Assets` as `TitleCheckA`. `TitleCheckA` is now the open scene.

2. Open the settings.

   a. Choose `Edit > Project Settings`, select Toolbox, and find the Editor Title switches under "This machine only".

   b. Write down whether each Editor Title switch is on or off, so step 9 can put them back.

3. Turn everything on.

   a. Turn on Override Window Name, Include VC Info, Include Scene Name and Include Build Target.

   b. Expect the Unity window title `Toolbox - TitleCheckA - Windows, Mac, Linux - Unity 6000.3.15f1 - AjsAgent/fix-86-title-scene-target`.

4. Turn the new switches off and on.

   a. Turn off Include Scene Name. Expect `Toolbox - Windows, Mac, Linux - Unity 6000.3.15f1 - AjsAgent/fix-86-title-scene-target`.

   b. Turn Include Scene Name back on, then turn off Include Build Target. Expect `Toolbox - TitleCheckA - Unity 6000.3.15f1 - AjsAgent/fix-86-title-scene-target`.

   c. Turn off Include Scene Name as well. Expect `Toolbox - Unity 6000.3.15f1 - AjsAgent/fix-86-title-scene-target`.

   d. Turn off Include VC Info. Expect `Toolbox - Unity 6000.3.15f1`.

   e. Turn Include Scene Name and Include Build Target back on. Expect `Toolbox - TitleCheckA - Windows, Mac, Linux - Unity 6000.3.15f1`.

5. Check the greying.

   a. Turn off Override Window Name. Expect Include VC Info, Include Scene Name and Include Build Target to be greyed out, and the title to go back to Unity's own (it starts `Toolbox - TitleCheckA - Windows, Mac, Linux - Unity 6.3 LTS (6000.3.15f1)`).

   b. Turn Override Window Name back on. Expect the three switches to be usable again and the title `Toolbox - TitleCheckA - Windows, Mac, Linux - Unity 6000.3.15f1`.

6. Change the scene.

   a. In the Project window, double-click `TitleCheckB` in `Assets`.

   b. Expect the title `Toolbox - TitleCheckB - Windows, Mac, Linux - Unity 6000.3.15f1`, without touching the settings.

7. Switch the build target. Each switch makes Unity reimport the project, which can take a few minutes.

   a. Choose `File > Build Profiles`. In the Platforms list, select Web, click Switch Platform, and wait for the progress bar to close.

   b. Expect the title's target part to change from `Windows, Mac, Linux` to the name Unity uses for the Web target, without touching the settings. If it only changes after you click somewhere in the editor, say so.

   c. In Build Profiles, select Windows (it may be listed as Windows, Mac, Linux), click Switch Platform, and wait. Expect `Toolbox - TitleCheckB - Windows, Mac, Linux - Unity 6000.3.15f1` again.

8. Check the three extra switches. Your graphics card may give a different tag from `<DX12>`; use whatever tag your title showed before step 8.

   a. Make sure Override Window Name is on. Turn off Include Scene Name, Include Build Target and Include VC Info. Turn on Include Project Name, Include Unity Version and Include Graphics API. Expect the switches listed in this order: Project Name, Scene Name, Build Target, Unity Version, VC Info, Graphics API. Expect the title `Toolbox - Unity 6000.3.15f1 <DX12>`.

   b. Turn off Include Project Name. Expect `Unity 6000.3.15f1 <DX12>`.

   c. Turn Include Project Name back on, then turn off Include Unity Version. Expect `Toolbox <DX12>`.

   d. Turn off Include Graphics API. Expect `Toolbox`, with no tag.

   e. Turn Include Graphics API back on. Expect `Toolbox <DX12>` again.

   f. Turn off Include Graphics API and Include Project Name, so every switch is off. Expect a blank title bar.

   g. Turn Include Graphics API back on. Expect only the tag, ` <DX12>`.

   h. Turn off Include Graphics API again, then in the Project window double-click `TitleCheckA`, and then turn on Include Scene Name. Expect `TitleCheckA` with no tag, both straight away and after a few seconds. If the tag shows up and stays, say so.

   i. Turn off Override Window Name. Expect all six switches to be greyed out and the title to go back to Unity's own, with its tag.

9. Clean up. Deleting cannot be undone.

   a. Put every Editor Title switch back to what you wrote down in step 2b. Include Project Name, Include Unity Version and Include Graphics API were not there then: put them back on, which is how they start.

   b. In the Project window, double-click `New Scene` in `Assets` to go back to your own scene.

   c. In the Project window, select `TitleCheckA` and `TitleCheckB` in `Assets`, right-click, choose Delete, and confirm.



