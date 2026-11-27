Part of #12

Bring back `Parse` and a settable `ValueString` on every game variable type, using invariant culture for numbers as CoreUtils did.

**Package:** Core (runtime).

**CoreUtils source** (under `coreutils-COPY/Packages/CoreUtils/`):
- `Runtime/GameVariables/BaseGameVariable.cs`
- `Runtime/GameVariables/GameVariable*.cs`

**Notes:** Dropped in the foundation because only the save system used it; restored because saving is coming back.

## Depends on

- #15 Rebuild the utility and extension libraries

## Depended on by

- #21 Rebuild saving game variables
- #25 Rebuild the UI bindings
- #31 Rebuild Asset Usages and its reference database

## Done when

It behaves like the CoreUtils original listed above, in the house code style (`_camelCase` fields, braces on their own line, UI Toolkit for new editor UI, the new Input System wherever input is read), with the bugs listed above fixed. Logic has automated tests, and the package's EditMode and PlayMode tests pass twice in Unity 6000.3.15f1. Anything only a person can check is listed as a manual check in the pull request.
