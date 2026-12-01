Refs #31 (part of #12)

## What this adds

The CoreUtils Asset Usages tool, rebuilt in the Tools package (`Packages/com.toolbox.tools/Editor/AssetUsages/`):

- **Asset Usages window** (`Tools > Toolbox > Asset Usages Window`, and right-click `Assets > Find All Uses in Project`): select assets in the Project window and see which assets use them ("Referenced by") and which assets they use ("Referencing"). Back and forward buttons, a lock toggle, "Find in Hierarchy", "Update ALL Files", "Select all" on each list. Now UI Toolkit.
- **Asset Usage Analysis window** (`Tools > Toolbox > Asset Usage Analysis Window`): every asset that something uses, with its number of users, most used first, filtered by file type. Now refreshes itself when the database changes.
- **The reference database** (`Library/GuidRefs.db`, same place as CoreUtils: it is a cache, never version controlled, rebuilt when missing). It is filled by a full scan the first time, rescanned weekly, and updated after every import from the existing asset change hub (`AssetChangeHub.Changed`, batched), not from a separate `AssetPostprocessor`.
- **Settings**: "Disable GUID Database" and "Disable Weekly Scan" on the Project Settings `Toolbox` page, in the Shared section. They are saved in `ProjectSettings/` (shared with the team), the same scope CoreUtils used.
- **SQLite 3.54.1** (x64 and ARM64 Windows builds from sqlite.org, owner's decision of 2026-12-01) replaces CoreUtils' `sqlite3.dll`, which was SQLite 3.6.23 from 2010 and x64 only. Each library's plugin settings load it only in the Editor, on Windows, on its own CPU. The sqlite-net wrapper (`SQLite.cs`) is copied unchanged with its licence header; both are listed in `Third Party Notices.md`.
- **Auto Fill fast search**: CoreUtils' Auto Fill asked the database for the prefabs that use a component's script before falling back to `AssetDatabase.FindAssets`. Auto Fill now lives in Core, which cannot see Tools, so Core has a small hook that the Tools package fills at load time (see "Shared files touched").

### Shared files touched

- `Packages/com.toolbox.core/Editor/AutoFill/AutoFillAssetFinder.cs`: one new `internal static Func<Type, IReadOnlyList<string>?>? ComponentPrefabSearch` hook. `FindGuids` asks it first, only for a component type with no custom filter and no search folder. `null` from the hook means "no answer, search normally"; an exception from the hook logs a warning and searches normally.
- `Packages/com.toolbox.core/Editor/AssemblyInfo.cs`: `InternalsVisibleTo` for `Toolbox.Tools.Editor` (to set the hook) and `Toolbox.Tools.Tests.Editor` (to test it).
- `Packages/com.toolbox.tools/Third Party Notices.md`: sqlite-net and SQLite entries.
- `.gitignore` is not changed. It ignores `*.dll` and `ARM64/` folders, so the two `sqlite3.dll` files and the ARM64 plugin meta were added with `git add -f`.

## Parity inventory (CoreUtils `EditorTools/AssetUsages`)

| CoreUtils item | Decision | Notes |
|---|---|---|
| `AssetUsageWindow` (IMGUI) | change | UI Toolkit. Same toolbar (back, forward, lock, Find in Hierarchy, Update ALL Files), selected-asset object fields, two lists with "Select all", status box. The status text now names `Project Settings > Toolbox` and has a third state (database could not be opened). |
| "References in Hierarchy" list in that window | drop | `UsageInfo.GetUsedByInScene` returned an empty list (its body was commented out), so the list never showed anything. |
| "Too many file IDs (max 900)" refusal | drop | Queries are now split into chunks of 500, so any number of selected assets works. |
| `AssetUsageAnalysisWindow` | keep (UI Toolkit already) | Now reloads on database changes, keeps the chosen file type. |
| `CustomEditorStyles` (IMGUI button style) | drop | The windows are UI Toolkit. |
| `FileEntry`, `FileEntryCount`, `UsageEntry` | keep | `[Serializable]` dropped (nothing serializes them). `FileEntryCount` has its own file. |
| `UsageInfo` | change | Now only the answer for a selection (targets, GUIDs, used-by, using). Its `OnGUI`, the unused `IsReferencedBy`, and the empty scene list are gone. |
| `GuidDataService` | keep, with fixes | Same public methods: `Init`, `Refresh`, `Updated`, `LoadUsing`, `LoadFiles`, `LoadUsedBy`, `GetFileReferences`. Import updates come from `AssetChangeHub.Changed`. The "Removing Old Files" progress step is dropped: the tables are emptied first, so it never had anything to remove. New: `SetDisabled`, `IsAvailable`, `SqliteVersion`. |
| `SQLite4Unity/SQLite.cs` | keep unchanged | Licence header kept; in `Third Party Notices.md`. |
| `SQLite4Unity/sqlite3.dll` (3.6.23, 2010) | change | Replaced by SQLite 3.54.1, one build per CPU (x86_64 and ARM64), Editor on Windows only. |
| Menu `Assets/Find All Uses in Project` (+ validate, priority 5000) | keep | Same path constant for item and validate. Off when the database is disabled or nothing is selected. |
| Menu `Tools/CoreUtils/Asset Usages Window` | change | `Tools/Toolbox/Asset Usages Window` |
| Menu `Tools/CoreUtils/Asset Usage Analysis Window` | change | `Tools/Toolbox/Asset Usage Analysis Window` |
| Setting "Disable GUID Database" | keep | Shared (ProjectSettings), now on the Toolbox settings page. Turning it on stops the database; turning it off opens it and fills it if empty. |
| Setting "Disable Weekly Scan" | keep | Same scope, same page. Not named in the issue; it belongs to the same database. |
| EditorPrefs key `AssetUsage.LastScan` | change | `Toolbox.AssetUsages.LastScan`. The old value is ignored, so the first start after this change may rescan once. |
| Database file `Library/GuidRefs.db` | keep | `Library/` is the right place in Unity 6 for a rebuildable cache. An existing CoreUtils file is read as it is (same tables). |
| Import updates through `AssetImportTracker.DelayedAssetsChanged` | change | `AssetChangeHub.Changed`. |
| Auto Fill's `GuidDataService.LoadUsedBy` fast path | change | Core hook, registered by `AutoFillPrefabSearch` in Tools. |
| Keyboard shortcuts | none | CoreUtils had none for these items, so there are no "Shortcut clashes". |

## Bugs fixed from CoreUtils

Each has a regression test (names in `GuidDatabaseTests`, `GuidDataServiceTests`, `AutoFillPrefabSearchTests`).

1. **File paths were pasted into the SQL text between double quotes**, so a path with a quote broke the statement (and a crafted one could run other SQL). Every query now binds its values as parameters. (`APathWithAQuoteIsStoredFoundAndRemoved`, `APathThatLooksLikeSqlIsOnlyData`.) Windows cannot create a file name with `"`, so the double-quote case is tested on the database directly; the service tests use a real file with an apostrophe and brackets in its name.
2. **Removing a file by path never removed its usage rows.** The two `DELETE`s were one multi-statement query (SQLite runs only the first), and the first one removed the file row the second one searched through. Deleted assets stayed listed as users. (`RemovingAFileByPathAlsoRemovesTheRowsThatNameIt`, `ADeletedAssetNoLongerUsesAnything`.)
3. **Moving an asset made everything that used it forget it.** The old path was removed like a deletion, which also deleted the rows saying others use it. Now only the old path is forgotten. (`ForgettingAnOldPathKeepsWhoUsesTheFile`, `AMovedAssetIsStillUsedByItsUsers`.)
4. **Every file counted as using itself** (`GetDependencies` includes the file), so the Analysis window listed every asset with a count of at least 1, used or not. Self rows are no longer stored or counted. (`AFileDoesNotCountAsUsingItself`.)
5. **Long selections.** `LoadUsedBy` could list a user twice or list a selected asset itself when the selection spanned several query chunks, and `LoadUsing`/`LoadFiles` had no chunking at all. (`ALongListOfGuidsIsAnsweredOnceAndWithoutTheTargetsThemselves`.)
6. **An import stored folders as files**, which the full scan skips. Now both skip them. (`AFolderIsNotStoredAsAFile`.)
7. **One dependency without a GUID threw `FormatException`** and stopped the whole file (or scan). Such dependencies are skipped.
8. **A failed update left a transaction open.** It is rolled back and logged.
9. **Auto Fill's fast search missed prefab variants and prefabs holding a derived component**, and matched a script by file name only (a same-named script in another namespace could win). It now matches the script by its class, adds scripts of derived types, and follows prefab variants from their base prefab. (`TheFastSearchFindsPrefabsThatHoldTheComponentIncludingVariants`, `AutoFillListsTheSamePrefabsAsTheNormalSearch`.)
10. **Find in Hierarchy would fail in Unity 6.3.** CoreUtils passed an `int` instance ID to Unity's internal search method, which now takes an `EntityId`, and it threw a null reference when the method or the Hierarchy window was missing. It passes the right type and logs a warning when it cannot search. (`FindInHierarchyHasAUnityMethodToCall` checks the method and its parameter type.)
11. **Back and forward history was lost on a domain reload** (a list of arrays cannot be serialized). It is wrapped so it is kept.
12. **The Analysis window's count and file type list went stale** when the database changed. They are reloaded.

## Evidence

Run from the worktree, each suite twice on the final commit. `error CS` lines in the logs: 0 in every run.

- EditMode run 1: `total=606 passed=605 failed=0 skipped=1`
- EditMode run 2: `total=606 passed=605 failed=0 skipped=1`
- PlayMode run 1: `total=218 passed=218 failed=0 skipped=0`
- PlayMode run 2: `total=218 passed=218 failed=0 skipped=0`

The one skipped EditMode test is the dropdown test that was already skipped on master. PlayMode has no new tests (the database and Auto Fill tests need the editor), only one new test component for them.

Library check (in the EditMode runs): `QueriesGoThroughTheBundledSqlite` reads `select sqlite_version()` and expects `3.54.1`, and finds `sqlite3.dll` among the editor process's loaded modules; it logs the path, which is the `Plugins/x86_64` file in the package. `EachSqliteLibraryLoadsOnlyInTheEditorOnItsOwnCpuOnWindows` checks both plugin settings. The logs hold no "multiple plugins" message (the visual scripting package's own SQLite library has a different file name, `Unity.VisualScripting.sqlite3.dll`).

