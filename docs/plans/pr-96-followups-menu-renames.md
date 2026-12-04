Refs #68, #69, #70, #72, #73, #74 (part of #12)

## What this adds

Six Tools > Toolbox menu items are renamed so each says what it acts on. Each shortcut suffix is kept exactly. Each command's Undo History entry uses the same words as its menu item. The two Zero commands were renamed further during the owner's manual check, because "Zero" did not say that the parent moves while its children stay where they are: `Reset Transform, Keep Children In Place` resets the selected object's position, rotation and scale; `Move Pivot To Children Center, Keep Children In Place` moves the selected object to the centre of the meshes below it and resets its rotation and scale. The second used to record the Zero entry; it now records its own name. Sort Siblings (#71) is not touched.

## Renames

| Old name | New name | Shortcut kept | Undo name |
| --- | --- | --- | --- |
| Apply Selected | Apply Selected Overrides | Ctrl+Shift+A | none recorded by the command itself (Unity records the prefab apply) |
| Group Selected | Group Selected Objects | Ctrl+Shift+Alt+G | Group Selected Objects |
| Revert Selected | Revert Selected Overrides | none | Revert Selected Overrides |
| Ungroup Selected | Ungroup Selected Objects | Shift+Alt+G | Ungroup Selected Objects |
| Zero Selected | Reset Transform, Keep Children In Place | Ctrl+Shift+Z | Reset Transform, Keep Children In Place |
| Zero Selected To Children Center | Move Pivot To Children Center, Keep Children In Place | none | Move Pivot To Children Center, Keep Children In Place |

## Evidence

Reviewer's run on 77f3b45e in a clean copy of the branch: EditMode `total=651 passed=650 failed=0 skipped=1` (0 `error CS` lines), PlayMode `total=237 passed=237 failed=0`.

Builder's runs:

- EditMode run 1: total=651 passed=650 failed=0 skipped=1 (master baseline 644 / 643 / 1, plus 7 new tests); 0 `error CS` lines.
- EditMode run 2: total=651 passed=650 failed=0 skipped=1; 0 `error CS` lines.
- PlayMode run 1: total=237 passed=237 failed=0 (master baseline 237 / 237); 0 `error CS` lines.
- PlayMode run 2: total=237 passed=237 failed=0; 0 `error CS` lines.

## Not covered by tests

- Unity's Shortcut Manager identifies a menu shortcut by its menu path, so anyone who rebound any of these shortcuts must rebind them under the new names.
- The menus and shortcuts in an open editor are only checked by the manual check below.

## Manual checks

Open the project folder (the folder that holds `Assets`, `Packages` and `ProjectSettings`).

0. Switch to this branch.

   a. Run `git switch AjsAgent/followups-menu-renames` in the project folder.

   b. Move other pull requests' check scripts out of `Assets`.

   c. Return to Unity and let it recompile.

1. Open a new scene.

   a. Choose `File > New Scene`, pick the Basic template, and click Create.

   b. In the Hierarchy, right-click an empty area and choose `Create Empty`. Do this three times, giving `GameObject`, `GameObject (1)` and `GameObject (2)`.

   c. In the Hierarchy, right-click `GameObject (2)` and choose `3D Object > Cube`. The Cube appears as its child.

   d. Unity may place new objects away from the origin. In the Inspector, set `GameObject (2)`'s Position to 0, 0, 0, then select the Cube and set its Position to 0, 0, 0 too, so the numbers below match.

2. See the new names.

   a. Open the `Tools > Toolbox` menu.

   b. Expect these entries: `Apply Selected Overrides`, `Group Selected Objects`, `Revert Selected Overrides`, `Ungroup Selected Objects`, `Reset Transform, Keep Children In Place`, `Move Pivot To Children Center, Keep Children In Place`.

   c. Expect no entry named `Apply Selected`, `Group Selected`, `Revert Selected`, `Ungroup Selected`, `Zero Selected` or `Zero Selected To Children Center`.

   d. Expect `Sort Siblings` unchanged.

3. Group the selected objects.

   a. In the Hierarchy, click `GameObject`, then Ctrl+click `GameObject (1)`.

   b. Choose `Tools > Toolbox > Group Selected Objects`.

   c. Open `Edit > Undo History` and expect an entry named `Group Selected Objects`.

4. Ungroup the selected objects.

   a. In the Hierarchy, select the new parent object that step 3 created (it holds `GameObject` and `GameObject (1)`).

   b. Choose `Tools > Toolbox > Ungroup Selected Objects`.

   c. In `Edit > Undo History`, expect an entry named `Ungroup Selected Objects`.

5. Reset a parent's Transform without moving its child.

   a. In the Hierarchy, select `GameObject (2)` (the Cube's parent). In the Inspector, set its Transform Position X to 5.

   b. Choose `Tools > Toolbox > Reset Transform, Keep Children In Place`.

   c. In the Inspector, expect `GameObject (2)` at Position 0, 0, 0. In the Scene view, the Cube has not moved: select it in the Hierarchy and expect its Position X to read 5, because it is now measured from its parent at 0. In `Edit > Undo History`, expect an entry named `Reset Transform, Keep Children In Place`.

6. Move a parent's pivot to its child without moving the child.

   a. In the Hierarchy, select `GameObject (2)` again. Its Position is 0, 0, 0 and the Cube sits at X 5 in the world.

   b. Choose `Tools > Toolbox > Move Pivot To Children Center, Keep Children In Place`.

   c. In the Inspector, expect `GameObject (2)` at Position 5, 0, 0, the centre of the Cube. The Cube has not moved in the Scene view: select it and expect Position 0, 0, 0, because it now sits exactly on its parent. In `Edit > Undo History`, expect an entry named `Move Pivot To Children Center, Keep Children In Place`.

7. Apply and revert overrides.

   a. Drag `GameObject (2)` from the Hierarchy into the `Assets` folder in the Project window. This makes the prefab `GameObject (2)` in the Project window, and the `GameObject (2)` instance in the Hierarchy turns blue.

   b. In the Hierarchy, select the Cube instance (the child of the `GameObject (2)` instance). In the Inspector, set its Box Collider Size to 3, 3, 3. The Size field turns bold, which marks an override.

   c. With the Cube instance still selected, choose `Tools > Toolbox > Revert Selected Overrides`. Expect the Box Collider Size back at 1, 1, 1, and an `Edit > Undo History` entry named `Revert Selected Overrides`.

   d. Set the Cube instance's Box Collider Size to 3, 3, 3 again, then choose `Tools > Toolbox > Apply Selected Overrides`. In the Project window, double-click the `GameObject (2)` prefab, select its Cube in the Hierarchy and expect Box Collider Size 3, 3, 3. Click the back arrow at the top of the Hierarchy to leave the prefab.

8. Confirm the shortcuts.

   a. In the Hierarchy, select two objects and press Ctrl+Shift+Alt+G; expect a group (`Group Selected Objects` in Undo History).

   b. With the group selected press Shift+Alt+G; expect it to ungroup.

   c. Select `GameObject (2)`, set its Position X to 3, then press Ctrl+Shift+Z; expect its Position back at 0, 0, 0. Press Ctrl+Shift+A on an overridden prefab instance; expect the override applied.

9. Clean up.

   a. In the Project window, right-click the `GameObject (2)` prefab made in step 7 and choose Delete. Deleting it cannot be undone, and it only holds check data.

   b. Choose `File > New Scene`, and when Unity asks to save the changes to the open scene, choose Don't Save.
