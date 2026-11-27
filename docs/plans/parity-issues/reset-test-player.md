Part of #12

Found by the owner's round 1 check on the x64 VM (2026-11-27). In a PlayMode run with "Run in player" (a built standalone player), one test fails:

`Toolbox.Core.Tests.PlayMode.ResetOnPlayTests.Play_StartsWithInitialValueAndNoOldListeners`: "variable dirtied before Play should still exist. Expected: not null. But was: null" (`Packages/com.toolbox.core/Tests/Runtime/ResetOnPlayTests.cs:32`).

**Cause:** the test's setup (`DirtyBeforePlay`, editor-only) creates an in-memory variable in the editor just before Play, and the test then checks that Play reset it. A built player is a separate program with no editor, so that variable never exists there. This is a limitation of the test, not of the reset code: resetting values on Play only matters in the editor, because a built game starts fresh each launch.

**Fix:** limit the test to the editor, for example with `[UnityPlatform(RuntimePlatform.WindowsEditor, RuntimePlatform.OSXEditor, RuntimePlatform.LinuxEditor)]`, so a player run skips it instead of failing. Check the other PlayMode tests for the same assumption.

Other results from the same VM check: EditMode in the editor 191/191 passed (including the dropdown real-window test, which is skipped in batch mode); PlayMode in the editor 32/32 passed.

## Depends on

- Nothing (the test is on master since #11).

## Depended on by

- Nothing; it keeps "Run in player" test runs clean for the VM checks after each round.

## Done when

A PlayMode "Run in player" run reports the reset test as skipped (not failed) and every other test passing, and an in-editor PlayMode run still runs and passes the reset test, with code reloading on and off.
