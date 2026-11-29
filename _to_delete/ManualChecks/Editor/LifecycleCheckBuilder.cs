using Toolbox.Core;
using UnityEditor;
using UnityEngine;

// Manual check helper: builds the lifecycle test objects in the open scene.
public static class LifecycleCheckBuilder
{
    private const string MenuPath = "Tools/Toolbox/Manual Checks/Build Lifecycle Test Objects";

    [MenuItem(MenuPath)]
    public static void Build()
    {
        Undo.IncrementCurrentGroup();
        GameObject root = new GameObject("LifecycleCheck");
        Undo.RegisterCreatedObjectUndo(root, "Build Lifecycle Test Objects");

        Camera cam = Camera.main;
        if (cam == null)
        {
            GameObject camObject = new GameObject("LifecycleCheck Camera");
            camObject.tag = "MainCamera";
            camObject.transform.SetParent(root.transform);
            cam = camObject.AddComponent<Camera>();
        }

        cam.transform.position = new Vector3(0, 0, -10);

        // Destroy after 3 seconds, Destroy on awake, Hide on awake.
        Cube("DestroyAfterTime 3s", root, new Vector3(-6, 3, 0)).AddComponent<DestroyAfterTime>().Seconds = 3f;
        Cube("DestroyOnAwake", root, new Vector3(-4, 3, 0)).AddComponent<DestroyOnAwake>();
        Cube("HideOnAwake", root, new Vector3(-2, 3, 0)).AddComponent<HideOnAwake>();

        // Ten spheres, each with a 50 percent chance to stay visible.
        for (int i = 0; i < 10; i++)
        {
            GameObject s = GameObject.CreatePrimitive(PrimitiveType.Sphere);
            s.name = "ShowRandomly " + i;
            s.transform.SetParent(root.transform);
            s.transform.position = new Vector3(-6 + i, 1, 0);
            s.AddComponent<ShowRandomly>().Chance = 0.5f;
        }

        // Random selection: three cubes, one shown.
        GameObject picker = new GameObject("RandomObjectSelection");
        picker.transform.SetParent(root.transform);
        GameObject[] options = new GameObject[3];
        for (int i = 0; i < 3; i++)
        {
            options[i] = Cube("Option " + i, picker, new Vector3(2 + i, 3, 0));
        }

        picker.AddComponent<RandomObjectSelection>().Objects = options;

        // Pause panel starts disabled; the probe enables it for two seconds.
        GameObject pause = new GameObject("PauseOnEnable panel");
        pause.transform.SetParent(root.transform);
        pause.SetActive(false);
        pause.AddComponent<PauseOnEnable>().PauseSpeed = 0f;

        // Trigger zone and a mover the probe moves in and out.
        GameObject zone = GameObject.CreatePrimitive(PrimitiveType.Cube);
        zone.name = "TriggerEvents zone";
        zone.transform.SetParent(root.transform);
        zone.transform.position = new Vector3(0, -2, 0);
        zone.GetComponent<Collider>().isTrigger = true;
        TriggerEvents events = zone.AddComponent<TriggerEvents>();

        GameObject mover = GameObject.CreatePrimitive(PrimitiveType.Sphere);
        mover.name = "Mover";
        mover.transform.SetParent(root.transform);
        mover.transform.position = new Vector3(8, -2, 0);
        mover.AddComponent<Rigidbody>().isKinematic = true;

        // Three canvases at different distances from the camera.
        CanvasSorter[] sorters = new CanvasSorter[3];
        float[] depths = { 20f, 10f, 2f };
        string[] names = { "Far", "Mid", "Near" };
        for (int i = 0; i < 3; i++)
        {
            GameObject c = new GameObject(names[i]);
            c.transform.SetParent(root.transform);
            c.transform.position = new Vector3(0, 0, depths[i]);
            c.AddComponent<Canvas>().renderMode = RenderMode.WorldSpace;
            sorters[i] = c.AddComponent<CanvasSorter>();
        }

        LifecycleProbe probe = root.AddComponent<LifecycleProbe>();
        probe.Zone = events;
        probe.Mover = mover.transform;
        probe.PausePanel = pause;
        probe.Canvases = sorters;
        Selection.activeGameObject = root;
        Undo.CollapseUndoOperations(Undo.GetCurrentGroup());
        Undo.SetCurrentGroupName("Build Lifecycle Test Objects");
    }

    private static GameObject Cube(string name, GameObject parent, Vector3 position)
    {
        GameObject c = GameObject.CreatePrimitive(PrimitiveType.Cube);
        c.name = name;
        c.transform.SetParent(parent.transform);
        c.transform.position = position;
        return c;
    }
}
