## What happens

In the Object Bookmarks window (**Tools > Toolbox > Object Bookmarks**), a bookmarked scene object shows only its hierarchy path. The owner ran the ARM64 re-run of pull request #57's manual check (part 1b of #88) in `Assets/New Scene.unity`. In step 3 they bookmarked `BmChild`, a child of `BmParent`, and the row read `BmParent/BmChild`. Nothing on the row says which scene the object is in.

The owner wants the scene name at the start of the row. In that check the row should read `New Scene/BmParent/BmChild`.

## Where

`Packages/com.toolbox.tools/Editor/Bookmarks/`:

- `BookmarkResolver.Create` (`BookmarkResolver.cs` line 39) saves only `go.FullName(FullName.Parts.FullScenePath)`, the hierarchy path. The scene isn't saved at all.
- `BookmarkResolver.GetDisplayName` (lines 94 to 109) shows that path as it is.
- `BookmarkResolver.ResolveSceneObject` (lines 63 to 91) searches every loaded scene, and the first match wins. Its own comment says this happens because the path has no scene name.
- `ObjectBookmark` (`ObjectBookmark.cs`) holds a kind and one reference string.
- `BookmarkKeys` (`BookmarkStorage.cs`, from line 57) uses the same EditorPrefs key names as CoreUtils, so bookmarks saved by CoreUtils still load.

## Change

- When a scene object is bookmarked, also save its scene's asset path, for example `Assets/New Scene.unity`. Use a new EditorPrefs key next to the existing ones: `..._Item{n}_Scene`. The existing key names stay unchanged, so bookmarks saved by CoreUtils and by the current version still load.
- Show a scene row as the scene's name (its file name without `.unity`), a slash, then the hierarchy path: `New Scene/BmParent/BmChild`.
- A scene that has never been saved has no asset path. Show it as `Untitled`, which is the name Unity's Hierarchy uses.
- A bookmark saved without a scene (an older one) still shows only the hierarchy path. It is still found in any loaded scene, as now.
- A bookmark saved with a scene is looked for only in that scene. When that scene isn't loaded, the row is grey, the same as a scene object that can't be found today. This also fixes the "first match in the first scene wins" problem when two open scenes have objects with the same path.
- The asset rows, the duplicate check and the row order are unchanged. Two bookmarks count as duplicates only when the scene and the path both match.

## Done when

- In the #57 manual check, bookmarking `BmChild` in `Assets/New Scene.unity` gives the row `New Scene/BmParent/BmChild`.
- Closing and reopening the window, and restarting Unity, keep the scene name on the row.
- EditMode tests cover four cases:
  - The display name includes the scene name.
  - A bookmark saved with no scene key still loads and shows the path alone.
  - The same path in two loaded scenes resolves to the bookmark's own scene.
  - A bookmark whose scene isn't loaded counts as missing.
- EditMode and PlayMode pass twice.
- The owner reruns pull request #57's manual check, with step 3b expecting `New Scene/BmParent/BmChild`.

## Depends on

Nothing.

## Depended on by

Nothing. It is one of the findings from #88's part 1b, like #105, #106, #111, #112 and #113. Build it after the part 1b pass, as with those.

Opened by Edens Agent
