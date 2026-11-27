Part of #12

Tools menu commands: Group (Ctrl+G), Ungroup (Ctrl+Shift+G), Zero Selected (Ctrl+Shift+Z), Zero to Children Center, Sort Siblings, Apply Selected (Ctrl+Shift+A), Revert Selected, Really Break Prefab Instance, Select Source Prefab, Reset Child Transform Overrides, Save Project Shortcut.

**Package:** Tools (editor).

**CoreUtils source** (under `coreutils-COPY/Packages/CoreUtils/`):
- `Editor/Utils/EditorUtils.cs`
- `Editor/Utils/PrefabUtils.cs`

**Notes:** Bug to fix: Apply Selected never applies anything; it only raises events nothing listens to. Zero also resets scale, which CoreUtils' docs did not say; document it.

## Depends on

- #15 Rebuild the utility and extension libraries

## Depended on by

- Nothing yet.

## Done when

It behaves like the CoreUtils original listed above, in the house code style (`_camelCase` fields, braces on their own line, UI Toolkit for new editor UI, the new Input System wherever input is read), with the bugs listed above fixed. Logic has automated tests, and the package's EditMode and PlayMode tests pass twice in Unity 6000.3.15f1. Anything only a person can check is listed as a manual check in the pull request.