## Not covered by tests

- **The ARM64 library cannot be loaded on the machine that built this** (the Unity editor here is an x64 program under emulation, so only the x64 library is ever loaded). Its plugin settings are tested, and the file is the unmodified sqlite.org 3.54.1 build, but no query has run through it. An ARM64 editor would be the first real use. If it fails to load, the database logs one error and the windows show an error box instead of failing silently.
- The database exists only on Windows: like CoreUtils, no macOS or Linux library is shipped. There the database cannot open and says so in the Console.
- How the windows look (layout, spacing, list scrolling) and the Hierarchy search that "Find in Hierarchy" starts: only a person can judge those. The manual check covers them.
- Keyboard use of the lists and the Project window's right-click item position.

## Manual checks

The check needs two small helper scripts. Create each file in a code editor and save it before you switch back to Unity. They are not part of this pull request. I compiled both in my own copy of the project (the EditMode tests ran with them in `Assets`, with no `error CS` line) and then removed them.

First file, `Assets/ManualChecks/AssetUsagesCheckPart.cs` (a component the Auto Fill step looks for; it has to live outside an `Editor` folder, because Unity does not let you add an editor script to a prefab):

```csharp
#nullable enable
using Toolbox.Core;
using UnityEngine;

// Manual check helper for the Asset Usages pull request. Not part of the package.
public class AssetUsagesCheckPart : MonoBehaviour
{
    [SerializeField, AutoFillAsset(CanBeNull = true)] private AssetUsagesCheckPart? _pick;
}
```

