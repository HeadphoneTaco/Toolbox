using System.Collections.Generic;
using System.IO;
using System.Linq;
using NUnit.Framework;
using UnityEditor;
using UnityEngine;
using UnityEngine.UIElements;
using Object = UnityEngine.Object;

namespace Toolbox.Core.Tests.Editor
{
    /// <summary>Buckets refill from their folders, the watcher obeys the settings switch, and the inspector builds.</summary>
    public class AssetBucketTests
    {
        private const string Root = "Assets/_BucketTests";
        private const string Source = Root + "/Source";

        private bool _originalDisable;

        [SetUp]
        public void SetUp()
        {
            _originalDisable = Core.Editor.ToolboxSettings.DisableAssetBucketScanning;
            Core.Editor.ToolboxSettings.DisableAssetBucketScanning = false;
            AssetDatabase.DeleteAsset(Root);
            AssetDatabase.CreateFolder("Assets", "_BucketTests");
            AssetDatabase.CreateFolder(Root, "Source");
        }

        [TearDown]
        public void TearDown()
        {
            Core.Editor.ToolboxSettings.DisableAssetBucketScanning = _originalDisable;
            AssetDatabase.DeleteAsset(Root);
            AssetDatabase.Refresh();
        }

        private static string WriteText(string name)
        {
            string path = Source + "/" + name + ".txt";
            File.WriteAllText(path, name);
            AssetDatabase.ImportAsset(path);
            return path;
        }

        private static T MakeBucket<T>() where T : BaseAssetBucket
        {
            T bucket = ScriptableObject.CreateInstance<T>();
            AssetDatabase.CreateAsset(bucket, Root + "/" + typeof(T).Name + ".asset");
            AssetDatabase.Refresh();
            bucket.EDITOR_Sources.Clear();
            bucket.EDITOR_Sources.Add(AssetDatabase.LoadAssetAtPath<Object>(Source));
            bucket.EDITOR_SourcesUpdated();
            return bucket;
        }

        private static Core.Editor.AssetChanges Imported(params string[] paths)
        {
            return new Core.Editor.AssetChanges(paths, null, null, null);
        }

        [Test]
        public void FindReferencesFillsBucketFromFolder()
        {
            WriteText("alpha");
            WriteText("beta");
            TextAssetBucket bucket = MakeBucket<TextAssetBucket>();

            Assert.IsTrue(Core.Editor.AssetBucketWatcher.FindReferences(bucket));

            Assert.AreEqual(2, bucket.Items.Length);
            Assert.IsNotNull(bucket.Get("ALPHA"));
            Assert.IsTrue(bucket.Has("beta"));
            Assert.IsFalse(bucket.Has("gamma"));
        }

        [Test]
        public void FindReferencesWithNoSourceFolderFindsNothing()
        {
            WriteText("alpha");
            TextAssetBucket bucket = MakeBucket<TextAssetBucket>();
            bucket.EDITOR_Sources.Clear();
            bucket.EDITOR_SourcesUpdated();

            Core.Editor.AssetBucketWatcher.FindReferences(bucket);

            Assert.AreEqual(0, bucket.AssetRefs.Count);
        }

        [Test]
        public void WatcherRefillsBucketWhenFileIsAddedToItsFolder()
        {
            WriteText("alpha");
            TextAssetBucket bucket = MakeBucket<TextAssetBucket>();
            Core.Editor.AssetBucketWatcher.FindReferences(bucket);
            Assert.AreEqual(1, bucket.AssetRefs.Count);

            string added = WriteText("beta");
            Core.Editor.AssetBucketWatcher.OnDatabaseChanged(Imported(added));

            Assert.AreEqual(2, bucket.AssetRefs.Count);
        }

        [Test]
        public void WatcherRefillsBucketWhenFileIsDeleted()
        {
            WriteText("alpha");
            string beta = WriteText("beta");
            TextAssetBucket bucket = MakeBucket<TextAssetBucket>();
            Core.Editor.AssetBucketWatcher.FindReferences(bucket);
            Assert.AreEqual(2, bucket.AssetRefs.Count);

            AssetDatabase.DeleteAsset(beta);
            Core.Editor.AssetBucketWatcher.OnDatabaseChanged(new Core.Editor.AssetChanges(null, new[] { beta }, null, null));

            Assert.AreEqual(1, bucket.AssetRefs.Count);
        }

