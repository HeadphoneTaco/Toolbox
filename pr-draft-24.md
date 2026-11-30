Refs #24 (part of #12)

## What this adds

The CoreUtils input components, rebuilt on the new Input System (no `UnityEngine.Input`, no `KeyCode`), under `Packages/com.toolbox.core/Runtime/Input/`:

- `KeyBindings` (CoreUtils `Keyboard`): the key-binding service with the on-screen list. Plus `KeyAction`, `KeyType` and `BindingKey`.
- `RaiseEventOnKeyPress`, `RaiseGameEventOnInput`, `EscapeQuit`, `EventOnMouseDown`.

Choice: key bindings map onto Input System controls (`Key`, `MouseButton`, read through `Keyboard.current` / `Mouse.current`), not InputActions. CoreUtils bindings are made in code with a key and a name, and the components pick a key in the Inspector, so a `Key` field is the closest match. Only `RaiseGameEventOnInput` uses an InputAction, because the original named an Input Manager button, and an action looked up by that same name is the direct equivalent.

`EventOnMouseDown` relied on `OnMouseDown`, which the Input System does not send. It now watches the primary pointer button. In its non-global mode a press becomes a ray from the topmost camera whose viewport holds the pointer (its event mask, ignoring the Ignore Raycast layer, like Unity did); the first collider hit decides, so a collider in front blocks the click. The release is reported to the object that was pressed, wherever the pointer is by then.

