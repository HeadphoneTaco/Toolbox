Refs #4 (part of #1)

## What this adds

Game events and game variables in `com.toolbox.core`, rebuilt from CoreUtils:

- **Events** are asset files (Create > Toolbox > Game Event): a plain event plus typed ones for bool, int, string, GameObject and Transform. Two prefabs that never reference each other can share one event asset; one raises it, the other hears it.
- **Variables** are events that also hold a value (Create > Toolbox > Game Variable): bool, int, float, float range, string, GameObject, Transform and Camera. Setting `Value` to an equal value does nothing; floats compare approximately.
- **Reset on Play:** every event and variable asset joins a shared list, and Unity's start-of-Play hook resets values to their starting value and removes old listeners. This works whether or not Unity reloads your code when you press Play (decision B).
- **Live Inspector edits:** while the game is running, the Inspector shows each variable's current value; changing it notifies listeners once. Nothing is raised in Edit mode.
- **Components:** `GameEventSender` raises an event on Awake, Start, Enable, Disable, Destroy or by hand; `OnGameEventDoAction` runs a UnityEvent when an event is raised.
- **Inspector** (UI Toolkit): the normal fields, the current value in Play mode, and a Raise button that works in Play mode.

## Changes from CoreUtils

- Values reset through the shared list instead of relying on code reloading, so turning code reloading off no longer leaves old values behind.
- The range variable's MinReached and MaxReached now fire when a value goes past a limit; CoreUtils compared the value before clamping, so overshoots fired nothing.
- The unused self-type parameter is gone (`BaseGameEvent<T>` instead of `BaseGameEvent<thisT, T>`).
- Fields use the house `_camelCase` style. This also renames `s_Batcher` in `AssetChangeHub` from #10.
- Dropped, as the plan said: `Storage`, `SaveLoadVariables`, `OptionStackBool`, `InitGameVariables` and the other listener scripts.
- Dropped: converting variable values to and from text (`Parse`, settable `ValueString`). Only the dropped save system used it.

## Evidence

Run in batch mode on a separate checkout with the `unity` command-line tool, Unity 6000.3.15f1:

- EditMode, two runs: `total="31" passed="30" failed="0" skipped="1"` both times (the skip is the dropdown real-window test from #5, which cannot open a window in batch mode).
- PlayMode with code reloading on, two runs: `total="23" passed="23" failed="0"` both times.
- PlayMode with code reloading off: `total="23" passed="23" failed="0"`. A test checks that the requested reload mode was really in effect during the run.
- No `error CS` lines in the Unity logs.

## Not covered by tests

- The Inspector's "Current Value" field is only compiled; the code path it calls is tested.
- Setting a value past a limit while it already sits at that limit fires nothing, because the clamped value is unchanged.

## Manual check

First open the project with this branch checked out (`AjsAgent/foundation-step3-events-variables`); `master` does not have this code until it merges.

Set up (Edit mode):

1. In the Project window, right-click > Create > Toolbox > Game Variable > Float. Name it `Test Float`.
2. Select `Test Float`. In the Inspector, tick **Debug Log** and set **Initial Value** to `1`.
3. In the Hierarchy, add a Cube (GameObject > 3D Object > Cube) and an empty GameObject named `Listener`.
4. On `Listener`, Add Component > On Game Event Do Action. Drag `Test Float` into **Game Event**.
5. In its **Action** list, press **+**, drag the Cube into the object slot, choose **GameObject > SetActive (bool)** and leave the tick box empty (meaning "hide").

Check (Play mode):

6. Press Play, then select `Test Float`. **Current Value** shows `1`.
7. Change **Current Value** to `5` and press Enter. You should see:
   - the Console shows one line `Raise Test Float(5)`, and
   - the Cube disappears from the Game and Scene views.
8. Type `5` again and press Enter. Nothing new appears in the Console, because an equal value is ignored.
9. Stop Play. The Cube comes back (Play-mode changes are undone).
10. Press Play again and select `Test Float`. **Current Value** is back to `1`, because values reset on every Play.
11. In Edit mode, changing **Initial Value** writes nothing to the Console.
