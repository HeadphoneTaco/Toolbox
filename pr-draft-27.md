Refs #27 (part of #12)

## What this adds
Rebuilds the CoreUtils motion and visual effect components in `Packages/com.toolbox.core` (namespace `Toolbox.Core`): Bounce, Pulse, PulseMaterial, ColorOffset, RotateRigidbody, RandomRotate, RandomInitialRotation, RotateWithTarget, FollowTargets, LookAtTarget, AlwaysOnTop, DistributeChildren, DistributeChildrenInGrid (runtime under `Runtime/Motion/`), and a UI Toolkit inspector for LookAtTarget (`Editor/Motion/`). Fields are renamed to `_camelCase` with `FormerlySerializedAs`, so scenes saved with CoreUtils names keep their values. No Add Component menu entries, no menu items, no shortcuts. One small internal helper, `MaterialColors`, picks the colour property name.

## Parity inventory
Keep: every public type above, all serialized settings, `HasChanged`/`Distribute` on DistributeChildren, `UpdateLook`, the public `Target`, `AxisOverride` and `Renderer` properties, the Look At Target inspector button (its label is unchanged).
Change: `Delay.ForFrameCount` in AlwaysOnTop is now `Wait.Frames(5, ...)` with `destroyCancellationToken`; the inspector is UI Toolkit; PulseMaterial and ColorOffset tint through property blocks; AlwaysOnTop's `IncludeChildren` field is now a private serialized field behind a property (old name kept through FormerlySerializedAs).
Drop: nothing. CoreUtils' `Editor<T>` base is reused from the existing package.

## Bugs fixed from CoreUtils (each has a regression test)
- Bounce: threw every frame when added from code (no curve).
- Pulse: threw on disable if a graphic had been destroyed.
- PulseMaterial: `Renderer.materials` cloned every material on each enable and never destroyed the clones. Property blocks now; no clone, no asset edit.
- ColorOffset: `source.material` and `target.material` cloned a material per target every frame (it also reassigned the shared material each frame). Reads the shared material and uses property blocks. It never edited the asset, only leaked instances.
- RandomRotate: threw in Start when the renderer field was empty (null use before the child fallback); now falls back, then to its own position.
- RotateWithTarget: `using UnityEditor` outside an editor guard (broke player builds); threw with no target or a combined/empty axis; kept its accumulated turn across disable and enable so the object jumped.
- FollowTargets: threw with no target list; negative swim divided by zero.
- LookAtTarget: the camera fallback was declared but never used; Flip rotated about a world vector used as a local axis (wrong for a raised target).
- AlwaysOnTop: created a new material on every enable and disable, never destroyed.
- DistributeChildren and DistributeChildrenInGrid: `a && b || c` precedence in `HasChanged`; the grid was centred on the requested rows instead of the rows used.
- RotateRigidbody: raised `maxAngularVelocity` to the configured speed (default 7 caps the default 100). See "Not covered".
- Decision to review: LookAtTarget now faces the util camera when its target is empty. CoreUtils did nothing in that case, so scenes with an empty target will start turning to the camera.

## Evidence
- EditMode run 1: total=545 passed=543 failed=1 skipped=1 (my undo-step assertion was wrong; fixed)
- EditMode run 2: total=545 passed=544 failed=0 skipped=1
- PlayMode run 1: total=203 passed=198 failed=5 (ColorOffset created its property block in a field initializer; the AlwaysOnTop tests had no material slot; both fixed)
- PlayMode run 2: total=203 passed=203 failed=0 skipped=0
- `error CS` count in all logs: 0. Extra EditMode run with the helper script present (compile check, then removed): total=545 passed=544 failed=0 skipped=1, error CS count 0.
- The last code fix (abb472a5) came after EditMode run 2, so the coordinator ran each suite once more on the final head ddada2bc: EditMode total=545 passed=544 failed=0 skipped=1; PlayMode total=203 passed=203 failed=0. On the final code, EditMode passed twice (the helper-compile run and this one) and PlayMode passed twice (run 2 and this one), with 0 `error CS` lines.

## Not covered by tests
- The RotateRigidbody regression test may not prove its fix: it reads the angular velocity after a physics step, but I did not confirm the 7 cap clamps without the fix, so it may pass either way.
- DistributeChildren and DistributeChildrenInGrid `OnValidate` still move children without an undo record. Not fixed: it is an Inspector field edit, not a button or menu command, and recording every child would change the edit's undo behaviour; left for a follow-up.
- The "exactly one undo step" for the Look At Target button is checked by its name and by one undo restoring both objects, not by the group index (the index assertion was wrong).
- Visual result of AlwaysOnTop in a real canvas and of the property-block tint under URP.

## Manual checks

Helper script. Create the file `Assets/ManualChecks/Editor/MotionCheck.cs` in the project folder with a code editor, paste this, and save it before switching back to Unity. It compiled in a worktree with the EditMode tests, then was removed.

