# Wait helpers

All file references are to `master`. Paths start at `Packages/com.toolbox.core/`.

## What it owns

Waiting in game code: for seconds, frames, real time or a condition. It replaces CoreUtils' `Delay`
classes (Foundation step 5, #6) with Unity 6 `Awaitable`. The fades in the UI bindings
(`Runtime/UI/FadeCanvasGroup.cs:138`, `Runtime/UI/TextFade.cs:80`) and the animator delay
(`Runtime/Animation/SetAnimatorBase.cs:74`) wait this way, calling `Awaitable` directly; no runtime
code calls the `Wait` class yet, only its tests.

## How it works

- Plain waits use Unity's own `Awaitable` directly, as `Runtime/Wait.cs` documents:
  `Delay.For(3, this)` becomes `await Awaitable.WaitForSecondsAsync(3, destroyCancellationToken)`;
  `Delay.Manual` becomes an `AwaitableCompletionSource`; and `.Then(...)` chains become sequential
  `await` statements.
- `Wait` (`Runtime/Wait.cs:22`) adds what Unity lacks: `Until(condition)`,
  `Until(condition, timeLimitSeconds)` (returns false when the limit ran out, timed in real time,
  `:40`), `Frames(count)` and `RealSeconds(seconds)`, which keeps counting while `Time.timeScale` is 0.
- Every helper takes a `CancellationToken` and checks it each frame (`:29`).

## Invariants

- **Every wait is cancellable.** Components pass `destroyCancellationToken`, so a destroyed object
  never resumes.
- **Condition waits check once immediately**, so a condition that is already true costs no frame.

## Traps

- A cancelled wait throws `OperationCanceledException`. That is the normal way out, not an error;
  callers that log exceptions must leave it alone.
- There is no live view of running waits. Issue #30 was closed as not planned with the owner's
  approval: Unity's async waits have no central list, so a viewer could show only waits started
  through `Wait`.
