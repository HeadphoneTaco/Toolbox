Refs #23 (part of #12)

## What this adds

Rebuilds the CoreUtils event and variable listener components in `com.toolbox.core`, namespace `Toolbox.Core`, under `Runtime/Listeners/`: EnableOnBool, OnFloatEventToBool, OnGameEventSetActive, OnGameEventSetAnimator, OnGameVariableSetActive, OnGameVariableSetEnabled, OnGameVariableToggle, OnVariableBoolEvents, OnVariableFloatEvents, OnVariableStringEvents, QuitEventHandler, SendGameEventOnEnter, SetBoolOnEnable, SetGameEventBoolWhenEnabled and TriggerSound. The TriggerSound inspector is rebuilt in UI Toolkit under `Editor/Listeners/`. They reuse the existing game event and game variable types, and the existing `AutoFill` attributes. Fields are renamed from `m_Name` to `_name` with `FormerlySerializedAs`, so CoreUtils scenes keep their values. `GameEventSender` and `OnGameEventDoAction` were already built and are untouched. No `AddComponentMenu`, so Unity's default Add Component placement applies.

## Parity inventory (keep / change / drop)

| CoreUtils type | Result |
|---|---|
| EnableOnBool | Keep. Change: no longer throws when the variable or target is empty (warns; target falls back to this object). Listens Awake to OnDestroy on purpose (target is usually itself). |
| OnFloatEventToBool | Keep. Change: warning text said "bool" for a float variable. |
| OnGameEventSetActive | Keep (Awake to OnDestroy, a hidden object must still hear Show). |
| OnGameEventSetAnimator | Keep, all four parameter types. Change: missing or destroyed animator warns instead of throwing. |
| OnGameVariableSetActive | Keep. Change: a destroyed target is skipped. |
| OnGameVariableSetEnabled | Keep, including Invert. Change: missing component warns instead of throwing. |
| OnGameVariableToggle | Keep. |
| OnVariableBoolEvents | Keep. |
| OnVariableFloatEvents | Keep. Change: a named handler instead of `OnVariableChanged.Invoke` as the subscription. |
| OnVariableStringEvents | Keep (OnEnable/OnDisable). |
| QuitEventHandler | Keep. Change: was subscribed in Start and never removed, and threw with no event; now OnEnable/OnDisable and warns. Namespace was `CoreUtils.UI`, now `Toolbox.Core`. |
| SendGameEventOnEnter | Keep. |
| SetBoolOnEnable | Keep. Change: no variable warns instead of throwing. |
| SetGameEventBoolWhenEnabled | Keep (including the check rate). Change: no variable warns instead of throwing. |
| TriggerSound | Keep every setting and public method (PlaySound, PlaySoundType, PlayWithDelay, Stop). Change: see bugs. |
| TriggerSoundEditor | Keep the Test button (Play mode only), rebuilt in UI Toolkit; it now follows Play mode changes and plays on every selected sound. |

Drops: none. No menu items or shortcuts existed in these types.

## Bugs fixed from CoreUtils

- QuitEventHandler subscribed in Start and never unsubscribed, and threw when no event was assigned. Test: `QuitEventHandler_QuitsOnEvent_AndStopsListeningWhenDisabled`, `QuitEventHandler_NoEvent_WarnsInsteadOfThrowing`.
- EnableOnBool threw when the variable was empty and (via `Start`) subscribed late. Tests: `EnableOnBool_NoVariable_WarnsInsteadOfThrowing`, `EnableOnBool_Destroy_RemovesItsListener`, `EnableOnBool_TargetIsSelf_CanBeShownAgainAfterHiding`.
- OnGameEventSetAnimator threw when there was no animator. Test: `OnGameEventSetAnimator_NoAnimator_WarnsOnEventInsteadOfThrowing`.
- OnGameVariableSetEnabled threw when no component was assigned. Test: `OnGameVariableSetEnabled_EnablesOrInverts_AndWarnsWithoutComponent`.
- SetBoolOnEnable and SetGameEventBoolWhenEnabled threw when no variable was assigned. Tests: `SetBoolOnEnable_NoVariable_WarnsInsteadOfThrowing`, `SetGameEventBoolWhenEnabled_SetsValueOnEnable_AndWarnsWithoutVariable`.
- TriggerSound: threw without an AudioSource, played a null clip when none was set, threw on a null name in PlaySoundType, and ran its first-sound wait check against time zero. Tests: `TriggerSound_NoAudioSource_WarnsInsteadOfThrowing`, `TriggerSound_NoClip_WarnsInsteadOfPlayingNull`, `TriggerSound_MinimumWaitSkipsRepeats_AndPlaySoundTypeMatchesNameIgnoringCase`.
- OnFloatEventToBool warned about a missing "bool" for a float variable. Test: `OnFloatEventToBool_NoVariable_WarnsAboutAFloat`.
- Listener removal is tested for every component (`Subscribers` count is zero after destroy or disable).

## Evidence

- EditMode run 1: `total=536 passed=535 failed=0 skipped=1`; 0 `error CS` lines.
- EditMode run 2 (with the manual-check helper script compiled in): `total=536 passed=535 failed=0 skipped=1`; 0 `error CS` lines.
- PlayMode run 1: `total=151 passed=151 failed=0`; 0 `error CS` lines.
- PlayMode run 2: `total=151 passed=151 failed=0`; 0 `error CS` lines.

## Not covered by tests