```csharp
using System.Reflection;
using Toolbox.Core;
using UnityEditor;
using UnityEngine;

public static class MotionCheck
{
    private const string CreateMenu = "Tools/Toolbox/Manual Checks/Motion/Create Check Objects";
    private const string LogMenu = "Tools/Toolbox/Manual Checks/Motion/Log Check Results";

    [MenuItem(CreateMenu)]
    private static void Create()
    {
        GameObject grid = new GameObject("MotionGrid");
        for (int i = 0; i < 5; i++)
        {
            GameObject c = GameObject.CreatePrimitive(PrimitiveType.Cube);
            c.name = "Cell" + i;
            c.transform.localScale = Vector3.one * 0.3f;
            c.transform.SetParent(grid.transform, false);
        }

        DistributeChildrenInGrid layout = grid.AddComponent<DistributeChildrenInGrid>();
        Set(layout, "_rows", 4);
        Set(layout, "_distance", 1f);
        layout.Distribute();

        GameObject target = new GameObject("MotionTarget");
        target.transform.position = new Vector3(3, 5, 4);
        GameObject looker = GameObject.CreatePrimitive(PrimitiveType.Cube);
        looker.name = "MotionLooker";
        looker.transform.position = new Vector3(0, 0, -6);
        LookAtTarget look = looker.AddComponent<LookAtTarget>();
        Set(look, "_target", target.transform);
        Set(look, "_flip", true);
        look.UpdateLook();

        GameObject quad = GameObject.CreatePrimitive(PrimitiveType.Quad);
        quad.name = "MotionPulseQuad";
        quad.transform.position = new Vector3(0, 0, -3);
        quad.GetComponent<MeshRenderer>().sharedMaterial = new Material(Shader.Find("Sprites/Default")) { color = Color.red };
        quad.AddComponent<PulseMaterial>();

        Log();
    }

    [MenuItem(LogMenu)]
    private static void Log()
    {
        GameObject grid = GameObject.Find("MotionGrid");
        GameObject looker = GameObject.Find("MotionLooker");
        GameObject target = GameObject.Find("MotionTarget");
        if (grid == null || looker == null || target == null)
        {
            Debug.Log("Motion check: objects not found, run Create Check Objects first");
            return;
        }

        Debug.Log("Motion check: grid first " + grid.transform.GetChild(0).localPosition.ToString("F2") + " last " + grid.transform.GetChild(4).localPosition.ToString("F2"));
        Vector3 away = (looker.transform.position - target.transform.position).normalized;
        Debug.Log("Motion check: looker faces away, angle " + Vector3.Angle(looker.transform.forward, away).ToString("F1"));
        Debug.Log("Motion check: material count " + Resources.FindObjectsOfTypeAll<Material>().Length);
    }

    private static void Set(object target, string field, object value)
    {
        target.GetType().GetField(field, BindingFlags.Instance | BindingFlags.NonPublic).SetValue(target, value);
    }
}
```

0. Switch to this branch.

   a. In the project folder (the folder that holds `Assets`, `Packages` and `ProjectSettings`) run `git switch AjsAgent/parity-27-motion`.

   b. Move other pull requests' check scripts out of `Assets`.

   c. Return to Unity and let it recompile.

1. Open a new scene.

   a. Choose `File > New Scene`, pick the Basic template, and click Create.

2. Create the check objects.

   a. Choose `Tools > Toolbox > Manual Checks > Motion > Create Check Objects`.

   b. In the Console, expect the line `Motion check: grid first (-0.50, 0.00, -1.00) last (-0.50, 0.00, 1.00)`. This is 5 cubes in 2 columns and 3 rows, centred on the parent: 4 rows were asked for, but 3 are enough for 5 cubes in 2 columns, and the grid is centred on the 3 it uses.

   c. Expect `Motion check: looker faces away, angle 0.0` (Flip turns the cube to face away from the target, even though the target is above it).

   d. A third line, `Motion check: material count ` followed by a number, also appears. Step 3 uses that line; nothing needs noting yet.

3. Check the red quad pulses without leaking materials.

   a. Click the Play button in the toolbar.

   b. In the Game or Scene view, the red quad `MotionPulseQuad` fades up and down.

   c. Choose `Tools > Toolbox > Manual Checks > Motion > Log Check Results` and note the `material count` as A.

   d. In the Hierarchy, select `MotionPulseQuad`. In the Inspector, clear and tick the checkbox of the Pulse Material component five times.

   e. Run `Log Check Results` again. The `material count` equals A.

   f. Click the Play button again to stop.

4. Check the Look At Target button undoes as one step.

   a. In the Hierarchy, select `MotionLooker`. In the Inspector, set the Transform Rotation to X 0, Y 0, Z 0.

   b. In the Inspector, on the Look At Target component, click `Update Look At Target`. The cube turns.

   c. Choose `Edit > Undo History`. The newest entry is named `Look At Target`.

   d. Click the entry recorded just before `Look At Target` (below it with Show Latest Action First, above it with Show Latest Action Last). The cube returns to rotation 0, 0, 0.

   e. Click the `Look At Target` entry itself to redo. The cube turns again.

5. Clean up.

   a. Choose `File > New Scene`, and when Unity asks to save the changes to the open scene, choose Don't Save. The check objects are thrown away with the scene, and this cannot be undone.

   b. In the Project window, delete `Assets/ManualChecks/Editor/MotionCheck.cs` and let Unity recompile.

   c. In the project folder, run `git switch master`.