        [Test]
        public void WatcherDoesNothingWhenScanningIsSwitchedOff()
        {
            WriteText("alpha");
            TextAssetBucket bucket = MakeBucket<TextAssetBucket>();
            Core.Editor.AssetBucketWatcher.FindReferences(bucket);

            Core.Editor.ToolboxSettings.DisableAssetBucketScanning = true;
            string added = WriteText("beta");
            Core.Editor.AssetBucketWatcher.OnDatabaseChanged(Imported(added));

            Assert.AreEqual(1, bucket.AssetRefs.Count);

            Core.Editor.ToolboxSettings.DisableAssetBucketScanning = false;
            Core.Editor.AssetBucketWatcher.OnDatabaseChanged(Imported(added));

            Assert.AreEqual(2, bucket.AssetRefs.Count);
        }

        [Test]
        public void WatcherSkipsBucketsSetToManualUpdate()
        {
            WriteText("alpha");
            TextAssetBucket bucket = MakeBucket<TextAssetBucket>();
            Core.Editor.AssetBucketWatcher.FindReferences(bucket);
            bucket.ManualUpdate = true;

            string added = WriteText("beta");
            Core.Editor.AssetBucketWatcher.OnDatabaseChanged(Imported(added));

            Assert.AreEqual(1, bucket.AssetRefs.Count);
        }

        [Test]
        public void ObjectBucketRefusesFolders()
        {
            ObjectBucket bucket = MakeBucket<ObjectBucket>();
            Object folder = AssetDatabase.LoadAssetAtPath<Object>(Source);

            Assert.IsFalse(bucket.EDITOR_CanAdd(folder));
            Assert.IsTrue(bucket.EDITOR_CanAdd(AssetDatabase.LoadAssetAtPath<Object>(WriteText("alpha"))));
        }

        [Test]
        public void GameVariableBucketFillsWithGameVariables()
        {
            GameVariableInt variable = ScriptableObject.CreateInstance<GameVariableInt>();
            AssetDatabase.CreateAsset(variable, Source + "/Score.asset");
            GameVariableBucket bucket = MakeBucket<GameVariableBucket>();

            Core.Editor.AssetBucketWatcher.FindReferences(bucket);

            Assert.AreEqual(1, bucket.Items.Length);
            Assert.AreSame(variable, bucket.Get("score"));
        }

        [Test]
        public void PrefabBucketAndPrefabReferenceBucketFillWithPrefabs()
        {
            GameObject go = new GameObject("Crate");
            PrefabUtility.SaveAsPrefabAsset(go, Source + "/Crate.prefab");
            Object.DestroyImmediate(go);
            AssetDatabase.ImportAsset(Source + "/Crate.prefab");

            PrefabBucket prefabs = MakeBucket<PrefabBucket>();
            Core.Editor.AssetBucketWatcher.FindReferences(prefabs);
            Assert.AreEqual(1, prefabs.Items.Length);
            Assert.IsNotNull(prefabs.Get("crate"));

            PrefabReferenceBucket refs = ScriptableObject.CreateInstance<PrefabReferenceBucket>();
            AssetDatabase.CreateAsset(refs, Root + "/Refs.asset");
            AssetDatabase.Refresh();
            refs.EDITOR_Sources.Clear();
            refs.EDITOR_Sources.Add(AssetDatabase.LoadAssetAtPath<Object>(Source));
            refs.EDITOR_SourcesUpdated();
            Core.Editor.AssetBucketWatcher.FindReferences(refs);
            Assert.AreEqual(1, refs.AssetRefs.Count);
            Assert.IsTrue(refs.Has("crate"));
            Assert.IsNotNull(refs.Get("crate"));

            // A forced refresh keeps the same single entry.
            Core.Editor.AssetBucketWatcher.FindReferences(refs, null, true);
            Assert.AreEqual(1, refs.AssetRefs.Count);
        }

        private class TestInstanceBucket : PrefabInstanceBucket<GameObject>
        {
        }

