Refs #67 (part of #12)

## What this adds

Copy Lighting Settings and Paste Lighting Settings now say which scenes are involved. The menu names stay fixed (owner decision on #67, no reflection on Unity's internal menu calls). After each command a Console line is logged and a short Scene view notification is shown:

- Copy: `Copied lighting settings from LightA`
- Paste: `Pasted lighting settings from LightA into LightB`

The scene is the active scene, as Copy and Paste already use. The clipboard now remembers the source scene's name with the copied settings. A scene that has not been saved has an empty name and is shown as `Untitled`. With no Scene view open, the notification is skipped and the Console line still appears. The text comes from a small pure class, `LightingMessages`.

## What changes

- Keep: the menu paths, the snapshot capture and apply, the validate function for Paste, the error log when a paste throws.
- Change: `LightingClipboard` stores the source scene name (`SourceSceneName`) and exposes `ActiveSceneName`; `LightingMenu` logs and notifies after a successful Copy or Paste.
- Add: `LightingMessages` (message text, `Untitled` for an empty name).
- Drop: nothing.

## Evidence

Reviewer's runs on 7a5a1bb in a clean copy of the branch (the builder's own runs did not finish):

- EditMode run 1: `total=649 passed=648 failed=0 skipped=1` (master baseline 644 / 643 / 1, plus 5 new tests; the skip is the known real-window dropdown test); 0 `error CS` lines.
- EditMode run 2: `total=649 passed=648 failed=0 skipped=1`; 0 `error CS` lines.
- PlayMode run 1: `total=237 passed=237 failed=0`.
- PlayMode run 2: `total=237 passed=237 failed=0`.

## Not covered by tests

The Scene view notification itself (needs an open Scene view), and the menu item calls.

## Manual checks

Helper scripts: none.

0. Switch to this branch.

   a. In the project folder (the folder that holds `Assets`, `Packages` and `ProjectSettings`), run `git switch AjsAgent/fix-67-lighting-scene-names`.

   b. Move other pull requests' check scripts out of `Assets`.

   c. Return to Unity and let it recompile.

1. Create the two scenes.

   a. Choose `File > New Scene`, pick the Basic template, and click Create.

   b. Choose `File > Save As`, go to a new folder `Assets/ManualChecks67` (create it in the Project window first), and save as `LightA`.

   c. Choose `File > New Scene`, pick the Basic template, and click Create, then save it in the same folder as `LightB`.

2. Change one lighting value in LightA.

   a. In the Project window, double-click `LightA` in `Assets/ManualChecks67` to open it.

   b. Choose `Window > Rendering > Lighting` and open the Environment tab. Under Environment Lighting, set Intensity Multiplier to `1.7`. Press Ctrl+S to save LightA.

3. Copy.

   a. Choose `Tools > Toolbox > Copy Lighting Settings`.

   b. Expect the Console line `Copied lighting settings from LightA`.

   c. Expect a short note with the same text in the Scene view. It fades after about two seconds, so look as soon as you click.

4. Paste.

   a. In the Project window, double-click `LightB` to open it. Check that its Intensity Multiplier is not `1.7`.

   b. Choose `Tools > Toolbox > Paste Lighting Settings`.

   c. Expect the Console line `Pasted lighting settings from LightA into LightB` and the same note in the Scene view.

   d. In the Lighting window, Environment tab, expect Intensity Multiplier `1.7`.

5. Clean up. Deleting cannot be undone.

   a. Choose `File > New Scene`, and if Unity asks to save the open scene, choose Don't Save.

   b. In the Project window, right-click the `ManualChecks67` folder and choose Delete, then confirm. This removes LightA and LightB for good.
