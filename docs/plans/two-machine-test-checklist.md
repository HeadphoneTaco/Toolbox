# Testing Toolbox on both machines: ARM64 and x64

This page covers issue #88 ("Test every feature in the native Windows ARM64 Unity editor") and the x64 VM check from the parity plan (`docs/plans/parity-build-plan.html`, section 4). The two machines are:

- **This PC:** Windows 11 on ARM64. Since 2026-12-04 it runs the native ARM64 Unity Hub 4.0.2 and Unity 6000.3.15f1 ARM64 editor.
- **The school VM:** 64-bit Windows on an x64 (Intel or AMD) processor. Claude can't run there, so every step on it is the owner's.

## Where it stands (2026-12-07)

| Check | ARM64 (this PC) | x64 (school VM) |
|---|---|---|
| EditMode tests, twice | Done: 681 passed, 0 failed, 1 skipped of 682, both runs | Done 2026-12-07 (open editor, once): 682 passed, 0 failed, 0 skipped |
| PlayMode tests, twice | Done: 237 of 237 passed, both runs | Done 2026-12-07 (once): 236 passed, 1 failed; the failed `MotionTests.ColorOffset_TintsTargetsThroughBlocks_NeverClonesOrEditsTheMaterial` (162 materials expected, 163 counted) passed on two reruns; fragile editor-wide count, #121 |
| SQLite loads its own CPU's library, version 3.54.1 | Done: loaded from `Plugins\ARM64\sqlite3.dll` | Done 2026-12-07: loaded from `Plugins\x86_64\sqlite3.dll` |
| Built-player tests, twice | Done with an ARM64 player: 214 passed, 0 failed, 2 editor-only skips of 216, both runs. An x64 player crashes here (see below) | Done 2026-12-07 with the default x64 player (once): 214 passed, 0 failed, 2 skipped; the Test Runner lists 21 more as not run, the editor-only tests compiled out of players |
| Hands-on checks (part 1 below) | 1a done 2026-12-05: input, title changer, Instant Screenshot and Asset Usages all passed. 1b done on this PC 2026-12-07: #8, #11, #44, #49, #50, #51, #52, #53, #54, #55, #56, #57, #58, #60, #61, #62, #63, #75, #76, #77, #78, #79, #80, #81, #83, #84, #93, #94, #97, #98, #102 and #90 passed (#90 through the owner's Test Runner Player run with an ARM64 player, 2026-12-07), #48 covered by the player runs (one editor crash in step 2 that did not come back on retry); from #11 on, the ARM64 editor runs with -force-d3d11 because D3D12 on the Adreno X1-85 (driver 31.0.137.0, newest offered for the Surface Pro 11) reset the GPU twice in Play mode | Done 2026-12-07: title changer passed (Unity runs as administrator there; hiding the graphics tag also hid its "Administrator: " prefix, owner wants its own switch, #122), Asset Usages passed (#87 steps 1 and 3, Referencing 14), saving passed (#93: saved, file read, loaded back) |

The automated runs used master at `d24e8268`, in batch mode with `unity test`. The one skipped test is `AssetDropdownSelectionTests.PickingThroughTheRealDropdownWindowReportsThatEntry`, which skips itself when the dropdown window can't open in batch mode. The full results are on issue #88.

## Part 1: hands-on checks in the ARM64 editor (this PC)

Each merged pull request has a "Manual checks" section with numbered steps and, where needed, a helper script with its full code and path. Run them in the ARM64 editor with the project on `master`, with these changes:

- **Skip step 0 ("Switch to this branch").** Every one of these pull requests is merged, so its code is already on master.
- **Where an expected title or message names the pull request's branch, expect `master` instead.** For example, #85's step 3 expects `Toolbox - Unity 6000.3.15f1 - master`.
- **Put each helper script at the path its check names, and move it to `_to_delete/` when that check is done**, so the next check's scripts compile on their own.
- **Report each check as passed, or the step letter that failed and what you saw instead.** Each failure gets its own bug issue.

### 1a. The four features most tied to the machine (do these first)

