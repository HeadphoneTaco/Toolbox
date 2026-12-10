#nullable enable
using System;
using System.Collections.Generic;
using System.Linq;
using UnityEditor;
using UnityEngine;
using UnityEngine.UIElements;

namespace Toolbox.Tools.Editor.AssetDragnet
{
    /// <summary>The Asset Dragnet window: pick a config, edit the ordered rules, preview where files end up, move them.</summary>
    public class DragnetWindow : EditorWindow
    {
        public const string MenuPath = "Tools/Toolbox/Asset Dragnet";

        private static DragnetWindow? _instance;

        private readonly Dictionary<string, bool> _expanded = new Dictionary<string, bool>();
        private readonly List<RuleView> _ruleViews = new List<RuleView>();
        private List<BaseDragnetConfig> _configs = new List<BaseDragnetConfig>();
        private BaseDragnetConfig? _config;
        private BaseDragnetConfig? _temporaryConfig;
        private int _filesPage;

        private Label? _errorLabel;
        private Foldout? _filesFoldout;
        private VisualElement? _filesList;
        private VisualElement? _treeContainer;
        private Button? _moveAllButton;
        private Foldout? _treeFoldout;
        private DragnetPreviewNode? _tree;

        public static DragnetWindow? Instance => _instance;

        /// <summary>The config the window is showing.</summary>
        public BaseDragnetConfig? Config => _config;

        [MenuItem(MenuPath)]
        private static void OpenFromMenu()
        {
            Init(null);
        }

        /// <summary>Opens the window, showing <paramref name="config"/> when given (otherwise the first config in the project).</summary>
        public static DragnetWindow Init(BaseDragnetConfig? config)
        {
            DragnetWindow window = GetWindow<DragnetWindow>(false, "Asset Dragnet");
            _instance = window;
            window.LoadConfigs(config);
            window.Show();
            return window;
        }

        private void OnEnable()
        {
            _instance = this;
        }

        private void OnDestroy()
        {
            if (_temporaryConfig != null)
            {
                DestroyImmediate(_temporaryConfig);
            }
        }

        private void CreateGUI()
        {
            LoadConfigs(_config);
        }

        private void LoadConfigs(BaseDragnetConfig? preferred)
        {
            _configs = AssetDatabase.FindAssets("t:" + nameof(BaseDragnetConfig))
                .Select(AssetDatabase.GUIDToAssetPath)
                .Select(AssetDatabase.LoadAssetAtPath<BaseDragnetConfig>)
                .Where(c => c != null)
                .ToList();

            if (preferred != null && _configs.Contains(preferred))
            {
                _config = preferred;
            }
            else if (_config == null || (!_configs.Contains(_config) && _config != _temporaryConfig))
            {
                _config = _configs.FirstOrDefault();
            }

            if (_config == null)
            {
                if (_temporaryConfig == null)
                {
                    _temporaryConfig = CreateInstance<UnityDragnetConfig>();
                    _temporaryConfig.hideFlags = HideFlags.DontSave;
                }

                _config = _temporaryConfig;
            }

            Build();
        }

