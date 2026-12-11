#nullable enable
using System.Collections.Generic;
using NUnit.Framework;
using Toolbox.Tools.Editor;
using UnityEditor;

namespace Toolbox.Tools.Tests.Editor
{
    public class BookmarkListTests
    {
        private const string Prefix = "BookmarkListTests_";

        private InMemoryStorage _storage = null!;
        private BookmarkKeys _keys = null!;

        [SetUp]
        public void SetUp()
        {
            _storage = new InMemoryStorage();
            _keys = new BookmarkKeys(Prefix);
        }

        [Test]
        public void Keys_MatchTheCoreUtilsFormat()
        {
            Assert.AreEqual("P_ObjectBookmarkWindow_ItemCount", new BookmarkKeys("P_").ItemCount);
            Assert.AreEqual("P_ObjectBookmarkWindow_Item3_IsSceneObject", new BookmarkKeys("P_").IsSceneObject(3));
            Assert.AreEqual("P_ObjectBookmarkWindow_Item3_GUID", new BookmarkKeys("P_").Guid(3));
            Assert.AreEqual("P_ObjectBookmarkWindow_Item3_ScenePath", new BookmarkKeys("P_").ScenePath(3));
        }

        [Test]
        public void Load_ReadsBookmarksSavedByCoreUtils()
        {
            // CoreUtils wrote the reference to BOTH the GUID and ScenePath keys for every item.
            _storage.SetInt(_keys.ItemCount, 2);
            _storage.SetInt(_keys.IsSceneObject(0), 0);
            _storage.SetString(_keys.Guid(0), "0123456789abcdef0123456789abcdef");
            _storage.SetString(_keys.ScenePath(0), "0123456789abcdef0123456789abcdef");
            _storage.SetInt(_keys.IsSceneObject(1), 1);
            _storage.SetString(_keys.Guid(1), "Root/Child");
            _storage.SetString(_keys.ScenePath(1), "Root/Child");

            BookmarkList list = new BookmarkList(_storage, _keys);
            list.Load();

            Assert.AreEqual(2, list.Items.Count);
            Assert.AreEqual(ObjectBookmark.ForAsset("0123456789abcdef0123456789abcdef"), list.Items[0]);
            Assert.AreEqual(ObjectBookmark.ForSceneObject("Root/Child"), list.Items[1]);
            Assert.AreEqual(0, list.LoadWarnings.Count);
        }

        [Test]
        public void Save_ThenLoad_RoundTripsInOrder()
        {
            BookmarkList list = new BookmarkList(_storage, _keys);
            list.Add(ObjectBookmark.ForSceneObject("A/B"));
            list.Add(ObjectBookmark.ForAsset("guid-one"));
            list.Add(ObjectBookmark.ForSceneObject("C"));

            BookmarkList reloaded = new BookmarkList(_storage, _keys);
            reloaded.Load();

            CollectionAssert.AreEqual(list.Items, reloaded.Items);
        }

        [Test]
        public void Save_WritesOnlyTheKeyThatMatchesTheKind()
        {
            BookmarkList list = new BookmarkList(_storage, _keys);
            list.Add(ObjectBookmark.ForAsset("guid-one"));
            list.Add(ObjectBookmark.ForSceneObject("A/B"));

            Assert.IsTrue(_storage.HasKey(_keys.Guid(0)));
            Assert.IsFalse(_storage.HasKey(_keys.ScenePath(0)), "CoreUtils wrote the GUID into the scene path key too");
            Assert.IsTrue(_storage.HasKey(_keys.ScenePath(1)));
            Assert.IsFalse(_storage.HasKey(_keys.Guid(1)), "CoreUtils wrote the scene path into the GUID key too");
        }

