# Singletons and app lifecycle

All file references are to `master`. Paths start at `Packages/com.toolbox.core/`.

## What it owns

Creating and finding the one instance of a manager component, and knowing whether the app is
really playing or is quitting, so nothing gets created during shutdown.

## How it works

- `Singleton<T>` (`Runtime/Utils/Singleton.cs:12`): `Instance` returns null with a warning when not
  playing or when quitting. Otherwise it finds an existing instance or creates one. A creation loads
  a prefab from `Resources` named after `T` when one exists (`:60`), or makes an empty GameObject,
  and marks it `DontDestroyOnLoad` (`:64`). `Exists` (`:24`) answers without creating anything.
  Duplicates are logged in development builds.
- `SingletonRegistry` (`Runtime/Utils/SingletonRegistry.cs`): each closed generic `Singleton<T>`
  registers a reset in its static constructor (`Singleton.cs:21`). At `SubsystemRegistration`, every
  reset runs and `AppTracker.ResetState` clears the quitting flag (`SingletonRegistry.cs:27`). The
  reason is the same as for the game event registry: statics survive when Play skips the domain reload.
- `AppTracker` (`Runtime/Utils/AppTracker.cs:10`) is itself a singleton. `IsPlaying` is true only
  when the app is playing and, in the editor, not about to leave Play mode. `IsQuitting` turns on, and
  `OnQuit` fires once, on `Application.quitting`, on leaving Play mode in the editor, or when the
  tracker is destroyed (`:80`).

## Invariants

- **`Instance` never creates an object while quitting or outside Play.** That is the shutdown leak
  this system exists to stop.
- **Every Play session starts with no cached instances and `IsQuitting` false**, whether or not code
  reloaded.

## Traps

- Destroying the `AppTracker` object marks the app as quitting (`AppTracker.cs:82`). After that,
  every `Singleton.Instance` returns null for the rest of the session.
- Not checked yet: no package code outside the tests calls `AppTracker.Instance`. So the tracker's
  `Awake`, which subscribes to `Application.quitting`, only runs if a game creates the tracker.
  Without it, `IsQuitting` may stay false during a real player quit. The editor path is still
  covered by `IsPlaying`. #19's notes list a real application quit as unverified. Settle this with a
  player-build test before relying on it.
