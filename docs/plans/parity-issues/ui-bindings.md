Part of #12

Bindings between UI controls and game variables (button, toggle, slider, dropdown, value text, anti-aliasing option), canvas-group and text fades, and the aspect-ratio lock.

**Package:** Core (runtime and editor).

**CoreUtils source** (under `coreutils-COPY/Packages/CoreUtils/`):
- `Runtime/UI/*.cs (9 files)`
- `Editor/UI/ToggleBindingEditor.cs`

**Notes:** `FadeCanvasGroup` and `TextFade` used the Delay system; rebuild them on the async wait helpers.

## Depends on

- #14 Restore converting game variable values to and from text
- #15 Rebuild the utility and extension libraries

## Depended on by

- Nothing yet.

## Done when

It behaves like the CoreUtils original listed above, in the house code style (`_camelCase` fields, braces on their own line, UI Toolkit for new editor UI, the new Input System wherever input is read), with the bugs listed above fixed. Logic has automated tests, and the package's EditMode and PlayMode tests pass twice in Unity 6000.3.15f1. Anything only a person can check is listed as a manual check in the pull request.
