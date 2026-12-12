# Asset Resaver manual check, rewritten for #118 (varied test assets)

## Helper scripts

Four files, none part of a package. The check tells the owner to create each in a code editor and save it before switching back to Unity. The runtime types are in `Assets/ManualChecks/` (they compile into the project so the `.asset` files can reference them); their editor and the maker are in `Assets/ManualChecks/Editor/`. The maker has five menu items under **Tools > Manual Checks**: Make Resaver Sample Assets, Add Stale Line To One, Check One For Stale Line, Make Two Read-only and Make Two Writable. All four files were compiled in a worktree on Unity 6000.3.15f1 (put in `Assets/ManualChecks/`, built by an EditMode test run, then removed): 0 `error CS`, no `warning CS` (see Measured).

**`Assets/ManualChecks/ResaverInspectedData.cs`**

```csharp
using UnityEngine;

namespace ManualChecks.Resaver
{
    /// <summary>A ScriptableObject whose type has a custom Inspector (ResaverInspectedDataEditor).</summary>
    public class ResaverInspectedData : ScriptableObject
    {
        public int Value = 1;
    }
}
```

**`Assets/ManualChecks/ResaverPlainData.cs`**

```csharp
using UnityEngine;

namespace ManualChecks.Resaver
{
    /// <summary>A ScriptableObject with no custom Inspector and no OnValidate.</summary>
    public class ResaverPlainData : ScriptableObject
    {
        public int Value = 2;
    }
}
```

**`Assets/ManualChecks/Editor/ResaverInspectedDataEditor.cs`**

```csharp
using UnityEditor;

namespace ManualChecks.Resaver
{
    /// <summary>The custom Inspector that makes ResaverInspectedData count as "shown in the Inspector first".</summary>
    [CustomEditor(typeof(ResaverInspectedData))]
    public class ResaverInspectedDataEditor : UnityEditor.Editor
    {
        public override void OnInspectorGUI()
        {
            EditorGUILayout.LabelField("Custom Inspector for the Asset Resaver check");
            DrawDefaultInspector();
        }
    }
}
```

**`Assets/ManualChecks/Editor/ResaverCheckMaker.cs`**

