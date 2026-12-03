Refs #21 (part of #12)

## What this adds

Rebuilds CoreUtils' game variable saving in the Core package (`Packages/com.toolbox.core/Runtime/GameVariables/`):

- `Storage`: a component that saves the chosen game variables to a JSON file and reloads them on Start. A change marks the data dirty and the file is written on the next Update.
- `SaveLoadVariables`: a Singleton (execution order -1500) that saves every variable of a Game Variable Bucket to PlayerPrefs when it changes, loads them on Awake, and optionally resets progress when a Game Event is raised.
- `VariableStorageFile` (internal): the file logic behind `Storage` (path, JSON, matching saved entries to variables by name), so it is testable without a scene.

## Parity inventory (keep / change / drop)

Storage
- Component saves chosen variables to JSON, reloads on Start, dirty flag then save next Update: keep.
- File name field `Saves/Game01` and the `{ "variables": [ { "name", "value" } ] }` JSON shape: keep (old files still load, since the name key is the same).
- Matching saved values to variables by list position: change. Now by variable name (see bug 1).
- "Saved data and variable counts don't match" error and bail-out: drop (matching by name makes it unnecessary).
- File written under `Application.dataPath`: change. Now `Application.persistentDataPath` (see bug 2).
- Editor-only `AssetDatabase.ImportAsset` after saving: drop. The file is no longer inside `Assets`, so there is nothing to import.
- Log on every save: change. Only when the new "Log Saves" checkbox is ticked (default off). Warnings and errors always log.
- Public `Load()` and `Save()` and a `FilePath` property: new (small, for tests and scripts).
- Subscribed to variables and never unsubscribed: change. Unsubscribes in OnDestroy.
- Bad saved text (FormatException since #14): change. Logs a warning naming the variable and keeps loading the rest.
- Object variables (GameObject, Transform, Camera) cannot be set from text and throw NotSupportedException: handled the same way (warning, carry on).

SaveLoadVariables
- Singleton, `DefaultExecutionOrder(-1500)`, bucket and optional reset event fields, public `Awake`/`OnDestroy`, static `LoadAll`/`SubscribeAll`: keep.
- PlayerPrefs key was the bare asset name: change. Now `Toolbox.GameVariable.` plus the asset name, so a variable can never overwrite or read a key some other code owns. Values CoreUtils saved under the bare name are not read (decision: reading bare keys would reintroduce the clash; this is a new rebuild, not a live upgrade).
- Reset called `PlayerPrefs.DeleteAll()`: change (behaviour change). It now deletes only the keys of the bucket's variables. It also now restores each variable's initial value and notifies listeners; CoreUtils deleted the keys and "reloaded", which left the live values untouched.
- Subscribed with lambdas that were never removed: change. Handlers are kept and removed in OnDestroy; `SubscribeAll` called twice no longer double-subscribes.
- Log on every save and load: change. Behind the "Log Saves" checkbox (default off).
- `variable.TryInit()` before loading: drop. Core variables initialise themselves when the asset loads; there is no such method.
- Bad saved text: change, as above (warning naming the variable, rest still loads).
- `LoadAll`/`SubscribeAll` when no instance exists: change. They do nothing instead of creating a Singleton from a static call outside Play mode.
- Two variables with the same asset name in the bucket: new. Error naming them, neither is saved or loaded.

## Bugs fixed from CoreUtils

1. `Storage` loaded by list position, so reordering the list put values into the wrong variables. Now matched by variable name (`Name`, which is the event name or the asset name). A name is only a safe key if unique, so two saved variables with the same name log an error naming it and neither is saved or loaded; a duplicate name inside the saved file is skipped with a warning. Saved entries with no variable and variables with no entry are ignored; there is no count check. Tests: `Reordered_List_LoadsValuesIntoTheRightVariables`, `SavedEntryWithNoVariable_IsIgnored`, `VariableWithNoSavedEntry_KeepsItsValue`, `DifferentCounts_StillLoadTheMatches`, `DuplicateVariableNames_*`, `DuplicateSavedEntries_AreNotLoaded`, and in Play mode `Start_LoadsSavedValues_ByName_EvenWhenListOrderDiffers`.
2. `Storage` wrote inside `Application.dataPath`, read-only in builds on several platforms. Now `Application.persistentDataPath`; the ImportAsset step is dropped. The file name may not be empty, rooted or contain `..` (error instead of writing outside the folder). Tests: `GetPath_*`.
3. Bad saved text threw FormatException and stopped loading. Both components catch it per variable, warn naming the variable and carry on. Tests: `BadText_WarnsNamingVariable_AndLoadsTheRest`, `ObjectVariable_CannotBeLoaded_WarnsInsteadOfThrowing`, and one Play mode test per component.
4. `SaveLoadVariables` lambda subscriptions were never removed (leaks, double saves with domain reload off). Tests: `Destroyed_StopsListeningToVariablesAndResetEvent`, `SubscribeAll_CalledAgain_DoesNotDoubleSave`.
5. `SaveLoadVariables` reset wiped every PlayerPrefs key and did not actually reset live values. Test: `Reset_DeletesOnlyItsOwnKeys_AndRestoresInitialValues` (a foreign key survives), `Reset_NotifiesListenersOfTheResetValue`.
6. `SaveLoadVariables` keyed PlayerPrefs on the bare asset name. Test: `Change_IsWrittenToPlayerPrefs_UnderThePrefixedKey`.
7. `Storage` never unsubscribed. Test: `Destroyed_StopsListening`.
8. Both components logged on every save. Now behind a checkbox, default off.

## Evidence

Reviewer's runs on the final commit b3c04d9, in a clean copy of the branch:
- EditMode run 1: `total=627 passed=626 failed=0 skipped=1` (the skip is the known real-window dropdown test).
- EditMode run 2, with both helper scripts below in `Assets/ManualChecks` (both compiled into the project assemblies): `total=627 passed=626 failed=0 skipped=1`.
- PlayMode run 1: `total=231 passed=231 failed=0`.
- PlayMode run 2: `total=231 passed=231 failed=0`.

Builder's runs:

- EditMode run 1: `total=627 passed=626 failed=0 skipped=1` (the skipped one is the known dropdown test).
- EditMode run 2 (with the manual-check helper scripts present, so they were compiled): `total=627 passed=626 failed=0 skipped=1`.
- PlayMode run 1: `total=231 passed=230 failed=1` (my duplicate-name test expected two error logs and got one per duplicated variable; the component now reports each duplicate name once, and the test was corrected to expect it).
- PlayMode run 2: `total=231 passed=231 failed=0`.
- `error CS` count in the Editor log after the runs: 0.
- New tests: 20 EditMode (`VariableStorageFileTests`) and 13 PlayMode (`StoragePlayTests`, `SaveLoadVariablesPlayTests`); the totals before this change work out to 607 EditMode and 218 PlayMode.

## Not covered by tests

- Every platform's real `persistentDataPath` (tests only check the path is built from `Application.persistentDataPath`, and write to it on this PC).
- A variable renamed after it was saved: its saved value is not found and the variable keeps its initial value (the name is the key).
- A save still pending in the same frame the object is destroyed or Play mode stops is not written (same as CoreUtils).
- Shortcut clashes: none; this adds no menu items or shortcuts.

## Manual checks

Helper script. In a code editor, create and save the file `Assets/ManualChecks/Editor/SaveCheck.cs` with exactly this code before switching back to Unity (it adds nothing to the menus outside `Tools/Toolbox/Manual Checks`):

```csharp
#nullable enable
using System.IO;
using Toolbox.Core;
using UnityEditor;
using UnityEngine;

public static class SaveCheck
{
    private const string Folder = "Assets/ManualChecks/SaveCheck";

    [MenuItem("Tools/Toolbox/Manual Checks/Save Check - Set Up")]
    private static void SetUp()
    {
        Directory.CreateDirectory(Folder);
        GameVariableInt score = Create<GameVariableInt>("CheckScore");
        GameVariableString label = Create<GameVariableString>("CheckLabel");

        GameObject go = new GameObject("SaveCheck");
        Storage storage = go.AddComponent<Storage>();
        SerializedObject so = new SerializedObject(storage);
        so.FindProperty("_fileName").stringValue = "Saves/ManualCheck";
        so.FindProperty("_logSaves").boolValue = true;
        SerializedProperty list = so.FindProperty("_savedVariables");
        list.arraySize = 2;
        list.GetArrayElementAtIndex(0).objectReferenceValue = score;
        list.GetArrayElementAtIndex(1).objectReferenceValue = label;
        so.ApplyModifiedProperties();
        go.AddComponent<SaveCheckDriver>().Init(score, label);
        Selection.activeGameObject = go;
        Debug.Log("Set up. Storage file: " + storage.FilePath);
    }

    [MenuItem("Tools/Toolbox/Manual Checks/Save Check - Clean Up")]
    private static void CleanUp()
    {
        GameObject? go = GameObject.Find("SaveCheck");
        if (go != null)
        {
            Object.DestroyImmediate(go);
        }

        AssetDatabase.DeleteAsset(Folder);
        string path = Application.persistentDataPath + "/Saves/ManualCheck.json";
        if (File.Exists(path))
        {
            File.Delete(path);
        }

        Debug.Log("Cleaned up.");
    }

    private static T Create<T>(string name) where T : ScriptableObject
    {
        T asset = ScriptableObject.CreateInstance<T>();
        AssetDatabase.CreateAsset(asset, Folder + "/" + name + ".asset");
        return asset;
    }
}
```

and the second file `Assets/ManualChecks/SaveCheckDriver.cs` (a runtime script, so it sits outside `Editor`):

```csharp
#nullable enable
using Toolbox.Core;
using UnityEngine;

public class SaveCheckDriver : MonoBehaviour
{
    [SerializeField] private GameVariableInt? _score;
    [SerializeField] private GameVariableString? _label;

    public void Init(GameVariableInt score, GameVariableString label)
    {
        _score = score;
        _label = label;
    }

    // Waits one frame so Storage (on the same object, whose Start may run after this one) has loaded first.
    private System.Collections.IEnumerator Start()
    {
        yield return null;
        Debug.Log($"Start: score={_score!.Value} label={_label!.Value}");
    }

    private void Update()
    {
        if (UnityEngine.InputSystem.Keyboard.current.spaceKey.wasPressedThisFrame)
        {
            _score!.Value += 1;
            _label!.Value = "saved " + _score.Value;
            Debug.Log($"Changed: score={_score.Value} label={_label.Value}");
        }
    }
}
```

Both helper files were compiled in a clean copy of this branch during the second EditMode run (see Evidence).

0. Switch to this branch.

   a. In the project folder (the folder that holds `Assets`, `Packages` and `ProjectSettings`), run `git switch AjsAgent/parity-21-saving`.

   b. Move other pull requests' check scripts out of `Assets`.

   c. Return to Unity and let it recompile.

1. Open a clean scene.

   a. Choose `File > New Scene`, pick the Basic template, and click Create.

2. Set up the check.

   a. Choose `Tools > Toolbox > Manual Checks > Save Check - Set Up`.

   b. Expect one Console line `Set up. Storage file: ` followed by a path that ends in `/Saves/ManualCheck.json`.

   c. Note that path. In a build or in the Editor it sits under the `persistentDataPath` folder, which for this project (company `DefaultCompany`, product `Toolbox`) is the `AppData\LocalLow\DefaultCompany\Toolbox` folder inside your Windows user folder, so the file is `Saves\ManualCheck.json` in there. The Console line from step 2b shows the full path. It is not inside `Assets`. The `Saves` folder and the file do not exist yet: Storage writes them the first time a value changes in Play mode (step 3), so an empty `Toolbox` folder at this point is expected. If your Company Name or Product Name in `Edit > Project Settings > Player` differ, the folder names follow them.

   d. In the Hierarchy window, expect a `SaveCheck` object with a Storage component; in the Inspector its Saved Variables list shows CheckScore then CheckLabel.

3. Save a value in Play mode.

   a. Click the Play button in the toolbar.

   b. Click inside the Game view, then press Space three times.

   c. Expect in the Console: `Start: score=0 label=` then three lines `Changed: score=1 label=saved 1`, `score=2 label=saved 2`, `score=3 label=saved 3`, and after each change a line `Storage: saved ` plus the file path.

4. Quit Play mode and read the file.

   a. Click the Play button again to stop.

   b. In File Explorer, open the folder shown in the Console line from step 2b. Open `ManualCheck.json` in a text editor.

   c. Expect two entries: name `CheckScore` with value `3`, and name `CheckLabel` with value `saved 3`.

5. Re-enter Play mode and see the values restored.

   a. Click the Play button.

   b. Expect in the Console a line `Storage: loaded ` plus the path, then `Start: score=3 label=saved 3`.

   c. Press Space once. Expect `Changed: score=4 label=saved 4`. Stop Play mode.

6. Check that reordering still loads correctly.

   a. In the Hierarchy window, select the `SaveCheck` object. In the Inspector, on the Storage component, drag the second Saved Variables entry (CheckLabel) above the first so the list reads CheckLabel, CheckScore.

   b. Click Play. Expect `Start: score=4 label=saved 4` (values did not swap). Stop Play mode.

7. Clean up.

   a. Choose `Tools > Toolbox > Manual Checks > Save Check - Clean Up`. Expect the Console line `Cleaned up.`; this deletes the `Assets/ManualChecks/SaveCheck` folder and the saved JSON file (neither can be undone, both only hold check data).

   b. Choose `File > New Scene`, and when Unity asks to save the changes to the open scene, choose Don't Save.

   c. Delete `Assets/ManualChecks/Editor/SaveCheck.cs` and `Assets/ManualChecks/SaveCheckDriver.cs`.