        private void Build()
        {
            VisualElement root = rootVisualElement;
            root.Clear();
            _ruleViews.Clear();
            if (_config == null)
            {
                return;
            }

            BaseDragnetConfig config = _config;
            root.style.paddingLeft = 6;
            root.style.paddingRight = 6;

            VisualElement toolbar = new VisualElement { name = "dragnet-toolbar" };
            toolbar.style.flexDirection = FlexDirection.Row;
            if (_configs.Count > 0)
            {
                List<string> names = _configs.Select(c => c.name).ToList();
                int index = Math.Max(0, _configs.IndexOf(config));
                PopupField<string> popup = new PopupField<string>("Configs", names, index) { name = "config-popup" };
                popup.style.flexGrow = 1;
                popup.style.flexShrink = 1;
                popup.style.flexBasis = 0;
                popup.RegisterValueChangedCallback(evt =>
                {
                    int newIndex = names.IndexOf(evt.newValue);
                    if (newIndex >= 0)
                    {
                        _config = _configs[newIndex];
                        _filesPage = 0;
                        Build();
                    }
                });
                toolbar.Add(popup);
            }
            else
            {
                Label none = new Label("No Dragnet configs in the project: using a temporary config that is not saved. Create one with Assets > Create > Toolbox > Asset Dragnet.") { name = "no-configs" };
                none.style.whiteSpace = WhiteSpace.Normal;
                none.style.flexGrow = 1;
                none.style.flexShrink = 1;
                none.style.flexBasis = 0;
                toolbar.Add(none);
            }

            Button refresh = new Button(() => { config.RefreshAssetPaths(); RefreshResults(); }) { text = "Refresh", name = "refresh" };
            refresh.style.flexShrink = 0;
            refresh.style.alignSelf = Align.FlexStart;
            toolbar.Add(refresh);
            root.Add(toolbar);

            ScrollView scroll = new ScrollView { name = "dragnet-scroll" };
            scroll.style.flexGrow = 1;
            root.Add(scroll);

            BuildSourceFields(scroll, config);
            scroll.Add(MakeDelayedField("Include Regex", config.IncludePattern, "include-field", v => { config.IncludePattern = v; config.RefreshAssetPaths(); }, config, "Include Regex Change", false));
            scroll.Add(MakeDelayedField("Exclude Regex", config.ExcludePattern, "exclude-field", v => { config.ExcludePattern = v; config.RefreshAssetPaths(); }, config, "Exclude Regex Change", false));

            _errorLabel = MakeErrorLabel("config-error");
            scroll.Add(_errorLabel);

            _filesFoldout = new Foldout { name = "files-foldout", value = config.ShowValidPaths };
            _filesFoldout.RegisterValueChangedCallback(evt =>
            {
                if (evt.target == _filesFoldout)
                {
                    config.ShowValidPaths = evt.newValue;
                    RefreshFiles();
                }
            });
            scroll.Add(_filesFoldout);
            _filesList = new VisualElement();
            _filesFoldout.Add(_filesList);

            Label rulesHeader = new Label("Rules") { name = "rules-header" };
            rulesHeader.style.unityFontStyleAndWeight = FontStyle.Bold;
            rulesHeader.style.marginTop = 8;
            scroll.Add(rulesHeader);

            Toggle realtime = new Toggle("Realtime Preview") { name = "realtime-toggle", value = config.RealtimePreview };
            realtime.tooltip = "If checked, rule pattern changes update as you type. Uncheck when there are lots of files to avoid slowness.";
            realtime.RegisterValueChangedCallback(evt =>
            {
                Undo.RecordObject(config, "Realtime Preview Change");
                config.RealtimePreview = evt.newValue;
                EditorUtility.SetDirty(config);
                Build();
            });
            scroll.Add(realtime);

            VisualElement rulesContainer = new VisualElement { name = "rules-container" };
            scroll.Add(rulesContainer);
            for (int i = 0; i < config.Rules.Count; i++)
            {
                RuleView view = new RuleView(this, config, config.Rules[i], i);
                _ruleViews.Add(view);
                rulesContainer.Add(view.Root);
            }

            Button addRule = new Button(() => { config.AddRule(); Build(); }) { text = "+ Add Rule", name = "add-rule" };
            scroll.Add(addRule);

            _treeFoldout = new Foldout { name = "changes-foldout", value = config.ShowChanges };
            _treeFoldout.style.marginTop = 8;
            _treeFoldout.RegisterValueChangedCallback(evt =>
            {
                if (evt.target == _treeFoldout)
                {
                    config.ShowChanges = evt.newValue;
                    RefreshTree();
                }
            });
            VisualElement treeButtons = new VisualElement();
            treeButtons.style.flexDirection = FlexDirection.Row;
            treeButtons.Add(new Button(() => SetAllExpanded(true)) { text = "Expand All", name = "expand-all" });
            treeButtons.Add(new Button(() => SetAllExpanded(false)) { text = "Collapse All", name = "collapse-all" });
            _treeFoldout.Add(treeButtons);
            _treeContainer = new VisualElement { name = "tree-container" };
            _treeFoldout.Add(_treeContainer);
            scroll.Add(_treeFoldout);

            _moveAllButton = new Button(MoveAll) { text = "Move All", name = "move-all" };
            root.Add(_moveAllButton);

            RefreshResults();
        }

