Part of #12

Cancellable progress bars, including the step-by-step and counted kinds, for long editor jobs.

**Package:** Core (editor).

**CoreUtils source** (under `coreutils-COPY/Packages/CoreUtils/`):
- `Editor/Utils/ProgressBar.cs`

**Notes:** Set aside in the foundation (decision E). Blocking jobs need a cancellable modal bar; consider Unity's Progress API for background jobs.

## Depends on

- Nothing.

## Depended on by

- Asset Usages, Asset Dragnet, Find Missing Scripts, Asset Resaver

## Done when

It behaves like the CoreUtils original listed above, in the house code style (`_camelCase` fields, braces on their own line, UI Toolkit for new editor UI, the new Input System wherever input is read), with the bugs listed above fixed. Logic has automated tests, and the package's EditMode and PlayMode tests pass twice in Unity 6000.3.15f1. Anything only a person can check is listed as a manual check in the pull request.
