Part of #12

Components that move, rotate, pulse, colour, follow, face, or lay out objects.

**Package:** Core (runtime and editor).

**CoreUtils source** (under `coreutils-COPY/Packages/CoreUtils/`):
- `Runtime/Utils/Bounce.cs`
- `Runtime/Utils/Pulse.cs`
- `Runtime/Utils/PulseMaterial.cs`
- `Runtime/Utils/ColorOffset.cs`
- `Runtime/Utils/RotateRigidbody.cs`
- `Runtime/Utils/RandomRotate.cs`
- `Runtime/Utils/RandomInitialRotation.cs`
- `Runtime/Utils/RotateWithTarget.cs`
- `Runtime/Utils/FollowTargets.cs`
- `Runtime/Utils/LookAtTarget.cs`
- `Editor/Utils/LookAtTargetEditor.cs`
- `Runtime/Utils/AlwaysOnTop.cs`
- `Runtime/Utils/DistributeChildren.cs`
- `Runtime/Utils/DistributeChildrenInGrid.cs`

**Notes:** `AlwaysOnTop` used the Delay system; rebuild it on the async wait helpers.

## Depends on

- #15 Rebuild the utility and extension libraries
- #16 Rebuild the inspector attributes and editor base helpers
- #19 Rebuild Singleton and the app lifecycle tracker

## Depended on by

- Nothing yet.

## Done when

It behaves like the CoreUtils original listed above, in the house code style (`_camelCase` fields, braces on their own line, UI Toolkit for new editor UI, the new Input System wherever input is read), with the bugs listed above fixed. Logic has automated tests, and the package's EditMode and PlayMode tests pass twice in Unity 6000.3.15f1. Anything only a person can check is listed as a manual check in the pull request.
