# Handoff: AjsAgent/parity-25-ui-bindings

## What the work is for
CoreUtils parity (parent #12), round 3, plan step 3d: rebuild the UI bindings in com.toolbox.core (button, toggle, slider, dropdown, value text and anti-aliasing option bound to game variables), the canvas-group and text fades, the aspect-ratio lock, and the ToggleBinding editor (now UI Toolkit).

## Where it stands
Built by a builder (feat 6c358b7, test fix 4b83127: 9 components in Runtime/UI, the editor in Editor/UI, tests in Tests/Runtime/UI and Tests/Editor/UI). No Delay calls left: the fades use the Toolbox wait helpers. Bugs fixed, each with a test: listeners never removed, anti-aliasing choice lost on a quality change, ButtonBinding.Text with no label, an unparseable dropdown option, a bad number format, a zero aspect ratio, Hide with no fade running. The legacy "tap" input to skip a text fade became any pointer press via the new Input System. Shared files touched: Runtime/Toolbox.Core.asmdef (adds UnityEngine.UI, Unity.TextMeshPro, Unity.InputSystem) and Tests/Runtime/Toolbox.Core.Tests.PlayMode.asmdef (adds UnityEngine.UI, Unity.TextMeshPro). I checked its result files, which name its worktree: the clean runs are EditMode 532/533 twice and PlayMode 96/96 twice; one earlier EditMode and one earlier PlayMode run each failed one of the builder's own new tests, fixed before the clean runs. Pushed, pull request #80 opened with a note on the asmdef overlap, #25 labelled needs review, branch released from the builder's worktree (.claude/worktrees/agent-a50bae401bdee2a24, still on disk).

Since then (all on this branch, pushed, head 42c1826; the owner's main folder is on this branch at 42c1826): master merged in as f9b6aab (#79's asmdef overlap resolved, all three references kept). The owner's check found and we fixed: DropDownBinding warned for an empty or null variable value (ebe8348, 6e3b5e3: it now checks BoxedValue and stays quiet; test Dropdown_EmptyVariableValue_StaysQuiet_MissingValueWarns); the helper's value text was too narrow for "Medium" (now 180 wide), AntiAliasing had no Console line or value text (helper now ticks Debug Log on it and adds a value text, step 4e); a Quality starting value found empty once could not be reproduced (the helper now logs "UiBindingsCheck: Quality starting value is Medium", which the owner saw); LockAspectRatio left the old frame in the bars and only refreshed on resize (42c1826: a hidden "Aspect Ratio Bars" camera clears the bars in a new Bar Colour setting, default black, and changes apply at once with an editor repaint). Latest runs: EditMode 534/535 twice, PlayMode 126/126 twice. The PR body (manual checks with the current helper) is up to date and MERGEABLE.

## The next step
Done. The owner confirmed the bars are clean and merged #80 as 4289a31f (2026-11-30); #25 is closed with the AjsAgent completed this label and an evidence comment. Left: removing the builder worktree .claude/worktrees/agent-a50bae401bdee2a24 and the leftover local branches local-25, AjsAgent/parity-25-wip and AjsAgent/parity-25-bars, only with the owner's yes. Next round 3 pair: the owner picks from #23, #24, #26, #27, #39 (#31 needs the SQLite confirmation).

## What is unverified
- All visuals and real input: how the controls look, the fades, the aspect bars, the pointer skip in TextFade, whether anti-aliasing visibly changes (only the QualitySettings value is tested).
- Whether the Game view lists a "4:3 Aspect" entry (step 8a says what to do if not), and whether TMP essentials need importing (step 2e covers it).

## The issue numbers
Parity parent #12. This branch: #25 via pull request #80, merged and closed. Also in review: #28 (#79). Waiting on the owner's SQLite confirmation: #31.
