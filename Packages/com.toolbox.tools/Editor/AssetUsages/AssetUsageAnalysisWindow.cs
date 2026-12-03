#nullable enable
using System.Collections.Generic;
using System.IO;
using System.Linq;
using Toolbox.Core.Editor;
using UnityEditor;
using UnityEngine;
using UnityEngine.UIElements;
using Object = UnityEngine.Object;

namespace Toolbox.Tools.Editor.AssetUsages
{
    /// <summary>
    /// Lists every asset that something uses with its number of users, most used first, and filters the list by file type.
    /// Derived from CoreUtils AssetUsageAnalysisWindow (MIT, see Third Party Notices.md).
    /// </summary>
    public class AssetUsageAnalysisWindow : EditorWindow
    {
        public const string WindowMenuPath = "Tools/Toolbox/Asset Usage Analysis Window";

        internal const string AllTypes = "ALL";

        private const string WindowTitle = "Asset Usage Analysis";

        private readonly List<FileEntryCount> _files = new List<FileEntryCount>();
        private readonly List<FileEntryCount> _filteredFiles = new List<FileEntryCount>();
        private string _filter = AllTypes;
        private Label? _count;
        private DropdownField? _filterField;
        private ListView? _list;

        /// <summary>The rows shown now, after the file type filter.</summary>
        internal IReadOnlyList<FileEntryCount> ShownFiles => _filteredFiles;

        [MenuItem(WindowMenuPath)]
        private static void OpenWindow()
        {
            GetWindow<AssetUsageAnalysisWindow>(WindowTitle).Show();
        }

        private void OnEnable()
        {
            GuidDataService.Init();
            GuidDataService.Updated += OnDatabaseUpdated;
        }

        private void OnDisable()
        {
            GuidDataService.Updated -= OnDatabaseUpdated;
        }

        private void CreateGUI()
        {
            VisualElement root = rootVisualElement;
            root.style.paddingLeft = 6;
            root.style.paddingRight = 6;
            root.style.paddingTop = 4;

            _count = new Label { name = "count" };
            root.Add(_count);

            _filterField = new DropdownField("File Type Filter", new List<string> { AllTypes }, 0) { name = "filter" };
            _filterField.RegisterValueChangedCallback(evt =>
            {
                _filter = evt.newValue;
                ApplyFilter();
            });
            root.Add(_filterField);

            _list = new ListView
            {
                name = "files",
                fixedItemHeight = RowHeight,
                selectionType = SelectionType.None,
                makeItem = MakeRow,
                itemsSource = _filteredFiles,
            };
            _list.bindItem = BindRow;
            _list.style.flexGrow = 1;
            root.Add(_list);

            Reload();
        }

        private const int RowHeight = 20;

        private void OnDatabaseUpdated(AssetChanges changes)
        {
            Reload();
        }

        /// <summary>Reads the list from the database again and keeps the chosen file type when it still exists.</summary>
        internal void Reload()
        {
            _files.Clear();
            _files.AddRange(GuidDataService.GetFileReferences());

            List<string> types = new List<string> { AllTypes };
            types.AddRange(_files.Select(file => Path.GetExtension(file.Path)).Distinct().OrderBy(extension => extension, System.StringComparer.Ordinal));
            if (!types.Contains(_filter))
            {
                _filter = AllTypes;
            }

            if (_filterField != null)
            {
                _filterField.choices = types;
                _filterField.SetValueWithoutNotify(_filter);
            }

            ApplyFilter();
        }

        internal void SetFilter(string filter)
        {
            _filter = filter;
            _filterField?.SetValueWithoutNotify(filter);
            ApplyFilter();
        }

        private void ApplyFilter()
        {
            _filteredFiles.Clear();
            _filteredFiles.AddRange(_filter == AllTypes ? _files : _files.Where(file => Path.GetExtension(file.Path) == _filter));

            if (_count != null)
            {
                _count.text = $"{_files.Count} Referenced Assets";
            }

            if (_list != null)
            {
                _list.itemsSource = _filteredFiles;
                _list.Rebuild();
            }
        }

        private static VisualElement MakeRow()
        {
            Button button = new Button();
            button.style.unityTextAlign = TextAnchor.MiddleLeft;
            button.clicked += () =>
            {
                if (button.userData is FileEntryCount file)
                {
                    Object? asset = AssetDatabase.LoadAssetAtPath<Object>(file.Path);
                    Selection.activeObject = asset;
                    EditorGUIUtility.PingObject(asset);
                }
            };
            return button;
        }

        private void BindRow(VisualElement element, int index)
        {
            if (element is Button button && index < _filteredFiles.Count)
            {
                FileEntryCount file = _filteredFiles[index];
                button.text = $"{file.DisplayPath} ({file.ReferenceCount})";
                button.userData = file;
                button.SetEnabled(file.Exists);
            }
        }
    }
}