        private void BuildSourceFields(VisualElement parent, BaseDragnetConfig config)
        {
            if (config is UnityDragnetConfig unityConfig)
            {
                parent.Add(MakeDelayedField("Project Search", unityConfig.AssetFilter, "asset-filter-field", v => { unityConfig.AssetFilter = v; config.RefreshAssetPaths(); }, config, "Asset Search Change", false));
            }
            else if (config is ExternalDragnetConfig externalConfig)
            {
                VisualElement row = new VisualElement();
                row.style.flexDirection = FlexDirection.Row;
                TextField field = MakeDelayedField("Root Folder", externalConfig.RootFolder, "root-folder-field", v => { externalConfig.RootFolder = v; config.RefreshAssetPaths(); }, config, "Change Root Search Folder", false);
                field.style.flexGrow = 1;
                row.Add(field);
                row.Add(new Button(() =>
                {
                    string chosen = EditorUtility.OpenFolderPanel("Root Folder", externalConfig.RootFolder, "");
                    if (!string.IsNullOrEmpty(chosen))
                    {
                        field.value = chosen;
                    }
                }) { text = "...", name = "browse-root-folder" });
                parent.Add(row);
            }
        }

        internal TextField MakeDelayedField(string label, string value, string fieldName, Action<string> apply, BaseDragnetConfig config, string undoName, bool realtime)
        {
            TextField field = new TextField(label) { name = fieldName, value = value ?? "", isDelayed = !realtime };
            field.RegisterValueChangedCallback(evt =>
            {
                Undo.RecordObject(config, undoName);
                apply(evt.newValue);
                EditorUtility.SetDirty(config);
                RefreshResults();
            });
            return field;
        }

        internal static Label MakeErrorLabel(string name)
        {
            Label label = new Label { name = name };
            label.style.color = Color.red;
            label.style.unityFontStyleAndWeight = FontStyle.Bold;
            label.style.whiteSpace = WhiteSpace.Normal;
            label.style.display = DisplayStyle.None;
            return label;
        }

        /// <summary>Re-reads the results of the config into every part of the window that shows them.</summary>
        internal void RefreshResults()
        {
            if (_config == null)
            {
                return;
            }

            string? error = _config.Error;
            if (_errorLabel != null)
            {
                _errorLabel.text = error ?? "";
                _errorLabel.style.display = error == null ? DisplayStyle.None : DisplayStyle.Flex;
            }

            RefreshFiles();
            foreach (RuleView view in _ruleViews)
            {
                view.Refresh();
            }

            _tree = null;
            RefreshTree();
        }

        private void RefreshFiles()
        {
            if (_config == null || _filesFoldout == null || _filesList == null)
            {
                return;
            }

            IReadOnlyList<string> paths = _config.AssetPaths;
            _filesPage = DragnetPaging.ClampPage(_filesPage, paths.Count);
            int shownStart = paths.Count == 0 ? 0 : _filesPage * DragnetPaging.ItemsPerPage + 1;
            List<string> page = DragnetPaging.GetPage(paths, _filesPage);
            SetWrappedTitle(_filesFoldout, paths.Count == 0 ? "Files (0)" : "Files (" + shownStart + "-" + (shownStart + page.Count - 1) + "/" + paths.Count + ")");
            _filesList.Clear();
            if (!_filesFoldout.value)
            {
                return;
            }

            _filesList.Add(MakePager(_filesPage, paths.Count, p => { _filesPage = p; RefreshFiles(); }));
            foreach (string path in page)
            {
                _filesList.Add(MakeWrappedLabel(path));
            }
        }

