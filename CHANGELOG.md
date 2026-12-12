# Changelog

What changed in this repo, newest first. One line per change: plain words first, exact detail after.

Each release has its own heading with its release date. Changes not yet released sit under Unreleased. Entries are grouped by the day they reached master, and each line names the pull request that brought it in.

## Unreleased

Nothing yet.

## 1.0.0 (2026-12-12)

- Starts this changelog, filled in from master's history and the merged pull requests.

### 2026-12-12

- Version 1.0.0: both packages' package.json files at 1.0.0, Toolbox Tools now depends on Toolbox Core 1.0.0, and the README shows how to stay on the v1.0.0 release (#138, issue #137).
- Asset Resaver no longer saves an open scene after Don't Save: when `.unity` is not skipped and an open scene in the resave list still has unsaved changes after Unity's save prompt (Unity returns true for both Save and Don't Save), that scene is skipped, left open and still unsaved, and the summary line counts it, for example `..., 0 scenes resaved, 1 scene skipped because its changes were not saved.` (`2 scenes skipped because their changes were not saved.` for two); open scenes without changes, scenes that are not open and Cancel behave as before (#136, issue #135).

### 2026-12-11

- Replace Prefab Instance now gives each new instance the replaced object's icon (the one set with the Inspector's icon button), so the icon survives the replace; Undo brings back the original with its icon and Redo gives the instance the icon again. An object with no icon leaves the instance with the prefab's own icon, only the object's own icon is copied (not its children's), and Append Prefab Instance is unchanged (#128, issue #117).
- The packages now install into an empty Unity 6000.3 project. Toolbox Core declares the two Unity packages it needs (`com.unity.inputsystem` 1.19.0 and `com.unity.ugui` 2.0.0); without them a git install stopped with 147 compile errors. The tests move out of both packages into `Packages/com.toolbox.tests`, a development-only package that is never published, so no install brings them in; copying the two package folders into a project without the Test Framework used to fail with 4,338 errors from them. The README gets requirements and step-by-step install instructions for the Package Manager window, `manifest.json` and a folder copy (#130, issue #129).
- An empty Folder row in an asset bucket's Inspector (Text Asset Bucket, Prefab Reference Bucket and the other buckets with a Folder list) now shows dimmer grey `(no folder)` text with the tooltip "Drag a folder from the Project window onto this field." instead of `<null>`; `BucketInspectorBuilder.FolderOf(null)` now returns an empty string, and a folder or asset directly in `Assets` now shows no location instead of the word `Assets`; deeper locations are unchanged (#131, issue #120).
- Asset Resaver now resaves scene files properly when `.unity` is removed from Skipped extensions: each scene is opened, saved and closed again (unless it was already open), instead of being loaded as an ordinary asset, which logged `Do not use ReadObjectThreaded on scene objects!` and counted the scene as resaved without saving it. If an open scene has unsaved changes, Unity's save prompt appears once first; Cancel skips the scenes and the summary says so, and unsaved changes are never discarded. The open scenes and the active scene are the same afterwards, a read-only scene counts as not editable (skipped), Cancel stops between scenes, and the summary line gains a scene count (`..., 3 scenes resaved.`). With the default settings nothing changes (#132, issue #119).
- The Instant High-Res Screenshot Window now reports saved paths with forward slashes only, for example `Saved Assets/ShotCheck/check_600x300.png` and `Took screenshot to: Assets/ShotCheck/check_600x300.png` (it showed a backslash before the file name), also for a folder outside the project and for numbered `_1`, `_2` names (#133, issue #105).
- The Asset Usages window sizes its two lists by the names they hold instead of splitting the width in half: each column is as wide as its longest button text (measured with the button's own style) plus the list's scroll bar, never wider, and in a window too narrow for both the list with the longer names gives way first while the other keeps its full width, and once the two are equal both shrink together; leftover width stays empty after the right column. The widths are measured again when the lists change and when the window is resized (#134, issue #106).

### 2026-12-10

- Object Bookmarks scene rows now start with the scene name, for example `New Scene/BmParent/BmChild` (`Untitled/...` for a scene never saved). The scene's asset path is saved under a new `..._Item{n}_Scene` EditorPrefs key beside the existing ones; a bookmark with a scene is looked for only in that scene and turns grey when it isn't loaded, so the same path in two open scenes no longer picks the first scene's object. Older bookmarks without the key still load, show the path alone and are found in any loaded scene. Scene rows also get an arrow that opens their scene, as double-clicking the .unity file does (#127, issue #114).

### 2026-12-07

- The Motion tests that check no material is cloned now count only materials a test could have made, so a material the editor creates on its own no longer fails them; they still catch a cloned material (#124, issue #121).
- Adds an Include Administrator switch for the editor title, on by default and Windows only: when Unity runs as administrator it keeps or removes Unity's "Administrator: " prefix, read from the real window text, and the title is now rewritten through Windows whenever the wanted text differs from Unity's, so the prefix also survives hiding the graphics API tag (#123, issue #122).
- The Transcribe Components window is easier to read: Source and Target headings, component rows labelled with the component type and its icon, bold object names, a fixed target column that lines up at every depth, tooltips on every `->` button, and "(added on transcribe)" in place of "(will be added)", a Refresh button, and the list refreshes itself after undo and redo (#125, issue #113).
- Asset Dragnet keeps its whole Refresh button in a narrow docked window, with or without a config, and wraps the "No Dragnet configs" note, the change details and the path lists (full path as a tooltip), and every foldout title, rule titles and folder names included, wraps the same way, while Refresh keeps its own height beside a tall wrapped note; each rule now has a gap and a divider line between Name and Find Regex (#126, issues #111 and #112).

### 2026-12-05

- Commits the shared Asset Usages and Asset Resaver settings files, so a fresh clone starts with the same shared settings: `ProjectSettings/ToolboxAssetUsages.asset` and `ProjectSettings/ToolboxAssetResaver.asset` (#109, issue #107). The wiki's Editor Tools page now explains the two sections of the Toolbox settings page.

### 2026-12-04

- The editor title changer gets a switch for each part of the title: project name, scene name, build target, Unity version, version control info and, on Windows, Unity's graphics tag such as `<DX12>`. With every switch off the title bar is blank (#103, issue #86).
- Sort Siblings now says how deep it sorts, and a new item sorts every level (#102, issue #71).
- The Instant Screenshot window's Save Folder field accepts a folder dropped from the Project window or File Explorer (#99, issue #64).
- Copy and Paste Lighting Settings names the scenes it copies from and to, with a Console line and a Scene view note (#98, issue #67).
- Clears the Toolbox compiler warnings (#97, issue #66).
- Renames six Tools menu items so each says what it acts on (#96, issues #68, #69, #70, #72, #73 and #74). Apply and Revert Selected Overrides were dropped, because Unity's own Overrides dropdown already handles several instances.

### 2026-12-03

- Rebuilds the option stack and the variable initializer (#94, issue #22).
- Rebuilds saving game variables (#93, issue #21).
- Removes the AI Assistant package from the project (98c83cea, `Packages/manifest.json`).
- Makes the Force Cursor Lock start test editor-only, so test runs in a built player pass (#90, issue #89).
- Commits the TextMesh Pro essential resources, 82 files under `Assets/TextMesh Pro` (#92, issue #91).
- Rebuilds Asset Usages and its reference database, on SQLite 3.54.1 for x64 and ARM64 (#87, issue #31).

### 2026-12-01

- Rebuilds the editor title changer (#85, issue #39).
- Rebuilds the motion and visual effect components (#84, issue #27).
- Rebuilds the state machine (#83, issue #26).
- Rebuilds the input components on the new Input System (#82, issue #24).
- Rebuilds the event and variable listener components (#81, issue #23).

### 2026-11-30

- Rebuilds the UI bindings, fades and aspect-ratio lock (#80, issue #25).

### 2026-11-29

- Rebuilds the object lifecycle and scene components (#79, issue #28).
- Rebuilds Asset Buckets (#78, issue #20).
- Rebuilds the Create C# Editor Script menu (#77, issue #43).
- Rebuilds the Find Missing Scripts window (#76, issue #34).
- Renames the string helpers whose names clash with .NET's built-in methods (#75, issue #46).
- Rebuilds Delete Empty Folders (#63, issue #42).
- Rebuilds Copy and Paste Lighting Settings (#62, issue #41).
- Rebuilds the Asset Resaver (#61, issue #40).
- Rebuilds the scene editing commands (#60, issue #37).
- Rebuilds the Instant Screenshot window (#59, issue #38).
- Rebuilds Replace and Append Prefab Instance (#58, issue #36).

### 2026-11-28

- Adds the repo README with a project overview, credits and the licence (06531877, b8e24c09).
- Adds the working notes under `docs/` (f6043709).
- Rebuilds the Object Bookmarks window (#57, issue #35).
- Rebuilds the Transcribe Components wizard (#56, issue #33).
- Rebuilds Asset Dragnet (#55, issue #32).
- Rebuilds the animator helpers (#54, issue #29).
- Rebuilds the rest of the searchable popup (#53, issue #18).
- Restores converting game variable values to and from text (#52, issue #14).
- Restores the import events and the unbatched change event (#51, issue #13).
- Rebuilds the inspector attributes and editor base helpers (#50, issue #16).
- Rebuilds Singleton and the app lifecycle tracker (#49, issue #19).

### 2026-11-27

- Runs the reset-on-Play test only in the editor (#48, issue #47).
- Adds the utility and extension libraries (#45, issue #15).
- Adds cancellable pop-up progress bars (#44, issue #17).
- Adds game events and variables (#11, Foundation step 3).
- Adds the batched asset change hub (#10, Foundation step 2).
- Adds async wait helpers to replace Delay (#9, Foundation step 5).
- Adds the settings page, AutoFill and the searchable dropdown (#8, Foundation step 4).
- Adds the Core and Tools package skeletons, `com.toolbox.core` and `com.toolbox.tools` (#7, Foundation step 1).

### 2026-11-26

- Creates the repo with its licence, its `.gitignore` and the Unity 6000.3.15f1 project (04003869, 7a180367, 683fd2ff).
