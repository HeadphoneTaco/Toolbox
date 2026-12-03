Refs #22 (part of #12)

## What this adds

Two types in `Packages/com.toolbox.core/Runtime/GameVariables/`, ported from CoreUtils:

- `OptionStackBool`: a Game Variable Bool asset that several objects push values onto and pop off. The latest live entry wins; with no entries the value falls back to the initial value. Entries of destroyed controllers are dropped. Create it with `Assets > Create > Toolbox > Game Variable > Option Stack Bool`.
- `InitGameVariables`: a MonoBehaviour that, on Awake, goes through every variable in a Game Variable Bucket (and reports clearly when no bucket is assigned).

Tests: 17 EditMode tests for the stack logic, 6 PlayMode tests (controllers enabling, disabling and being destroyed over several frames; `InitGameVariables` on Awake).

## Parity inventory (keep / change / drop)

OptionStackBool
- Type derived from `GameVariableBool`, pairs of (controller, value), latest live entry wins, fallback to the initial value: keep.
- `AddOption(Object, bool)` and `RemoveOption(Object)` returning the new value: keep.
- Warning when the controller already had an entry (the entry moves to the top), warning when removing an unknown controller: keep (same texts).
- Destroyed controllers pruned on every add or remove; event raised only when the value really changes: keep.
- Create menu entry: change. CoreUtils had `CoreUtils/Stack Variable Bool`; now `Toolbox/Game Variable/Option Stack Bool` (the other Core variable assets moved from `CoreUtils/` to `Toolbox/Game Variable/`; "Stack Variable" renamed to match the type name). Menu order is kept (`MenuOrder.VariableBool`).
- Namespace `CoreUtils.GameVariables` to `Toolbox.Core`, `m_` fields to `_camelCase`, `#nullable enable`: change (house style).
- Setting the value directly: change. CoreUtils logged an error and still changed the value. Now it logs the error and refuses (value unchanged, nothing raised). Reason: the stack owns the value; a direct write would be overwritten or lost on the next push or pop and would leave listeners out of step with the stack.
- Null or destroyed controller passed to `AddOption`: change. CoreUtils threw a NullReferenceException. Now logs an error and ignores the call.
- Null or destroyed controller passed to `RemoveOption`: change. Same exception in CoreUtils. Now logs a warning, prunes destroyed entries and returns the value.
- Pair list cleared when the variable resets (Play start, `ResetValue`): change (new). See bugs.
- Public `OptionCount` property (live entries): change (new, small, so tests and checks can see the stack).
- LINQ (`FirstOrDefault`, `Any`, `Last`) replaced by plain loops: change (no behaviour change; push and pop can run every frame).
- Controller comparison by reference: change. See bugs.

InitGameVariables
- MonoBehaviour with a `GameVariableBucket` field filled by `AutoFillAsset` (default name "Game Variable Bucket"), looping the bucket's items on Awake, skipping missing ones: keep.
- Calls `TryInit()` on each variable: change. Core's `BaseGameVariable` has no `TryInit` and no lazy initialisation; every variable is initialised when its asset loads (OnEnable) and again at Play start by the reset registry. So Awake now reads each variable (`BoxedValue`), which loads the asset and has the same visible effect (every variable in the bucket is loaded and at its initial value). Calling `ResetValue()` instead was rejected: it would wipe values that a scene loaded later should keep.
- Missing bucket: change. CoreUtils threw a NullReferenceException in Awake. Now logs an error naming the object and returns.
- Field `m_GameVariableBucket` renamed `_gameVariableBucket`: change (house style). Existing CoreUtils scenes that set the old field name will need the bucket assigned again (there is no `FormerlySerializedAs` because the namespace and script GUID change anyway).

Drops: none.

## Bugs fixed from CoreUtils

The issue lists none. Found by reading, each with a regression test:

