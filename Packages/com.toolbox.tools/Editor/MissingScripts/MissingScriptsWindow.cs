#nullable enable
using System.Collections.Generic;
using UnityEditor;
using UnityEditor.UIElements;
using UnityEngine;
using UnityEngine.UIElements;

namespace Toolbox.Tools.Editor.MissingScripts
{
    /// <summary>Finds missing scripts in the open scenes or in every prefab, counts them and removes them.</summary>
    public class MissingScriptsWindow : EditorWindow
    {
        public const string MenuPath = "Tools/Toolbox/Find Missing Scripts Window";

        private const string ProgressTitle = "Finding missing scripts...";

        private enum Modes
        {
            Scene,
            Prefabs
        }

        private Modes _mode = Modes.Scene;
        private MissingScriptReport? _report;
        private Toggle? _sceneToggle;
        private Toggle? _prefabsToggle;
        private Label? _summary;
        private VisualElement? _list;

        [MenuItem(MenuPath)]
        private static void OpenFromMenu()
        {
            GetWindow<MissingScriptsWindow>(false, "Missing Scripts").Show();
        }

        private void CreateGUI()
        {
            VisualElement root = rootVisualElement;
            root.style.paddingLeft = 6;
            root.style.paddingRight = 6;

            VisualElement toolbar = new VisualElement { name = "toolbar" };
            toolbar.style.flexDirection = FlexDirection.Row;
            _sceneToggle = ModeButton("In Scene", Modes.Scene);
            _prefabsToggle = ModeButton("In All Prefabs", Modes.Prefabs);
            toolbar.Add(_sceneToggle);
            toolbar.Add(_prefabsToggle);
            Button refresh = new Button(Refresh) { text = "Refresh", name = "refresh" };
            toolbar.Add(refresh);
            root.Add(toolbar);

            _summary = new Label { name = "summary" };
            _summary.style.unityFontStyleAndWeight = FontStyle.Bold;
            _summary.style.unityTextAlign = TextAnchor.MiddleCenter;
            _summary.style.marginTop = 6;
            _summary.style.marginBottom = 6;
            root.Add(_summary);

            ScrollView scroll = new ScrollView { name = "results" };
            scroll.style.flexGrow = 1;
            _list = scroll;
            root.Add(scroll);

            Button clearAll = new Button(ClearAll) { text = "Clear All", name = "clear-all" };
            root.Add(clearAll);

            Refresh();
        }

        private Toggle ModeButton(string label, Modes mode)
        {
            Toggle toggle = new Toggle(label) { name = "mode-" + mode.ToString().ToLowerInvariant() };
            toggle.RegisterValueChangedCallback(evt =>
            {
                if (evt.newValue && _mode != mode)
                {
                    _mode = mode;
                    Refresh();
                }
                else
                {
                    UpdateToggles();
                }
            });
            return toggle;
        }

        private void UpdateToggles()
        {
            _sceneToggle?.SetValueWithoutNotify(_mode == Modes.Scene);
            _prefabsToggle?.SetValueWithoutNotify(_mode == Modes.Prefabs);
        }

        private void Refresh()
        {
            UpdateToggles();
            try
            {
                _report = _mode == Modes.Scene
                    ? MissingScriptFinder.FindInScenes(Progress)
                    : MissingScriptFinder.FindInPrefabs(Progress);
            }
            finally
            {
                EditorUtility.ClearProgressBar();
            }

            if (_report.Cancelled)
            {
                Debug.Log("Find Missing Scripts: cancelled, the counts cover only what was searched");
            }

            Rebuild();
        }

        private static bool Progress(int index, int total, string name)
        {
            return EditorUtility.DisplayCancelableProgressBar(ProgressTitle, "Searching " + name, index / (float)total);
        }

        private void Rebuild()
        {
            if (_list == null || _summary == null || _report == null)
            {
                return;
            }

            _list.Clear();
            _summary.text = _report.MissingTotal > 0
                ? $"{_report.MissingTotal:N0} missing references in {_report.SearchTotal:N0} GameObjects"
                : $"No missing references found in {_report.SearchTotal:N0} GameObjects";

            foreach (MissingScriptRoot root in _report.Roots)
            {
                _list.Add(RootRow(root));
            }
        }

        private VisualElement RootRow(MissingScriptRoot root)
        {
            VisualElement box = new VisualElement { name = "root-" + root.Root.name };
            box.style.marginTop = 6;

            VisualElement header = new VisualElement();
            header.style.flexDirection = FlexDirection.Row;
            Label title = new Label("Missing Scripts found in ");
            header.Add(title);
            ObjectField field = new ObjectField { objectType = typeof(GameObject), value = root.Root };
            field.SetEnabled(false);
            field.style.flexGrow = 1;
            header.Add(field);
            header.Add(new Button(() => ClearRoot(root)) { text = "Clear Object" });
            box.Add(header);

            foreach (MissingScriptEntry entry in root.Entries)
            {
                Label line = new Label(entry.DisplayPath);
                line.style.marginLeft = 16;
                box.Add(line);
            }

            return box;
        }

        private void ClearRoot(MissingScriptRoot root)
        {
            MissingScriptReport single = new MissingScriptReport();
            single.Roots.Add(root);
            Remove(single);
        }

        private void ClearAll()
        {
            if (_report != null)
            {
                Remove(_report);
            }
        }

        private void Remove(MissingScriptReport report)
        {
            if (_mode == Modes.Scene)
            {
                int removed = MissingScriptRemover.RemoveFromScene(report);
                Debug.Log($"Find Missing Scripts: removed {removed} from the open scenes");
            }
            else
            {
                int removed = MissingScriptRemover.RemoveFromPrefabs(report, out List<string> skipped);
                foreach (string path in skipped)
                {
                    Debug.LogWarning($"Find Missing Scripts: {path} is not under Assets and was not changed");
                }

                Debug.Log($"Find Missing Scripts: removed {removed} from prefabs and saved them");
            }

            Refresh();
        }
    }
}
