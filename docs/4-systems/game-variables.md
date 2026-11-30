# Game variables

All file references are to `master`. Paths start at `Packages/com.toolbox.core/`.

## What it owns

Shared values (bool, int, float, float range, string, GameObject, Transform, Camera) held in
ScriptableObject assets: reading, setting, converting to and from text, and telling listeners when the
value changes. The UI bindings (#25), the listener components (#23) and, later, saving (#21) all read
and write through it.

## How it works

- `BaseGameVariable` (`Runtime/GameVariables/BaseGameVariable.cs:8`) derives from
  [`BaseGameEvent`](game-events.md), so a variable is also an event. It registers with the same
  registry and is reset at the start of each Play session.
- `BaseGameVariable<T>` keeps two values: `_initialValue`, which is serialized and edited in the
  Inspector, and `_currentValue`, the runtime value, which is not serialized. `ResetValue` copies the
  first into the second.
- Setting `Value` (`:35`) runs `Sanitize` (`:40`, for example clamping a float range), skips if the
  value is equal (`:41`), stores it, then raises. Raising logs `Raise <name>(<value as text>)` and
  calls `Changed` (`:125`) inside a try/catch, so one failing listener is logged and does not stop
  the variable.
- `BoxedValue` and `ValueType` let editor code and the UI bindings work without knowing `T`.
- Text: `ValueString` reads with `ToText` (`"--null--"` for null) and writes with `Parse`, using the
  invariant culture for numbers. Bad text throws `FormatException` and leaves the value unchanged.
- Live Inspector edits during Play: `OnValidate` (`:91`) raises once when the current value was
  changed behind the variable's back (the 2026-11-27 decision "Live Inspector edits notify listeners").

## Invariants

- **Setting an equal value raises nothing.** Listeners rely on `Changed` meaning a real change.
- **`_currentValue` is never written to disk.** Play-mode changes must not leak into the asset. Saving
  game variables (#21) has to use its own store, not the serialized field.
- `Sanitize` runs on every path into the value, including `ResetValue`.

## Traps

- An empty or `--null--` value is legitimate before Play. The dropdown binding warned on it until
  #80's fixes (`ebe8348`, `6e3b5e3`); code that reads a variable's text in edit mode must treat both
  as "no value yet".
- For #21: bad saved text throws `FormatException`, so a loader must catch it per variable, or one
  bad entry stops every later variable from loading.