1. A direct write logged an error but still changed the value (`DirectSetIsRefusedAndRaisesNothing`, `SetFromTextIsRefusedToo`). Decision: refuse (reason above).
2. `AddOption(null, ...)` and `RemoveOption(null)` threw NullReferenceException, because the code read `controller.name` (`AddOptionWithNullControllerLogsErrorAndIsIgnored`, `RemoveOptionWithNullControllerWarnsAndIsIgnored`).
3. The pair list is a plain field on a ScriptableObject. With domain reload off, it survived from one Play session to the next while the value was reset, so the stack and the value disagreed. The variable reset path (`ResetValue`, also run by `GameEventRegistry` at Play start) now clears the list (`ResetValueEmptiesTheStackWithoutRaising`, `ResetStateEmptiesTheStackLikePlayStartDoes`).
4. Comparing controllers with Unity's `==` treats any two destroyed objects as equal. Controllers are now compared by reference (`TwoDestroyedControllersAreNotTreatedAsTheSameEntry`).
5. LINQ allocations on push and pop: replaced by loops (no test needed, behaviour is covered by the stack tests).
6. `InitGameVariables` with no bucket threw a NullReferenceException; now a clear error (`InitGameVariablesWithoutBucketFailsLoudly`).

Left as in CoreUtils on purpose: a destroyed controller is dropped at the next push or pop (or when `OptionCount` is read), not at the moment of destruction, because nothing is notified when an object is destroyed. Controllers that pop in `OnDisable` (the normal pattern, and what the check below uses) are never affected.

## Evidence

Reviewer's runs on the final commit 9d2e70d, in a clean copy of the branch with the helper script below in `Assets/ManualChecks` (it compiled into the project assembly):
- EditMode run 1: `total=624 passed=623 failed=0 skipped=1` (the skip is the known real-window dropdown test).
- EditMode run 2: `total=624 passed=623 failed=0 skipped=1`.
- PlayMode run 1: `total=224 passed=224 failed=0`.
- PlayMode run 2: `total=224 passed=224 failed=0`.

Builder's runs:

- EditMode run 1: total=624 passed=620 failed=3 skipped=1 (the 3 failures were wrong expectations in my new tests: bool text "True" and a destroyed-entry timing assumption; tests corrected, no production change). An earlier attempt before it did not run at all (compile error in a test, see "Not covered").
- EditMode run 2: total=624 passed=623 failed=0 skipped=1
- PlayMode run 1: total=224 passed=224 failed=0 skipped=0
- PlayMode run 2: total=224 passed=224 failed=0 skipped=0
- `error CS` lines in the compile log of the final code: 0.

New tests are included in those totals (17 EditMode, 6 PlayMode), so the numbers before this change would be 607 and 218 (derived by subtraction, not measured on master).

## Not covered by tests

- The Create menu entry and the Inspector look of the new assets (manual check below).
- Behaviour with Enter Play Mode options (domain reload off) was checked only through `GameEventRegistry.ResetAll()` in an EditMode test, not in a real reload-off Play session.
- Documentation tiers: no docs tier changed because notes live on the plan branch.

## Manual checks

Helper script. Create the file `Assets/ManualChecks/OptionStackCheck.cs` in a code editor, paste this and save it before switching back to Unity. (It was compiled in a clean copy of this branch during the test runs in Evidence, then removed.)

```csharp
using Toolbox.Core;
using UnityEngine;

public class OptionStackCheck : MonoBehaviour
{
    private OptionStackBool _stack;

    private void Awake()
    {
        _stack = ScriptableObject.CreateInstance<OptionStackBool>();
        _stack.name = "Check Stack";
        _stack.Changed += value => Debug.Log("[OptionStackCheck] value changed to " + value);

        CreatePusher("Pusher A", true);
        CreatePusher("Pusher B", false);
        Debug.Log("[OptionStackCheck] Ready. Value " + _stack.Value + ", entries " + _stack.OptionCount);
    }

    private void CreatePusher(string objectName, bool pushValue)
    {
        GameObject go = new GameObject(objectName);
        go.SetActive(false);
        OptionStackCheckPusher pusher = go.AddComponent<OptionStackCheckPusher>();
        pusher.Stack = _stack;
        pusher.PushValue = pushValue;
        go.SetActive(true);
    }
}

public class OptionStackCheckPusher : MonoBehaviour
{
    public OptionStackBool Stack;
    public bool PushValue;
    private bool _quitting;

    private void OnEnable()
    {
        Debug.Log("[OptionStackCheck] " + name + " pushes " + PushValue);
        Stack.AddOption(this, PushValue);
    }

    private void OnDisable()
    {
        if (_quitting)
        {
            return;
        }

        Debug.Log("[OptionStackCheck] " + name + " pops");
        Stack.RemoveOption(this);
    }

    private void OnApplicationQuit()
    {
        _quitting = true;
    }
}
```

