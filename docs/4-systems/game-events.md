# Game events

All file references are to `master` (this notes branch has no `Packages/` folder). Paths start at
`Packages/com.toolbox.core/`.

## What it owns

Named signals that live as ScriptableObject assets, so a scene object can raise one and any other
object can react without either knowing about the other. It owns raising, listening and the clean
start of every Play session. Holding a value is not its job: that is [game variables](game-variables.md),
which is built on top of it.

## How it works

- `BaseGameEvent` (`Runtime/GameEvents/BaseGameEvent.cs:11`) is the asset. It has a display name,
  a description and a Debug Log tick box. `Raise()` (`:66`) calls the subclass's `RaiseDefault`,
  which logs (when ticked) and invokes `GenericEvent`, the payload-free C# event every listener can use.
- `BaseGameEvent<T>` (`:73`) adds a typed `Event` and `Raise(T value)`. The typed events are
  `GameEventBool`, `GameEventInt`, `GameEventString`, `GameEventGameObject` and `GameEventTransform`;
  `GameEvent` is the plain one (`Runtime/GameEvents/GameEvent.cs`).
- `GameEventRegistry` (`Runtime/GameEvents/GameEventRegistry.cs`) remembers every event asset that
  has run `OnEnable` (`BaseGameEvent.cs:33`). At `SubsystemRegistration` (`GameEventRegistry.cs:53`),
  the first moment of every Play session, `ResetAll` drops every listener and returns every variable
  to its initial value. It also sweeps `Resources.FindObjectsOfTypeAll` (`:37`) to catch assets that
  are loaded but have not run `OnEnable` yet.
- Scene-side helpers: `GameEventSender` raises an event from a UnityEvent, and `OnGameEventDoAction`
  runs a UnityEvent when an event is raised. The listener components of issue #23 build on these.

## Invariants

- **Every Play session starts with no listeners on any event.** This must hold when Unity's
  Enter Play Mode options skip the domain reload, because static and ScriptableObject state then
  survives from the last session. The registry reset is what guarantees it; never move that reset
  to a later load type.
- **A listener that subscribes must unsubscribe** (in `OnDisable` or `OnDestroy`). The registry
  reset hides leaks between sessions, but not within one. Leaked listeners were a bug fixed in #25.
- `ValueString` on a plain event is empty, and setting it throws `NotSupportedException`
  (`BaseGameEvent.cs:23`). Code that sets values from text must check for a variable first.

## Traps

- An event asset that is never loaded never registers. The `FindObjectsOfTypeAll` sweep covers
  assets that are loaded but not yet enabled; it cannot cover assets that nothing has loaded, and
  those have no state to reset anyway.
- The Debug Log line is `Raise <asset name>(<value>)`. Manual checks quote it exactly, so a change
  to that format breaks every manual check that expects it.