Second file, `Assets/ManualChecks/Editor/AssetUsagesCheck.cs`:

```csharp
#nullable enable
using System.IO;
using UnityEditor;
using UnityEngine;

// Manual check helper for the Asset Usages pull request. Not part of the package.
public static class AssetUsagesCheck
{
    private const string Folder = "Assets/_AssetUsagesCheck";
    private const string Menu = "Tools/Toolbox/Manual Checks/Asset Usages/";

    [MenuItem(Menu + "1 Create Check Assets")]
    private static void CreateCheckAssets()
    {
        if (AssetDatabase.IsValidFolder(Folder))
        {
            Debug.LogWarning("AssetUsagesCheck: " + Folder + " already exists. Run '3 Remove Check Assets' first.");
            return;
        }

        AssetDatabase.CreateFolder("Assets", "_AssetUsagesCheck");

        Texture2D texture = new Texture2D(4, 4);
        File.WriteAllBytes(Folder + "/Tex.png", texture.EncodeToPNG());
        Object.DestroyImmediate(texture);
        AssetDatabase.ImportAsset(Folder + "/Tex.png");
        CreateMaterial("It's a Mat");

        GameObject partA = new GameObject("Part A");
        partA.AddComponent<AssetUsagesCheckPart>();
        GameObject partAAsset = PrefabUtility.SaveAsPrefabAsset(partA, Folder + "/Part A.prefab");
        Object.DestroyImmediate(partA);

        GameObject variantInstance = (GameObject)PrefabUtility.InstantiatePrefab(partAAsset);
        PrefabUtility.SaveAsPrefabAsset(variantInstance, Folder + "/Part B Variant.prefab");
        Object.DestroyImmediate(variantInstance);

        GameObject plain = new GameObject("Plain");
        PrefabUtility.SaveAsPrefabAsset(plain, Folder + "/Plain.prefab");
        Object.DestroyImmediate(plain);

        GameObject holder = new GameObject("Check Holder");
        holder.AddComponent<AssetUsagesCheckPart>();
        Undo.RegisterCreatedObjectUndo(holder, "Create Check Holder");

        AssetDatabase.SaveAssets();
        Debug.Log("AssetUsagesCheck: created Tex.png, It's a Mat.mat, Part A.prefab, Part B Variant.prefab and Plain.prefab in " + Folder + ", and the Check Holder object in the scene.");
    }

    [MenuItem(Menu + "2 Add Second Material")]
    private static void AddSecondMaterial()
    {
        if (!AssetDatabase.IsValidFolder(Folder))
        {
            Debug.LogWarning("AssetUsagesCheck: run '1 Create Check Assets' first.");
            return;
        }

        CreateMaterial("Second Mat");
        AssetDatabase.SaveAssets();
        Debug.Log("AssetUsagesCheck: created Second Mat.mat, which uses Tex.png.");
    }

    [MenuItem(Menu + "3 Remove Check Assets")]
    private static void RemoveCheckAssets()
    {
        AssetDatabase.DeleteAsset(Folder);
        foreach (AssetUsagesCheckPart part in Object.FindObjectsByType<AssetUsagesCheckPart>(FindObjectsSortMode.None))
        {
            Object.DestroyImmediate(part.gameObject);
        }

        Debug.Log("AssetUsagesCheck: removed " + Folder + " and the Check Holder object.");
    }

    private static void CreateMaterial(string name)
    {
        Material material = new Material(Shader.Find("Sprites/Default"));
        AssetDatabase.CreateAsset(material, Folder + "/" + name + ".mat");
        material.SetTexture("_MainTex", AssetDatabase.LoadAssetAtPath<Texture2D>(Folder + "/Tex.png"));
        EditorUtility.SetDirty(material);
    }
}
```

