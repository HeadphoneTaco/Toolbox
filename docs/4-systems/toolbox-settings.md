# Toolbox settings

Editor only. All file references are to `master`. Paths start at `Packages/com.toolbox.core/`.

## What it owns

Every Toolbox setting, and the one Project Settings page that shows them, Edit > Project Settings >
Toolbox. Settings are split into two scopes: shared settings saved with the project, and settings for
this machine only.

## How it works

- `ToolboxProjectSettings` (`Editor/Settings/ToolboxProjectSettings.cs:8`) is a `ScriptableSingleton`
  saved to `ProjectSettings/ToolboxProjectSettings.asset`, which is version controlled.
- `ToolboxUserSettings` (`Editor/Settings/ToolboxUserSettings.cs:8`) is saved under the user's
  preferences folder as `Toolbox/ToolboxUserSettings.asset`, which is not version controlled. It holds
  "log asset imports" and "disable asset bucket scanning".
- `ToolboxSettings` (`Editor/Settings/ToolboxSettings.cs:5`) is the static front door other code
  uses. Each setter saves only when the value really changed.
- `ToolboxSettingsProvider` (`Editor/Settings/ToolboxSettingsProvider.cs:13`, path `Project/Toolbox`)
  builds the page in UI Toolkit. Tools add their own blocks with `RegisterSharedSection` or
  `RegisterMachineSection`. The section headings are plain, "Shared" and "This machine only"; the
  explanation of where each is saved lives in the project wiki's Editor Tools page, section "Toolbox
  Settings" (decision 2026-12-05). Registered today:
  - Shared: Asset Resaver (`Packages/com.toolbox.tools/Editor/AssetResaver/ResaveSettingsSection.cs:17`)
    and Asset Usages (`Packages/com.toolbox.tools/Editor/AssetUsages/AssetUsagesSettingsSection.cs:15`).
  - This machine only: Editor Title
    (`Packages/com.toolbox.tools/Editor/TitleChanger/TitleChangerSettingsSection.cs:15`), saved as
    `Toolbox/ToolboxTitleChanger.asset` in the preferences folder.

## Invariants

- **A setting that one person's machine needs (logging, scanning) is a machine setting, never
  shared.** Otherwise one person switching off scanning would switch it off for everyone.
- **Tools register sections; they do not add their own settings pages.**

## Traps

- A tool's own `ScriptableSingleton` (for example `ResaveSettings`) writes its own file under
  `ProjectSettings/`. `ProjectSettings/ToolboxAssetResaver.asset` and
  `ProjectSettings/ToolboxAssetUsages.asset` are committed on master since #109 (issue #107), so they
  no longer turn up as untracked files. A new shared tool's file will, until it is committed too.
- `ProjectSettings/ToolboxProjectSettings.asset` is not on master (checked 2026-12-05 with
  `git ls-tree origin/master ProjectSettings/`): it holds only a schema version, and no code in the
  packages saves it yet (a search for `ToolboxProjectSettings` finds only its class and one test).
