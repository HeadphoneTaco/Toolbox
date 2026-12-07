## What happens

In an asset bucket's Inspector, an empty **Folder** row shows the text `<null>` beside its object field. A new **Text Asset Bucket** starts with one empty row, so this is the first thing a user sees. The owner noticed it during the ARM64 re-run of pull request #78's manual check (part 1b of #88), at step 2, and took it for an error. It is a programmer's placeholder, not an error. It shouldn't be shown to users.

## Where

`Packages/com.toolbox.core/Editor/AssetBuckets/BucketInspectorBuilder.cs`:

- Line 171: each Folder row adds a label after its object field. The label shows the folder's location, or `" <null> "` when the row has no folder.
- Lines 23 to 27: `FolderOf` also returns `" <null> "` for a null path. It is a public method, so tests or other code may rely on that value.

Both asset-bucket Inspectors share this builder (`AssetBucketEditor` and `AssetRefBucketEditor`), so the change covers every bucket type that has a Folder list.

## Change

- For a row with no folder, show `(no folder)` in Unity's grey secondary-text colour, so the row reads as waiting for input rather than broken.
- Give the label a tooltip, "Drag a folder from the Project window onto this field.".
- Make `FolderOf` return an empty string for a null path, and add the `(no folder)` text in the row instead. First check every caller and test of `FolderOf` with a search, and list them in the pull request.
- Leave the rows that do have a folder unchanged.

## Done when

- A new Text Asset Bucket's empty Folder row shows a grey `(no folder)` with the tooltip, and no `<null>` anywhere.
- A Prefab Reference Bucket's empty row shows the same.
- A searched list of `FolderOf` callers is in the pull request, and none of them breaks.
- An EditMode test checks the empty row's label text.
- EditMode and PlayMode pass twice.
- The owner opens a new Text Asset Bucket and confirms the row reads clearly.

## Depends on

Nothing.

## Depended on by

Nothing. It is one of the findings from #88's part 1b, alongside #111 to #119. Build it after the part 1b pass, as with those.

Opened by Edens Agent