        [Test]
        public void GetOrCreateReturnsTheExistingInstanceWhenOneExists()
        {
            GameObject prefab = new GameObject("Thing");
            TestInstanceBucket bucket = ScriptableObject.CreateInstance<TestInstanceBucket>();
            bucket.AssetRefs.Add(new AssetReference(prefab, "Thing", ""));

            GameObject first = bucket.GetOrCreate("thing");
            GameObject second = bucket.GetOrCreate("thing");

            Assert.IsNotNull(first);
            Assert.AreNotSame(prefab, first);
            Assert.AreSame(first, second);
            Assert.IsNull(bucket.GetOrCreate("missing"));

            Object.DestroyImmediate(first);
            Object.DestroyImmediate(prefab);
            Object.DestroyImmediate(bucket);
        }

        [Test]
        public void SceneBucketItemNamesDropFolderAndExtension()
        {
            SceneBucket bucket = ScriptableObject.CreateInstance<SceneBucket>();
            SerializedObject so = new SerializedObject(bucket);
            SerializedProperty items = so.FindProperty("_items");
            items.arraySize = 1;
            items.GetArrayElementAtIndex(0).stringValue = "Assets/Scenes/Main.unity";
            so.ApplyModifiedPropertiesWithoutUndo();

            CollectionAssert.AreEqual(new[] { "Main" }, bucket.ItemNames);
            Assert.IsTrue(bucket.Has("main"));

            Object.DestroyImmediate(bucket);
        }

        [Test]
        public void InspectorShowsManualUpdateOrTheScanningNote()
        {
            TextAssetBucket bucket = MakeBucket<TextAssetBucket>();
            UnityEditor.Editor editor = UnityEditor.Editor.CreateEditor(bucket);
            try
            {
                VisualElement on = editor.CreateInspectorGUI();
                Assert.IsNotNull(on.Q<Toggle>("ManualUpdate"));
                Assert.IsNotNull(on.Q<Button>("ForceRefresh"));
                Assert.IsNotNull(on.Q<Button>("AddSource"));

                Core.Editor.ToolboxSettings.DisableAssetBucketScanning = true;
                VisualElement off = editor.CreateInspectorGUI();
                Assert.IsNull(off.Q<Toggle>("ManualUpdate"));
                Assert.IsNotNull(off.Q<Button>("ForceRefresh"));
                Assert.IsNotNull(off.Q<HelpBox>());
            }
            finally
            {
                Object.DestroyImmediate(editor);
            }
        }

        [Test]
        public void InspectorListsAssetsAndFlagsNameCollisions()
        {
            WriteText("alpha");
            TextAssetBucket bucket = MakeBucket<TextAssetBucket>();
            Core.Editor.AssetBucketWatcher.FindReferences(bucket);
            UnityEditor.Editor editor = UnityEditor.Editor.CreateEditor(bucket);
            try
            {
                VisualElement ui = editor.CreateInspectorGUI();
                Assert.AreEqual("Asset List (x1)", ui.Q<Foldout>("AssetFoldout").text);
                Assert.AreEqual(0, ui.Query<HelpBox>().ToList().Count(h => h.text == Core.Editor.BucketInspectorBuilder.CollisionNote));
            }
            finally
            {
                Object.DestroyImmediate(editor);
            }

            List<Core.Editor.BucketRow> rows = new List<Core.Editor.BucketRow>
            {
                new Core.Editor.BucketRow("a", "x", null),
                new Core.Editor.BucketRow("A", "y", null),
                new Core.Editor.BucketRow("b", "z", null),
            };
            Assert.AreEqual(2, Core.Editor.BucketInspectorBuilder.FindDuplicates(rows).Count);
        }

        [Test]
        public void SourceChangeIsOneUndoStepThatUndoRestores()
        {
            TextAssetBucket bucket = MakeBucket<TextAssetBucket>();
            int before = bucket.EDITOR_Sources.Count;
            Undo.IncrementCurrentGroup();
            int groupBefore = Undo.GetCurrentGroup();

            Core.Editor.BucketInspectorBuilder.RunUndoable(bucket, "Change Bucket Source", () =>
            {
                bucket.EDITOR_Sources.Add(null);
                bucket.EDITOR_Sources.Add(null);
            });

            Assert.AreEqual(before + 2, bucket.EDITOR_Sources.Count);
            Assert.AreEqual("Change Bucket Source", Undo.GetCurrentGroupName());
            Undo.PerformUndo();
            Assert.AreEqual(before, bucket.EDITOR_Sources.Count);
            Assert.GreaterOrEqual(Undo.GetCurrentGroup(), groupBefore);
        }
    }
}