- The TriggerSound Test button's click in Play mode and its showing and hiding on Play mode changes (only the edit-mode hidden state is tested).
- Actual audio output of TriggerSound (tests count plays, they do not listen).
- OnGameEventSetAnimator setting each parameter type on a real controller.
- `OnTriggerEnter` firing from physics in SendGameEventOnEnter (the raise is tested directly).

## Manual checks

Helper script. Create the file `Assets/ManualChecks/Editor/ListenersCheck.cs` in a code editor, paste this and save it before returning to Unity. It was compiled in a worktree with the EditMode test run and then removed.

```csharp
#nullable enable
using System.IO;
using Toolbox.Core;
using UnityEditor;
using UnityEngine;

namespace ManualChecks
{
    /// <summary>Manual check helper for the listener components (issue 23).</summary>
    public static class ListenersCheck
    {
        private const string BuildPath = "Tools/Toolbox/Manual Checks/Listeners/Build Check Objects";
        private const string FlipPath = "Tools/Toolbox/Manual Checks/Listeners/Flip Check Bool";
        private const string AssetPath = "Assets/ManualChecks/ListenersCheckBool.asset";

        [MenuItem(BuildPath)]
        private static void Build()
        {
            Directory.CreateDirectory("Assets/ManualChecks");
            GameVariableBool variable = AssetDatabase.LoadAssetAtPath<GameVariableBool>(AssetPath);
            if (variable == null)
            {
                variable = ScriptableObject.CreateInstance<GameVariableBool>();
                AssetDatabase.CreateAsset(variable, AssetPath);
            }

            Undo.IncrementCurrentGroup();
            GameObject cube = GameObject.CreatePrimitive(PrimitiveType.Cube);
            cube.name = "Check Cube";
            Undo.RegisterCreatedObjectUndo(cube, "Build Check Objects");

            GameObject listener = new GameObject("Check Listener");
            Undo.RegisterCreatedObjectUndo(listener, "Build Check Objects");
            EnableOnBool comp = listener.AddComponent<EnableOnBool>();
            SerializedObject so = new SerializedObject(comp);
            so.FindProperty("_target").objectReferenceValue = cube;
            so.FindProperty("_bool").objectReferenceValue = variable;
            so.ApplyModifiedPropertiesWithoutUndo();

            GameObject sound = new GameObject("Check Sound");
            Undo.RegisterCreatedObjectUndo(sound, "Build Check Objects");
            sound.AddComponent<AudioSource>().playOnAwake = false;
            sound.AddComponent<TriggerSound>();

            Undo.SetCurrentGroupName("Build Check Objects");
            Undo.CollapseUndoOperations(Undo.GetCurrentGroup());
        }

        [MenuItem(FlipPath)]
        private static void Flip()
        {
            GameVariableBool variable = AssetDatabase.LoadAssetAtPath<GameVariableBool>(AssetPath);
            if (variable == null)
            {
                Debug.LogWarning("ListenersCheck: run Build Check Objects first.");
                return;
            }

            variable.Value = !variable.Value;
            Debug.Log($"ListenersCheck: bool is now {variable.Value}");
        }

        [MenuItem(FlipPath, true)]
        private static bool FlipValidate() => Application.isPlaying;
    }
}
```

0. Switch to this branch.

   a. In the project folder (the folder that holds `Assets`, `Packages` and `ProjectSettings`), run `git switch AjsAgent/parity-23-listeners`.

   b. Move the check scripts of other pull requests out of `Assets`, then create `ListenersCheck.cs` as above.

   c. Return to Unity and let it recompile.

1. Build the check objects.

   a. Choose `File > New Scene`, pick the Basic template, and click Create.

   b. Choose Tools > Toolbox > Manual Checks > Listeners > Build Check Objects.

   c. In the Hierarchy, expect three new objects: Check Cube, Check Listener and Check Sound. The file `Assets/ManualChecks/ListenersCheckBool.asset` appears in the Project window.

2. Check that the cube follows the variable.

   a. In the Hierarchy, select Check Listener. In the Inspector, expect the EnableOnBool component with Target set to Check Cube and Bool set to ListenersCheckBool.

   b. Press Play. In the Scene view, expect the cube to be hidden (the variable starts false).

   c. Choose Tools > Toolbox > Manual Checks > Listeners > Flip Check Bool. In the Console, expect `ListenersCheck: bool is now True`, and the cube to appear.

   d. Choose Flip Check Bool again. Expect `ListenersCheck: bool is now False` and the cube hidden.

3. Check the TriggerSound Test button.

   a. Still in Play mode, in the Hierarchy select Check Sound. In the Inspector, expect a Test button below the TriggerSound fields.

   b. Click Test. In the Console, expect the warning `TriggerSound has no clip to play.` (the object has no clip), and no error.

   c. Press Stop. Select Check Sound again; expect no Test button.

4. Check that destroying the listener leaves nothing behind.

   a. Press Play. In the Hierarchy, select Check Listener and delete it (Edit > Delete).

   b. Choose Flip Check Bool. Expect `ListenersCheck: bool is now True`, no error, and the cube staying hidden.

   c. Press Stop.

5. Check undo of the build step.

   a. Choose Edit > Undo History. Click the entry recorded just before Build Check Objects (below it with Show Latest Action First, above it with Show Latest Action Last). Expect the three objects to disappear. Click the Build Check Objects entry to bring them back.

6. Clean up.

   a. Choose `File > New Scene`, and when Unity asks to save the changes to the open scene, choose Don't Save.

   b. In the Project window, delete `Assets/ManualChecks/ListenersCheckBool.asset` and `Assets/ManualChecks/Editor/ListenersCheck.cs`. Deleting cannot be undone, so do this last.

   c. Run `git switch master` in the project folder.