0. Switch to this branch.

   a. In the project folder (the folder that holds `Assets`, `Packages` and `ProjectSettings`), run `git switch AjsAgent/parity-31-asset-usages`.

   b. Move the check scripts of other pull requests out of `Assets`. Save the two helper scripts above at their paths.

   c. Return to Unity and let it recompile. The first time Unity loads this branch, a progress bar titled "Refreshing Guid Reference Database" may appear; wait until it closes.

1. Open a new scene.

   a. Choose `File > New Scene`, pick the Basic template, and click Create.

2. Create the check assets.

   a. Choose `Tools > Toolbox > Manual Checks > Asset Usages > 1 Create Check Assets`.

   b. The Console shows `AssetUsagesCheck: created Tex.png, It's a Mat.mat, Part A.prefab, Part B Variant.prefab and Plain.prefab in Assets/_AssetUsagesCheck, and the Check Holder object in the scene.`

   c. In the Project window, the folder `Assets/_AssetUsagesCheck` holds `Tex`, `It's a Mat`, `Part A`, `Part B Variant` and `Plain`. The Hierarchy window holds `Check Holder`.

3. Find where a real asset of the project is used.

   a. In the Project window, open `Assets/Settings` and click `PC_Renderer`.

   b. Right-click `PC_Renderer` and choose `Find All Uses in Project`.

   c. A window titled "Asset Usages" opens. At the top is a grey box with a "!" in a speech bubble that says Asset Usages file scanning is switched on in Edit > Project Settings > Toolbox. Under it is a row with `<` and `>` buttons, a "Lock Current Selection" toggle, and the buttons "Find in Hierarchy" and "Update ALL Files". Under that, "Selected Asset" and one object field named `PC_Renderer`.

   d. The left list is headed "Referenced by 1 asset:" and holds one button, `Settings/PC_RPAsset.asset`. The right list is headed "Referencing 14 assets:" on a clean copy of master. Your folder has uncommitted changes to files in `Assets/Settings`, so that number may differ; the left list is what this step checks.

   e. Click the button `Settings/PC_RPAsset.asset`. The Project window selects `PC_RPAsset`, and the Asset Usages window changes to "Referenced by 0 assets:" and a "Referencing" list (5 assets on a clean copy of master).

   f. Click the `<` button in the Asset Usages window. The Project window selects `PC_Renderer` again and the window shows "Referenced by 1 asset:" with `Settings/PC_RPAsset.asset`.