```csharp
using System.IO;
using UnityEditor;
using UnityEngine;

namespace ManualChecks.Resaver
{
    /// <summary>Makes the mixed sample assets for the Asset Resaver manual check (issue 118).</summary>
    public static class ResaverCheckMaker
    {
        private const string Root = "Assets/ManualChecks/ResaverSample";

        [MenuItem("Tools/Manual Checks/Make Resaver Sample Assets")]
        private static void Make()
        {
            Directory.CreateDirectory(Root + "/Inner/Deeper");
            Directory.CreateDirectory(Root + "/Skipped");
            AssetDatabase.Refresh();

            Shader lit = Shader.Find("Universal Render Pipeline/Lit");
            Shader error = Shader.Find("Hidden/InternalErrorShader");

            // Materials: four on a real shader (at three folder depths), one broken on purpose, and the 400 Many files.
            AssetDatabase.CreateAsset(new Material(lit), Root + "/One.mat");
            AssetDatabase.CreateAsset(new Material(lit), Root + "/Two.mat");
            AssetDatabase.CreateAsset(new Material(lit), Root + "/Inner/Three.mat");
            AssetDatabase.CreateAsset(new Material(lit), Root + "/Inner/Deeper/Four.mat");
            AssetDatabase.CreateAsset(new Material(error), Root + "/Broken.mat");
            for (int i = 0; i < 400; i++)
            {
                AssetDatabase.CreateAsset(new Material(lit), Root + "/Many" + i.ToString("000") + ".mat");
            }

            // A prefab with child objects and components.
            GameObject parent = new GameObject("ResaverPrefab");
            parent.AddComponent<BoxCollider>();
            GameObject cube = GameObject.CreatePrimitive(PrimitiveType.Cube);
            cube.name = "ChildCube";
            cube.transform.SetParent(parent.transform);
            GameObject lamp = new GameObject("ChildLight");
            lamp.AddComponent<Light>();
            lamp.transform.SetParent(parent.transform);
            PrefabUtility.SaveAsPrefabAsset(parent, Root + "/ResaverPrefab.prefab");
            Object.DestroyImmediate(parent);

            // ScriptableObjects: one whose type has a custom Inspector, one whose type has none.
            AssetDatabase.CreateAsset(ScriptableObject.CreateInstance<ResaverInspectedData>(), Root + "/Inspected.asset");
            AssetDatabase.CreateAsset(ScriptableObject.CreateInstance<ResaverPlainData>(), Root + "/Plain.asset");

            // Types in an ignored namespace (UnityEngine): an animation clip and a physics material.
            AssetDatabase.CreateAsset(new AnimationClip(), Root + "/Clip.anim");
            AssetDatabase.CreateAsset(new PhysicsMaterial(), Root + "/Bouncy.physicMaterial");

            // One file holding two assets: a material and a mesh.
            Material holder = new Material(lit);
            AssetDatabase.CreateAsset(holder, Root + "/Holder.asset");
            Mesh mesh = new Mesh { name = "SubMesh" };
            mesh.vertices = new[] { Vector3.zero, Vector3.up, Vector3.right };
            mesh.triangles = new[] { 0, 1, 2 };
            AssetDatabase.AddObjectToAsset(mesh, holder);

            // A texture, a text file, and a file of a type Unity loads nothing from (.xyz).
            Texture2D texture = new Texture2D(4, 4);
            File.WriteAllBytes(Root + "/Picture.png", texture.EncodeToPNG());
            Object.DestroyImmediate(texture);
            File.WriteAllText(Root + "/Notes.txt", "Asset Resaver check notes.\n");
            File.WriteAllText(Root + "/Unknown.xyz", "Unity has no importer for this extension.\n");

            // Files with a default skipped extension: a scene, a shader and a script.
            // The scene is written as text: creating a scene through the editor fails while an unsaved untitled scene is open.
            File.WriteAllText(Root + "/Skipped/SkippedScene.unity", "%YAML 1.1\n%TAG !u! tag:unity3d.com,2011:\n--- !u!29 &1\nOcclusionCullingSettings:\n  m_ObjectHideFlags: 0\n  serializedVersion: 2\n--- !u!104 &2\nRenderSettings:\n  m_ObjectHideFlags: 0\n  serializedVersion: 10\n--- !u!157 &3\nLightmapSettings:\n  m_ObjectHideFlags: 0\n  serializedVersion: 13\n--- !u!196 &4\nNavMeshSettings:\n  serializedVersion: 2\n  m_ObjectHideFlags: 0\n");
            File.WriteAllText(Root + "/Skipped/SkippedShader.shader", "Shader \"ManualChecks/ResaverSkipped\"\n{\n    SubShader\n    {\n        Pass { }\n    }\n}\n");
            File.WriteAllText(Root + "/Skipped/SkippedScript.cs", "namespace ManualChecks.Resaver\n{\n    public static class SkippedScript\n    {\n    }\n}\n");

            AssetDatabase.SaveAssets();
            AssetDatabase.Refresh();
            Debug.Log("Resaver sample assets made in " + Root);
        }

        [MenuItem("Tools/Manual Checks/Add Stale Line To One")]
        private static void AddStaleLine()
        {
            File.AppendAllText(Root + "/One.mat", "# stale\n");
            Debug.Log("Stale line added to One.mat");
        }

        [MenuItem("Tools/Manual Checks/Check One For Stale Line")]
        private static void CheckStaleLine()
        {
            bool there = File.ReadAllText(Root + "/One.mat").Contains("# stale");
            Debug.Log(there ? "One.mat still has the stale line" : "One.mat has no stale line");
        }

        [MenuItem("Tools/Manual Checks/Make Two Read-only")]
        private static void MakeTwoReadOnly()
        {
            File.SetAttributes(Root + "/Two.mat", FileAttributes.ReadOnly);
            Debug.Log("Two.mat is read-only");
        }

        [MenuItem("Tools/Manual Checks/Make Two Writable")]
        private static void MakeTwoWritable()
        {
            File.SetAttributes(Root + "/Two.mat", FileAttributes.Normal);
            Debug.Log("Two.mat is writable");
        }
    }
}
```

## Which file type loads nothing

A temporary EditMode test wrote nine candidate files into a scratch folder, ran `AssetDatabase.Refresh()`, then logged `AssetDatabase.LoadAllAssetsAtPath(path).Length` for each (the call `ResaveRunner.cs` line 72 uses). Result in Unity 6000.3.15f1:

| File | Assets loaded |
| --- | --- |
| `a.xyz` (unknown extension, text inside) | 0 |
| `e.bin` (empty) | 0 |
| `b.mat` (not YAML), `c.asset` (empty), `d.prefab` (garbage) | 0, but each logs an import error |
| `i.asset` (broken YAML) | 2 |
| `f.bytes` (empty) | 1 TextAsset |
| `h.asmdef` | 1 AssemblyDefinitionAsset |
| `j.uxml` | 3 |