No menu items, no shortcuts, no `AddComponentMenu` (components keep Unity's default Add Component placement).

Shared files touched: `Packages/com.toolbox.core/Tests/Runtime/Toolbox.Core.Tests.PlayMode.asmdef` (two references added: `Unity.InputSystem` and `Unity.InputSystem.TestFramework`, the Input System's `InputTestFixture`). Nothing else shared.

## Parity inventory (keep / change / drop)

| CoreUtils | Verdict | Now |
| --- | --- | --- |
| class `Keyboard` | change | `KeyBindings` (clashes with the Input System's `Keyboard`). Still a singleton service; still draws the list of bindings on screen with `OnGUI` (display only, not input) |
| `Keyboard.OnKeyDown / OnKeyUp / OnKeyHold` (12 overloads: string or `Func<string>` name, one key or an array) | keep | same 12 overloads, taking `BindingKey` (a `Key` or a `MouseButton` converts to it). Arrays are `BindingKey[]`, so write `new BindingKey[] { Key.LeftCtrl, Key.S }` (a bare `new[] { Key.A, Key.B }` is a `Key[]` and does not convert) |
| `Keyboard.HasAction` | keep | `KeyBindings.HasAction` |
| `Keyboard.KeyType` (Down, Up, Hold) | keep | top-level `KeyType` |
| `Keyboard.KeyAction` | keep | top-level `KeyAction` (same members; `MainKey` is now a `BindingKey`, not `object`) |
| `KeyCode` letters, digits, F-keys, arrows, Escape, etc. | change | `Key` (`Alpha0..9` is `Digit0..9`, `UpArrow` keeps its name, `BackQuote` is `Backquote`) |
| `KeyCode.Mouse0/1/2` | change | `MouseButton.Left/Right/Middle` (plus `Forward` and `Back`, new) |
| `KeyCode.Mouse3..6`, joystick `KeyCode`s | drop | not mouse or keyboard keys in the Input System; no use found |
| Shifted symbol `KeyCode`s (`Exclaim`, `At`, `Hash`, `Dollar`, `Ampersand`, `Caret`, `Asterisk`, `LeftParen`, `RightParen`, `Plus`, `Underscore`, `DoubleQuote`, `Greater`, `Less`, `Colon`, `Question`) | drop | the Input System has physical keys only, so there is no "!" key. Bind Shift plus the base key instead (`Key.LeftShift, Key.Digit1` for "!"), which is what CoreUtils expanded them to |
| `KeyCode.LeftCommand/RightCommand` and `LeftWindows/RightWindows` | change | one pair, `Key.LeftMeta/RightMeta` (`Key.LeftCommand` / `LeftWindows` are aliases of it). Label shows "Meta" instead of "Cmd" / "Win" |
| Left and right modifier read as one | keep | either side of Shift, Ctrl, Alt, Meta counts |
| A `None` in a combination | change | `Key.None` entries are skipped. In CoreUtils one `None` made the whole combination never fire. All `None` still registers nothing and returns null |
| Combination rules (one key goes down, the rest held; longer combinations block shorter ones with another label) | keep | unchanged |
| Log line `Ctrl-S Down: name` on each non-hold trigger; throwing action logged | keep | unchanged |
| Key labels (`Up`, `PgDn`, `0`..`9`, symbols, `Shift`, `Ctrl`, `Alt`) | keep | same text; mouse labels corrected (see bugs) |
| `RaiseEventOnKeyPress` fields `m_Shift`, `m_Control`, `m_Command`, `m_Event` | keep | `_shift`, `_control`, `_command`, `_event` with `FormerlySerializedAs`, so scenes and prefabs keep their values |
| `RaiseEventOnKeyPress.m_Key` (`KeyCode`, default Escape) | change | `_key` (`Key`, default Escape). The saved number means a different key in the new enum, so it is deliberately not carried over: existing instances read as Escape and need their key chosen again |
| `RaiseGameEventOnInput.m_InputName` ("Menu", an Input Manager button) | change | `_inputName` (same text, `FormerlySerializedAs`), found by name in the project-wide actions (Project Settings > Input System Package) |
| `RaiseGameEventOnInput` | change | new optional field `_actions` (an Input Actions asset searched instead of the project-wide actions). Raises when the action is released, as `GetButtonUp` did |
| `RaiseGameEventOnInput.m_Event` | keep | `_event` with `FormerlySerializedAs` |
| `EscapeQuit` (`Input.GetKey("escape")`, public `Quit()`) | keep | held Escape quits; `Quit()` is still public for UnityEvents. Quits through the rebuilt `UnityUtils.Quit()` from #19 (leaves play mode in the editor, ends the process in a build) instead of its own copy |
| `EventOnMouseDown` fields `m_Global`, `MouseDown`, `MouseUp` | keep | `_global` (`FormerlySerializedAs`), `MouseDown`, `MouseUp` (names unchanged, so saved listeners survive) |
| `EventOnMouseDown` global mode (left button, not over UI) | change | primary pointer button (left mouse, touch or pen), so touch still works as it did through Unity's touch-to-mouse emulation. Fires for a press that starts not over UI; the release fires `MouseUp` |
| `EventOnMouseDown` `OnMouseDown` / `OnMouseUp` | change | replaced by the ray described above |

## Bugs fixed from CoreUtils

Each has a regression test.

1. Mouse labels were swapped: `Mouse0` (left) showed "RClick" and `Mouse1` showed "LClick". Now `LClick` / `RClick`. (`Labels_MouseLeftIsLClick_RightIsRClick`)
2. Ctrl was missing from the modifier list, so Ctrl+S was listed and ordered under Ctrl instead of S. (`MainKey_SkipsAllModifiers_IncludingCtrl`)
3. Registering a binding with no service (not playing, or quitting) threw a `NullReferenceException`; it now returns null. (`Registering_WhileQuitting_ReturnsNull_InsteadOfThrowing`)
4. A null action or name function failed later inside the update; it is now refused at registration. (`NullAction_IsRefused`)
5. The on-screen list drew an empty box when there were no bindings; it now draws nothing. (display only; not covered by a test)
6. `RaiseEventOnKeyPress` and `RaiseGameEventOnInput` threw every time with no event assigned; they now log one warning per press. (`KeyPress_NoEventAssigned_WarnsInsteadOfThrowing`, `InputEvent_NoEventAssigned_WarnsInsteadOfThrowing`)
7. `RaiseGameEventOnInput` with a missing button name failed on every frame; it now warns once. (`InputEvent_UnknownActionName_WarnsOnce`)
8. `EventOnMouseDown` (global) threw every frame in a scene with no EventSystem. (`Global_ClickFiresDownThenUp_WithNoEventSystem`)
9. `EventOnMouseDown` (global) kept "button was down" across a disable, so the next enable fired a `MouseUp` with no `MouseDown`. (`Global_Disabled_WhileHeld_DoesNotFireUpLater`)
10. `EventOnMouseDown` (global) fired `MouseDown` when a held button was dragged from a UI element onto empty space. A press now counts only from the frame it starts. (`Global_ButtonAlreadyHeldBeforeItStarted_DoesNotFireDown`; the drag-off-UI case itself is not tested, see below)

## Bugs fixed from CoreUtils - not found

`EscapeQuit` had no defect beyond reading the old input; the quit itself is now the shared helper.

## Evidence

- EditMode run 1: total=535 passed=534 failed=0 (1 skipped, the known dropdown test)
- EditMode run 2: total=535 passed=534 failed=0 (1 skipped)
- PlayMode run 1: total=162 passed=162 failed=0
- PlayMode run 2: total=162 passed=162 failed=0
- error CS lines in the four result files: 0 each. The manual-check helper script was compiled in the worktree during the EditMode runs, then removed.

## Not covered by tests

- The on-screen list drawing (`OnGUI`) and that it no longer draws when empty.
- Pressing on a UI element in global mode (needs an EventSystem with a raycaster; the null-EventSystem path is tested).
- Touch and pen pointers for `EventOnMouseDown` (tests use the mouse device only).
- `EscapeQuit` really leaving play mode or ending the process (the test replaces the quit; `UnityUtils.Quit` is #19's).
- `RaiseGameEventOnInput` against the project-wide actions asset (tests assign their own Input Actions asset).
- Not checked in an open editor: shortcut clashes. There are none (no menu items, no shortcuts).

## Manual checks

This check uses a helper script. It is not part of the package. In the project folder (the folder that holds `Assets`, `Packages` and `ProjectSettings`), create the file `Assets/ManualChecks/Editor/InputCheck.cs` in a code editor, paste this code and save it, before switching back to Unity. It was compiled in the pull request's worktree (put there, EditMode tests run, build checked, then removed).

```csharp
using Toolbox.Core;
using UnityEditor;
using UnityEngine;
using UnityEngine.InputSystem;

// Manual check helper for the input components. Not part of the package.
[InitializeOnLoad]
public static class InputCheck
{
    private const string EventPath = "Assets/ManualChecks/InputCheckEvent.asset";
    private const string CameraName = "Input Check Camera";
    private const string CubeName = "Input Check Cube";
    private const string KeysName = "Input Check Keys";
    private const string QuitName = "Input Check Escape Quit";

    static InputCheck()
    {
        EditorApplication.playModeStateChanged += OnPlayModeChanged;
    }

    [MenuItem("Tools/Toolbox/Manual Checks/Input Check/Create Objects")]
    private static void Create()
    {
        System.IO.Directory.CreateDirectory("Assets/ManualChecks");
        GameEvent gameEvent = ScriptableObject.CreateInstance<GameEvent>();
        AssetDatabase.CreateAsset(gameEvent, EventPath);
        SerializedObject eventObject = new SerializedObject(gameEvent);
        eventObject.FindProperty("_debugLog").boolValue = true;
        eventObject.ApplyModifiedPropertiesWithoutUndo();
        AssetDatabase.SaveAssets();

        GameObject camera = new GameObject(CameraName);
        camera.transform.position = new Vector3(0, 0, -10);
        camera.AddComponent<Camera>();

        GameObject cube = GameObject.CreatePrimitive(PrimitiveType.Cube);
        cube.name = CubeName;
        EventOnMouseDown mouse = cube.AddComponent<EventOnMouseDown>();
        SerializedObject mouseObject = new SerializedObject(mouse);
        mouseObject.FindProperty("_global").boolValue = false;
        mouseObject.ApplyModifiedPropertiesWithoutUndo();

        GameObject keys = new GameObject(KeysName);
        RaiseEventOnKeyPress press = keys.AddComponent<RaiseEventOnKeyPress>();
        SerializedObject pressObject = new SerializedObject(press);
        pressObject.FindProperty("_shift").boolValue = true;
        pressObject.FindProperty("_event").objectReferenceValue = gameEvent;
        pressObject.ApplyModifiedPropertiesWithoutUndo();

        Debug.Log("Input check objects created. Enter Play mode.");
    }

    [MenuItem("Tools/Toolbox/Manual Checks/Input Check/Add Escape Quit")]
    private static void AddEscapeQuit()
    {
        new GameObject(QuitName).AddComponent<EscapeQuit>();
        Debug.Log("Escape Quit added. Pressing Escape in Play mode now ends Play mode.");
    }

    [MenuItem("Tools/Toolbox/Manual Checks/Input Check/Remove Objects")]
    private static void Remove()
    {
        foreach (string objectName in new[] { CameraName, CubeName, KeysName, QuitName })
        {
            GameObject found = GameObject.Find(objectName);
            if (found != null)
            {
                Object.DestroyImmediate(found);
            }
        }

        AssetDatabase.DeleteAsset(EventPath);
        Debug.Log("Input check objects removed.");
    }

    private static void OnPlayModeChanged(PlayModeStateChange change)
    {
        if (change != PlayModeStateChange.EnteredPlayMode)
        {
            return;
        }

        GameObject cube = GameObject.Find(CubeName);
        if (cube != null)
        {
            EventOnMouseDown mouse = cube.GetComponent<EventOnMouseDown>();
            mouse.MouseDown.AddListener(() => Debug.Log("Cube MouseDown"));
            mouse.MouseUp.AddListener(() => Debug.Log("Cube MouseUp"));
        }

        KeyBindings.OnKeyDown("Check ctrl k", new BindingKey[] { Key.LeftCtrl, Key.K }, () => Debug.Log("Ctrl+K binding ran"));
        KeyBindings.OnKeyDown("Check space", Key.Space, () => Debug.Log("Space binding ran"));
    }
}
```

0. Switch to this branch.

   a. In the project folder, run `git switch AjsAgent/parity-24-input`.

   b. Move the check scripts of other pull requests out of `Assets` (for example any other file under `Assets/ManualChecks`), keeping only `InputCheck.cs` there.

   c. Return to Unity and let it recompile. The Console must show no red errors.

1. Create the check objects.

   a. Choose `File > New Scene`, pick the Basic template, and click Create. The check objects go into this scene, which is thrown away at the end.

   b. In the top menu, choose Tools > Toolbox > Manual Checks > Input Check > Create Objects.

   c. Expect the Console line `Input check objects created. Enter Play mode.`

   d. In the Hierarchy, expect three new objects: Input Check Camera, Input Check Cube and Input Check Keys. In the Project window, expect `Assets/ManualChecks/InputCheckEvent.asset`.

   e. In the Hierarchy, select Main Camera and untick the checkbox at the top left of the Inspector, so only Input Check Camera draws.

2. Enter Play mode and look at the Game view.

   a. Click the Play button. Expect a cube in the middle of the Game view.

   b. Expect a small text box near the bottom left corner of the Game view, drawn dimmed because it is display only, with two lines: `Space: Check space` and `Ctrl-K: Check ctrl k`.

   c. Click once on an empty part of the Game view so it has focus. Expect no Console output.

3. Click the cube.

   a. Press and hold the left mouse button on the cube. Expect the Console line `Cube MouseDown`.

   b. Release it. Expect the Console line `Cube MouseUp`.

4. Click away from the cube.

   a. Click and release on an empty part of the Game view. Expect no new Console lines.

5. Release away from the cube.

   a. Press and hold on the cube. Expect `Cube MouseDown`.

   b. Drag the pointer off the cube onto empty space and release. Expect `Cube MouseUp`.

6. Check the key press component.

   a. Press Escape alone. Expect no Console line starting with `Raise`.

   b. Hold Shift and press Escape. Expect the Console line `Raise InputCheckEvent`.

7. Check the key bindings.

   a. Press Space. Expect `Space binding ran`, then `Space Down: Check space`.

   b. Press K alone. Expect nothing.

   c. Hold Ctrl and press K. Expect `Ctrl+K binding ran`, then `Ctrl-K Down: Check ctrl k`. Ctrl+K is also Unity's own Search shortcut, so the Search window may open as well; if it does, close it and report it, since the two Console lines are what this step checks.

   d. Repeat with the right Ctrl key. Expect the same two lines.

8. Check Escape Quit.

   a. Click the Play button to leave Play mode.

   b. In the top menu, choose Tools > Toolbox > Manual Checks > Input Check > Add Escape Quit. Expect the Console line `Escape Quit added. Pressing Escape in Play mode now ends Play mode.`

   c. Enter Play mode, click the Game view, and press Escape. Expect Play mode to end by itself, with no red errors in the Console.

9. Clean up. This deletes `Assets/ManualChecks/InputCheckEvent.asset` and the check objects, and cannot be undone.

   a. In the top menu, choose Tools > Toolbox > Manual Checks > Input Check > Remove Objects. Expect the Console line `Input check objects removed.`

   b. Choose `File > New Scene`, and when Unity asks to save the changes to the open scene, choose Don't Save.

   c. In the Project window, delete `Assets/ManualChecks/Editor/InputCheck.cs`.

   d. In the project folder, run `git switch master`.

