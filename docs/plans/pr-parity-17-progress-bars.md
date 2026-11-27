Refs #17 (part of #12)

## What this adds

CoreUtils' cancellable pop-up progress bars, rebuilt in `Toolbox.Core.Editor` with the same public names (choice G: pop-up bar only):

- `ProgressBarEnum<T>`: steps named by an enum, each with a `[ProgressStep("Label", weight)]` attribute that sets its share of the bar.
- `ProgressBarCounted`: a bar of N equal steps, for loops over files or assets.
- Bars nest: a step of one bar can host a whole child bar that fills only that step's share.
- Pressing Cancel throws `ProgressBar.UserCancelledException`, and `Done()` closes the pop-up.
- Updates are limited to one every 0.1 seconds, as in CoreUtils, so fast loops are not slowed down by redrawing.

## Changes from CoreUtils

- The calls to Unity's pop-up go through a small internal interface, so tests can simulate Cancel and the clock without opening a real pop-up.
- Starting an enum step that does not exist throws a clear `ArgumentException` instead of a null-reference error.

## Evidence

Run in batch mode on a separate checkout with the `unity` command-line tool, Unity 6000.3.15f1:

- EditMode, two runs: `total="40" passed="39" failed="0" skipped="1"` both times. The skip is the dropdown real-window test from #5, which cannot open a window in batch mode.
- PlayMode: `total="23" passed="23" failed="0"`.
- The 9 new progress bar tests (weights, nesting, counted steps, cancel, cancel ignored when not cancellable, throttling, closing, silent mode) passed in both EditMode runs.
- No `error CS` or `warning CS` lines in the Unity logs.

## Not covered by tests

The real pop-up is never opened by the tests. Manual check, after merging: I can show a 5-second test bar in your open editor with the `unity` tool. Watch that it fills, press Cancel once to see it stop, and tell me what you saw.
