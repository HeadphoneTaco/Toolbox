Part of #12

`Storage` (saves chosen variables to a JSON file) and `SaveLoadVariables` (saves a bucket of variables to PlayerPrefs, with a reset-progress event).

**Package:** Core (runtime).

**CoreUtils source** (under `coreutils-COPY/Packages/CoreUtils/`):
- `Runtime/GameVariables/Storage.cs`
- `Runtime/GameVariables/SaveLoadVariables.cs`

**Notes:** Bugs to fix: `Storage` matches saved values by list position, so reordering the list loads values into the wrong variables; it writes inside `Application.dataPath`, which is read-only in builds on several platforms.

## Depends on

- #14 Restore converting game variable values to and from text
- #15 Rebuild the utility and extension libraries
- #19 Rebuild Singleton and the app lifecycle tracker
- #20 Rebuild Asset Buckets

## Depended on by

- Nothing yet.

## Done when

It behaves like the CoreUtils original listed above, in the house code style (`_camelCase` fields, braces on their own line, UI Toolkit for new editor UI, the new Input System wherever input is read), with the bugs listed above fixed. Logic has automated tests, and the package's EditMode and PlayMode tests pass twice in Unity 6000.3.15f1. Anything only a person can check is listed as a manual check in the pull request.
