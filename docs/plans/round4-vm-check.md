# Round 4 x64 VM check

The end-of-round check from section 4 of `docs/plans/parity-build-plan.html`, for round 4. The owner runs it on the school's x64 Windows VM, where Claude cannot run, and replies with the results.

**What it tests:** master at `722b098f` (the merge of pull request #94, after pull request #93). Round 4 added two things to `Packages/com.toolbox.core/Runtime/GameVariables/`:

- **Saving game variables** (issue #21, pull request #93): `Storage` saves chosen variables to a JSON file under Unity's `persistentDataPath` folder, and `SaveLoadVariables` saves them to PlayerPrefs.
- **The option stack** (issue #22, pull request #94): `OptionStackBool` (a true/false variable that objects push values onto and pop off) and `InitGameVariables`.

On the owner's ARM64 PC, this exact commit passed EditMode 643 of 644 (1 skipped in batch runs) and PlayMode 237 of 237, one run each. The VM is the first real x64 processor to run round 4, and the only machine here that can run a built Windows player.

## Steps

1. **Update the Toolbox folder to master.** On the VM, open the Toolbox folder you cloned in round 2 (the one that holds `Assets`, `Packages` and `ProjectSettings`). Right-click an empty part of the folder window and choose *Open in Terminal*, then run `git pull origin master`. Expect the output to end with a summary of changed files. Then run `git log -1 --oneline` and expect `722b098f Merge pull request #94 from HeadphoneTaco/AjsAgent/parity-22-option-stack`.
2. **Open the project.** In Unity Hub, open the Toolbox project and wait for the import to finish. If Unity offers Safe Mode, choose Ignore and copy the first red Console error into your reply.
3. **EditMode tests.** Open `Window > General > Test Runner`, select the EditMode tab and press Run All. Expect 644 passed and 0 failed. On the PC, `PickingThroughTheRealDropdownWindowReportsThatEntry` skips itself in batch runs; in the Test Runner window it runs, and it passed on the VM in round 3.
4. **PlayMode tests in the editor.** Select the PlayMode tab and press Run All. Expect 237 passed and 0 failed.
5. **PlayMode tests in a built Windows player.** Run the PlayMode tests in a player, the same way as in rounds 2 and 3. Expect total=216 passed=214 failed=0 skipped=2. This expectation is worked out, not measured: round 3's player run was 197 total with 2 skips, and round 4 added 19 PlayMode tests (13 for saving, 6 for the option stack), none of them marked editor-only. If the total differs, reply with the actual numbers; a different total is not a failure by itself.
6. **VM-only step for #21: the save file lands outside `Assets`.**
   - a. Copy the two helper scripts from the "Manual checks" section of pull request #93 into the project: `Assets/ManualChecks/Editor/SaveCheck.cs` and `Assets/ManualChecks/SaveCheckDriver.cs`. Save both in a code editor, then return to Unity and wait for it to recompile. The Console must show no red errors.
   - b. Choose `File > New Scene`, pick the Basic template and click Create.
   - c. Choose `Tools > Toolbox > Manual Checks > Save Check - Set Up`. Expect one Console line that starts `Set up. Storage file:` and ends in `/Saves/ManualCheck.json`. The path should sit in the `AppData\LocalLow` folder of your Windows user folder, not under the project's `Assets` folder. The file does not exist yet.
   - d. Click Play, click inside the Game view and press Space once. Expect `Changed: score=1 label=saved 1` and then a `Storage: saved` line with the same path. Click Play again to stop.
   - e. In File Explorer, open the folder from the step c line. Expect `ManualCheck.json`, holding `CheckScore` with value `1` and `CheckLabel` with value `saved 1`.
   - f. Clean up: choose `Tools > Toolbox > Manual Checks > Save Check - Clean Up` (expect `Cleaned up.`; this deletes the check's two variable assets and the JSON file), then `File > New Scene` and choose Don't Save, then delete the two helper scripts.
7. **Reply** with the passed, failed and skipped counts for steps 3, 4 and 5, the names of any failed tests, and the save file's full path from step 6c.

## Unverified before the run

- Steps 1 and 5 are untested on the VM, because Claude cannot run there. A built x64 player crashes during start-up on the ARM64 PC, so step 5's player run has never happened for round 4 code.
- Step 5's expected counts are worked out by subtraction, as explained in the step.
- The helper scripts in step 6 compiled and ran on the ARM64 PC during pull request #93's manual check. They have not run on the VM yet.

## Status

2026-12-03: written, waiting for the owner's run.

## Results (2026-12-03, from the owner's three result files)

- Step 3, EditMode: total=644 passed=644 failed=0 skipped=0. The dropdown test that skips itself in batch runs ran and passed.
- Step 4, PlayMode in the editor: total=237 passed=237 failed=0 skipped=0.
- Step 5, PlayMode in a built Windows player: total=216 passed=214 failed=0 skipped=2, exactly the worked-out expectation. The two skips are the editor-only tests `ResetOnPlayTests.Play_StartsWithInitialValueAndNoOldListeners` and `CursorLockAndSceneLoaderTests.ForceCursorLock_NoOverride_ListedDisabledAtStart_EvenIfTickedBefore` (the #89 fix). All 19 round 4 tests (`StoragePlayTests`, `SaveLoadVariablesPlayTests`, `OptionStackBoolPlayTests`) ran in the player and passed.
- Step 6, save file: written to `AppData/LocalLow/DefaultCompany/Toolbox/Saves/ManualCheck.json` inside the owner's Windows user folder on the VM, outside the project's `Assets` folder.
- The round 4 x64 VM check is complete. Round 4 is done.
