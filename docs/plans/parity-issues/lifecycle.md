Part of #12

Components that destroy, hide, disable or randomly show objects, pause, lock the cursor, load scenes additively, sort canvases and raise trigger events.

**Package:** Core (runtime).

**CoreUtils source** (under `coreutils-COPY/Packages/CoreUtils/`):
- `Runtime/Utils/DestroyAfterTime.cs`
- `Runtime/Utils/DestroyOnAwake.cs`
- `Runtime/Utils/HideOnAwake.cs`
- `Runtime/Utils/DisableInBuild.cs`
- `Runtime/Utils/DisableInRelease.cs`
- `Runtime/Utils/ShowRandomly.cs`
- `Runtime/Utils/RandomObjectSelection.cs`
- `Runtime/Utils/PauseOnEnable.cs`
- `Runtime/Utils/ForceCursorLock.cs`
- `Runtime/Utils/AdditiveSceneLoader.cs`
- `Runtime/Utils/CanvasSorter.cs`
- `Runtime/Utils/CanvasSorterManager.cs`
- `Runtime/Utils/TriggerEvents.cs`

## Depends on

- #15 Rebuild the utility and extension libraries
- #19 Rebuild Singleton and the app lifecycle tracker

## Depended on by

- Nothing yet.

## Done when

It behaves like the CoreUtils original listed above, in the house code style (`_camelCase` fields, braces on their own line, UI Toolkit for new editor UI, the new Input System wherever input is read), with the bugs listed above fixed. Logic has automated tests, and the package's EditMode and PlayMode tests pass twice in Unity 6000.3.15f1. Anything only a person can check is listed as a manual check in the pull request.