        /// <summary>A plain-text label that wraps at spaces and carries its full text as a tooltip, for paths a narrow window would cut off.</summary>
        internal static Label MakeWrappedLabel(string text)
        {
            Label label = new Label(text) { enableRichText = false, tooltip = text };
            label.style.whiteSpace = WhiteSpace.Normal;
            return label;
        }

        /// <summary>Sets a foldout's title as plain text that wraps inside a narrow window, with the full title as the tooltip.</summary>
        internal static void SetWrappedTitle(Foldout foldout, string text)
        {
            foldout.text = text;
            Toggle toggle = foldout.Q<Toggle>() ?? throw new InvalidOperationException("Foldout '" + foldout.name + "' has no toggle to hold its title.");
            toggle.tooltip = text;
            Label title = toggle.Q<Label>(className: Toggle.textUssClassName) ?? throw new InvalidOperationException("Foldout '" + foldout.name + "' has no title label.");
            title.enableRichText = false;
            title.style.whiteSpace = WhiteSpace.Normal;
            title.style.flexShrink = 1;
            title.style.minWidth = 0;
            if (title.parent != null)
            {
                title.parent.style.flexShrink = 1;
                title.parent.style.minWidth = 0;
            }
        }

        internal static VisualElement MakePager(int page, int total, Action<int> setPage)
        {
            VisualElement row = new VisualElement { name = "pager" };
            row.style.flexDirection = FlexDirection.Row;
            Button previous = new Button(() => setPage(page - 1)) { text = "<", name = "page-previous" };
            previous.SetEnabled(page > 0);
            Button next = new Button(() => setPage(page + 1)) { text = ">", name = "page-next" };
            next.SetEnabled(page < DragnetPaging.PageCount(total) - 1);
            row.Add(previous);
            row.Add(next);
            return row;
        }

        private void RefreshTree()
        {
            if (_config == null || _treeContainer == null || _treeFoldout == null)
            {
                return;
            }

            DragnetPlan plan = _config.Plan;
            SetWrappedTitle(_treeFoldout, "All Changes (" + plan.Changes.Count + (plan.ConflictCount > 0 ? ", " + plan.ConflictCount + " conflicts" : "") + ")");
            _moveAllButton?.SetEnabled(plan.Changes.Count > 0);
            _treeContainer.Clear();
            if (!_treeFoldout.value)
            {
                return;
            }

            _tree = DragnetPreviewNode.Build(System.IO.Path.GetFileName(_config.RootPath), plan.Changes);
            foreach (DragnetPreviewNode child in _tree.Children)
            {
                _treeContainer.Add(MakeNodeView(child));
            }
        }

        private VisualElement MakeNodeView(DragnetPreviewNode node)
        {
            Foldout foldout = new Foldout { name = "node:" + node.Path };
            SetWrappedTitle(foldout, node.Name + (node.Change != null && node.Change.HasConflict ? "  (conflict)" : ""));
            if (node.HasConflict)
            {
                foldout.style.color = Color.red;
            }

            if (node.IsFolder)
            {
                bool open = !_expanded.TryGetValue(node.Path, out bool stored) || stored;
                foldout.value = open;
                bool populated = false;
                void Populate()
                {
                    if (populated)
                    {
                        return;
                    }

                    populated = true;
                    foreach (DragnetPreviewNode child in node.Children)
                    {
                        foldout.Add(MakeNodeView(child));
                    }
                }

                if (open)
                {
                    Populate();
                }

                foldout.RegisterValueChangedCallback(evt =>
                {
                    if (evt.target != foldout)
                    {
                        return;
                    }

                    _expanded[node.Path] = evt.newValue;
                    if (evt.newValue)
                    {
                        Populate();
                    }
                });
            }
            else
            {
                foldout.value = false;
                bool populated = false;
                foldout.RegisterValueChangedCallback(evt =>
                {
                    if (evt.target == foldout && evt.newValue && !populated)
                    {
                        populated = true;
                        foldout.Add(MakeWrappedLabel(node.Change!.GetInfo()));
                    }
                });
            }

            return foldout;
        }

