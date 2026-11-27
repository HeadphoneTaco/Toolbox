Part of #12

"Find All Uses in Project": a database of which assets use which, kept up to date on import, the Asset Usages and Asset Usage Analysis windows, and the settings switches. Also give `[AutoFillAsset]` its fast component-prefab search through the database again.

**Package:** Tools (editor).

**CoreUtils source** (under `coreutils-COPY/Packages/CoreUtils/`):
- `Editor/EditorTools/AssetUsages/*.cs (7 files)`
- `Editor/EditorTools/AssetUsages/SQLite4Unity/SQLite.cs`

**Notes:** Bug to fix: queries paste file paths into the SQL text, so a path containing a quote breaks them. Check the SQLite native library works on Windows ARM64 (this machine).

## Depends on

- #14 Restore converting game variable values to and from text
- #15 Rebuild the utility and extension libraries
- #16 Rebuild the inspector attributes and editor base helpers
- #17 Rebuild the progress bars

## Depended on by

- Nothing yet.

## Done when

It behaves like the CoreUtils original listed above, in the house code style (`_camelCase` fields, braces on their own line, UI Toolkit for new editor UI, the new Input System wherever input is read), with the bugs listed above fixed. Logic has automated tests, and the package's EditMode and PlayMode tests pass twice in Unity 6000.3.15f1. Anything only a person can check is listed as a manual check in the pull request.
