#nullable enable
using System;
using System.IO;
using UnityEditor;
using UnityEditor.UIElements;
using UnityEngine;
using UnityEngine.UIElements;

namespace Toolbox.Tools.Editor
{
    /// <summary>Instant Screenshot window. Rendering and saving live in <see cref="ScreenshotCapture"/>.</summary>
    public class ScreenshotWindow : EditorWindow
    {
        private const string PrefPrefix = "Toolbox.Screenshot.";
        private const int DefaultWidth = 2560;
        private const int DefaultHeight = 1440;

        [SerializeField] private Camera? _camera;

        private readonly ScreenshotOptions _options = new ScreenshotOptions();
        private bool _openAfter = true;
        private string _lastScreenshot = "";
        private Label? _info;
        private Label? _message;
        private IntegerField? _widthField;
        private IntegerField? _heightField;
        private SliderInt? _multiplierField;
        private Button? _openLast;

        [MenuItem("Tools/Toolbox/Instant High-Res Screenshot Window")]
        private static void Open()
        {
            GetWindow<ScreenshotWindow>().titleContent = new GUIContent("Screenshot");
        }

        private void OnEnable()
        {
            _options.Width = EditorPrefs.GetInt(PrefPrefix + "Width", DefaultWidth);
            _options.Height = EditorPrefs.GetInt(PrefPrefix + "Height", DefaultHeight);
            _options.Multiplier = EditorPrefs.GetInt(PrefPrefix + "Multiplier", 1);
            _options.Transparent = EditorPrefs.GetBool(PrefPrefix + "Transparent", false);
            _options.Folder = EditorPrefs.GetString(PrefPrefix + "Folder", EditorPrefs.GetString("ScreenshotTaker.SavePath", ""));
            _options.NamePattern = EditorPrefs.GetString(PrefPrefix + "NamePattern", ScreenshotOptions.DefaultNamePattern);
            _openAfter = EditorPrefs.GetBool(PrefPrefix + "OpenAfter", true);
        }

        private void Save()
        {
            EditorPrefs.SetInt(PrefPrefix + "Width", _options.Width);
            EditorPrefs.SetInt(PrefPrefix + "Height", _options.Height);
            EditorPrefs.SetInt(PrefPrefix + "Multiplier", _options.Multiplier);
            EditorPrefs.SetBool(PrefPrefix + "Transparent", _options.Transparent);
            EditorPrefs.SetString(PrefPrefix + "Folder", _options.Folder);
            EditorPrefs.SetString(PrefPrefix + "NamePattern", _options.NamePattern);
            EditorPrefs.SetBool(PrefPrefix + "OpenAfter", _openAfter);
        }

