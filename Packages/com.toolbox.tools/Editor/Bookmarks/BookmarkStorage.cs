#nullable enable
using System.IO;
using UnityEditor;

namespace Toolbox.Tools.Editor
{
    /// <summary>Key/value store the bookmarks are saved to. Lets tests save without touching real EditorPrefs.</summary>
    public interface IBookmarkStorage
    {
        bool HasKey(string key);

        int GetInt(string key);

        string GetString(string key);

        void SetInt(string key, int value);

        void SetString(string key, string value);

        void DeleteKey(string key);
    }

    /// <summary>Saves bookmarks in EditorPrefs, as the CoreUtils Object Bookmarks window did.</summary>
    public sealed class EditorPrefsBookmarkStorage : IBookmarkStorage
    {
        public bool HasKey(string key)
        {
            return EditorPrefs.HasKey(key);
        }

        public int GetInt(string key)
        {
            return EditorPrefs.GetInt(key);
        }

        public string GetString(string key)
        {
            return EditorPrefs.GetString(key);
        }

        public void SetInt(string key, int value)
        {
            EditorPrefs.SetInt(key, value);
        }

        public void SetString(string key, string value)
        {
            EditorPrefs.SetString(key, value);
        }

        public void DeleteKey(string key)
        {
            EditorPrefs.DeleteKey(key);
        }
    }

    /// <summary>
    /// The EditorPrefs key names. They are identical to CoreUtils' so bookmarks saved there still load:
    /// "{projectFolder}_ObjectBookmarkWindow_ItemCount" and "..._Item{n}_IsSceneObject / _GUID / _ScenePath".
    /// </summary>
    public sealed class BookmarkKeys
    {
        private readonly string _prefix;

        public BookmarkKeys(string prefix)
        {
            _prefix = prefix;
        }

        public string ItemCount => _prefix + "ObjectBookmarkWindow_ItemCount";

        /// <summary>The CoreUtils prefix: the project folder name and an underscore.</summary>
        public static string ProjectPrefix()
        {
            return Path.GetFileName(Directory.GetCurrentDirectory()) + "_";
        }

        public string IsSceneObject(int index)
        {
            return _prefix + "ObjectBookmarkWindow_Item" + index + "_IsSceneObject";
        }

        public string Guid(int index)
        {
            return _prefix + "ObjectBookmarkWindow_Item" + index + "_GUID";
        }

        public string ScenePath(int index)
        {
            return _prefix + "ObjectBookmarkWindow_Item" + index + "_ScenePath";
        }
    }
}