        private void SetAllExpanded(bool expanded)
        {
            if (_config == null)
            {
                return;
            }

            DragnetPreviewNode root = DragnetPreviewNode.Build(System.IO.Path.GetFileName(_config.RootPath), _config.Plan.Changes);
            SetExpanded(root, expanded);
            RefreshTree();
        }

        private void SetExpanded(DragnetPreviewNode node, bool expanded)
        {
            if (!node.IsFolder)
            {
                return;
            }

            _expanded[node.Path] = expanded;
            foreach (DragnetPreviewNode child in node.Children)
            {
                SetExpanded(child, expanded);
            }
        }

        private void MoveAll()
        {
            if (_config == null)
            {
                return;
            }

            DragnetMoveResult result;
            try
            {
                result = _config.MoveAll((fraction, message) => EditorUtility.DisplayCancelableProgressBar("Asset Dragnet", message, fraction));
            }
            finally
            {
                EditorUtility.ClearProgressBar();
            }

            foreach (string warning in result.Warnings)
            {
                Debug.LogWarning("Asset Dragnet: " + warning);
            }

            foreach (string error in result.Errors)
            {
                Debug.LogError("Asset Dragnet: " + error);
            }

            Debug.Log("Asset Dragnet: moved " + result.Moved + ", skipped " + result.Skipped + ", failed " + result.Failed + ", removed " + result.DeletedFolders.Count + " empty folders.");
            RefreshResults();
        }

        /// <summary>The view of one rule: header buttons, fields, error and its changes.</summary>
        private class RuleView
        {
            private readonly DragnetWindow _window;
            private readonly BaseDragnetConfig _config;
            private readonly DragnetRule _rule;
            private readonly int _index;
            private readonly Foldout _foldout;
            private readonly Label _error;
            private readonly Foldout _changesFoldout;
            private readonly VisualElement _changesList;
            private int _page;

