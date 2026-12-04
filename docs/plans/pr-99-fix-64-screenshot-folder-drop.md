Refs #64 (part of #12)

## What this adds

The Save Folder field in the Instant High-Res Screenshot window now accepts a dragged folder and fills itself with its path.

- A folder dragged from the Project window gives its `Assets/...` path.
- A folder dragged from Windows File Explorer gives its full path, with forward slashes (the same form the Browse button gives).
- A file is refused: the cursor shows the "not allowed" symbol and the field does not change.
- Several items dragged at once are refused, even if all are folders (decided: the field holds one folder).
- The path logic is one small pure function, `ScreenshotFolderDrop.Resolve`, in `Packages/com.toolbox.tools/Editor/Screenshot/ScreenshotFolderDrop.cs`. The window only wires `DragUpdatedEvent` and `DragPerformEvent` to it.

## What changes

- `ScreenshotWindow.cs`: two drag callbacks on the Save Folder field.
- New `ScreenshotFolderDrop.cs` and `ScreenshotFolderDropTests.cs` (6 EditMode tests: Project folder, Explorer folder with backslashes, trailing slash, file, several items, empty drop).
- Nothing else changes. No docs tier changed because notes live on the plan branch.

## Evidence

Reviewer's run on bc7715f in a clean copy of the branch: EditMode `total=650 passed=649 failed=0 skipped=1` (0 `error CS` lines), PlayMode `total=237 passed=237 failed=0`.

Builder's runs:

- EditMode run 1: total=650 passed=649 failed=0 skipped=1 (baseline 644/643/1 plus 6 new)
- EditMode run 2: total=650 passed=649 failed=0 skipped=1
- PlayMode run 1: total=237 passed=237 failed=0
- PlayMode run 2: total=237 passed=237 failed=0
- `error CS` lines in the logs: 0

## Not covered by tests

- The drag events themselves (cursor shape, drop in the real window). Unity cannot simulate a drag from the Project window or File Explorer in a test, so this is the manual check.

## Manual checks

0. Switch to this branch.

   a. Run `git switch AjsAgent/fix-64-screenshot-folder-drop` in the project folder (the folder that holds `Assets`, `Packages` and `ProjectSettings`).

   b. Move other pull requests' check scripts out of `Assets`.

   c. Return to Unity and let it recompile.

1. Open the window and make a folder.

   a. Choose `Tools > Toolbox > Instant High-Res Screenshot Window`. Write down what the Save Folder field reads now, so step 6 can put it back.

   b. In the Project window, right-click `Assets`, choose `Create > Folder`, and name it `ShotCheck`.

2. Drag the Project folder onto the field.

   a. Drag `ShotCheck` from the Project window onto the Save Folder field in the Screenshot window.

   b. Expect the field to read `Assets/ShotCheck`.

3. Take a screenshot.

   a. In the Screenshot window, click `Take Screenshot`.

   b. Expect the Console line `Took screenshot to: Assets/ShotCheck/...png` and a new .png inside `ShotCheck` in the Project window.

4. Drag a file.

   a. Drag any file (for example the .png just made) from the Project window onto the Save Folder field.

   b. Expect the "not allowed" cursor while hovering, and the field still reading `Assets/ShotCheck` after the drop.

5. Drag a folder from File Explorer.

   a. In File Explorer, open your Pictures folder, right-click an empty area and choose `New > Folder`, and name it `ShotCheckExplorer`. Drag `ShotCheckExplorer` onto the Save Folder field in Unity's Screenshot window.

   b. Expect the field to show the folder's full path with forward slashes, ending in `/Pictures/ShotCheckExplorer`. Nothing is saved there unless you click Take Screenshot; you can delete `ShotCheckExplorer` in File Explorer afterwards.

6. Clean up. Deleting cannot be undone.

   a. In the Project window, right-click the `ShotCheck` folder (which holds the screenshot) and choose Delete.

   b. In the Screenshot window, type the Save Folder value you wrote down in step 1a back into the field.
