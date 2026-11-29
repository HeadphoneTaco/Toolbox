# Handoff: AjsAgent/parity-25-ui-bindings

## What the work is for
CoreUtils parity (parent #12), round 3, plan step 3d: rebuild the UI bindings in com.toolbox.core (button, toggle, slider, dropdown, value text and anti-aliasing option bound to game variables), the canvas-group and text fades, the aspect-ratio lock, and the ToggleBinding editor (now UI Toolkit).

## Where it stands
Built by a builder (feat 6c358b7, test fix 4b83127: 9 components in Runtime/UI, the editor in Editor/UI, tests in Tests/Runtime/UI and Tests/Editor/UI). No Delay calls left: the fades use the Toolbox wait helpers. Bugs fixed, each with a test: listeners never removed, anti-aliasing choice lost on a quality change, ButtonBinding.Text with no label, an unparseable dropdown option, a bad number format, a zero aspect ratio, Hide with no fade running. The legacy "tap" input to skip a text fade became any pointer press via the new Input System. Shared files touched: Runtime/Toolbox.Core.asmdef (adds UnityEngine.UI, Unity.TextMeshPro, Unity.InputSystem) and Tests/Runtime/Toolbox.Core.Tests.PlayMode.asmdef (adds UnityEngine.UI, Unity.TextMeshPro). I checked its result files, which name its worktree: the clean runs are EditMode 532/533 twice and PlayMode 96/96 twice; one earlier EditMode and one earlier PlayMode run each failed one of the builder's own new tests, fixed before the clean runs. Pushed, pull request #80 opened with a note on the asmdef overlap, #25 labelled needs review, branch released from the builder's worktree (.claude/worktrees/agent-a50bae401bdee2a24, still on disk).

## The next step
#80 and #79 (#28) both change Toolbox.Core.asmdef's references and conflict when combined (local test merge). #80's list already contains #79's addition. #79 merged first; master was merged into this branch as f9b6aab (all three references kept), and the project passed EditMode 532/533 and PlayMode 125/125 twice. The owner checks #80; after the merge, close #25 with the label and an evidence comment.

## What is unverified
- All visuals and real input: how the controls look, the fades, the aspect bars, the pointer skip in TextFade, whether anti-aliasing visibly changes (only the QualitySettings value is tested).
- Whether the Game view lists a "4:3 Aspect" entry (step 8a says what to do if not), and whether TMP essentials need importing (step 2e covers it).

## The issue numbers
Parity parent #12. This branch: #25 via pull request #80. Also in review: #28 (#79). Waiting on the owner's SQLite confirmation: #31.
