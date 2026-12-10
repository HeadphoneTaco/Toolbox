#nullable enable
using System.Collections.Generic;

namespace Toolbox.Tools.Editor
{
    /// <summary>The ordered list of bookmarks, with loading from and saving to an <see cref="IBookmarkStorage"/>.</summary>
    public sealed class BookmarkList
    {
        private readonly IBookmarkStorage _storage;
        private readonly BookmarkKeys _keys;
        private readonly List<string> _loadWarnings = new List<string>();

        public BookmarkList(IBookmarkStorage storage, BookmarkKeys keys)
        {
            _storage = storage;
            _keys = keys;
        }

        /// <summary>The bookmarks in display order. The window's list view reorders this list directly, then calls <see cref="Save"/>.</summary>
        public List<ObjectBookmark> Items { get; } = new List<ObjectBookmark>();

        /// <summary>Entries that could not be loaded on the last <see cref="Load"/> (and so were dropped).</summary>
        public IReadOnlyList<string> LoadWarnings => _loadWarnings;

        public void Load()
        {
            Items.Clear();
            _loadWarnings.Clear();

            int count = _storage.HasKey(_keys.ItemCount) ? _storage.GetInt(_keys.ItemCount) : 0;
            for (int i = 0; i < count; i++)
            {
                if (!_storage.HasKey(_keys.IsSceneObject(i)))
                {
                    _loadWarnings.Add("Couldn't find the type of object for bookmark #" + i + ", so it was dropped.");
                    continue;
                }

                bool isSceneObject = _storage.GetInt(_keys.IsSceneObject(i)) == 1;
                string reference = _storage.GetString(isSceneObject ? _keys.ScenePath(i) : _keys.Guid(i));
                if (string.IsNullOrEmpty(reference))
                {
                    _loadWarnings.Add("Bookmark #" + i + " has no " + (isSceneObject ? "scene path" : "asset GUID") + ", so it was dropped.");
                    continue;
                }

                if (!isSceneObject)
                {
                    Items.Add(ObjectBookmark.ForAsset(reference));
                    continue;
                }

                // A missing key is an older bookmark with no scene; an empty value is a scene that was never saved.
                string? scene = _storage.HasKey(_keys.Scene(i)) ? _storage.GetString(_keys.Scene(i)) : null;
                Items.Add(ObjectBookmark.ForSceneObject(reference, scene));
            }
        }

        public void Save()
        {
            int previousCount = _storage.HasKey(_keys.ItemCount) ? _storage.GetInt(_keys.ItemCount) : 0;
            _storage.SetInt(_keys.ItemCount, Items.Count);

            for (int i = 0; i < Items.Count; i++)
            {
                ObjectBookmark bookmark = Items[i];
                bool isScene = bookmark.Kind == BookmarkKind.SceneObject;
                _storage.SetInt(_keys.IsSceneObject(i), isScene ? 1 : 0);
                _storage.SetString(isScene ? _keys.ScenePath(i) : _keys.Guid(i), bookmark.Reference);
                _storage.DeleteKey(isScene ? _keys.Guid(i) : _keys.ScenePath(i));
                if (isScene && bookmark.ScenePath != null)
                {
                    _storage.SetString(_keys.Scene(i), bookmark.ScenePath);
                }
                else
                {
                    _storage.DeleteKey(_keys.Scene(i));
                }
            }

            // Slots left over from a longer list would otherwise stay in EditorPrefs for good.
            for (int i = Items.Count; i < previousCount; i++)
            {
                _storage.DeleteKey(_keys.IsSceneObject(i));
                _storage.DeleteKey(_keys.Guid(i));
                _storage.DeleteKey(_keys.ScenePath(i));
                _storage.DeleteKey(_keys.Scene(i));
            }
        }

        /// <summary>Adds the bookmark and saves. Returns false (and adds nothing) when the same bookmark is already listed.</summary>
        public bool Add(ObjectBookmark bookmark)
        {
            if (Items.Contains(bookmark))
            {
                return false;
            }

            Items.Add(bookmark);
            Save();
            return true;
        }

        /// <summary>Removes the bookmark at the index and saves. Returns false when the index is out of range.</summary>
        public bool RemoveAt(int index)
        {
            if (index < 0 || index >= Items.Count)
            {
                return false;
            }

            Items.RemoveAt(index);
            Save();
            return true;
        }

        /// <summary>Moves a bookmark to a new position and saves. Returns false when either index is out of range.</summary>
        public bool Move(int fromIndex, int toIndex)
        {
            if (fromIndex < 0 || fromIndex >= Items.Count || toIndex < 0 || toIndex >= Items.Count)
            {
                return false;
            }

            ObjectBookmark bookmark = Items[fromIndex];
            Items.RemoveAt(fromIndex);
            Items.Insert(toIndex, bookmark);
            Save();
            return true;
        }
    }
}
