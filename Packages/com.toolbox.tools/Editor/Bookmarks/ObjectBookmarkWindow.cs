#nullable enable
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEditor.UIElements;
using UnityEngine;
using UnityEngine.UIElements;
using Object = UnityEngine.Object;

namespace Toolbox.Tools.Editor
{
    /// <summary>
    /// Bookmarks for project assets (saved by GUID) and scene objects (saved by hierarchy path). Click a bookmark to select
    /// it, use the arrow to open an asset, drag rows to reorder, and drop an object on the field to add one.
    /// </summary>
    public sealed class ObjectBookmarkWindow : EditorWindow
    {
        private const float RowHeight = 22f;
        private const float ButtonWidth = 22f;

        private BookmarkList? _bookmarks;
        private ListView? _listView;
        private HelpBox? _emptyHelp;

        [MenuItem("Tools/Toolbox/Object Bookmarks")]
        public static void OpenWindow()
        {
            ObjectBookmarkWindow window = GetWindow<ObjectBookmarkWindow>(false, "Bookmarks");
            window.Show();
        }

        private void OnEnable()
        {
            EditorApplication.hierarchyChanged += RefreshList;
            EditorApplication.projectChanged += RefreshList;
            EditorSceneManager.sceneOpened += OnSceneOpened;
        }

        private void OnDisable()
        {
            EditorApplication.hierarchyChanged -= RefreshList;
            EditorApplication.projectChanged -= RefreshList;
            EditorSceneManager.sceneOpened -= OnSceneOpened;
        }

        private void CreateGUI()
        {
            _bookmarks = new BookmarkList(new EditorPrefsBookmarkStorage(), new BookmarkKeys(BookmarkKeys.ProjectPrefix()));
            _bookmarks.Load();
            foreach (string warning in _bookmarks.LoadWarnings)
            {
                Debug.LogWarning("ObjectBookmarks: " + warning, this);
            }

            _listView = new ListView(_bookmarks.Items, RowHeight, MakeRow, BindRow)
            {
                reorderable = true,
                reorderMode = ListViewReorderMode.Animated,
                selectionType = SelectionType.None,
                showAlternatingRowBackgrounds = AlternatingRowBackground.ContentOnly
            };
            _listView.style.flexGrow = 1;
            _listView.itemIndexChanged += (_, _) => _bookmarks.Save();

            _emptyHelp = new HelpBox("No bookmarks yet. Drop an asset or a scene object on the field below.", HelpBoxMessageType.Info);

            ObjectField addField = new ObjectField("Add New Bookmark")
            {
                objectType = typeof(Object),
                allowSceneObjects = true,
                tooltip = "Drag/drop new scene and asset objects here to bookmark them."
            };
            addField.RegisterValueChangedCallback(OnAddFieldChanged);

            rootVisualElement.Add(_emptyHelp);
            rootVisualElement.Add(_listView);
            rootVisualElement.Add(addField);
            UpdateEmptyHelp();
        }

        private void OnSceneOpened(UnityEngine.SceneManagement.Scene scene, OpenSceneMode mode)
        {
            RefreshList();
        }

        private void RefreshList()
        {
            if (_listView == null)
            {
                return;
            }

            _listView.RefreshItems();
            UpdateEmptyHelp();
        }

        private void UpdateEmptyHelp()
        {
            if (_emptyHelp != null && _bookmarks != null)
            {
                _emptyHelp.style.display = _bookmarks.Items.Count == 0 ? DisplayStyle.Flex : DisplayStyle.None;
            }
        }

        private void OnAddFieldChanged(ChangeEvent<Object> evt)
        {
            if (evt.newValue == null || _bookmarks == null)
            {
                return;
            }

            ObjectBookmark? bookmark = BookmarkResolver.Create(evt.newValue, out string? error);
            if (bookmark == null)
            {
                Debug.LogWarning("ObjectBookmarks: " + error);
            }
            else if (_bookmarks.Add(bookmark))
            {
                _listView?.RefreshItems();
            }

            // Clear the field so the next drop is a change again.
            ((ObjectField)evt.target).SetValueWithoutNotify(null);
            UpdateEmptyHelp();
        }

