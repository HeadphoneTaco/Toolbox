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
        internal const string HeadingRowName = "TranscribeHeadingRow";
        internal const string SourceColumnName = "TranscribeSourceColumn";
        internal const string ButtonSlotName = "TranscribeButtonSlot";
        internal const string ArrowButtonName = "TranscribeArrowButton";
        internal const string NodeLabelName = "TranscribeObjectLabel";
        internal const string ComponentLabelName = "TranscribeComponentLabel";
        internal const string WillBeAddedName = "TranscribeWillBeAdded";
        internal const string RefreshButtonName = "refresh";
        internal const string RefreshTooltip = "Rebuild the list from the scene, for example after an undo.";
        internal const string CopyComponentTooltip = "Copy this component to the target";
        internal const string CreateObjectTooltip = "Create this object under the target";
        private const string WillBeAddedText = "(added on transcribe)";
        private const float IndentWidth = 14f;
        private const float SourceColumnWidth = 240f;
        private const float ButtonSlotWidth = 36f;

        private GameObject? _source;
        private GameObject? _target;
        private bool _createMissingObjects;
        private TranscribePlan? _plan;
        private VisualElement? _rows;
        private Label? _message;
        private Button? _transcribeAll;

        /// <summary>The rows container, for tests.</summary>
        internal VisualElement? Rows => _rows;

        /// <summary>Sets the source and target without the selection, for tests.</summary>
        internal void SetObjects(GameObject? source, GameObject? target)
        {
            _source = source;
            _target = target;
            Refresh();
        }

        [MenuItem("Tools/Toolbox/Transcribe Components")]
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

        private void OnEnable()
        {
            Undo.undoRedoPerformed += Refresh;
        }

        private void OnDisable()
        {
            Undo.undoRedoPerformed -= Refresh;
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

            Button refresh = new Button(Refresh) { text = "Refresh", tooltip = RefreshTooltip, name = RefreshButtonName };
            root.Add(refresh);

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
            _rows.Add(CreateHeadingRow());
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

            VisualElement row = CreateRow();
            VisualElement sourceColumn = CreateSourceColumn(row, depth);
            sourceColumn.Add(CreateObjectLabel(node.Source, NodeLabelName, bold: true));

            VisualElement buttonSlot = CreateButtonSlot(row);
            if (node.Target == null)
            {
                buttonSlot.Add(CreateArrowButton(() => CreateTarget(node), CreateObjectTooltip));
            }

            if (node.Target != null)
            {
                row.Add(CreateObjectLabel(node.Target, NodeLabelName, bold: true));
            }

            _rows!.Add(row);

            foreach (TranscribeComponentEntry entry in node.Components)
            {
                AddComponentRow(node, entry, depth + 1);
            }

            foreach (TranscribeNode child in node.Children)
            {
                AddNodeRows(child, depth + 1);
            }
        }

        private void AddComponentRow(TranscribeNode node, TranscribeComponentEntry entry, int depth)
        {
            VisualElement row = CreateRow();
            VisualElement sourceColumn = CreateSourceColumn(row, depth);
            Toggle enabled = new Toggle { value = entry.Enabled };
            enabled.RegisterValueChangedCallback(evt => entry.Enabled = evt.newValue);
            sourceColumn.Add(enabled);
            sourceColumn.Add(CreateComponentLabel(entry.Source));

            VisualElement buttonSlot = CreateButtonSlot(row);
            buttonSlot.Add(CreateArrowButton(() => TranscribeComponent(node, entry), CopyComponentTooltip));

            if (entry.Target != null)
            {
                row.Add(CreateComponentLabel(entry.Target));
            }
            else
            {
                string targetName = node.Target != null ? node.Target.name : "the target";
                Label pending = new Label(WillBeAddedText) { name = WillBeAddedName, tooltip = $"Added to {targetName} when you transcribe." };
                row.Add(pending);
            }

            _rows!.Add(row);
        }

        private static VisualElement CreateRow()
        {
            VisualElement row = new VisualElement();
            row.style.flexDirection = FlexDirection.Row;
            row.style.alignItems = Align.Center;
            return row;
        }

        /// <summary>The source column has a fixed width; only its content is indented, so the target column starts at the same x on every row.</summary>
        private static VisualElement CreateSourceColumn(VisualElement row, int depth)
        {
            VisualElement column = new VisualElement { name = SourceColumnName };
            column.style.flexDirection = FlexDirection.Row;
            column.style.alignItems = Align.Center;
            column.style.width = SourceColumnWidth;
            column.style.flexShrink = 0;
            column.style.paddingLeft = depth * IndentWidth;
            row.Add(column);
            return column;
        }

        private static VisualElement CreateButtonSlot(VisualElement row)
        {
            VisualElement slot = new VisualElement { name = ButtonSlotName };
            slot.style.width = ButtonSlotWidth;
            slot.style.flexShrink = 0;
            row.Add(slot);
            return slot;
        }

        private static Button CreateArrowButton(System.Action onClick, string tooltip)
        {
            return new Button(onClick) { text = "->", tooltip = tooltip, name = ArrowButtonName };
        }

        private static VisualElement CreateHeadingRow()
        {
            VisualElement row = CreateRow();
            row.name = HeadingRowName;
            VisualElement sourceColumn = CreateSourceColumn(row, 0);
            sourceColumn.Add(CreateHeadingLabel("Source"));
            CreateButtonSlot(row);
            row.Add(CreateHeadingLabel("Target"));
            return row;
        }

        private static Label CreateHeadingLabel(string text)
        {
            Label label = new Label(text);
            label.style.unityFontStyleAndWeight = FontStyle.Bold;
            return label;
        }

        private static Label CreateObjectLabel(Object o, string labelName, bool bold)
        {
            // Clicking pings the object in the Hierarchy.
            Label label = new Label(o.name) { name = labelName };
            label.style.minWidth = 80;
            if (bold)
            {
                label.style.unityFontStyleAndWeight = FontStyle.Bold;
            }

            label.RegisterCallback<ClickEvent>(_ => EditorGUIUtility.PingObject(o));
            return label;
        }

        /// <summary>A component is labelled with its type (with its icon if Unity has one), not with its object's name.</summary>
        private static VisualElement CreateComponentLabel(Component component)
        {
            VisualElement holder = new VisualElement();
            holder.style.flexDirection = FlexDirection.Row;
            holder.style.alignItems = Align.Center;
            Texture? icon = EditorGUIUtility.ObjectContent(component, component.GetType()).image;
            if (icon != null)
            {
                Image image = new Image { image = icon };
                image.style.width = 16;
                image.style.height = 16;
                holder.Add(image);
            }

            Label label = new Label(component.GetType().Name) { name = ComponentLabelName };
            label.style.minWidth = 80;
            label.RegisterCallback<ClickEvent>(_ => EditorGUIUtility.PingObject(component));
            holder.Add(label);
            return holder;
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

        internal void TranscribeAll()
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
