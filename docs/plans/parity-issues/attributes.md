Part of #12

`[ReadOnly]` and `[ToggleButton]` with their drawers, the typed `Editor<T>` base class, shared editor styles, property helpers, the reorderable-list helper and the selection tracker.

**Package:** Core (runtime and editor).

**CoreUtils source** (under `coreutils-COPY/Packages/CoreUtils/`):
- `Runtime/Utils/ReadOnlyAttribute.cs`
- `Editor/Utils/ReadOnlyDrawer.cs`
- `Runtime/Utils/ToggleButtonAttribute.cs`
- `Editor/Utils/ToggleButtonAttributeEditor.cs`
- `Editor/Utils/AttributeDrawer.cs`
- `Editor/Utils/Editor.cs`
- `Editor/Utils/CustomEditorStyle.cs`
- `Editor/Utils/PropertyUtils.cs`
- `Editor/Utils/ReorderableListGUI.cs`
- `Editor/Utils/EditorSelectionTracker.cs`

**Notes:** Drawers in UI Toolkit.

## Depends on

- #15 Rebuild the utility and extension libraries

## Depended on by

- #20 Rebuild Asset Buckets
- #23 Rebuild the event and variable listener components
- #26 Rebuild the state machine
- #27 Rebuild the motion and visual effect components
- #31 Rebuild Asset Usages and its reference database
- #34 Rebuild the Find Missing Scripts window
- #43 Rebuild the Create C# Editor Script menu

## Done when

It behaves like the CoreUtils original listed above, in the house code style (`_camelCase` fields, braces on their own line, UI Toolkit for new editor UI, the new Input System wherever input is read), with the bugs listed above fixed. Logic has automated tests, and the package's EditMode and PlayMode tests pass twice in Unity 6000.3.15f1. Anything only a person can check is listed as a manual check in the pull request.