1. **Input components** (pull request #82, issue #24): real keyboard and mouse devices go through the new Input System on ARM64.
2. **Editor title changer** (pull requests #85 and #103, issue #39): the editor's own window title on the ARM64 editor.
3. **Instant Screenshot** (pull requests #59 and #99, issue #38): rendering on the Adreno ARM64 graphics driver.
4. **Asset Usages** (pull request #87, issue #31): its steps 3 and 4 check that "Find All Uses in Project" lists uses through the ARM64 SQLite library.

### 1b. Every other manual check

Pull requests #8, #11, #44, #48 to #58, #60 to #63, #75 to #81, #83, #84, #90, #93, #94, #97, #98 and #102. Issue #65 asks for the same re-run in a clean project. One pass can serve both if it's recorded on each issue.

## Part 2: the x64 VM check (school VM)

**First time only:**

1. Install Unity Hub, then Unity 6000.3.15f1 from **Hub > Installs**. On an x64 machine the Hub installs the x64 editor.
2. Sign in to GitHub; the repository is private.
3. Clone `https://github.com/HeadphoneTaco/Toolbox`.

**Every time:**

1. Pull `master` in that folder.
2. In Unity Hub, choose **Add > Add project from disk** and pick the folder, then open it with 6000.3.15f1.
3. Choose **Window > General > Test Runner**.
4. Select **EditMode** and press **Run All**. Expect 682 tests with none failed. In the open editor the dropdown-window test may run instead of skipping, so 682 passed is fine, and so is 681 passed with 1 skipped.
5. In the EditMode list, click `GuidDataServiceTests.QueriesGoThroughTheBundledSqlite`. The output panel at the bottom should read `AssetUsages test: sqlite3.dll loaded from <your clone folder>\Packages\com.toolbox.tools\Editor\AssetUsages\Plugins\x86_64\sqlite3.dll`. The `x86_64` folder is the point: it shows the x64 library loaded on the x64 editor.
6. Select **PlayMode** and press **Run All**. Expect 237 passed, none failed. Then select the **Player** tab (the third tab, after EditMode and PlayMode; Test Framework 1.6.0 has no "Run All In Player" button) and press **Run All**, which builds Unity's default x64 player and runs the tests in it. The build target must be Windows (**File > Build Profiles**), and the build fails if the scene list names a scene that no longer exists. Leave any Windows Firewall prompt for `PlayerWithTests.exe` alone; on this PC a run where Cancel was clicked crashed once. Expect 216 tests: 214 passed and 2 skipped (both editor-only), none failed.
7. Do the VM-only steps:
   - **Title changer** (pull request #85's steps 1 to 6): with the branch shown as `master`, the title reads `Toolbox - Unity 6000.3.15f1 - master` at step 3. `Toolbox` is your clone's folder name, so use whatever you named it.
   - **Asset Usages** (pull request #87's steps 1 to 4): "Find All Uses in Project" opens the Asset Usages window and lists uses.
   - **Saving** (pull request #93's manual check): saving a variable writes a save file outside the Assets folder.
8. Reply with the passed and failed counts for EditMode and PlayMode, the SQLite line from step 5, the names of any failed tests, and the result of each VM-only step.

## Built players on this PC

Tried on 2026-12-05 from the ARM64 editor, in a throwaway worktree of master (results on issue #88):

- **An x64 player crashes here.** It crashes inside `UnityPlayer.dll` straight after creating the Direct3D 12 device on the Adreno GPU, before any test runs. That's the same crash the x64 editor's player hit on 2026-12-03. x64 player checks stay on the VM.
- **An ARM64 player works.** Set the Windows player architecture to ARM64 (in the editor, File > Build Profiles > Windows > Architecture > ARM64; in a script, `UnityEditor.WindowsStandalone.UserBuildSettings.architecture = OSArchitecture.ARM64`), then run the PlayMode tests in the player. It passed 214 of 216 twice, with the two editor-only tests skipped.
- **The main project folder is set to ARM64 since 2026-12-07** (owner's request, to run the player tests from the Test Runner window's Player tab). Don't change the architecture in a folder unless you mean to keep it. The setting is saved in `Library` and applies to every Windows build from then on.

On the VM, the player run in part 2, step 6 uses Unity's default x64 player and needs no change.
