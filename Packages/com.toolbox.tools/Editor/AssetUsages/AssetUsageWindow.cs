#nullable enable
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using Toolbox.Core;
using Toolbox.Core.Editor;
using UnityEditor;
using UnityEditor.UIElements;
using UnityEngine;
using UnityEngine.UIElements;
using Object = UnityEngine.Object;

namespace Toolbox.Tools.Editor.AssetUsages
{
    /// <summary>
    /// Shows which assets use the selected assets and which assets they use, from the reference database.
    /// Derived from CoreUtils AssetUsageWindow (MIT, see Third Party Notices.md).
    /// </summary>
    public class AssetUsageWindow : EditorWindow
    {
        public const string AssetsMenuPath = "Assets/Find All Uses in Project";
        public const string WindowMenuPath = "Tools/Toolbox/Asset Usages Window";

        private const int AssetsMenuPriority = 5000;
        private const string WindowTitle = "Asset Usages";
        private const int RowHeight = 20;
        private const float FallbackScrollBarWidth = 13;

        [Serializable]
        private class SelectionSet
        {
            public Object[] Objects = Array.Empty<Object>();
        }

        [SerializeField] private Object[] _selectedObjects = Array.Empty<Object>();
        [SerializeField] private bool _lockSelection;
        [SerializeField] private List<SelectionSet> _goBack = new List<SelectionSet>();
        [SerializeField] private List<SelectionSet> _goForward = new List<SelectionSet>();

        private UsageInfo? _info;
        private HelpBox? _status;
        private Button? _backButton;
        private Button? _forwardButton;
        private Toggle? _lockToggle;
        private Button? _findInHierarchy;
        private VisualElement? _targets;
        private Label? _message;
        private VisualElement? _columns;
        private Label? _usedByHeader;
        private ListView? _usedByList;
        private Label? _usingHeader;
        private Button? _probe;
        private readonly float[] _columnNeeds = new float[2];
        private ListView? _usingList;

        /// <summary>The usage answer shown now. Null when nothing is selected yet.</summary>
        internal UsageInfo? Info => _info;

        [MenuItem(AssetsMenuPath, true, AssetsMenuPriority)]
        private static bool OpenForSelectionEnabled()
        {
            return !GuidDataService.IsDisabled && Selection.objects.Length > 0;
        }

        [MenuItem(AssetsMenuPath, false, AssetsMenuPriority)]
        private static void OpenForSelection()
        {
            AssetUsageWindow window = GetWindow<AssetUsageWindow>(WindowTitle);
            window.Show();
            window.SelectionChanged(Selection.objects, false);
        }

        [MenuItem(WindowMenuPath)]
        private static void OpenWindow()
        {
            GetWindow<AssetUsageWindow>(WindowTitle).Show();
        }

        private void OnEnable()
        {
            GuidDataService.Init();
            GuidDataService.Updated += OnDatabaseUpdated;
            Selection.selectionChanged += OnEditorSelectionChanged;
        }

        private void OnDisable()
        {
            GuidDataService.Updated -= OnDatabaseUpdated;
            Selection.selectionChanged -= OnEditorSelectionChanged;
        }

        private void CreateGUI()
        {
            VisualElement root = rootVisualElement;
            root.style.paddingLeft = 6;
            root.style.paddingRight = 6;
            root.style.paddingTop = 4;

            _status = new HelpBox(string.Empty, HelpBoxMessageType.Info) { name = "status" };
            root.Add(_status);

            VisualElement toolbar = new VisualElement { name = "toolbar" };
            toolbar.style.flexDirection = FlexDirection.Row;
            toolbar.style.alignItems = Align.Center;
            _backButton = new Button(GoBack) { text = "<", name = "back" };
            _forwardButton = new Button(GoForward) { text = ">", name = "forward" };
            _lockToggle = new Toggle("Lock Current Selection") { name = "lock", value = _lockSelection };
            _lockToggle.RegisterValueChangedCallback(evt => _lockSelection = evt.newValue);
            toolbar.Add(_backButton);
            toolbar.Add(_forwardButton);
            toolbar.Add(_lockToggle);
            VisualElement spacer = new VisualElement();
            spacer.style.flexGrow = 1;
            toolbar.Add(spacer);
            _findInHierarchy = new Button(FindInHierarchy) { text = "Find in Hierarchy", name = "find-in-hierarchy" };
            toolbar.Add(_findInHierarchy);
            toolbar.Add(new Button(() => EditorApplication.delayCall += GuidDataService.Refresh) { text = "Update ALL Files", name = "update-all" });
            root.Add(toolbar);

            _targets = new VisualElement { name = "targets" };
            _targets.style.flexDirection = FlexDirection.Row;
            _targets.style.flexWrap = Wrap.Wrap;
            root.Add(_targets);

            _message = new Label { name = "message" };
            _message.style.unityFontStyleAndWeight = FontStyle.Bold;
            root.Add(_message);

            _columns = new VisualElement { name = "columns" };
            _columns.style.flexDirection = FlexDirection.Row;
            _columns.style.flexGrow = 1;
            _columns.Add(BuildColumn("used-by", out _usedByHeader, out _usedByList));
            _columns.Add(BuildColumn("using", out _usingHeader, out _usingList));
            _probe = new Button { name = "width-probe" };
            _probe.pickingMode = PickingMode.Ignore;
            _probe.style.position = Position.Absolute;
            _probe.style.visibility = Visibility.Hidden;
            _columns.Add(_probe);
            _columns.RegisterCallback<GeometryChangedEvent>(_ => UpdateColumnWidths());
            root.Add(_columns);

            if (_selectedObjects.Length > 0)
            {
                _info = new UsageInfo(_selectedObjects);
            }

            Rebuild();
        }

