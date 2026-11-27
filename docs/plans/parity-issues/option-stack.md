Part of #12

`OptionStackBool` (a bool that several objects push and pop values onto; the latest wins) and `InitGameVariables` (initialises every variable in a bucket on Awake).

**Package:** Core (runtime).

**CoreUtils source** (under `coreutils-COPY/Packages/CoreUtils/`):
- `Runtime/GameVariables/OptionStackBool.cs`
- `Runtime/GameVariables/InitGameVariables.cs`

## Depends on

- #20 Rebuild Asset Buckets

## Depended on by

- Nothing yet.

## Done when

It behaves like the CoreUtils original listed above, in the house code style (`_camelCase` fields, braces on their own line, UI Toolkit for new editor UI, the new Input System wherever input is read), with the bugs listed above fixed. Logic has automated tests, and the package's EditMode and PlayMode tests pass twice in Unity 6000.3.15f1. Anything only a person can check is listed as a manual check in the pull request.
