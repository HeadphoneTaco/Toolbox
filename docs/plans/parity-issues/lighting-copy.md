Part of #12

Copies one scene's lighting and render settings and pastes them into another.

**Package:** Tools (editor).

**CoreUtils source** (under `coreutils-COPY/Packages/CoreUtils/`):
- `Editor/Utils/CopyLightingSettings.cs`

**Notes:** It reaches Unity internals by reflection; check they still exist in Unity 6.

## Depends on

- Nothing.

## Depended on by

- Nothing yet.

## Done when

It behaves like the CoreUtils original listed above, in the house code style (`_camelCase` fields, braces on their own line, UI Toolkit for new editor UI, the new Input System wherever input is read), with the bugs listed above fixed. Logic has automated tests, and the package's EditMode and PlayMode tests pass twice in Unity 6000.3.15f1. Anything only a person can check is listed as a manual check in the pull request.
