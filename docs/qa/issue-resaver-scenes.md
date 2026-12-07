## What happens

The Asset Resaver (**Tools > Toolbox > Resave Assets...**) skips files by extension. The setting is **Skipped extensions**, under **Edit > Project Settings > Toolbox > Shared**, and it defaults to `.unity, .cs, .dll, .shader, .cginc`. During the ARM64 re-run of pull request #61's manual check (part 1b of #88), the owner emptied **Skipped extensions** and resaved a selection of 450 files. Editor.log shows the result three times:

- `Asset Resaver done: 449 of 450 files resaved, 0 not editable (skipped), 1 without loadable assets, 451 shown in the Inspector first.`
- In each run, 13 lines of Unity's error `Do not use ReadObjectThreaded on scene objects!`. They come from `AssetDatabase.LoadAllAssetsAtPath` at `ResaveRunner.cs` line 76, called on `.unity` files.

So when `.unity` is not skipped, scene files are treated like any other asset. Unity refuses to load them that way, logs errors, and the scenes are counted as "resaved" without having been opened and saved.

The owner decided (2026-12-06): **Skipped extensions** must be followed exactly. If `.unity` is removed from it, every `.unity` file in the selection is resaved properly.

## Where

`Packages/com.toolbox.tools/Editor/AssetResaver/`:

- `ResaveCollector.cs` (line 73) drops files whose extension is in **Skipped extensions**. That stays as it is.
- `ResaveRunner.cs` (lines 60 to 110) loads every remaining file with `LoadAllAssetsAtPath`, selects it when it needs the Inspector, marks it dirty and saves in groups. This has no path for scenes.
- `ResaveJob.cs` runs the runner a step per editor frame, with the progress pop-up and **Cancel**.

## Change

- In the runner, handle a `.unity` file on its own path, not through `LoadAllAssetsAtPath`:
  1. Open the scene with `EditorSceneManager.OpenScene` in additive mode, unless it is already open.
  2. Mark it dirty with `EditorSceneManager.MarkSceneDirty`.
  3. Save it with `EditorSceneManager.SaveScene`.
  4. Close it again with `EditorSceneManager.CloseScene`, if it wasn't open before.
- Before the first scene, if any open scene has unsaved changes, ask once with Unity's own save prompt, `EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo`. If the user cancels, skip the scenes and say so in the summary. Never discard their unsaved changes.
- After the run, the same scenes are open as before, and the same one is active.
- A scene file that is read-only counts as "not editable (skipped)", like other files.
- Add the scene count to the summary line, for example `..., 3 scenes resaved.`, so a run shows the scenes were really opened and saved.
- **Cancel** stops between scenes, never in the middle of one, and still restores the open scenes.
- With the default settings (`.unity` skipped), nothing changes.

## Done when

- With `.unity` removed from **Skipped extensions**, resaving a folder that holds scenes logs no `ReadObjectThreaded` errors. Each scene file's modified time changes, and the summary line counts the scenes.
- An open scene with unsaved changes triggers the save prompt first. Choosing Cancel leaves it untouched and skips the scenes.
- The open scenes and the active scene are the same after the run, including after **Cancel**.
- EditMode tests cover four cases: a scene that isn't open, a scene that's already open, a read-only scene, and the default settings still skipping `.unity`.
- EditMode and PlayMode pass twice.
- The owner repeats their experiment (empty **Skipped extensions**, resave a folder holding scenes) and sees no errors.

## Depends on

Nothing. #118 (varied test assets for the Asset Resaver check) should include a scene in its sample set. If #118 is done first, its check covers this too.

## Depended on by

Nothing. It is one of the findings from #88's part 1b, alongside #111 to #118. Build it after the part 1b pass, as with those.

Opened by Edens Agent