An unknown extension such as `.xyz` loads nothing and logs no error, so the helper makes `Unknown.xyz`. The measured run confirms it: exactly 1 "without loadable assets".

## Rewritten check (steps 0 to clean-up)

The four helper files above are created by hand in step 1, at the paths given with each one. The check runs on `master`; it is not tied to a pull request.

If **Log asset imports** is on (Edit > Project Settings > Toolbox, under This machine only; off by default), an extra `Asset changes: ...` line follows each resave. That line comes from Toolbox's import log, not from the Asset Resaver, so the steps below name only the Asset Resaver line.

Updated 2026-12-12: since #132 (merged 2026-12-11) every Asset Resaver line ends with a scene count, so each expected line below ends `, 0 scenes resaved.` All three were measured again on master (see Measured).

0. Switch to master.

   a. This check runs on `master`. In the project folder (the folder that holds `Assets`, `Packages` and `ProjectSettings`), run `git switch master`, then `git pull`.

   b. Move any check scripts left from an earlier check out of `Assets`, because a script written for another branch's code can fail with `error CS0246` here.

   c. Return to Unity and let it recompile.

1. Make the sample assets.

   a. Create the folder `Assets/ManualChecks/Editor`. In your code editor, create the four helper files above at their exact paths, paste each script, and save each one before switching back to Unity.

   b. Wait for compiling to finish; the Console shows no errors.

   c. Choose **Tools > Manual Checks > Make Resaver Sample Assets**. Expect the Console line `Resaver sample assets made in Assets/ManualChecks/ResaverSample`. Unity then compiles once more, because the helper also made a `.cs` file; wait for it to finish.

   d. In the Project window, open `Assets/ManualChecks/ResaverSample`. Expect these files directly in it: `One`, `Two`, `Broken` and `Many000` to `Many399` (all materials), `ResaverPrefab` (prefab), `Inspected` and `Plain` (assets), `Clip` (animation clip), `Bouncy` (physics material), `Holder` (a material with a mesh inside it), `Picture` (texture), `Notes` (text) and `Unknown.xyz`. Expect two folders: `Inner` (holding `Three` and a folder `Deeper` that holds `Four`) and `Skipped` (holding `SkippedScene`, `SkippedShader` and `SkippedScript`).

   e. In the Project window, select `One`. In the Inspector, expect the material preview to look like a normal lit sphere, not solid magenta. Select `Broken`: its preview is solid magenta, because it is made on the error shader on purpose.

2. Check the menu and the window.

   a. Open **Tools > Toolbox > Resave Assets...**. The old **Tools > CoreUtils > Resave Assets...** is not there.

   b. Expect a window titled "Asset Resaver" with two radio buttons, **Resave All** and **Resave Selection** (Resave Selection chosen), and a **Resave** button.

3. Check the selection message.

   a. Click an empty area of the Project window so nothing is selected. Expect a warning box (yellow triangle) in the Asset Resaver window reading `Nothing Selected`, and its **Resave** button greyed out.

   b. In the Project window, select the material `One`. Expect the box to read `1 objects selected` and the **Resave** button enabled.

4. Resave the whole folder and see a real rewrite.

   a. Choose **Tools > Manual Checks > Add Stale Line To One**. Expect the Console line `Stale line added to One.mat`.

   b. Choose **Tools > Manual Checks > Check One For Stale Line**. Expect the Console line `One.mat still has the stale line`.

   c. In the Project window, select the **ResaverSample** folder itself (not the files in it). In the Asset Resaver window, with **Resave Selection** chosen, click **Resave**.

   d. Expect a pop-up titled "Asset Resaver" showing asset names such as `Assets/ManualChecks/ResaverSample/Many017.mat / Many017`, which then closes.

   e. Expect one new Console line from the resave: `Asset Resaver done: 413 of 414 files resaved, 0 not editable (skipped), 1 without loadable assets, 407 shown in the Inspector first, 0 scenes resaved.`

   f. Read the numbers against the folder. The 414 is every file under `ResaverSample` and its sub-folders (`Inner` and `Inner/Deeper` included) except the three files in `Skipped`: a `.unity`, a `.shader` and a `.cs`, which are on the default Skipped extensions list. The folder holds 417 files, and the three skipped ones are not counted anywhere in the line; the `0 scenes resaved` at the end is 0 because `.unity` is skipped. The 1 without loadable assets is `Unknown.xyz`, which Unity loads nothing from, so it is also not among the 413 resaved. The 407 shown in the Inspector first are the 405 materials, the material inside `Holder`, and `Inspected` (its type has a custom Inspector). `Plain` (no custom Inspector), `Clip` and `Bouncy` (types in `UnityEngine`, an ignored namespace) and `ResaverPrefab` (only built-in components, also in `UnityEngine`) are resaved but not counted there.

   g. Expect the ResaverSample folder to be selected again in the Project window.

   h. Choose **Tools > Manual Checks > Check One For Stale Line** again. Expect the Console line `One.mat has no stale line`, because Unity rewrote the file.

