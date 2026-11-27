Part of #12

The components that connect game events and variables to objects: show, hide, enable, toggle, set animator values, map floats to bools, raise events on enter or enable, and play sounds.

**Package:** Core (runtime).

**CoreUtils source** (under `coreutils-COPY/Packages/CoreUtils/`):
- `Runtime/Utils/EnableOnBool.cs`
- `Runtime/Utils/OnFloatEventToBool.cs`
- `Runtime/Utils/OnGameEventSetActive.cs`
- `Runtime/Utils/OnGameEventSetAnimator.cs`
- `Runtime/Utils/OnGameVariableSetActive.cs`
- `Runtime/Utils/OnGameVariableSetEnabled.cs`
- `Runtime/Utils/OnGameVariableToggle.cs`
- `Runtime/Utils/OnVariableBoolEvents.cs`
- `Runtime/Utils/OnVariableFloatEvents.cs`
- `Runtime/Utils/OnVariableStringEvents.cs`
- `Runtime/Utils/QuitEventHandler.cs`
- `Runtime/Utils/SendGameEventOnEnter.cs`
- `Runtime/Utils/SetBoolOnEnable.cs`
- `Runtime/Utils/SetGameEventBoolWhenEnabled.cs`
- `Runtime/Utils/TriggerSound.cs`
- `Editor/Utils/TriggerSoundEditor.cs`

**Notes:** `GameEventSender` and `OnGameEventDoAction` are already built.

## Depends on

- #15 Rebuild the utility and extension libraries
- #16 Rebuild the inspector attributes and editor base helpers

## Depended on by

- Nothing yet.

## Done when

It behaves like the CoreUtils original listed above, in the house code style (`_camelCase` fields, braces on their own line, UI Toolkit for new editor UI, the new Input System wherever input is read), with the bugs listed above fixed. Logic has automated tests, and the package's EditMode and PlayMode tests pass twice in Unity 6000.3.15f1. Anything only a person can check is listed as a manual check in the pull request.