        [Test]
        public void Save_AfterRemoval_DeletesTheLeftOverKeys()
        {
            BookmarkList list = new BookmarkList(_storage, _keys);
            list.Add(ObjectBookmark.ForAsset("one"));
            list.Add(ObjectBookmark.ForAsset("two"));
            list.Add(ObjectBookmark.ForSceneObject("three"));

            Assert.IsTrue(list.RemoveAt(2));

            Assert.AreEqual(2, _storage.GetInt(_keys.ItemCount));
            Assert.IsFalse(_storage.HasKey(_keys.IsSceneObject(2)));
            Assert.IsFalse(_storage.HasKey(_keys.Guid(2)));
            Assert.IsFalse(_storage.HasKey(_keys.ScenePath(2)));
        }

        [Test]
        public void Load_SceneBookmarkSavedWithNoSceneKey_LoadsWithNoScene()
        {
            // What CoreUtils and the earlier Toolbox version saved: no _Scene key.
            _storage.SetInt(_keys.ItemCount, 1);
            _storage.SetInt(_keys.IsSceneObject(0), 1);
            _storage.SetString(_keys.ScenePath(0), "Root/Child");
            BookmarkList list = new BookmarkList(_storage, _keys);

            list.Load();

            Assert.AreEqual(1, list.Items.Count);
            Assert.IsNull(list.Items[0].ScenePath);
            Assert.AreEqual("Root/Child", Toolbox.Tools.Editor.BookmarkResolver.GetDisplayName(list.Items[0]), "an old bookmark shows the path alone");
        }

        [Test]
        public void SaveAndLoad_SceneBookmark_KeepsTheSceneUnderTheNewKey()
        {
            BookmarkList list = new BookmarkList(_storage, _keys);
            list.Add(ObjectBookmark.ForSceneObject("A/B", "Assets/New Scene.unity"));
            list.Add(ObjectBookmark.ForSceneObject("C", string.Empty));
            list.Add(ObjectBookmark.ForSceneObject("D"));

            Assert.AreEqual("P_ObjectBookmarkWindow_Item0_Scene", new BookmarkKeys("P_").Scene(0));
            Assert.AreEqual("Assets/New Scene.unity", _storage.GetString(_keys.Scene(0)));
            Assert.IsTrue(_storage.HasKey(_keys.Scene(1)), "a never-saved scene is saved as an empty value, not left out");
            Assert.IsFalse(_storage.HasKey(_keys.Scene(2)), "a bookmark with no scene writes no scene key");

            BookmarkList reloaded = new BookmarkList(_storage, _keys);
            reloaded.Load();
            CollectionAssert.AreEqual(list.Items, reloaded.Items);
        }

        [Test]
        public void Add_SamePathInDifferentScenes_IsNotADuplicate()
        {
            BookmarkList list = new BookmarkList(_storage, _keys);

            Assert.IsTrue(list.Add(ObjectBookmark.ForSceneObject("A/B", "Assets/One.unity")));
            Assert.IsTrue(list.Add(ObjectBookmark.ForSceneObject("A/B", "Assets/Two.unity")));
            Assert.IsFalse(list.Add(ObjectBookmark.ForSceneObject("A/B", "Assets/One.unity")), "same scene and path is a duplicate");
            Assert.AreEqual(2, list.Items.Count);
        }

        [Test]
        public void Remove_SceneBookmark_DeletesItsSceneKey()
        {
            BookmarkList list = new BookmarkList(_storage, _keys);
            list.Add(ObjectBookmark.ForSceneObject("A", "Assets/One.unity"));

            list.RemoveAt(0);

            Assert.IsFalse(_storage.HasKey(_keys.Scene(0)));
        }

        [Test]
        public void Add_DuplicateBookmark_IsRejected()
        {
            BookmarkList list = new BookmarkList(_storage, _keys);

            Assert.IsTrue(list.Add(ObjectBookmark.ForAsset("guid")));
            Assert.IsFalse(list.Add(ObjectBookmark.ForAsset("guid")));
            Assert.IsTrue(list.Add(ObjectBookmark.ForSceneObject("guid")), "same text but a different kind is a different bookmark");

            Assert.AreEqual(2, list.Items.Count);
        }

