Part of #12

Child objects as states with one active at a time, state events, and an inspector with a button per state that also works outside Play mode.

**Package:** Core (runtime and editor).

**CoreUtils source** (under `coreutils-COPY/Packages/CoreUtils/`):
- `Runtime/StateMachine/*.cs (4 files)`
- `Runtime/Utils/OnStateChangeEvents.cs`
- `Editor/StateMachine/StateEditor.cs`
- `Editor/StateMachine/StateMachineEditor.cs`

## Depends on

- #15 Rebuild the utility and extension libraries
- #16 Rebuild the inspector attributes and editor base helpers

## Depended on by

- Nothing yet.

## Done when

It behaves like the CoreUtils original listed above, in the house code style (`_camelCase` fields, braces on their own line, UI Toolkit for new editor UI, the new Input System wherever input is read), with the bugs listed above fixed. Logic has automated tests, and the package's EditMode and PlayMode tests pass twice in Unity 6000.3.15f1. Anything only a person can check is listed as a manual check in the pull request.
