Refs #26 (part of #12)

## What this adds

The state machine from CoreUtils, rebuilt in `com.toolbox.core`: a `StateMachine` treats its child objects as states, one active at a time, with enter and exit events (`State`, `StateEvents`, `StateMachineEvents`), plus the Animator `OnStateChangeEvents` behaviour. Its inspectors are rebuilt in UI Toolkit: a button per state, Exit, Previous and Next on the machine, Select and Exit on a state. The buttons work outside Play mode. Each button records exactly one undo step named after the action ("Select State", "Exit State", "Next State", "Previous State"), and one undo restores every state object.

New files: `Runtime/StateMachine/` (State, StateEvents, StateMachine, StateMachineEvents), `Runtime/Utils/OnStateChangeEvents.cs`, `Editor/StateMachine/` (StateEditor, StateMachineEditor, StateMachineActions), and tests in `Tests/Runtime/StateMachine/` and `Tests/Editor/StateMachine/`. No shared files touched. Components keep Unity's default Add Component placement.

## Parity inventory (keep / change / drop)

| CoreUtils item | Decision |
|---|---|
| `StateMachine`: default state, Verbose, Allow Reentry, `CurrentState`, `DefaultState`, `FirstState`, `LastState`, six events, `Next`, `Previous`, `Exit`, `SetDefaultState`, three `ChangeState` overloads, edit-mode behaviour | Keep. Fields renamed `_camelCase` with `FormerlySerializedAs`, so saved scenes load. `ChangeState(GameObject)` and `ChangeState(string)` now accept null explicitly. |
| `State`: machine reference, `IsFirst`, `IsLast`, `OnEntered`, `OnExited`, `Init`, `SetState`, `ChangeState` x3, `Next`, `Previous`, `Exit` | Keep. Subscription and null handling changed (see bugs). |
| `StateEvents`: `StateActiveEvent`, `OnStateEntered`, `OnStateExited` | Keep. Falls back to the State on the same object when the reference is empty. |
| `StateMachineEvents`: six UnityEvents | Keep. Same fallback to the machine on the same object. |
| `OnStateChangeEvents` (Animator state behaviour) | Keep, fix (see bugs). |
| `StateMachineEditor` (IMGUI): warning when no children, default fields, `-1. Exit` plus one button per state, green for current, Previous and Next | Change: rebuilt in UI Toolkit, same layout (wrapping rows about 200 px wide), same colours idea, refreshes on hierarchy change and undo. With no children it shows the warning and hides the fields, as before. |
| `StateEditor` (IMGUI): Select and Exit buttons | Change: UI Toolkit, same buttons, enabled the same way. |
| Undo in the editors | Change: Select, Exit, Next and Previous each record one named undo step (CoreUtils recorded none for Select, and only a partial one for the others). |
| Menu items, settings, shortcuts | None existed. Nothing added. |
| Drops | None. |

## Bugs fixed from CoreUtils

Each has a regression test.

1. `State` subscribed to its machine in both `Awake` and `Init`, so every change was heard twice. Now one guarded subscription. (`Regression_StateEnteredFiresOncePerChange_NotTwice`)
2. `StateEvents.OnDestroy` unsubscribed the UnityEvent's `Invoke`, not its own handlers, so it never let go. (`Regression_StateEvents_StopFiringOnceDestroyed`)
3. `StateMachineEvents` threw a NullReferenceException in `OnEnable` with no machine. Now a warning. (`Regression_StateMachineEvents_WithNoMachine_DoesNotThrow`)
4. `State.IsLast` and the `StateMachine` property dereferenced a missing parent. (`Regression_IsLast_OnAStateWithNoParent_DoesNotThrow`)
5. `SetDefaultState` with an unknown name threw. Now a warning. (`Regression_SetDefaultState_WithAnUnknownName_DoesNotThrow`)
6. `OnStateChangeEvents` sent the exit event from `OnStateUpdate`, every frame, and never on exit. (`Regression_OnStateChangeEvents_SendsExitOnExit_NotOnEveryUpdate`)
7. Outside Play mode `ChangeState(GameObject)` skipped the child check, so a stranger object switched every state off. (`Regression_ChangeState_OutsidePlayMode_IgnoresAnObjectThatIsNotAChild`)
8. Outside Play mode the first call into a machine ran the Play mode initialisation, which switched every state off except the default before doing what was asked (so Next from B went to the wrong place). Initialisation is now Play mode only. (`Regression_FirstButtonOutsidePlayMode_DoesNotResetTheStatesToTheDefaultFirst`)
9. The inspector buttons recorded no undo, or an incomplete one. (`SelectButton_RecordsOneUndoStep...`, `ExitNextAndPrevious_EachRecordOneNamedStep...`)

## Evidence

EditMode run 1: the first attempt did not finish (Unity exited with code 1, no result); the second attempt finished with total=544 passed=540 failed=3 (two were a click helper in my new tests that did not fire, one found a real bug, number 8 below).
EditMode run 2: total=545 passed=544 failed=0 skipped=1 (the known skipped dropdown test).
PlayMode run 1: total=200 passed=199 failed=1 (a wrong assertion in my new test about sibling index, removed).
PlayMode run 2: total=200 passed=200 failed=0.

