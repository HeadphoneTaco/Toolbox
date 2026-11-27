Part of #12

Finds missing scripts in the open scenes or in every prefab, counts them, and removes them.

**Package:** Tools (editor).

**CoreUtils source** (under `coreutils-COPY/Packages/CoreUtils/`):
- `Editor/EditorTools/FindMissingScriptsWindow.cs`

## Depends on

- #15 Rebuild the utility and extension libraries
- #16 Rebuild the inspector attributes and editor base helpers

## Depended on by

- Nothing yet.

## Done when

It behaves like the CoreUtils original listed above, in the house code style (`_camelCase` fields, braces on their own line, UI Toolkit for new editor UI, the new Input System wherever input is read), with the bugs listed above fixed. Logic has automated tests, and the package's EditMode and PlayMode tests pass twice in Unity 6000.3.15f1. Anything only a person can check is listed as a manual check in the pull request.
