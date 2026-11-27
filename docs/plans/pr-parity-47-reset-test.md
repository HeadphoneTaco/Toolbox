Refs #47 (part of #12)

## What this changes

`ResetOnPlayTests.Play_StartsWithInitialValueAndNoOldListeners` now runs only in the editor (`[UnityPlatform(WindowsEditor, OSXEditor, LinuxEditor)]`). Its setup creates a variable inside the editor just before Play and checks that Play resets it; a built player has no editor, so in a "Run in player" test run the variable never existed and the test failed. Resetting values on Play only matters in the editor, because a built game starts fresh each launch. No package code changes.

## Evidence

- PlayMode in the editor, two runs on a separate checkout with the `unity` command-line tool, Unity 6000.3.15f1: `total="32" passed="32" failed="0"` both times, with the reset test still running and passing.
- The owner's round 1 x64 VM check found the failure: "Run in player" PlayMode 31/32, failing only this test.

## Not checked here

A "Run in player" run could not be repeated on this machine: the editor accepted `-runTests -testPlatform StandaloneWindows64` but exited without running tests or writing results (cause not found; Windows player support is installed). Manual check on the x64 VM after merging: Test Runner > PlayMode > Run All in player. Expected: the reset test shows as skipped and every other test passes.
