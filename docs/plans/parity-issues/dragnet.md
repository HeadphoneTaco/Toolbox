Part of #12

Batch rename and move of assets (and plain files) with ordered regex rules, a folder-tree preview and moves that keep asset IDs.

**Package:** Tools (editor).

**CoreUtils source** (under `coreutils-COPY/Packages/CoreUtils/`):
- `Editor/EditorTools/AssetDragnet/Scripts/*.cs (8 files)`

## Depends on

- #17 Rebuild the progress bars
- #15 Rebuild the utility and extension libraries

## Depended on by

- Nothing.

## Done when

It behaves like the CoreUtils original listed above, in the house code style (`_camelCase` fields, braces on their own line, UI Toolkit for new editor UI, the new Input System wherever input is read), with the bugs listed above fixed. Logic has automated tests, and the package's EditMode and PlayMode tests pass twice in Unity 6000.3.15f1. Anything only a person can check is listed as a manual check in the pull request.
