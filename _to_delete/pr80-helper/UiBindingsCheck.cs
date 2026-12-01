#nullable enable
using System.IO;
using TMPro;
using Toolbox.Core;
using UnityEditor;
using UnityEditor.Events;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem.UI;
using UnityEngine.UI;

// Manual check helper for the UI bindings. Builds a canvas in the open scene with every control bound to a variable.
public static class UiBindingsCheck
{
    private const string MenuPath = "Tools/Toolbox/Manual Checks/Build UI Bindings Canvas";
    private const string Folder = "Assets/ManualChecks/UiBindings";

    [MenuItem(MenuPath)]
    private static void Build()
    {
        Directory.CreateDirectory(Folder);

        GameVariableBool music = Asset<GameVariableBool>("Music");
        GameVariableFloatRange volume = Asset<GameVariableFloatRange>("Volume");
        Set(volume, "_maxValue", 10f);
        GameVariableString quality = Asset<GameVariableString>("Quality");
        Set(quality, "_initialValue", "Medium");
        GameVariableBool antiAliasing = Asset<GameVariableBool>("AntiAliasing");
        GameEvent sayHello = Asset<GameEvent>("SayHello");
        Set(sayHello, "_debugLog", true);
        Set(antiAliasing, "_debugLog", true);
        AssetDatabase.SaveAssets();

        // Camera with the aspect lock; the canvas renders through it so the bars show around the UI.
        Camera cam = Camera.main != null ? Camera.main : new GameObject("Main Camera", typeof(Camera)).GetComponent<Camera>();
        cam.gameObject.tag = "MainCamera";
        cam.clearFlags = CameraClearFlags.SolidColor;
        cam.backgroundColor = new Color(0.1f, 0.1f, 0.3f);
        if (cam.GetComponent<LockAspectRatio>() == null)
        {
            cam.gameObject.AddComponent<LockAspectRatio>();
        }

        if (Object.FindFirstObjectByType<EventSystem>() == null)
        {
            new GameObject("EventSystem", typeof(EventSystem), typeof(InputSystemUIInputModule));
        }

        GameObject canvasGo = new GameObject("UI Bindings Canvas", typeof(Canvas), typeof(CanvasScaler), typeof(GraphicRaycaster));
        Canvas canvas = canvasGo.GetComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceCamera;
        canvas.worldCamera = cam;
        canvas.planeDistance = 1;
        CanvasScaler scaler = canvasGo.GetComponent<CanvasScaler>();
        scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        scaler.referenceResolution = new Vector2(960, 540);

        DefaultControls.Resources res = new DefaultControls.Resources
        {
            standard = Builtin("UI/Skin/UISprite.psd"),
            background = Builtin("UI/Skin/Background.psd"),
            inputField = Builtin("UI/Skin/InputFieldBackground.psd"),
            knob = Builtin("UI/Skin/Knob.psd"),
            checkmark = Builtin("UI/Skin/Checkmark.psd"),
            dropdown = Builtin("UI/Skin/DropdownArrow.psd"),
            mask = Builtin("UI/Skin/UIMask.psd")
        };
        TMP_DefaultControls.Resources tmpRes = new TMP_DefaultControls.Resources
        {
            standard = res.standard,
            background = res.background,
            inputField = res.inputField,
            knob = res.knob,
            checkmark = res.checkmark,
            dropdown = res.dropdown,
            mask = res.mask
        };

        // Row 1: toggle bound to Music, with its value shown beside it.
        GameObject toggle = Place(DefaultControls.CreateToggle(res), canvasGo, -300, 200, 220, 30);
        Bind<ToggleBinding>(toggle, ("_variable", music), ("_control", toggle.GetComponent<Toggle>()));
        ValueText(canvasGo, music, 0, 200, null);

        // Row 2: slider bound to Volume (0 to 10), value shown with one decimal.
        GameObject slider = Place(DefaultControls.CreateSlider(res), canvasGo, -300, 140, 220, 20);
        Bind<SliderBinding>(slider, ("_variable", volume), ("_control", slider.GetComponent<Slider>()));
        ValueText(canvasGo, volume, 0, 140, "0.0");

        // Row 3: dropdown bound to Quality.
        GameObject dropdown = Place(TMP_DefaultControls.CreateDropdown(tmpRes), canvasGo, -300, 80, 220, 30);
        TMP_Dropdown dd = dropdown.GetComponent<TMP_Dropdown>();
        dd.options.Clear();
        dd.options.Add(new TMP_Dropdown.OptionData("Low"));
        dd.options.Add(new TMP_Dropdown.OptionData("Medium"));
        dd.options.Add(new TMP_Dropdown.OptionData("High"));
        Bind<DropDownBinding>(dropdown, ("_variable", quality), ("_dropdown", dd));
        ValueText(canvasGo, quality, 0, 80, null);

        // Row 4: button bound to the SayHello event.
        GameObject button = Place(DefaultControls.CreateButton(res), canvasGo, -300, 20, 220, 30);
        Bind<ButtonBinding>(button, ("_gameEvent", sayHello), ("_button", button.GetComponent<Button>()));

        // Row 5: toggle bound to AntiAliasing, which also drives the project's anti-aliasing setting.
        GameObject aaToggle = Place(DefaultControls.CreateToggle(res), canvasGo, -300, -40, 220, 30);
        Bind<ToggleBinding>(aaToggle, ("_variable", antiAliasing), ("_control", aaToggle.GetComponent<Toggle>()));
        GameObject aaHolder = new GameObject("AntialiasingOptionBinding");
        aaHolder.transform.SetParent(canvasGo.transform, false);
        Bind<AntialiasingOptionBinding>(aaHolder, ("_gameVariable", antiAliasing));

        // Fades: the panel fades in over 2 seconds each time it is switched on.
        GameObject panel = Place(DefaultControls.CreatePanel(res), canvasGo, 250, 150, 300, 120);
        CanvasGroup group = panel.AddComponent<CanvasGroup>();
        Bind<FadeCanvasGroup>(panel, ("_canvasGroup", group), ("_fadeOnEnable", true), ("_fadeDuration", 2f));
        panel.name = "Fading Panel";

        GameObject show = Place(DefaultControls.CreateButton(res), canvasGo, 150, 50, 120, 30);
        show.name = "Show Panel Button";
        SetButtonText(show, "Show panel");
        UnityEventTools.AddBoolPersistentListener(show.GetComponent<Button>().onClick, panel.SetActive, true);
        GameObject hide = Place(DefaultControls.CreateButton(res), canvasGo, 290, 50, 120, 30);
        hide.name = "Hide Panel Button";
        SetButtonText(hide, "Hide panel");
        UnityEventTools.AddBoolPersistentListener(hide.GetComponent<Button>().onClick, panel.SetActive, false);

        // Text fade: reveals itself letter by letter when Play starts; a click or touch skips to the full text.
        GameObject text = Place(DefaultControls.CreateText(res), canvasGo, 250, -60, 400, 60);
        text.name = "Fading Text";
        Text legacy = text.GetComponent<Text>();
        legacy.text = "This text is revealed one letter at a time.";
        legacy.color = Color.white;
        text.AddComponent<TextFade>();

        Selection.activeGameObject = canvasGo;
        UnityEditor.SceneManagement.EditorSceneManager.MarkAllScenesDirty();
        Debug.Log("UiBindingsCheck: built UI Bindings Canvas");
    }

