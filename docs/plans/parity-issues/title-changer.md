Part of #12

Adds version-control details to the Unity editor's window title.

**Package:** Tools (editor).

**CoreUtils source** (under `coreutils-COPY/Packages/CoreUtils/`):
- `Editor/Utils/UnityEditorTitleChanger.cs`

**Notes:** Windows only (user32 calls); check it on Windows ARM64. Consider Unity's `EditorApplication.updateMainWindowTitle`, which works on every platform.

## Depends on

- #15 Rebuild the utility and extension libraries
- #46 Resolve name clashes between CoreUtils string helpers and .NET's built-in string methods

## Depended on by

- Nothing yet.

## Done when

It behaves like the CoreUtils original listed above, in the house code style (`_camelCase` fields, braces on their own line, UI Toolkit for new editor UI, the new Input System wherever input is read), with the bugs listed above fixed. Logic has automated tests, and the package's EditMode and PlayMode tests pass twice in Unity 6000.3.15f1. Anything only a person can check is listed as a manual check in the pull request.
