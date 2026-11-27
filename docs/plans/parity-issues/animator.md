Part of #12

Components that force or randomise animator states and set animator parameters.

**Package:** Core (runtime).

**CoreUtils source** (under `coreutils-COPY/Packages/CoreUtils/`):
- `Runtime/Utils/ForceAnimState.cs`
- `Runtime/Utils/RandomAnim.cs`
- `Runtime/Utils/SetAnimatorBase.cs`
- `Runtime/Utils/SetAnimatorBool.cs`
- `Runtime/Utils/SetAnimatorInt.cs`

**Notes:** `SetAnimatorBase` used the Delay system; rebuild it on the async wait helpers.

## Depends on

- #15 Rebuild the utility and extension libraries

## Depended on by

- Nothing yet.

## Done when

It behaves like the CoreUtils original listed above, in the house code style (`_camelCase` fields, braces on their own line, UI Toolkit for new editor UI, the new Input System wherever input is read), with the bugs listed above fixed. Logic has automated tests, and the package's EditMode and PlayMode tests pass twice in Unity 6000.3.15f1. Anything only a person can check is listed as a manual check in the pull request.
