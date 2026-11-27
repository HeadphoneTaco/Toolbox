Refs #5 (part of #1)

## What this adds

Shared editor helpers in `com.toolbox.core`:

- **Toolbox settings page** under Edit > Project Settings > Toolbox, with a "Shared" section (saved in `ProjectSettings/`, shared with the team) and a "This machine only" section (saved per user). Later tools add their own sections through `RegisterSharedSection` and `RegisterMachineSection`. First setting: "Log asset imports" (this machine only, off by default), which the asset change hub (#3) will read.
- **AutoFill attributes** for game scripts: `[AutoFill]`, `[AutoFillFromParent]`, `[AutoFillFromChildren]`, `[AutoFillFromScene]`. When the Inspector shows an empty field with one of these, it fills it from the object, its parents, its children (nearest first) or the scene, including switched-off objects. It never fills in Play mode or on list elements, and never re-assigns an equal value.
- **`[AutoFillAsset]`**: an object field plus a button that opens a searchable list of matching project assets (Unity's `AdvancedDropdown`). Without `CanBeNull`, it assigns the first match or the one named by `DefaultName`.

## Changes from CoreUtils

- CoreUtils found component prefabs through its asset-usage database; that tool is not built yet, so this searches prefabs with `AssetDatabase.FindAssets` (as the plan says).
- `SearchFilter` now adds the asset type automatically unless the filter already contains its own `t:`. CoreUtils' check could never pass, so its type was always replaced.
- The drawers use an object field bound to the property rather than a property field, which avoids a drawer drawing itself.
- The shared settings file has no settings yet, only a version number for future changes.

## Evidence

Run in batch mode on a separate checkout with the `unity` command-line tool, Unity 6000.3.15f1:

- EditMode, first run: `result="Passed" total="17" passed="17" failed="0"`.
- EditMode, second run: `result="Passed" total="17" passed="17" failed="0"`.
- PlayMode: `result="Passed" total="2" passed="2" failed="0"` (the existing smoke tests).
- No `error CS` lines in the Unity logs.

## Needs a manual check (not covered by tests)

The drawers only run inside an open Inspector, so these need a person. First, open the project with this branch checked out (`AjsAgent/foundation-step4-editor-helpers`), because `master` does not have this code until it merges.

1. Add `using Toolbox.Core;` at the top of a MonoBehaviour script and the field `[AutoFillFromChildren] public Rigidbody body;`, add a Rigidbody to a child object, then select the parent. The field fills. In Play mode it does not.
2. In the same script, put `[AutoFillAsset]` on a ScriptableObject field. The first matching asset is assigned, and the button opens a searchable list.
3. Open Edit > Project Settings > Toolbox. Both sections show, and the "Log asset imports" toggle keeps its value after closing and reopening the window.