        [Test]
        public void RemoveAt_OutOfRange_ReturnsFalseAndKeepsItems()
        {
            BookmarkList list = new BookmarkList(_storage, _keys);
            list.Add(ObjectBookmark.ForAsset("one"));

            Assert.IsFalse(list.RemoveAt(-1));
            Assert.IsFalse(list.RemoveAt(1));
            Assert.AreEqual(1, list.Items.Count);
        }

        [Test]
        public void Move_ReordersAndSaves()
        {
            BookmarkList list = new BookmarkList(_storage, _keys);
            list.Add(ObjectBookmark.ForAsset("a"));
            list.Add(ObjectBookmark.ForAsset("b"));
            list.Add(ObjectBookmark.ForAsset("c"));

            Assert.IsTrue(list.Move(0, 2));

            BookmarkList reloaded = new BookmarkList(_storage, _keys);
            reloaded.Load();
            Assert.AreEqual("b", reloaded.Items[0].Reference);
            Assert.AreEqual("c", reloaded.Items[1].Reference);
            Assert.AreEqual("a", reloaded.Items[2].Reference);
            Assert.IsFalse(list.Move(0, 3));
        }

        [Test]
        public void Load_DropsEntriesWithoutATypeOrReference_AndSaysSo()
        {
            _storage.SetInt(_keys.ItemCount, 4);
            // #0 has no IsSceneObject key at all.
            _storage.SetInt(_keys.IsSceneObject(1), 0); // asset with no GUID: CoreUtils made a blank, broken row for this
            _storage.SetInt(_keys.IsSceneObject(2), 1); // scene object with no path
            _storage.SetInt(_keys.IsSceneObject(3), 0);
            _storage.SetString(_keys.Guid(3), "good");

            BookmarkList list = new BookmarkList(_storage, _keys);
            list.Load();

            Assert.AreEqual(1, list.Items.Count);
            Assert.AreEqual("good", list.Items[0].Reference);
            Assert.AreEqual(3, list.LoadWarnings.Count);
        }

        [Test]
        public void Load_WithNoSavedData_IsEmpty()
        {
            BookmarkList list = new BookmarkList(_storage, _keys);
            list.Load();

            Assert.AreEqual(0, list.Items.Count);
        }

        [Test]
        public void EditorPrefsStorage_RoundTripsAndCleansUp()
        {
            const string prefix = "ToolboxBookmarkTest_EditorPrefs_";
            BookmarkKeys keys = new BookmarkKeys(prefix);
            EditorPrefsBookmarkStorage storage = new EditorPrefsBookmarkStorage();
            BookmarkList list = new BookmarkList(storage, keys);
            try
            {
                list.Add(ObjectBookmark.ForAsset("guid-x"));
                list.Add(ObjectBookmark.ForSceneObject("Scene/Object"));

                BookmarkList reloaded = new BookmarkList(storage, keys);
                reloaded.Load();
                CollectionAssert.AreEqual(list.Items, reloaded.Items);
            }
            finally
            {
                list.Items.Clear();
                list.Save();
                storage.DeleteKey(keys.ItemCount);
            }

            Assert.IsFalse(EditorPrefs.HasKey(keys.ItemCount));
            Assert.IsFalse(EditorPrefs.HasKey(keys.IsSceneObject(0)));
            Assert.IsFalse(EditorPrefs.HasKey(keys.Guid(0)));
            Assert.IsFalse(EditorPrefs.HasKey(keys.ScenePath(1)));
        }

        private sealed class InMemoryStorage : IBookmarkStorage
        {
            private readonly Dictionary<string, object> _values = new Dictionary<string, object>();

            public bool HasKey(string key)
            {
                return _values.ContainsKey(key);
            }

            public int GetInt(string key)
            {
                return _values.TryGetValue(key, out object? v) && v is int i ? i : 0;
            }

            public string GetString(string key)
            {
                return _values.TryGetValue(key, out object? v) && v is string s ? s : string.Empty;
            }

            public void SetInt(string key, int value)
            {
                _values[key] = value;
            }

            public void SetString(string key, string value)
            {
                _values[key] = value;
            }

            public void DeleteKey(string key)
            {
                _values.Remove(key);
            }
        }
    }
}
