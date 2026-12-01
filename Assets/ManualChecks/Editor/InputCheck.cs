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

        KeyBindings.OnKeyDown("Check ctrl j", new BindingKey[] { Key.LeftCtrl, Key.J }, () => Debug.Log("Ctrl+J binding ran"));
        KeyBindings.OnKeyDown("Check space", Key.Space, () => Debug.Log("Space binding ran"));
    }
}