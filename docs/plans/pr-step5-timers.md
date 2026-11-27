Refs #6 (part of #1)

## What this adds

`Toolbox.Core.Wait`, small async wait helpers built on Unity 6's `Awaitable`, replacing CoreUtils' Delay system and its promise library:

- `Wait.Until(condition, token)` waits until a condition is true, checked once per frame.
- `Wait.Until(condition, timeLimitSeconds, token)` does the same with a time limit and returns `false` if the limit ran out.
- `Wait.Frames(count, token)` waits a number of frames.
- `Wait.RealSeconds(seconds, token)` waits real time and keeps counting while the game is paused (`Time.timeScale` is 0).

Every helper takes a cancel token. Passing an object's `destroyCancellationToken` stops the wait when the object is destroyed, by throwing `OperationCanceledException`.

## How CoreUtils calls map over

Written in the class's documentation comments:

- `Delay.For(3, this)` becomes `await Awaitable.WaitForSecondsAsync(3, destroyCancellationToken)` (Unity's own scaled-time wait).
- `Delay.Manual` becomes `AwaitableCompletionSource`: await its `Awaitable`, then call `SetResult()` to finish.
- Chained `.Then(...)` calls become `await` lines one after another in one async method.

## Evidence

Run in batch mode on a separate checkout with the `unity` command-line tool, Unity 6000.3.15f1:

- PlayMode, first clean run: `result="Passed" total="9" passed="9" failed="0"` (7 wait tests and 2 smoke tests). An earlier attempt failed during package setup with a file-access error in Unity's package cache, before any test ran.
- PlayMode, second run: `result="Passed" total="9" passed="9" failed="0"`.
- EditMode: `result="Passed" total="2" passed="2" failed="0"`.
- No `error CS` lines in the Unity logs.

The wait tests measure time and frames. Each has passed twice, but two runs cannot rule out an occasional timing failure on a busy machine.