    private static T Asset<T>(string name) where T : ScriptableObject
    {
        string path = $"{Folder}/{name}.asset";
        T? existing = AssetDatabase.LoadAssetAtPath<T>(path);
        if (existing != null)
        {
            return existing;
        }

        T created = ScriptableObject.CreateInstance<T>();
        AssetDatabase.CreateAsset(created, path);
        return created;
    }

    private static Sprite Builtin(string path) => AssetDatabase.GetBuiltinExtraResource<Sprite>(path);

    private static GameObject Place(GameObject go, GameObject parent, float x, float y, float width, float height)
    {
        go.transform.SetParent(parent.transform, false);
        RectTransform rect = (RectTransform)go.transform;
        rect.anchorMin = rect.anchorMax = new Vector2(0.5f, 0.5f);
        rect.anchoredPosition = new Vector2(x, y);
        rect.sizeDelta = new Vector2(width, height);
        return go;
    }

    private static void ValueText(GameObject canvas, BaseGameVariable variable, float x, float y, string? format)
    {
        GameObject go = Place(TMP_DefaultControls.CreateText(new TMP_DefaultControls.Resources()), canvas, x, y, 180, 30);
        go.name = $"{variable.name} Value Text";
        Bind<ValueTextBinding>(go, ("_variable", variable), ("_label", go.GetComponent<TextMeshProUGUI>()), ("_optionalStringFormat", format ?? ""));
    }

    private static void SetButtonText(GameObject button, string text)
    {
        button.GetComponentInChildren<Text>().text = text;
    }

    private static void Bind<T>(GameObject go, params (string field, object value)[] fields) where T : Component
    {
        T component = go.AddComponent<T>();
        SerializedObject so = new SerializedObject(component);
        foreach ((string field, object value) in fields)
        {
            SerializedProperty property = so.FindProperty(field);
            switch (value)
            {
                case Object o: property.objectReferenceValue = o; break;
                case bool b: property.boolValue = b; break;
                case float f: property.floatValue = f; break;
                case string s: property.stringValue = s; break;
            }
        }

        so.ApplyModifiedPropertiesWithoutUndo();
    }

    private static void Set(Object target, string field, object value)
    {
        SerializedObject so = new SerializedObject(target);
        SerializedProperty property = so.FindProperty(field);
        switch (value)
        {
            case bool b: property.boolValue = b; break;
            case float f: property.floatValue = f; break;
            case string s: property.stringValue = s; break;
        }

        so.ApplyModifiedPropertiesWithoutUndo();
        EditorUtility.SetDirty(target);
    }
}