0. Switch to this branch.

   a. In the project folder (the folder that holds `Assets`, `Packages` and `ProjectSettings`), run `git switch AjsAgent/parity-22-option-stack`.

   b. Move any check scripts that belong to other pull requests out of `Assets` (for example everything under `Assets/ManualChecks`), then create `Assets/ManualChecks/OptionStackCheck.cs` with the code above.

   c. Return to Unity and let it finish recompiling. The Console must show no red errors.

1. Open a clean scene.

   a. Choose `File > New Scene`, pick the Basic template, and click Create.

   b. In the Hierarchy, right-click and choose `Create Empty`. Name it `Check`.

   c. In the Project window, select `Assets/ManualChecks/OptionStackCheck.cs` and drag it onto the `Check` object in the Hierarchy. In the Inspector, the `Check` object now shows an `Option Stack Check` component.

2. Check the create menu entry.

   a. In the Project window, right-click an empty area of the `Assets` folder and choose `Create > Toolbox > Game Variable`.

   b. The submenu lists `Option Stack Bool` next to `Bool`, `Float`, `Int` and the others. Press Escape to close the menu without creating anything.

3. Start Play mode and read the start-up lines.

   a. Click the Play button.

   b. In the Console, the lines read exactly, in this order: `[OptionStackCheck] Pusher A pushes True`, `[OptionStackCheck] value changed to True`, `[OptionStackCheck] Pusher B pushes False`, `[OptionStackCheck] value changed to False`, `[OptionStackCheck] Ready. Value False, entries 2`.

   c. In the Hierarchy, two new objects `Pusher A` and `Pusher B` exist. B was pushed last, so the value is False.

4. Disable the newest object.

   a. In the Hierarchy, select `Pusher B`. In the Inspector, clear the checkbox at the left of its name at the top.

   b. The Console adds: `[OptionStackCheck] Pusher B pops` then `[OptionStackCheck] value changed to True`. The value follows A again.

5. Enable it again.

   a. In the Inspector, tick the checkbox of `Pusher B` again.

   b. The Console adds: `[OptionStackCheck] Pusher B pushes False` then `[OptionStackCheck] value changed to False`.

6. Disable the older object: nothing changes.

   a. In the Hierarchy, select `Pusher A` and clear its checkbox in the Inspector.

   b. The Console adds only: `[OptionStackCheck] Pusher A pops`. There is no `value changed` line, because B is still the latest entry and its value (False) is unchanged.

7. Enable the older object: it becomes the newest.

   a. Tick the checkbox of `Pusher A` again.

   b. The Console adds: `[OptionStackCheck] Pusher A pushes True` then `[OptionStackCheck] value changed to True`.

8. Destroy the newest object.

   a. In the Hierarchy, right-click `Pusher A` and choose `Delete`.

   b. The Console adds: `[OptionStackCheck] Pusher A pops` then `[OptionStackCheck] value changed to False`. The value falls back to B's entry.

9. Destroy the last object.

   a. In the Hierarchy, right-click `Pusher B` and choose `Delete`.

   b. The Console adds only: `[OptionStackCheck] Pusher B pops`. The stack is empty and the initial value (False) is the same as the current value, so no `value changed` line appears.

10. Stop Play mode.

    a. Click the Play button again to leave Play mode. No new Console lines and no red errors appear.

11. Clean up.

    a. Choose `File > New Scene`, and when Unity asks to save the changes to the open scene, choose Don't Save.

    b. Delete `Assets/ManualChecks/OptionStackCheck.cs` (the Project window, right-click, Delete). Nothing else was created, so there is nothing else to remove. Deleting the script cannot be undone with Ctrl+Z, but you can recreate it from the code above.