            public RuleView(DragnetWindow window, BaseDragnetConfig config, DragnetRule rule, int index)
            {
                _window = window;
                _config = config;
                _rule = rule;
                _index = index;

                Root = new VisualElement { name = "rule-" + index };
                Root.style.marginTop = 4;

                _foldout = new Foldout { name = "rule-foldout-" + index, value = rule.ShowDetails };
                _foldout.RegisterValueChangedCallback(evt =>
                {
                    if (evt.target == _foldout)
                    {
                        rule.ShowDetails = evt.newValue;
                    }
                });
                Root.Add(_foldout);

                VisualElement buttons = new VisualElement();
                buttons.style.flexDirection = FlexDirection.Row;
                buttons.Add(MakeButton("+", "Insert a rule above", "rule-insert-" + index, () => { config.AddRuleAt(index); window.Build(); }, true));
                buttons.Add(MakeButton("Top", "Move to the top", "rule-top-" + index, () => { config.MoveRule(rule, Direction.Top); window.Build(); }, index > 0));
                buttons.Add(MakeButton("Up", "Move up", "rule-up-" + index, () => { config.MoveRule(rule, Direction.Up); window.Build(); }, index > 0));
                buttons.Add(MakeButton("Down", "Move down", "rule-down-" + index, () => { config.MoveRule(rule, Direction.Down); window.Build(); }, index < config.Rules.Count - 1));
                buttons.Add(MakeButton("Bottom", "Move to the bottom", "rule-bottom-" + index, () => { config.MoveRule(rule, Direction.Bottom); window.Build(); }, index < config.Rules.Count - 1));
                buttons.Add(MakeButton("Delete", "Delete this rule", "rule-delete-" + index, () => { config.RemoveRule(rule); window.Build(); }, true));
                _foldout.Add(buttons);

                _foldout.Add(window.MakeDelayedField("Name", rule.Name, "rule-name-" + index, v => rule.Name = v, config, "Rule Name Change", true));

                VisualElement divider = new VisualElement { name = "rule-divider-" + index };
                divider.style.height = 1;
                divider.style.marginTop = 8;
                divider.style.marginBottom = 4;
                divider.style.backgroundColor = new Color(0.5f, 0.5f, 0.5f, 0.6f);
                _foldout.Add(divider);

                _foldout.Add(window.MakeDelayedField("Find Regex", rule.SearchPattern, "rule-find-" + index, v => { rule.SearchPattern = v; config.RefreshChanges(); }, config, "Find Rule Change", config.RealtimePreview));
                _foldout.Add(window.MakeDelayedField("Replace Regex", rule.ReplacePattern, "rule-replace-" + index, v => { rule.ReplacePattern = v; config.RefreshChanges(); }, config, "Replace Rule Change", config.RealtimePreview));
                if (index > 0)
                {
                    Toggle only = new Toggle("Only Search Changes") { name = "rule-only-changes-" + index, value = rule.OnlySearchChanges };
                    only.RegisterValueChangedCallback(evt =>
                    {
                        Undo.RecordObject(config, "Only Search Changes Rule Change");
                        rule.OnlySearchChanges = evt.newValue;
                        EditorUtility.SetDirty(config);
                        config.RefreshChanges();
                        window.RefreshResults();
                    });
                    _foldout.Add(only);
                }

                _error = MakeErrorLabel("rule-error-" + index);
                _foldout.Add(_error);

                _changesFoldout = new Foldout { name = "rule-changes-" + index, value = false };
                _changesList = new VisualElement();
                _changesFoldout.Add(_changesList);
                _changesFoldout.RegisterValueChangedCallback(evt =>
                {
                    if (evt.target == _changesFoldout)
                    {
                        Refresh();
                    }
                });
                _foldout.Add(_changesFoldout);
            }

            public VisualElement Root { get; }

            public void Refresh()
            {
                DragnetPlan plan = _config.Plan;
                IReadOnlyList<DragnetChange> changes = _index < plan.ChangesByRule.Count ? plan.ChangesByRule[_index] : new DragnetChange[0];
                SetWrappedTitle(_foldout, "Rule #" + (_index + 1) + ": " + _rule + " (x" + changes.Count + ")");

                string? error = _rule.Error;
                _error.text = error ?? "";
                _error.style.display = error == null ? DisplayStyle.None : DisplayStyle.Flex;

                _changesFoldout.style.display = error == null && changes.Count > 0 ? DisplayStyle.Flex : DisplayStyle.None;
                _page = DragnetPaging.ClampPage(_page, changes.Count);
                List<DragnetChange> pageItems = DragnetPaging.GetPage(changes, _page);
                int start = changes.Count == 0 ? 0 : _page * DragnetPaging.ItemsPerPage + 1;
                SetWrappedTitle(_changesFoldout, "Changes (" + start + "-" + (start + pageItems.Count - 1) + "/" + changes.Count + ")");
                _changesList.Clear();
                if (!_changesFoldout.value)
                {
                    return;
                }

                _changesList.Add(MakePager(_page, changes.Count, p => { _page = p; Refresh(); }));
                foreach (DragnetChange change in pageItems)
                {
                    _changesList.Add(MakeWrappedLabel(change.GetPathBeforeRule(_index) + "   ->   " + change.GetPathAfterRule(_index)));
                }
            }

            private static Button MakeButton(string text, string tooltip, string name, Action click, bool enabled)
            {
                Button button = new Button(click) { text = text, tooltip = tooltip, name = name };
                button.SetEnabled(enabled);
                return button;
            }
        }
    }
}