        private VisualElement MakeRow()
        {
            VisualElement row = new VisualElement();
            row.style.flexDirection = FlexDirection.Row;
            row.style.alignItems = Align.Stretch;

            Button select = new Button { name = "select" };
            select.style.flexGrow = 1;
            select.style.flexShrink = 1;
            select.style.unityTextAlign = TextAnchor.MiddleLeft;
            select.style.textOverflow = TextOverflow.Ellipsis;
            select.style.unityTextOverflowPosition = TextOverflowPosition.Start;
            select.style.overflow = Overflow.Hidden;

            // Unity replaces a cut-off button's tooltip with its full text unless this is off, which hid the hint.
            // It is set once the row is on a panel, because setting it earlier logs a DPI warning.
            select.RegisterCallback<AttachToPanelEvent>(_ => select.displayTooltipWhenElided = false);
            select.clicked += () => Select(row);

            Button open = new Button { name = "open", text = "↗", tooltip = "Open asset." };
            open.style.width = ButtonWidth;
            open.clicked += () => OpenAsset(row);

            Button remove = new Button { name = "remove", text = "X", tooltip = "Remove bookmark." };
            remove.style.width = ButtonWidth;
            remove.clicked += () => Remove(row);

            row.Add(select);
            row.Add(open);
            row.Add(remove);
            return row;
        }

        private void BindRow(VisualElement row, int index)
        {
            if (_bookmarks == null || index >= _bookmarks.Items.Count)
            {
                return;
            }

            ObjectBookmark bookmark = _bookmarks.Items[index];
            row.userData = index;

            bool exists = BookmarkResolver.Exists(bookmark);
            bool isAsset = bookmark.Kind == BookmarkKind.Asset;

            Button select = row.Q<Button>("select");
            select.text = BookmarkResolver.GetDisplayName(bookmark);
            select.tooltip = isAsset ? "Select asset in Project window." : "Select object in Hierarchy.";
            select.SetEnabled(exists);

            // Asset rows open the asset; scene rows that saved their scene open that scene, even while it isn't loaded.
            bool hasScene = !isAsset && !string.IsNullOrEmpty(bookmark.ScenePath);
            Button open = row.Q<Button>("open");
            open.style.display = isAsset || hasScene ? DisplayStyle.Flex : DisplayStyle.None;
            open.tooltip = isAsset ? "Open asset." : "Open scene " + BookmarkResolver.SceneName(bookmark.ScenePath ?? "") + ".";
            open.SetEnabled(isAsset ? exists : BookmarkResolver.CanOpenScene(bookmark));
        }

        private void Select(VisualElement row)
        {
            ObjectBookmark? bookmark = BookmarkAt(row);
            if (bookmark != null && !BookmarkResolver.Select(bookmark))
            {
                RefreshList();
            }
        }

        private void OpenAsset(VisualElement row)
        {
            ObjectBookmark? bookmark = BookmarkAt(row);
            if (bookmark == null)
            {
                return;
            }

            bool opened = bookmark.Kind == BookmarkKind.Asset ? BookmarkResolver.OpenAsset(bookmark) : BookmarkResolver.OpenScene(bookmark);
            if (!opened)
            {
                RefreshList();
            }
        }

        private void Remove(VisualElement row)
        {
            if (_bookmarks != null && row.userData is int index && _bookmarks.RemoveAt(index))
            {
                RefreshList();
            }
        }

        private ObjectBookmark? BookmarkAt(VisualElement row)
        {
            if (_bookmarks != null && row.userData is int index && index >= 0 && index < _bookmarks.Items.Count)
            {
                return _bookmarks.Items[index];
            }

            return null;
        }
    }
}