Second clean pass on the committed head c2eb16da, run by the coordinator after the builder's fixes:

- EditMode run 3: total=545 passed=544 failed=0 skipped=1.
- PlayMode run 3: total=200 passed=200 failed=0.

So each suite passed twice on the final code (EditMode runs 2 and 3, PlayMode runs 2 and 3). `error CS` count: 0 in the logs of runs 3; every run compiled and ran tests.

## Not covered by tests

- The look of the inspectors (colours, wrapping at different widths).
- Undo of a button pressed in Play mode: the active flags are restored, but the machine's remembered current state is not part of undo.
- The `OnStateChangeEvents` behaviour inside a real Animator Controller (the tests call its methods directly).

## Manual checks

Helper script. Create `Assets/ManualChecks/Editor/StateMachineCheck.cs` with this exact content and save it in a code editor before switching back to Unity.

```csharp
using Toolbox.Core;
using UnityEditor;
using UnityEngine;

public static class StateMachineCheck
{
    [MenuItem("Tools/Toolbox/Checks/Build State Machine Demo")]
    public static void Build()
    {
        GameObject root = new GameObject("DemoMachine");
        root.AddComponent<StateMachine>();
        foreach (string n in new[] { "Idle", "Walk", "Run" })
        {
            GameObject child = new GameObject(n);
            child.transform.SetParent(root.transform);
            child.AddComponent<State>();
            child.SetActive(false);
        }

        Selection.activeGameObject = root;
        Debug.Log("StateMachineCheck: built DemoMachine with Idle, Walk, Run");
    }

    [MenuItem("Tools/Toolbox/Checks/Log Active State")]
    public static void LogActive()
    {
        StateMachine machine = Object.FindFirstObjectByType<StateMachine>();
        GameObject current = machine.CurrentState;
        Debug.Log("StateMachineCheck: active state = " + (current == null ? "none" : current.name));
    }
}
```

0. Switch to this branch.

   a. In the project folder (the folder that holds `Assets`, `Packages` and `ProjectSettings`), run `git switch AjsAgent/parity-26-state-machine`.

   b. Move the check scripts of other pull requests out of `Assets` (for example out of `Assets/ManualChecks`).

   c. Return to Unity and let it recompile.

1. Open a new scene.

   a. Choose `File > New Scene`, pick the Basic template, and click Create.

2. Build the demo.

   a. Choose `Tools > Toolbox > Checks > Build State Machine Demo`.

   b. In the Console, expect `StateMachineCheck: built DemoMachine with Idle, Walk, Run`.

   c. In the Hierarchy, the DemoMachine instance is selected, with Idle, Walk and Run as children (all three greyed out as inactive).

3. Look at the machine inspector.

   a. In the Inspector, find the State Machine component on DemoMachine.

   b. Expect, under the fields, a row of buttons: `-1. Exit` and `0. Idle`, `1. Walk`, `2. Run`, then `Previous` and `Next`. `-1. Exit` is tinted green because no state is active.

4. Select a state outside Play mode.

   a. Click `1. Walk` in the Inspector.

   b. In the Hierarchy, Walk becomes active (Idle and Run stay inactive) and the `1. Walk` button turns green.

   c. Choose `Tools > Toolbox > Checks > Log Active State`; in the Console expect `StateMachineCheck: active state = Walk`.

5. Undo it.

   a. Choose `Edit > Undo History`.

   b. Expect an entry named `Select State`. Click the entry recorded just before `Select State` (below it with Show Latest Action First, above it with Show Latest Action Last).

   c. In the Hierarchy, Idle, Walk and Run are all inactive again, and `-1. Exit` is green. Only one click was needed.

   d. Click the `Select State` entry itself to redo; Walk is active again.

6. Try Next, Previous and Exit.

   a. In the Inspector, click `Next`; Run becomes active. Undo History shows a `Next State` entry.

   b. Click `Next` again; Run stays active, because Next does nothing on the last state (as in CoreUtils).

   c. Click `Previous`; Walk becomes active and Run inactive. Undo History shows a `Previous State` entry.

   d. Click `-1. Exit`; nothing is active and `-1. Exit` is tinted green. Undo History shows `Exit State`.

7. Try the state inspector.

   a. In the Hierarchy, select the Idle child of DemoMachine.

   b. In the Inspector, expect Select and Exit buttons under the State component. Exit is greyed out (nothing is active).

   c. Click Select; Idle becomes active and Select greys out. Undo History shows `Select State`.

8. Check Play mode events.

   a. Press Play. In the Hierarchy, DemoMachine has no active child (no default state is set).

   b. Select DemoMachine, and in the Inspector click `2. Run`; Run becomes active and its button turns green.

   c. Press Play again to stop.

9. Clean up.

   a. Nothing here is saved to your own scenes. Choose `File > New Scene`, and when Unity asks to save the changes to the open scene, choose Don't Save.

   b. In the Project window, delete `Assets/ManualChecks/Editor/StateMachineCheck.cs` and let Unity recompile.

   c. In the project folder, run `git switch master`.