5. Cancel a resave.

   a. In the Project window, select the **ResaverSample** folder again. In the Asset Resaver window, with **Resave Selection** chosen, click **Resave**.

   b. After a couple of seconds, click **Cancel** on the pop-up.

   c. Expect the pop-up to close, the Console line `Asset Resaver cancelled: N of 414 files resaved, ...` with N between 1 and 413, and the ResaverSample folder selected again.

6. Skip a read-only file.

   a. Choose **Tools > Manual Checks > Make Two Read-only**. Expect the Console line `Two.mat is read-only`.

   b. In the Project window, select the material `Two`. In the Asset Resaver window, with **Resave Selection** chosen, click **Resave**. Expect the Console line `Asset Resaver done: 0 of 1 files resaved, 1 not editable (skipped), 0 without loadable assets, 0 shown in the Inspector first, 0 scenes resaved.` and no error.

   c. Choose **Tools > Manual Checks > Make Two Writable**. Expect the Console line `Two.mat is writable`.

7. Check the settings and a run without materials.

   a. Open **Edit > Project Settings > Toolbox**. Under Shared, expect an **Asset Resaver** section with **Skipped extensions** (`.unity, .cs, .dll, .shader, .cginc`), **Ignored namespaces** (`UnityEngine, UnityEditor, UnityEngine.UI`) and **Assets per save** (1000).

   b. Add `.mat` to **Skipped extensions**. In the Project window, select the **ResaverSample** folder; in the Asset Resaver window, with **Resave Selection** chosen, click **Resave**. Expect the Console line `Asset Resaver done: 8 of 9 files resaved, 0 not editable (skipped), 1 without loadable assets, 2 shown in the Inspector first, 0 scenes resaved.` The 9 files are everything that is not a `.mat`: `ResaverPrefab`, `Inspected`, `Plain`, `Clip`, `Bouncy`, `Holder`, `Picture`, `Notes` and `Unknown.xyz`. The 2 shown in the Inspector first are `Inspected` and the material inside `Holder` (a `.asset` file, so `.mat` does not skip it).

   c. Remove `.mat` from **Skipped extensions** again. `ProjectSettings/ToolboxAssetResaver.asset` is part of the project (committed on master), so adding `.mat` changed it and removing `.mat` undoes that change: the Skipped extensions are back to `.unity, .cs, .dll, .shader, .cginc`.

8. Check that Resave All asks first.

   a. In the Asset Resaver window, choose **Resave All**. Expect a warning box (yellow triangle) reading `Resaving everything will take a looooong time`.

   b. Click **Resave**. Expect a dialog asking `Do you want to attempt to resave EVERY asset in the project?  It will take a long time.`

   c. Click **Nononononono, get me out of here**. Expect nothing to run and no new Console line. Do not resave the whole project unless you want to.

9. Clean up.

   a. No undo step is needed; nothing here is recorded for undo.

   b. In the Project window, delete the `Assets/ManualChecks` folder. This removes the helper scripts and the sample assets, and Unity compiles once more.

## Measured

