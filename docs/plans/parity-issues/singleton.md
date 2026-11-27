Part of #12

`Singleton<T>` (finds, loads from Resources, or creates one instance; never during quit), `SingletonScriptableObject<T>` and `AppTracker` (playing/quitting state and a quit event).

**Package:** Core (runtime).

**CoreUtils source** (under `coreutils-COPY/Packages/CoreUtils/`):
- `Runtime/Utils/Singleton.cs`
- `Runtime/Utils/SingletonScriptableObject.cs`
- `Runtime/Utils/AppTracker.cs`

**Notes:** Must also work with code reloading off on Play (reset static state at start-up, like game events).

## Depends on

- #15 Rebuild the utility and extension libraries

## Depended on by

- #21 Rebuild saving game variables
- #24 Rebuild the input components on the new Input System
- #27 Rebuild the motion and visual effect components
- #28 Rebuild the object lifecycle and scene components
- #30 Rebuild a live view of running waits

## Done when

It behaves like the CoreUtils original listed above, in the house code style (`_camelCase` fields, braces on their own line, UI Toolkit for new editor UI, the new Input System wherever input is read), with the bugs listed above fixed. Logic has automated tests, and the package's EditMode and PlayMode tests pass twice in Unity 6000.3.15f1. Anything only a person can check is listed as a manual check in the pull request.
