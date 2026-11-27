Part of #12

The `Keyboard` key-binding service and the components that raise events or quit on key presses and mouse clicks.

**Package:** Core (runtime).

**CoreUtils source** (under `coreutils-COPY/Packages/CoreUtils/`):
- `Runtime/Utils/Keyboard.cs`
- `Runtime/Utils/RaiseEventOnKeyPress.cs`
- `Runtime/Utils/RaiseGameEventOnInput.cs`
- `Runtime/Utils/EscapeQuit.cs`
- `Runtime/Utils/EventOnMouseDown.cs`

**Notes:** CoreUtils reads Unity's old input system (`KeyCode`, `Input`); the house standards require the new Input System, so key bindings map onto Input System controls or actions.

## Depends on

- #15 Rebuild the utility and extension libraries
- #19 Rebuild Singleton and the app lifecycle tracker

## Depended on by

- Nothing yet.

## Done when

It behaves like the CoreUtils original listed above, in the house code style (`_camelCase` fields, braces on their own line, UI Toolkit for new editor UI, the new Input System wherever input is read), with the bugs listed above fixed. Logic has automated tests, and the package's EditMode and PlayMode tests pass twice in Unity 6000.3.15f1. Anything only a person can check is listed as a manual check in the pull request.