Re-measured 2026-12-12 on master at a96213b4 (after #132, #136 and #138), Unity 6000.3.15f1: the same four helper files in a worktree's `Assets/ManualChecks/`, and a temporary EditMode test (removed afterwards) that called the helper menus through `EditorApplication.ExecuteMenuItem` and ran `ResaveCollector.CollectSelection(...)` and `new ResaveRunner(options, new UnityResaveFileOps(), null).Run(paths)` to the end. Test result `total="1" passed="1" failed="0"`, ended 04:42:33 UTC. Logged lines, in order: `Resaver sample assets made in Assets/ManualChecks/ResaverSample`, `Stale line added to One.mat`, `One.mat still has the stale line`, then:

- `MEASURED default (collected 414): Asset Resaver done: 413 of 414 files resaved, 0 not editable (skipped), 1 without loadable assets, 407 shown in the Inspector first, 0 scenes resaved.` (step 4e)
- `One.mat has no stale line`, `Two.mat is read-only`
- `MEASURED read-only Two (collected 1): Asset Resaver done: 0 of 1 files resaved, 1 not editable (skipped), 0 without loadable assets, 0 shown in the Inspector first, 0 scenes resaved.` (step 6b)
- `Two.mat is writable`
- `MEASURED with .mat skipped (collected 9): Asset Resaver done: 8 of 9 files resaved, 0 not editable (skipped), 1 without loadable assets, 2 shown in the Inspector first, 0 scenes resaved.` (step 7b; built as the default options plus `.mat`, not through the settings page)

The original measurement, before the scene count existed:

Worktree on master, Unity 6000.3.15f1, `unity test <worktree> --mode EditMode --filter TmpResaverMeasureTests` (one run, no rerun). A temporary EditMode test in `Packages/com.toolbox.tools/Tests/Editor/` called the helper menus through `EditorApplication.ExecuteMenuItem("Tools/Manual Checks/...")` (each returned true), and ran the tool's own `ResaveCollector.CollectSelection(...)` and `new ResaveRunner(options, new UnityResaveFileOps(), null).Run(paths)` to the end, logging `runner.Result`. The settings step used `ResaveSettings.instance`, `SkippedExtensions.Add/Remove(".mat")` and `SaveSettings()`, the calls the settings page makes. Test result: `total="1" passed="1" failed="0"`. Editor.log: 0 `error CS`, 0 `warning CS`.

Order of the logged lines in the run:

- `Resaver sample assets made in Assets/ManualChecks/ResaverSample` (step 1c)
- `Stale line added to One.mat` (step 4a)
- `One.mat still has the stale line` (step 4b)
- `MEASURED default (collected 414): Asset Resaver done: 413 of 414 files resaved, 0 not editable (skipped), 1 without loadable assets, 407 shown in the Inspector first.` (step 4e)
- `One.mat has no stale line` (step 4h, after the resave)
- `Two.mat is read-only` (step 6a)
- `MEASURED read-only Two (collected 1): Asset Resaver done: 0 of 1 files resaved, 1 not editable (skipped), 0 without loadable assets, 0 shown in the Inspector first.` (step 6b; the draft had derived this from code, and the measured line is identical)
- `Two.mat is writable` (step 6c)
- `MEASURED with .mat skipped (collected 9): Asset Resaver done: 8 of 9 files resaved, 0 not editable (skipped), 1 without loadable assets, 2 shown in the Inspector first.` (step 7b)
- `MEASURED settings now: .unity,.cs,.dll,.shader,.cginc` (after removing `.mat`, step 7c)

Settings file: after that run, `git status` in the worktree listed `ProjectSettings/ToolboxAssetResaver.asset` as modified, but `git diff` printed only the warning `LF will be replaced by CRLF` and no content change, and `git diff -w --ignore-cr-at-eol` was empty. So adding and removing `.mat` leaves the content unchanged; only the line endings Unity writes differ from the committed copy (the same status also showed `EditorBuildSettings.asset`, `ProjectSettings.asset` and `ShaderGraphSettings.asset` modified, which Unity rewrites on open).

Not measured: that `Plain`, `Clip`, `Bouncy` and `ResaverPrefab` each count 0 shown in the Inspector (derived from `InspectorNeeds.cs` and the sum 405 + 1 + 1 = 407, not from separate runs). Steps 2, 3, 5, 8 and the pop-up in 4d need an open editor with a person; the preview look in 1e and the Project window look of the scene file were not seen. The cancel line in 5c is not measured (cancel needs the pop-up). The file-type probe and the scene-as-text fix (`EditorSceneManager.NewScene(..., Additive)` throws while an untitled scene is open) come from the previous builder's runs.

## New line for the builder rules (`docs/plans/round3-builder-rules.md`, add to the manual-checks list)

- A check helper that generates test assets makes a varied set that covers each branch of the tool's logic: each skip rule (one file per default skipped extension, kept out of the counts), each counter in the result line (every counter non-zero in at least one step), and each kind of file the tool treats differently (a type with and without a custom Inspector, a type in an ignored namespace, a file with several assets, a file Unity loads nothing from, a nested folder). Use a real shader for ordinary materials so previews look normal, and the error shader only where a broken material is the point (#118). Measure every expected Console line by running the helper and the tool in an editor, and put each expected count in the steps; never work it out by hand.
