# Round 3 x64 VM check

The end-of-round check from section 4 of `docs/plans/parity-build-plan.html`, for round 3. The owner runs it on the school's x64 Windows VM, where Claude cannot run, and replies with the results.

**What it tests:** master at `0656054c` (the merge of pull request #87, the last round 3 issue). That code is identical to `35ce3ff1`, which passed on the owner's ARM64 PC: EditMode 606 of 607 (1 skipped in batch runs) and PlayMode 218 of 218, twice each. The VM is the first real x64 processor to run round 3, and the first to run the x64 SQLite library natively.

## Steps

1. **Update the Toolbox folder to master.** On the VM, open the Toolbox folder you cloned in round 2 (the one that holds `Assets`, `Packages` and `ProjectSettings`). Right-click an empty part of the folder window and choose *Open in Terminal*, then run `git pull origin master`. Expect the output to end with a summary of changed files, and `git log -1 --oneline` to show `0656054c Merge pull request #87`.
2. **Open the project.** In Unity Hub, open the Toolbox project and wait for the import to finish. If Unity offers Safe Mode, choose Ignore and copy the first red Console error into your reply. On the first open after this update, a progress bar titled "Refreshing Guid Reference Database" may appear: that is Asset Usages building its database, so wait until it closes.
3. **EditMode tests.** Open `Window > General > Test Runner`, select the EditMode tab and press Run All. Expect 607 passed and 0 failed. On the PC, `PickingThroughTheRealDropdownWindowReportsThatEntry` skips itself in batch runs; in the Test Runner window it runs, and it passed on the VM in round 2.
4. **PlayMode tests.** Select the PlayMode tab and press Run All. Expect 218 passed and 0 failed.
5. **VM-only step for #31, Asset Usages.** In the Project window, open `Assets/Settings`, right-click `PC_Renderer` and choose `Find All Uses in Project`. Expect a window titled "Asset Usages" whose left list is headed "Referenced by 1 asset:" with one button, `Settings/PC_RPAsset.asset`, and whose right list ("Referencing ... assets:") is not empty. This shows the x64 SQLite library working on a real x64 processor; the EditMode tests `QueriesRunOnTheCurrentSqliteLibrary` and `QueriesGoThroughTheBundledSqlite` check its version, 3.54.1.
6. **VM-only step for #39, the title changer.** Choose `Edit > Project Settings`, then `Toolbox` in the left list. Under "This machine only", tick "Override Window Name", then "Include VC Info". Expect the main window's title to read `Toolbox - Unity 6000.3.15f1 - master` (the first part is the project folder's name, `Toolbox` if git named it, which is its default). Untick both again afterwards; the title returns to Unity's own.
7. **Reply** with the passed, failed and skipped counts for EditMode and PlayMode, the names of any failed tests, and what steps 5 and 6 showed.

## Unverified before the run

- Step 1's command and output are untested: Claude cannot run on the VM.
- The VM's clone folder name, which decides the first part of the title in step 6.
- The exact "Referencing" count in step 5 on a clean master: counting referenced GUIDs in the file gives a different number from Unity's own, so only the stable parts are stated.

## Status

2026-12-03: blocked before step 1. The school had removed Unity Hub from the VM, and the current Hub installer (`UnityHubSetup-x64.msix`) fails on the VM with Windows' "Invalid value for registry" message. Unity's page "Install a deprecated Hub version" (https://docs.unity.com/en-us/hub/install-legacy-hub) offers Unity Hub 3.22.6 as an ordinary `.exe` (`UnityHubSetup-3.22.6-x64.exe`), which does not need App Installer. Reinstalling either Hub may need the school's permission.

2026-12-03, later: the owner got Unity Hub working on the VM and is running the steps.

## Results (2026-12-03, from the owner's result files and Unity log)

- EditMode: total=607 passed=607 failed=0 skipped=0. The dropdown test that skips itself in batch runs ran and passed.
- PlayMode in the editor: total=218 passed=218 failed=0.
- Step 5, Asset Usages: working (owner's report), so the x64 SQLite library runs on a real x64 processor.
- Step 6, title changer: working (owner's report).
- Extra, PlayMode in a built Windows player (as in round 2): total=197 passed=195 failed=1 skipped=1. The skip is `ResetOnPlayTests.Play_StartsWithInitialValueAndNoOldListeners`, editor-only by design, as in round 2. The failure is `CursorLockAndSceneLoaderTests.ForceCursorLock_NoOverride_ListedDisabledAtStart_EvenIfTickedBefore` ("nothing has clicked a Game view"): an editor-only test missing its editor-only mark, because in a player a locked cursor in a focused window counts as locked (the #28 design). Fix: issue #89, branch AjsAgent/fix-89-cursor-test-player, commit 08594110.
- The player build log also warned that `System.Windows.Forms.dll` "is referenced by user code". None of Toolbox's eight compiled assemblies references it; the references are in code-analysis libraries inside Unity's AI Assistant (`com.unity.ai.assistant`) and Pipeline (`com.unity.pipeline`) packages. No Toolbox change needed. The rest of the player log is warnings that tests trigger on purpose, and the C# nullable warnings that #66 tracks.
- The fix's player run could not be done on the ARM64 PC: the x64 player crashed in UnityPlayer.dll during start-up, before any test ran. Pull request #90's manual check is that player run on the VM.
- With the #89 fix (pull request #90, b628409e), the player run on the VM passed: total=197 passed=195 failed=0 skipped=2. Round 3's VM check is complete once #90 merges.
- 2026-12-03: #90 merged (b7121077). The round 3 VM check is complete.
