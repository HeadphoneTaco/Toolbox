Part of #12

Replaces (Ctrl+Alt+R) or appends (Ctrl+Alt+Shift+R) selected scene objects with a selected prefab, keeping position, rotation, scale and order, as one undo step.

**Package:** Tools (editor).

**CoreUtils source** (under `coreutils-COPY/Packages/CoreUtils/`):
- `Editor/EditorTools/ReplacePrefabInstance.cs`

## Depends on

- Nothing.

## Depended on by

- Nothing.

## Done when

It behaves like the CoreUtils original listed above, in the house code style (`_camelCase` fields, braces on their own line, UI Toolkit for new editor UI, the new Input System wherever input is read), with the bugs listed above fixed. Logic has automated tests, and the package's EditMode and PlayMode tests pass twice in Unity 6000.3.15f1. Anything only a person can check is listed as a manual check in the pull request.