        public void CreateGUI()
        {
            VisualElement root = rootVisualElement;
            root.style.paddingLeft = 6;
            root.style.paddingRight = 6;
            root.style.paddingTop = 6;

            if (_camera == null)
            {
                _camera = Camera.main != null ? Camera.main : FindFirstObjectByType<Camera>();
            }

            ObjectField cameraField = new ObjectField("Camera") { objectType = typeof(Camera), allowSceneObjects = true, value = _camera };
            cameraField.RegisterValueChangedCallback(evt => _camera = evt.newValue as Camera);
            root.Add(cameraField);

            _widthField = new IntegerField("Width") { value = _options.Width };
            _widthField.RegisterValueChangedCallback(evt =>
            {
                _options.Width = evt.newValue;
                Changed();
            });
            root.Add(_widthField);

            _heightField = new IntegerField("Height") { value = _options.Height };
            _heightField.RegisterValueChangedCallback(evt =>
            {
                _options.Height = evt.newValue;
                Changed();
            });
            root.Add(_heightField);

            _multiplierField = new SliderInt("Multiplier", 1, ScreenshotOptions.MaxMultiplier) { value = _options.Multiplier, showInputField = true };
            _multiplierField.RegisterValueChangedCallback(evt =>
            {
                _options.Multiplier = evt.newValue;
                Changed();
            });
            root.Add(_multiplierField);

            Toggle transparent = new Toggle("Transparent Background") { value = _options.Transparent };
            transparent.RegisterValueChangedCallback(evt =>
            {
                _options.Transparent = evt.newValue;
                Changed();
            });
            root.Add(transparent);

            TextField folder = new TextField("Save Folder") { value = _options.Folder };
            folder.RegisterValueChangedCallback(evt =>
            {
                _options.Folder = evt.newValue;
                Changed();
            });
            folder.RegisterCallback<DragUpdatedEvent>(evt =>
            {
                bool ok = ScreenshotFolderDrop.Resolve(DragAndDrop.paths, Directory.Exists) != null;
                DragAndDrop.visualMode = ok ? DragAndDropVisualMode.Copy : DragAndDropVisualMode.Rejected;
                evt.StopPropagation();
            });
            folder.RegisterCallback<DragPerformEvent>(evt =>
            {
                string? dropped = ScreenshotFolderDrop.Resolve(DragAndDrop.paths, Directory.Exists);
                if (dropped != null)
                {
                    DragAndDrop.AcceptDrag();
                    folder.value = dropped;
                }

                evt.StopPropagation();
            });
            root.Add(folder);
            root.Add(new Button(() =>
            {
                string start = Directory.Exists(_options.Folder) ? _options.Folder : Application.dataPath;
                string picked = EditorUtility.OpenFolderPanel("Folder to save screenshots in", start, "");
                if (!string.IsNullOrEmpty(picked))
                {
                    folder.value = picked;
                }
            })
            { text = "Browse" });

            TextField pattern = new TextField("File Name") { value = _options.NamePattern, tooltip = "Use {width}, {height} and {time}. .png is added." };
            pattern.RegisterValueChangedCallback(evt =>
            {
                _options.NamePattern = evt.newValue;
                Changed();
            });
            root.Add(pattern);

            Toggle openAfter = new Toggle("Open After Saving") { value = _openAfter };
            openAfter.RegisterValueChangedCallback(evt =>
            {
                _openAfter = evt.newValue;
                Changed();
            });
            root.Add(openAfter);

            VisualElement presets = new VisualElement();
            presets.style.flexDirection = FlexDirection.Row;
            presets.Add(new Button(() =>
            {
                Vector2 view = Handles.GetMainGameViewSize();
                SetSize((int)view.x, (int)view.y, _options.Multiplier);
            })
            { text = "Set To Screen Size" });
            presets.Add(new Button(() => SetSize(DefaultWidth, DefaultHeight, 1)) { text = "Default Size" });
            root.Add(presets);

            _info = new Label();
            _info.style.unityFontStyleAndWeight = FontStyle.Bold;
            _info.style.marginTop = 6;
            root.Add(_info);

            Button take = new Button(Take) { text = "Take Screenshot" };
            take.style.height = 40;
            root.Add(take);

            VisualElement openRow = new VisualElement();
            openRow.style.flexDirection = FlexDirection.Row;
            _openLast = new Button(() => EditorUtility.RevealInFinder(_lastScreenshot)) { text = "Show Last Screenshot" };
            openRow.Add(_openLast);
            openRow.Add(new Button(() =>
            {
                if (Directory.Exists(_options.Folder))
                {
                    EditorUtility.RevealInFinder(_options.Folder);
                }
            })
            { text = "Open Folder" });
            root.Add(openRow);

            _message = new Label();
            _message.style.whiteSpace = WhiteSpace.Normal;
            root.Add(_message);
            Changed();
        }

        private void SetSize(int width, int height, int multiplier)
        {
            _options.Width = width;
            _options.Height = height;
            _options.Multiplier = multiplier;
            _widthField?.SetValueWithoutNotify(width);
            _heightField?.SetValueWithoutNotify(height);
            _multiplierField?.SetValueWithoutNotify(multiplier);
            Changed();
        }

        private void Changed()
        {
            Save();
            string? problem = ScreenshotCapture.Validate(_options);
            if (_info != null)
            {
                _info.text = problem ?? $"Screenshot will be taken at {_options.OutputWidth} x {_options.OutputHeight} px";
            }

            _openLast?.SetEnabled(_lastScreenshot.Length > 0);
        }

        private void Take()
        {
            if (_camera == null)
            {
                Show("No camera chosen.");
                return;
            }

            try
            {
                _lastScreenshot = ScreenshotCapture.TakeAndSave(_camera, _options, DateTime.Now);
                Show($"Saved {_lastScreenshot}");
                Debug.Log($"Took screenshot to: {_lastScreenshot}");
                if (_openAfter)
                {
                    Application.OpenURL(_lastScreenshot);
                }

                Changed();
            }
            catch (Exception e) when (e is ArgumentException || e is IOException || e is UnauthorizedAccessException)
            {
                Show(e.Message);
                Debug.LogError($"Screenshot failed: {e.Message}");
            }
        }

        private void Show(string text)
        {
            if (_message != null)
            {
                _message.text = text;
            }
        }
    }
}
