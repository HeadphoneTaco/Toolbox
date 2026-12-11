# Builder briefs for #105 and #106 (written 2026-12-11)

The owner asked for #105 and #106 to be built while the #119 and #120 builders were running. At most two builders run at once, so these wait for a free slot; each brief below is the exact text the builder gets. Baseline: master at cd8f6e9b (EditMode 722 total, 721 passed, 1 skipped; PlayMode 237). If master has moved by the time a builder starts, its brief still says "from origin/master"; update the baseline numbers to the newest measured ones.

## #105: Show screenshot paths with forward slashes only

Build issue #105 in HeadphoneTaco/Toolbox (Unity 6000.3.15f1): "Show screenshot paths with forward slashes only". Read the full issue first: `"C:\Program Files\GitHub CLI\gh.exe" issue view 105 --repo HeadphoneTaco/Toolbox` (run from C:\GitHub\Toolbox). Build exactly its "What to change" and meet its "Done when" list.

Read and follow the builder rules: `C:\GitHub\Toolbox\.claude\worktrees\plan-docs\docs\plans\round3-builder-rules.md`. Updates to that file:
- C# detail standards: `C:\Users\micha\.claude\plugins\cache\aj-house-rules\house-rules\2.97.1\rules\standards\csharp-unity-detail.md`.
- Tests live in `Packages/com.toolbox.tests` (`Tools/Editor` for EditMode tests of the Tools package). Never add tests inside `com.toolbox.core` or `com.toolbox.tools`.
- Baseline: as given by the parent at start, plus your new tests.
- No CoreUtils parity inventory: a small fix in an already rebuilt tool. Skip that section of the PR draft.

Branch: `AjsAgent/fix-105-screenshot-slashes` from origin/master.

Things to get right:
- `Packages/com.toolbox.tools/Editor/Screenshot/ScreenshotCapture.cs` joins folder and file name with `Path.Combine` (issue says lines 126 and 131; check). Make every path the window line and the Console line show use forward slashes only, and keep the numbered-name check (`_1`, `_2`, ...) working: test it with an existing file so a `_1` name is produced, and check that name has no backslash.
- EditMode tests: `TakeAndSave` returns no backslash for a folder inside the project (for example under a temporary `Assets/` folder the test removes) and for a full path outside it (a temporary folder under the system temp directory the test removes).
- Search the Screenshot folder for any other place a path is shown to the user (window label, Console line, tooltip) and cover it the same way; list them in the draft with file:line.
- Add one line to `CHANGELOG.md` under the newest dated heading for today's date (create `### <today>` above the others if today has none), ending `(#TBD, issue #105)`.

Manual check for the PR draft: base it on pull request #59's check (`"C:\Program Files\GitHub CLI\gh.exe" pr view 59 --repo HeadphoneTaco/Toolbox`); only the steps needed to save one screenshot into `Assets/ShotCheck` twice (so a `_1` name appears) and read the window line and the Console line, then clean up. Give the exact menu path from the menu bar, checked in code.

Run tests with `unity test <your worktree path> --mode EditMode -o <dir>/e1.xml` etc., in the background with a Bash timeout of at most 60000 ms; never `sleep` loops, never a `timeout` wrapper. EditMode twice and PlayMode twice on your final commit. Also count `warning CS` lines.

Write the PR draft to `C:\Users\micha\AppData\Local\Temp\claude\s\959564180076\scratchpad\pr-105.md` (first line `Refs #105`). Commit with a `fix:` message ending in `Committed by Edens Agent`. Do not push or open a PR. Report as the rules say.

## #106: Size the Asset Usages lists by the names they hold

Build issue #106 in HeadphoneTaco/Toolbox (Unity 6000.3.15f1): "Size the Asset Usages lists by the names they hold". Read the full issue first: `"C:\Program Files\GitHub CLI\gh.exe" issue view 106 --repo HeadphoneTaco/Toolbox` (run from C:\GitHub\Toolbox). Build exactly its "What to change" and meet its "Done when" list.

Read and follow the builder rules: `C:\GitHub\Toolbox\.claude\worktrees\plan-docs\docs\plans\round3-builder-rules.md`. Updates to that file:
- C# detail standards: `C:\Users\micha\.claude\plugins\cache\aj-house-rules\house-rules\2.97.1\rules\standards\csharp-unity-detail.md`.
- Tests live in `Packages/com.toolbox.tests` (`Tools/Editor` for EditMode tests of the Tools package). Never add tests inside `com.toolbox.core` or `com.toolbox.tools`.
- Baseline: as given by the parent at start, plus your new tests.
- No CoreUtils parity inventory: a layout change in an already rebuilt tool. Skip that section of the PR draft.

Branch: `AjsAgent/fix-106-usages-column-widths` from origin/master.

Things to get right:
- Keep the width rule in a plain function with no UI Toolkit in it (inputs: each column's needed width and the available width; output: each column's width), so EditMode tests cover it directly: a short and a long list, two long lists in a narrow width (both shrink in proportion, neither collapses), an empty list, and spare width never pushing a column past its need. Name what happens to leftover width when both columns are satisfied, and say so in the draft.
- Measure each column's needed width from the real button text with the button's own style (for example `TextElement.MeasureTextSize` on the button, plus its padding and border), plus the list's vertical scroll bar width. Do not use a characters-times-pixels guess. Say in the draft which call you used.
- Re-measure whenever the lists change (new selection, Back, Forward, database update) and when the window is resized (`GeometryChangedEvent`). Headers ("Referenced by N assets:") and "Select all" stay with their columns.
- A UI check in an EditMode test: open the window on a known asset with a short "Referenced by" list and a long "Referencing" list (build both from test assets the test makes and removes), let layout run, and check the resolved widths follow the rule. If the window cannot lay out in a test, say so and say what covers it instead.
- Add one line to `CHANGELOG.md` under the newest dated heading for today's date (create `### <today>` above the others if today has none), ending `(#TBD, issue #106)`.

Manual check for the PR draft: base it on pull request #87's check (`"C:\Program Files\GitHub CLI\gh.exe" pr view 87 --repo HeadphoneTaco/Toolbox`); steps for the owner's own case (select `Assets/Settings/PC_Renderer.asset` with the window about 1,100 px wide: left column ends just past `Settings/PC_RPAsset.asset`, right column's paths in full), then narrow the window and see both columns share the shortfall, then Back and Forward. Give the exact menu path from the menu bar, checked in code. Say that the owner's folder may differ from a clean master in which assets reference `PC_Renderer`.

Run tests with `unity test <your worktree path> --mode EditMode -o <dir>/e1.xml` etc., in the background with a Bash timeout of at most 60000 ms; never `sleep` loops, never a `timeout` wrapper. EditMode twice and PlayMode twice on your final commit. Also count `warning CS` lines.

Write the PR draft to `C:\Users\micha\AppData\Local\Temp\claude\s\959564180076\scratchpad\pr-106.md` (first line `Refs #106`). Commit with a `fix:` message ending in `Committed by Edens Agent`. Do not push or open a PR. Report as the rules say.
