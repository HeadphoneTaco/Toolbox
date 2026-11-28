#nullable enable
using System.Linq;
using UnityEditor;
using UnityEditor.UIElements;
using UnityEngine;
using UnityEngine.UIElements;
using Object = UnityEngine.Object;

namespace Toolbox.Tools.Editor
{
    /// <summary>
    /// Copies components from one object hierarchy to another and points references at the target hierarchy.
    /// The matching and copying lives in <see cref="TranscribePlan"/>; this window only shows it.
    /// </summary>
    public class TranscribeComponentsWindow : EditorWindow
    {
        private const float IndentWidth = 12f;

        private GameObject? _source;
        private GameObject? _target;
        private bool _createMissingObjects;
        private TranscribePlan? _plan;
        private VisualElement? _rows;
        private Label? _message;
        private Button? _transcribeAll;

        [MenuItem("Tools/CoreUtils/Transcribe Components Window")]
        private static void Open()
        {
            TranscribeComponentsWindow window = GetWindow<TranscribeComponentsWindow>();
            window.titleContent = new GUIContent("Transcribe Components");
            window.UseSelection();
            window.Refresh();
        }

        /// <summary>Takes the active selection as the source and another selected object as the target.</summary>
        private void UseSelection()
        {
            GameObject? source = _source != null ? _source : Selection.activeGameObject;
            GameObject? target = _target != null ? _target : Selection.gameObjects.FirstOrDefault(go => go != source);
            _source = IsSceneObject(source) ? source : null;
            _target = IsSceneObject(target) ? target : null;
        }

        private static bool IsSceneObject(GameObject? go)
        {
            return go != null && string.IsNullOrEmpty(AssetDatabase.GetAssetPath(go));
        }

        public void CreateGUI()
        {
            UseSelection();
            VisualElement root = rootVisualElement;
            root.style.paddingLeft = 6;
            root.style.paddingRight = 6;
            root.style.paddingTop = 6;
            root.style.paddingBottom = 6;

            Toggle createMissing = new Toggle("Create Missing Objects") { value = _createMissingObjects };
            createMissing.RegisterValueChangedCallback(evt => _createMissingObjects = evt.newValue);
            root.Add(createMissing);

            ObjectField sourceField = new ObjectField("Source") { objectType = typeof(GameObject), allowSceneObjects = true, value = _source };
            sourceField.RegisterValueChangedCallback(evt =>
            {
                _source = evt.newValue as GameObject;
                Refresh();
            });
            root.Add(sourceField);

            ObjectField targetField = new ObjectField("Target") { objectType = typeof(GameObject), allowSceneObjects = true, value = _target };
            targetField.RegisterValueChangedCallback(evt =>
            {
                _target = evt.newValue as GameObject;
                Refresh();
            });
            root.Add(targetField);

            _message = new Label();
            _message.style.whiteSpace = WhiteSpace.Normal;
            root.Add(_message);

            ScrollView scroll = new ScrollView();
            scroll.style.flexGrow = 1;
            _rows = scroll;
            root.Add(scroll);

            _transcribeAll = new Button(TranscribeAll) { text = "Transcribe All" };
            root.Add(_transcribeAll);

            Refresh();
        }

        /// <summary>Rebuilds the pairing from the chosen source and target and redraws the rows.</summary>
        internal void Refresh()
        {
            if (_rows == null || _message == null || _transcribeAll == null)
            {
                return;
            }

            _rows.Clear();
            string? problem = TranscribePlan.Validate(_source, _target);
            _plan = problem == null ? TranscribePlan.Build(_source!, _target!) : null;
            _message.text = problem ?? string.Empty;
            _message.style.display = problem == null ? DisplayStyle.None : DisplayStyle.Flex;
            _transcribeAll.SetEnabled(_plan != null);

            if (_plan != null)
            {
                AddNodeRows(_plan.Root, 0);
            }
        }

        private void AddNodeRows(TranscribeNode node, int depth)
        {
            if (!node.IsImportant && depth > 0)
            {
                return;
            }

            VisualElement row = CreateRow(depth);
            row.Add(CreateObjectLabel(node.Source));

            if (node.Target == null)
            {
                Button create = new Button(() => CreateTarget(node)) { text = "->" };
                row.Add(create);
            }
            else
            {
                row.Add(new Label("  "));
                row.Add(CreateObjectLabel(node.Target));
            }

            _rows!.Add(row);

            foreach (TranscribeComponentEntry entry in node.Components)
            {
                AddComponentRow(node, entry, depth + 2);
            }

            foreach (TranscribeNode child in node.Children)
            {
                AddNodeRows(child, depth + 1);
            }
        }

        private void AddComponentRow(TranscribeNode node, TranscribeComponentEntry entry, int depth)
        {
            VisualElement row = CreateRow(depth);
            Toggle enabled = new Toggle { value = entry.Enabled };
            enabled.RegisterValueChangedCallback(evt => entry.Enabled = evt.newValue);
            row.Add(enabled);
            row.Add(CreateObjectLabel(entry.Source));
            row.Add(new Button(() => TranscribeComponent(node, entry)) { text = "->" });
            row.Add(entry.Target != null ? CreateObjectLabel(entry.Target) : new Label("(will be added)"));
            _rows!.Add(row);
        }

        private static VisualElement CreateRow(int depth)
        {
            VisualElement row = new VisualElement();
            row.style.flexDirection = FlexDirection.Row;
            row.style.alignItems = Align.Center;
            row.style.marginLeft = depth * IndentWidth;
            return row;
        }

        private static VisualElement CreateObjectLabel(Object o)
        {
            // Clicking pings the object in the Hierarchy.
            Label label = new Label(o.name);
            label.style.minWidth = 120;
            label.RegisterCallback<ClickEvent>(_ => EditorGUIUtility.PingObject(o));
            return label;
        }

        private void CreateTarget(TranscribeNode node)
        {
            if (_plan == null)
            {
                return;
            }

            TranscribeResult result = new TranscribeResult();
            Undo.IncrementCurrentGroup();
            if (_plan.CreateTarget(node, result))
            {
                TranscribePlan.Fill(node);
            }

            Report(result);
            Refresh();
        }

        private void TranscribeComponent(TranscribeNode node, TranscribeComponentEntry entry)
        {
            if (_plan == null)
            {
                return;
            }

            Report(_plan.TranscribeComponent(node, entry, _createMissingObjects));
            Refresh();
        }

        private void TranscribeAll()
        {
            if (_plan == null)
            {
                return;
            }

            Report(_plan.TranscribeAll(_createMissingObjects));
            Refresh();
        }

        private void Report(TranscribeResult result)
        {
            foreach (string warning in result.Warnings)
            {
                Debug.LogWarning(warning);
            }

            Debug.Log($"Transcribe Components: copied {result.ComponentsCopied} component(s), created {result.ObjectsCreated} object(s), rewrote {result.ReferencesRewritten} reference(s), {result.Warnings.Count} warning(s).");
        }
    }
}