4. Find the uses of an asset next to a file with an apostrophe in its name.

   a. In the Project window, open `Assets/_AssetUsagesCheck` and click `Tex`.

   b. The left list of the Asset Usages window is headed "Referenced by 1 asset:" and holds one button, `_AssetUsagesCheck/It's a Mat.mat`. The right list is headed "Referencing 0 assets:".

   c. Click that button. The Project window selects `It's a Mat`, and the window shows "Referencing 1 asset:" with one button, `_AssetUsagesCheck/Tex.png`.

5. Watch the database follow an import.

   a. In the Project window, click `Tex` again, so the Asset Usages window shows "Referenced by 1 asset:".

   b. Choose `Tools > Toolbox > Manual Checks > Asset Usages > 2 Add Second Material`.

   c. The Console shows `AssetUsagesCheck: created Second Mat.mat, which uses Tex.png.`

   d. Without touching the Asset Usages window, wait a second or two. Its left list changes to "Referenced by 2 assets:" and holds two buttons, in this order: `_AssetUsagesCheck/It's a Mat.mat` and `_AssetUsagesCheck/Second Mat.mat`.

6. Check Auto Fill's drop-down.

   a. In the Hierarchy window, click `Check Holder`.

   b. In the Inspector, the "Asset Usages Check Part (Script)" component has a field named `Pick`, with a small `v` button on its right.

   c. Click the `v` button. A search list opens. It holds exactly three entries, in this order: `None`, `Part A`, `Part B Variant`. `Plain` is not in it (it has no such component), and neither is `Check Holder` (it is not a prefab).

   d. Choose `Part B Variant`. The `Pick` field now names `Part B Variant`.

7. Try Find in Hierarchy.

   a. In the Project window, click `Part B Variant`.

   b. In the Asset Usages window, click "Find in Hierarchy".

   c. The Hierarchy window's search box fills in with a reference search and the list narrows to `Check Holder`, the one object in the scene that refers to it (its `Pick` field was set to `Part B Variant` in step 6). This is the one step no test or run has shown yet: if the list does not narrow to `Check Holder`, say what it shows.

8. Look at the Analysis window.

   a. Choose `Tools > Toolbox > Asset Usage Analysis Window`.

   b. A window titled "Asset Usage Analysis" opens. Its first line reads a number followed by "Referenced Assets", under it is a "File Type Filter" drop-down set to `ALL`, and below that a list of buttons written as a path followed by a number in brackets, the most used first.

   c. In "File Type Filter", choose `.png`. The list now holds only `.png` paths, and one of them is the button `_AssetUsagesCheck/Tex.png (2)`.

   d. Click that button. The Project window selects `Tex`.

9. Try the settings switch.

   a. Choose `Edit > Project Settings`, and in the list on the left, click `Toolbox`.

   b. In the "Shared" section is a bold "Asset Usages" label with two toggles, "Disable GUID Database" and "Disable Weekly Scan", both off.

   c. Turn on "Disable GUID Database".

   d. In the Asset Usages window, the box at the top now has a yellow triangle and says Asset Usages file scanning is switched off in Edit > Project Settings > Toolbox.

   e. In the Project window, right-click `Tex`. The item `Find All Uses in Project` is greyed out.

   f. Turn "Disable GUID Database" off again. The box in the Asset Usages window returns to the "!" in a speech bubble, and `Find All Uses in Project` can be chosen again.

10. Clean up.

    a. Warning first: the settings in step 9 are saved in the project's `ProjectSettings` folder, so they are not undone by closing anything. Both toggles are off again, which is the default.

    b. Choose `Tools > Toolbox > Manual Checks > Asset Usages > 3 Remove Check Assets`. The Console shows `AssetUsagesCheck: removed Assets/_AssetUsagesCheck and the Check Holder object.` The assets are deleted for good; they were only for this check.

    c. Close the Asset Usages and Asset Usage Analysis windows.

    d. Choose `File > New Scene`, and when Unity asks to save the changes to the open scene, choose Don't Save.

    e. In the Project window, delete the two helper scripts, `Assets/ManualChecks/AssetUsagesCheckPart.cs` and `Assets/ManualChecks/Editor/AssetUsagesCheck.cs`.

    f. In the project folder, run `git switch master`.

