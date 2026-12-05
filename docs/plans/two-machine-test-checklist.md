# Testing Toolbox on both machines: ARM64 and x64

This page covers issue #88 ("Test every feature in the native Windows ARM64 Unity editor") and the x64 VM check from the parity plan (`docs/plans/parity-build-plan.html`, section 4). The two machines are:

- **This PC:** Windows 11 on ARM64. Since 2026-12-04 it runs the native ARM64 Unity Hub 4.0.2 and Unity 6000.3.15f1 ARM64 editor.
- **The school VM:** 64-bit Windows on an x64 (Intel or AMD) processor. Claude can't run there, so every step on it is the owner's.

## Where it stands (2026-12-04)

| Check | ARM64 (this PC) | x64 (school VM) |
|---|---|---|
| EditMode tests, twice | Done: 681 passed, 0 failed, 1 skipped of 682, both runs | Waiting |
| PlayMode tests, twice | Done: 237 of 237 passed, both runs | Waiting |
| SQLite loads its own CPU's library, version 3.54.1 | Done: loaded from `Plugins\ARM64\sqlite3.dll` | Waiting (expect `Plugins\x86_64\sqlite3.dll`) |
| Hands-on checks (part 1 below) | Waiting | Only the VM-only steps in part 2 |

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
6. Select **PlayMode** and press **Run All**. Expect 237 passed, none failed.
7. Do the VM-only steps:
   - **Title changer** (pull request #85's steps 1 to 6): with the branch shown as `master`, the title reads `Toolbox - Unity 6000.3.15f1 - master` at step 3. `Toolbox` is your clone's folder name, so use whatever you named it.
   - **Asset Usages** (pull request #87's steps 1 to 4): "Find All Uses in Project" opens the Asset Usages window and lists uses.
   - **Saving** (pull request #93's manual check): saving a variable writes a save file outside the Assets folder.
8. Reply with the passed and failed counts for EditMode and PlayMode, the SQLite line from step 5, the names of any failed tests, and the result of each VM-only step.

## Not covered yet

- **Built players on ARM64.** Player test runs crashed on this PC when the editor was x64 (UnityPlayer.dll at start-up, round 3 notes, 2026-12-03). They haven't been tried with the native ARM64 editor, so for now player checks stay on the x64 VM.
