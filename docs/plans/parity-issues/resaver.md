Part of #12

Forces selected or all assets to re-save in the current format, with Perforce handling.

**Package:** Tools (editor).

**CoreUtils source** (under `coreutils-COPY/Packages/CoreUtils/`):
- `Editor/Utils/AssetResaver.cs`
- `Editor/Utils/AssetResaver.Resaver.cs`

## Depends on

- #15 Rebuild the utility and extension libraries
- #17 Rebuild the progress bars

## Depended on by

- Nothing yet.

## Done when

It behaves like the CoreUtils original listed above, in the house code style (`_camelCase` fields, braces on their own line, UI Toolkit for new editor UI, the new Input System wherever input is read), with the bugs listed above fixed. Logic has automated tests, and the package's EditMode and PlayMode tests pass twice in Unity 6000.3.15f1. Anything only a person can check is listed as a manual check in the pull request.
