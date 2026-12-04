Refs #71 (part of #12)

## What this adds

- The menu item `Tools/Toolbox/Sort Siblings` is now `Tools/Toolbox/Sort Siblings By Name (One Level)`, so it says how deep it sorts. Its undo entry has the same name.
- A new item, `Tools/Toolbox/Sort Siblings And Children By Name (All Levels)`, sorts the selected objects' sibling level and then every level below each of those siblings (children, grandchildren, and so on, inactive objects included). It records one undo step with that name. It is greyed out under the same condition as the one-level item (no editable scene object selected). It has no shortcut.
- Both items share one path constant with their validate functions in `ToolsMenuPaths.cs`.

## What changed

- Old name: `Sort Siblings`. New names: `Sort Siblings By Name (One Level)` and `Sort Siblings And Children By Name (All Levels)`.
- Behaviour kept for the one-level item: each selected object and its siblings are sorted alphabetically by name, one level only; scene roots are sorted per scene; equal names keep their order; one undo step. Its shortcut is unchanged (it had none, and none was added).
- Tests updated: the menu path and undo name checks, and the menu item count (seven commands, each with a validator).

## Evidence

Runs on `61ceb2c3` (branch at master `d99a0c18` plus this commit), each one alone on the machine:

- EditMode run 1: `total=663 passed=662 failed=0 skipped=1`
- EditMode run 2: `total=663 passed=662 failed=0 skipped=1`
- PlayMode run 1: `total=237 passed=237 failed=0`
- PlayMode run 2: `total=237 passed=237 failed=0`

The skipped test is `AssetDropdownSelectionTests.PickingThroughTheRealDropdownWindowReportsThatEntry`, skipped on purpose. Master's baseline is 657 EditMode tests; the 6 new ones are the all-levels tests (several levels, inactive objects, equal names, scene roots, one undo step restoring every level, and the one-level command leaving deeper levels alone).

## Not covered by tests

- Menu greying (validate functions) is not exercised through the open menu.
- Undo of scene-root order: Unity has no children-order undo for scene roots, so a root reorder is not undone by Ctrl+Z (the one-level item behaves the same). Levels below a parent are restored.

## Manual checks

Helper script: none needed.

0. Switch to this branch.

   a. In the project folder (the folder that holds `Assets`, `Packages` and `ProjectSettings`), run `git switch AjsAgent/fix-71-sort-depth`.

   b. Move other pull requests' check scripts out of `Assets`.

   c. Return to Unity and let it recompile.

1. Open a new scene.

   a. Choose `File > New Scene`, pick the Basic template, and click Create.

2. Build a small hierarchy with unsorted names.

   a. In the Hierarchy, choose `GameObject > Create Empty` and rename it `Root`.

   b. In the Hierarchy, select `Root` and choose `GameObject > Create Empty Child`. Rename the new object `Beta`. Select `Root` again, choose `GameObject > Create Empty Child`, and rename it `Alpha`. Beta is now above Alpha.

   c. In the same way, select `Beta` and create two children with `GameObject > Create Empty Child`: first `Zed`, then `Yak`.

   d. Select `Yak` and create two children the same way: first `Two`, then `One`.

   e. Select `Alpha` and create two children the same way: first `Nine`, then `Eight`.

   f. Select `Yak` in the Hierarchy and, in the Inspector, untick the checkbox left of its name so it is inactive.

   g. Expected Hierarchy, expanded: Root > Beta (Zed, Yak (Two, One)), Alpha (Nine, Eight).

3. Run the one-level item.

   a. In the Hierarchy, select `Beta`.

   b. Choose `Tools > Toolbox > Sort Siblings By Name (One Level)`.

   c. Expected: under `Root` the order is Alpha, Beta. The children of `Beta` are still Zed, Yak; those of `Alpha` are still Nine, Eight; those of `Yak` are still Two, One.

4. Undo it.

   a. Choose `Edit > Undo History`.

   b. Click the entry recorded just before `Sort Siblings By Name (One Level)` (below it with Show Latest Action First, above it with Show Latest Action Last).

   c. Expected: under `Root` the order is Beta, Alpha again.

5. Run the all-levels item.

   a. In the Hierarchy, select `Beta`.

   b. Choose `Tools > Toolbox > Sort Siblings And Children By Name (All Levels)`.

   c. Expected: Root > Alpha (Eight, Nine), Beta (Yak (One, Two), Zed). `Yak` is inactive and still sorted.

6. Undo it.

   a. In `Edit > Undo History`, click the entry recorded just before `Sort Siblings And Children By Name (All Levels)` (below it with Show Latest Action First, above it with Show Latest Action Last).

   b. Expected: Root > Beta (Zed, Yak (Two, One)), Alpha (Nine, Eight); every level is back in one step.

7. Check the greyed state.

   a. Click an empty area of the Hierarchy so nothing is selected.

   b. Open the `Tools > Toolbox` menu.

   c. Expected: both sort items are greyed out and neither shows a shortcut.

8. Clean up.

   a. Choose `File > New Scene`, and when Unity asks to save the changes to the open scene, choose Don't Save.
