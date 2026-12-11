# Rules every round 3 builder follows (HeadphoneTaco/Toolbox)

## Setup
- Unity 6000.3.15f1. Two packages: `Packages/com.toolbox.core` and `Packages/com.toolbox.tools`. CoreUtils source to port is under `coreutils-COPY/Packages/CoreUtils/` in the main folder `C:\GitHub\Toolbox` (read it from there; it is untracked, so it is not in your worktree).
- Before writing C#, read `C:\Users\micha\.claude\plugins\cache\aj-house-rules\house-rules\2.95.0\rules\standards\csharp-unity-detail.md`. House style: `#nullable enable`, `_camelCase` private fields, Allman braces, one class per file, UI Toolkit for new editor UI, the new Input System wherever input is read, no `UnityEngine.Input`.
- Look at how existing rebuilt tools in the packages are written (for example `Packages/com.toolbox.tools/Editor/SceneCommands/` and `Packages/com.toolbox.tools/Editor/Screenshot/`) and match them.

## Port carefully
- Before building, inventory the CoreUtils original from its code: every public type, menu item, setting and behaviour, marked keep, change or drop. Put that inventory in the pull request draft. Name every drop and why.
- Every menu item goes under `Tools/Toolbox/...` (owner's rule). Keep CoreUtils' item names unless they are unclear. Do not add keyboard shortcuts CoreUtils did not have; if CoreUtils had one, keep it and list it under "Shortcut clashes" as "not checked in an open editor" (the owner checks).
- A `[MenuItem]` and its validate function must use one shared path constant: Unity 6 only pairs them when both paths carry the same shortcut suffix.
- Any command that changes the scene or assets records exactly one undo step named after the command (`Undo.SetCurrentGroupName` plus `Undo.CollapseUndoOperations`), and an undo of it restores everything. Test that.
- Fix the bugs the issue lists, each with a regression test.

## Tests
- New tests go in `Packages/com.toolbox.tests` (`Core/Editor`, `Core/Runtime`, `Tools/Editor`, `Tools/Runtime`), never inside `com.toolbox.core` or `com.toolbox.tools`: the released packages carry no tests (owner, 2026-12-11; applies once pull request #130 is merged, before that the old `Packages/*/Tests` folders are on master).
- Run from your own worktree path only, never `C:\GitHub\Toolbox` (the owner's editor is open there).
- `unity test <your worktree path> --mode EditMode -o <dir>/e1.xml`, again as e2.xml; `--mode PlayMode` as p1.xml and p2.xml. Each run takes minutes: run it in the background with a Bash timeout of at most 60000 ms and read the result when notified. Never loop with `sleep`.
- Quote the `total= passed= failed=` line of each XML and the count of `error CS` lines in the logs. Expected baseline on master: EditMode 481 passed of 482 (1 skipped dropdown test), PlayMode 63 of 63, plus your new tests.

## Pull request draft (write it, do not open it)
Write the full body to the file path the brief gives. Sections: What this adds; Parity inventory (keep / change / drop); Bugs fixed from CoreUtils; Evidence (the four result lines); Not covered by tests; Manual checks. First line: `Refs #N (part of #12)`. Never write "Closes"/"Fixes". No local paths (no `C:\...`), no "Generated with Claude Code" line, no other footer.

Manual checks, the owner's rules (all of them matter):
- Numbered steps, each a short title sentence, with actions and expectations as lettered sub-steps written as indented paragraphs: `   a. text` (three spaces for steps 1 to 9, four from 10), a blank line between every line.
- Step 0 "Switch to this branch.": a. `git switch <branch>` in the project folder, defined as "the folder that holds `Assets`, `Packages` and `ProjectSettings`"; b. move other pull requests' check scripts out of `Assets`; c. return to Unity and let it recompile.
- Any helper script: complete code in a fenced block ABOVE the numbered steps (never inside a list item), with its exact path (`Assets/ManualChecks/Editor/<Name>.cs` for editor scripts), and tell the owner to create and save the file in a code editor before switching back to Unity. Compile it in your worktree (put it there, run the EditMode tests, check it built, then remove it) and say so.
- Give exact Console lines to expect, exact values, exact menu paths, and name the window or panel for every click ("In the Project window, select…", "In the Inspector…"). When an object exists both as a prefab asset and in the scene, say "the X instance in the Hierarchy" or "the X prefab in the Project window" every time.
- Undo steps: use Edit > Undo History. Clicking an entry returns the scene to the state right after that entry ran, so to undo a command say "click the entry recorded just before <command entry name>" and add "(below it with Show Latest Action First, above it with Show Latest Action Last)". To redo, click the command's own entry. Never say "below" or "above" alone. Hierarchy selection changes are undo steps too.
- Describe what the owner will actually see, and never guess colours. In Unity 6, a UI Toolkit `HelpBox` (and IMGUI `EditorGUILayout.HelpBox`) is a grey box with an icon: Info is a "!" in a speech bubble, Warning a yellow triangle, Error a red circle. The box itself is not blue, yellow or red.
- Avoid wording a literal name could make look like a typo; avoid terminal commands where a UI action does the job (the owner's File Explorer does not open PowerShell from the address bar).
- If the helper creates scene objects, the first numbered step opens a new scene ("Choose `File > New Scene`, pick the Basic template, and click Create.") and the clean-up step discards it ("Choose `File > New Scene`, and when Unity asks to save the changes to the open scene, choose Don't Save."), so nothing lands in the owner's own scenes (#82).
- A key the owner presses in Play mode must not be a Unity editor shortcut: Ctrl+K opened Unity's Search window in #82's check and the binding never ran. Free Ctrl+letter combinations in the owner's editor (measured 2026-12-01): Ctrl+E, H, J, L, M, Q. Plain letters and Space were fine.
- A check that counts Unity objects to prove nothing leaks must count only the scene's own objects. `Resources.FindObjectsOfTypeAll<Material>()` also returns material files and about 110 of Unity's hidden render and editor materials, which come and go by themselves (#84's count drifted from 161 to 157). Skip `EditorUtility.IsPersistent` objects, `HideFlags.DontSave` objects and names starting with "Hidden/".
- A manual check covers what only a person can judge. Leave out anything an automated test already proves (#84's grid step added nothing), and include the component's main job as it runs in Play mode (#84 had no step or test for Look At Target following a moving target).
- A check that changes or reads Position, Rotation or Scale builds its test objects from visible geometry, never empty GameObjects (#115): Unity's built-in cube with a smaller "Nose" cube on its front (+Z) face so a turn shows, no new materials, and clearly different shapes or starting values for objects that should end up looking different. A helper menu under `Tools/Manual Checks` builds them, not recorded in Undo, and frames them in the Scene view. Keep the Inspector values in the steps as the exact check.
- Test a component's every-frame behaviour in PlayMode, over several frames with the input changing, not only by calling its update method directly.
- A helper that makes a material which must use a texture: use `Universal Render Pipeline/Unlit` and set `_BaseMap`. `Sprites/Default` marks `_MainTex` as `PerRendererData`, so the material never saves the texture (#87's check showed no users for that reason).
- Count values in a check from the same call the feature uses (for example `AssetDatabase.GetDependencies(path, false)` for direct uses, not the recursive form), and say when the owner's folder may differ from a clean master.
- When master changes while a pull request waits for the owner's check (for example a commit that adds project assets), merge master into the branch whenever master changes, before the owner runs the check, or the check runs without them (#90 lacked #92's TextMesh Pro files).
- End with a clean-up step. Warn first if anything cannot be undone.

## Committing
Create your branch from current master: `git fetch origin` then `git switch -c <branch> origin/master`. Commit on that branch with a `feat:`/`fix:` message ending in the line `Committed by Edens Agent` (no Co-Authored-By line; the hook refuses it) and a body sentence saying no docs tier changed because notes live on the plan branch. If a hook refuses a commit, do not work around it: leave the work uncommitted and say so. Do not push, do not open a pull request, do not edit anything under `docs/`.

## Report
Short: branch, commit (or "uncommitted"), files changed, the parity inventory's drops, the four test result lines, `error CS` count, the draft's path, and anything you were unsure about or could not check.
