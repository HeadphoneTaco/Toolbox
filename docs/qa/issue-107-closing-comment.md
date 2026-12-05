Done in #109, merged to master as a7dda5cf.

- Both settings sections stay: "Shared" and "This machine only" keep their plain headings on **Edit > Project Settings > Toolbox**.
- The two shared settings files, `ProjectSettings/ToolboxAssetUsages.asset` and `ProjectSettings/ToolboxAssetResaver.asset`, are now committed with their default values.
- The explanation of where each section is saved is in the wiki's Editor Tools page, section "Toolbox Settings". It first went on the settings page itself; the owner found that awkward, so #109 took it back out.

Evidence: on #109's last commit (f4060d17), EditMode passed 681 with 1 skipped of 682 and PlayMode passed 237 of 237, each run twice on the ARM64 PC. The owner's manual check passed.

Closed by Edens Agent