        private VisualElement BuildColumn(string id, out Label header, out ListView list)
        {
            VisualElement column = new VisualElement { name = id };
            // Width is set by UpdateColumnWidths from the names each list holds.
            column.style.flexGrow = 0;
            column.style.flexShrink = 0;

            header = new Label { name = id + "-header" };
            column.Add(header);

            ListView view = new ListView
            {
                name = id + "-list",
                fixedItemHeight = RowHeight,
                selectionType = SelectionType.None,
                makeItem = MakeRow,
            };
            view.style.flexGrow = 1;
            view.bindItem = (element, index) => BindRow(view, element, index);
            list = view;
            column.Add(view);

            column.Add(new Button(() => SelectAll(view)) { text = "Select all", name = id + "-select-all" });
            return column;
        }

        private static VisualElement MakeRow()
        {
            Button button = new Button();
            button.style.unityTextAlign = TextAnchor.MiddleLeft;
            button.clicked += () =>
            {
                if (button.userData is FileEntry file)
                {
                    Object? asset = AssetDatabase.LoadAssetAtPath<Object>(file.Path);
                    Selection.activeObject = asset;
                    EditorGUIUtility.PingObject(asset);
                }
            };
            return button;
        }

        private static void BindRow(ListView view, VisualElement element, int index)
        {
            if (element is Button button && view.itemsSource is List<FileEntry> files && index < files.Count)
            {
                FileEntry file = files[index];
                button.text = file.DisplayPath;
                button.userData = file;
                button.SetEnabled(file.Exists);
            }
        }

        private static void SelectAll(ListView view)
        {
            if (view.itemsSource is not List<FileEntry> files)
            {
                return;
            }

            Selection.objects = files.Select(file => AssetDatabase.LoadAssetAtPath<Object>(file.Path)).Where(asset => asset != null).ToArray();
            EditorGUIUtility.PingObject(Selection.activeObject);
        }

        private void OnEditorSelectionChanged()
        {
            SelectionChanged(Selection.objects, false);
        }

        private void OnDatabaseUpdated(AssetChanges changes)
        {
            SelectionChanged(_selectedObjects, true);
            Rebuild();
        }

        /// <summary>Shows the usages of the given selection. Only project assets count; scene objects are ignored.</summary>
        internal void SelectionChanged(Object[]? selection, bool force)
        {
            Object[] oldSelection = _selectedObjects;

            // Nothing to show for an empty selection; keep the last answer.
            if (selection == null || selection.Length == 0)
            {
                return;
            }

            Object[] projectAssets = selection.Select(GetRootAsset).Where(asset => asset != null).Select(asset => asset!).Distinct().ToArray();
            if (projectAssets.Length == 0)
            {
                return;
            }

            if (!_lockSelection || _selectedObjects.Length == 0)
            {
                _selectedObjects = projectAssets;
            }

            // The same selection as before needs no new query.
            if (!force && _info != null && _info.Targets.IsEqual(_selectedObjects))
            {
                return;
            }

            // Only a changed selection moves through the back and forward history.
            if (!oldSelection.IsEqual(_selectedObjects))
            {
                UpdateHistory(oldSelection);
            }

            _info = new UsageInfo(_selectedObjects);
            Rebuild();
        }

