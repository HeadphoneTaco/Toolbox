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
  `RegisterMachineSection`; the Asset Resaver does this
  (`Packages/com.toolbox.tools/Editor/AssetResaver/ResaveSettingsSection.cs:17`).

## Invariants

- **A setting that one person's machine needs (logging, scanning) is a machine setting, never
  shared.** Otherwise one person switching off scanning would switch it off for everyone.
- **Tools register sections; they do not add their own settings pages.**

## Traps

- A tool's own `ScriptableSingleton` (for example `ResaveSettings`) writes its own file under
  `ProjectSettings/`. That is why `ProjectSettings/ToolboxAssetResaver.asset` appears as a new
  untracked file in a project folder after the resaver runs.
