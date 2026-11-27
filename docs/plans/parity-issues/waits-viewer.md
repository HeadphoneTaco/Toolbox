Part of #12

CoreUtils' Delay inspector listed every running delay and its name while playing. The foundation replaced Delay with async waits, which have no such list.

**Package:** Core (editor).

**CoreUtils source** (under `coreutils-COPY/Packages/CoreUtils/`):
- `Editor/Delay/DelayEditor.cs`
- `Runtime/Delay/Delay.cs`

**Notes:** Decide the design first: track waits started through the Wait helpers (name, owner, time left) and show them in an editor window. Plain `Awaitable` waits cannot be listed.

## Depends on

- #15 Rebuild the utility and extension libraries
- #19 Rebuild Singleton and the app lifecycle tracker

## Depended on by

- Nothing yet.

## Done when

It behaves like the CoreUtils original listed above, in the house code style (`_camelCase` fields, braces on their own line, UI Toolkit for new editor UI, the new Input System wherever input is read), with the bugs listed above fixed. Logic has automated tests, and the package's EditMode and PlayMode tests pass twice in Unity 6000.3.15f1. Anything only a person can check is listed as a manual check in the pull request.