        private void UpdateHistory(Object[] oldSelection)
        {
            Object[]? previous = LastOf(_goBack);
            Object[]? next = LastOf(_goForward);

            if (previous != null && previous.Length > 0 && previous.IsEqual(_selectedObjects))
            {
                // Going back: drop the entry just used and keep the old selection to go forward to.
                Pop(_goBack);
                if (oldSelection.Length > 0)
                {
                    _goForward.Add(new SelectionSet { Objects = oldSelection });
                }
            }
            else if (next != null && next.Length > 0 && next.IsEqual(_selectedObjects))
            {
                Pop(_goForward);
                if (oldSelection.Length > 0)
                {
                    _goBack.Add(new SelectionSet { Objects = oldSelection });
                }
            }
            else
            {
                // A new selection: the old one goes onto the back list and the forward list is cleared.
                if (oldSelection.Length > 0)
                {
                    _goBack.Add(new SelectionSet { Objects = oldSelection });
                }

                _goForward.Clear();
            }
        }

        private static Object[]? LastOf(List<SelectionSet> list)
        {
            return list.Count == 0 ? null : list[list.Count - 1].Objects;
        }

        // Pops again when the entry holds only deleted objects.
        private static void Pop(List<SelectionSet> list)
        {
            bool found = false;
            while (!found && list.Count > 0)
            {
                found = list[list.Count - 1].Objects.Any(asset => asset != null);
                list.RemoveAt(list.Count - 1);
            }
        }

        private static Object? GetRootAsset(Object asset)
        {
            string path = AssetDatabase.GetAssetPath(asset);
            return string.IsNullOrEmpty(path) ? null : AssetDatabase.LoadAssetAtPath<Object>(path);
        }

        private void GoBack()
        {
            Selection.objects = LastLive(_goBack);
            EditorGUIUtility.PingObject(Selection.activeObject);
        }

        private void GoForward()
        {
            Selection.objects = LastLive(_goForward);
            EditorGUIUtility.PingObject(Selection.activeObject);
        }

        private static Object[] LastLive(List<SelectionSet> list)
        {
            SelectionSet? set = list.LastOrDefault(entry => entry.Objects.Any(asset => asset != null));
            return set?.Objects ?? Array.Empty<Object>();
        }

        private void Rebuild()
        {
            if (_status == null || _targets == null || _message == null || _columns == null || _usedByList == null || _usingList == null
                || _usedByHeader == null || _usingHeader == null || _backButton == null || _forwardButton == null || _findInHierarchy == null)
            {
                return;
            }

            ShowStatus();
            _backButton.SetEnabled(_goBack.Count > 0);
            _forwardButton.SetEnabled(_goForward.Count > 0);
            _lockToggle?.SetValueWithoutNotify(_lockSelection);
            _findInHierarchy.SetEnabled(_info != null && _info.Targets.Length == 1);

            _targets.Clear();
            if (_info == null || _info.Targets.Length == 0)
            {
                _message.text = "Select an asset in the Project window.";
                _columns.style.display = DisplayStyle.None;
                return;
            }

            _targets.Add(new Label(_info.Guids.Length != 1 ? "Selected Assets x" + _info.Guids.Length.ToString("N0") : "Selected Asset") { style = { unityFontStyleAndWeight = FontStyle.Bold, width = new Length(100, LengthUnit.Percent) } });
            for (int i = 0; i < _info.Targets.Length; i++)
            {
                int index = i;
                ObjectField field = new ObjectField { objectType = typeof(Object), allowSceneObjects = false, value = _info.Targets[i] };
                field.style.minWidth = 160;
                field.RegisterValueChangedCallback(evt => ReplaceTarget(index, evt.newValue));
                _targets.Add(field);
            }

            if (_info.Guids.Length == 0)
            {
                _message.text = "Nothing selected.";
                _columns.style.display = DisplayStyle.None;
                return;
            }

            _message.text = string.Empty;
            _columns.style.display = DisplayStyle.Flex;

            List<FileEntry> usedBy = _info.UsedBy;
            _usedByHeader.text = "Referenced by " + usedBy.Count.ToString("N0") + (usedBy.Count != 1 ? " assets:" : " asset:");
            _usedByList.itemsSource = usedBy;
            _usedByList.Rebuild();

            List<FileEntry> uses = _info.Using;
            _usingHeader.text = "Referencing " + uses.Count.ToString("N0") + (uses.Count != 1 ? " assets:" : " asset:");
            _usingList.itemsSource = uses;
            _usingList.Rebuild();

            // The lists changed: measure again once layout has run.
            _columns.schedule.Execute(UpdateColumnWidths);
        }

        /// <summary>Each column's measured need, in pixels: used-by first, using second.</summary>
        internal float[] ColumnNeeds => (float[])_columnNeeds.Clone();

        /// <summary>
        /// Measures what each column needs and applies the width rule. A column needs its longest button text (measured
        /// with the button's own style) plus the button's padding, border and margin and the list's vertical scroll bar,
        /// and at least the width of its header and "Select all" button.
        /// </summary>
        internal void UpdateColumnWidths()
        {
            if (_columns == null || _probe == null || _usedByList == null || _usingList == null || _usedByHeader == null || _usingHeader == null
                || _columns.resolvedStyle.display == DisplayStyle.None || _columns.childCount < 3)
            {
                return;
            }

            float available = _columns.resolvedStyle.width;
            if (float.IsNaN(available) || float.IsNaN(_probe.resolvedStyle.paddingLeft))
            {
                return;
            }

            _columnNeeds[0] = MeasureNeed(_usedByList, _usedByHeader, _columns[0].Q<Button>("used-by-select-all"));
            _columnNeeds[1] = MeasureNeed(_usingList, _usingHeader, _columns[1].Q<Button>("using-select-all"));
            float[] widths = AssetUsageColumnWidths.Compute(_columnNeeds, available);
            _columns[0].style.width = widths[0];
            _columns[1].style.width = widths[1];
        }

        private float MeasureNeed(ListView list, Label header, Button? selectAll)
        {
            float need = Mathf.Max(MeasureText(header, header.text), selectAll != null ? MeasureText(selectAll, selectAll.text) : 0);
            if (_probe != null && list.itemsSource is List<FileEntry> files && files.Count > 0)
            {
                float widest = 0;

                // The longest few by character count; a proportional font can make a shorter string the wider one.
                foreach (FileEntry file in files.OrderByDescending(f => f.DisplayPath.Length).Take(20))
                {
                    widest = Mathf.Max(widest, MeasureText(_probe, file.DisplayPath));
                }

                float scrollBar = list.Q<ScrollView>().verticalScroller.resolvedStyle.width;
                if (float.IsNaN(scrollBar) || scrollBar <= 0)
                {
                    scrollBar = FallbackScrollBarWidth;
                }

                need = Mathf.Max(need, widest + scrollBar);
            }

            return need;
        }

        // The text width from the element's own style, plus its padding, border and margin.
        private static float MeasureText(TextElement element, string text)
        {
            IResolvedStyle style = element.resolvedStyle;
            float frame = style.paddingLeft + style.paddingRight + style.borderLeftWidth + style.borderRightWidth + style.marginLeft + style.marginRight;
            float width = element.MeasureTextSize(text, 0, VisualElement.MeasureMode.Undefined, 0, VisualElement.MeasureMode.Undefined).x;
            return Mathf.Ceil(width + (float.IsNaN(frame) ? 0 : frame));
        }

        private void ReplaceTarget(int index, Object? replacement)
        {
            if (_info == null)
            {
                return;
            }

            Object[] copy = _info.Targets.ToArray();
            copy[index] = replacement!;
            Selection.objects = copy;
        }

        private void ShowStatus()
        {
            if (_status == null)
            {
                return;
            }

            if (GuidDataService.IsDisabled)
            {
                _status.messageType = HelpBoxMessageType.Warning;
                _status.text = "Asset Usages file scanning is switched off in Edit > Project Settings > Toolbox. Usages may not be accurate. Use 'Update ALL Files' to refresh the database if files have changed.";
            }
            else if (!GuidDataService.IsAvailable)
            {
                _status.messageType = HelpBoxMessageType.Error;
                _status.text = "The reference database could not be opened, so no usages can be shown. See the Console for the reason.";
            }
            else
            {
                _status.messageType = HelpBoxMessageType.Info;
                _status.text = "Asset Usages file scanning is switched on in Edit > Project Settings > Toolbox. If it was switched on recently, usages may not be accurate. Use 'Update ALL Files' to refresh the database.";
            }
        }

        private void FindInHierarchy()
        {
            if (_info == null || _info.Targets.Length != 1)
            {
                return;
            }

            SearchHierarchyFor(_info.Targets[0]);
        }

        private static void SearchHierarchyFor(Object target)
        {
            MethodInfo? search = typeof(SearchableEditorWindow).GetMethod("SearchForReferencesToInstanceID", BindingFlags.Static | BindingFlags.Public | BindingFlags.NonPublic);
            bool hierarchyOpen = Resources.FindObjectsOfTypeAll<SearchableEditorWindow>().Any(window => window.GetType().FullName == "UnityEditor.SceneHierarchyWindow");

            if (search == null || search.GetParameters().Length != 1 || search.GetParameters()[0].ParameterType != typeof(EntityId))
            {
                Debug.LogWarning("Asset Usages: Find in Hierarchy is not available in this Unity version.");
                return;
            }

            if (!hierarchyOpen)
            {
                Debug.LogWarning("Asset Usages: open the Hierarchy window first, then use Find in Hierarchy.");
                return;
            }

            search.Invoke(null, new object[] { target.GetEntityId() });
        }
    }
}
