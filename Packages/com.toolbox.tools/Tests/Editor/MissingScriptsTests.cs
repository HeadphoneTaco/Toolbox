#nullable enable
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using NUnit.Framework;
using Toolbox.Tools.Editor.MissingScripts;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace Toolbox.Tools.Tests.Editor
{
    public class MissingScriptsTests
    {
        private const string Folder = "Assets/_MissingScriptsTest";
        private const string PrefabPath = Folder + "/Broken.prefab";
        private const string ScenePath = Folder + "/Broken.unity";
        private const string NoSuchScriptGuid = "0123456789abcdef0123456789abcdef";

        private Scene _scene;

        [SetUp]
        public void SetUp()
        {
            CleanUp();
            AssetDatabase.CreateFolder("Assets", "_MissingScriptsTest");
            Undo.ClearAll();
        }

        [TearDown]
        public void CleanUp()
        {
            if (_scene.IsValid() && _scene.isLoaded)
            {
                EditorSceneManager.CloseScene(_scene, true);
            }

            _scene = default;
            AssetDatabase.DeleteAsset(Folder);
            AssetDatabase.Refresh();
            Undo.ClearAll();
        }

        /// <summary>
        /// YAML of a root named "X" with two missing scripts and one child also named "X" with one missing script. The
        /// scripts point at a GUID no script has.
        /// </summary>
        private static string HierarchyYaml(bool scene)
        {
            StringBuilder sb = new StringBuilder();
            sb.AppendLine("%YAML 1.1");
            sb.AppendLine("%TAG !u! tag:unity3d.com,2011:");
            AppendObject(sb, 100, 200, new[] { 300, 301 }, 0, new[] { 210 });
            AppendObject(sb, 110, 210, new[] { 310 }, 200, new int[0]);
            foreach (int id in new[] { 300, 301 })
            {
                AppendMissing(sb, id, 100);
            }

            AppendMissing(sb, 310, 110);
            if (scene)
            {
                sb.AppendLine("--- !u!1660057539 &9223372036854775807");
                sb.AppendLine("SceneRoots:");
                sb.AppendLine("  m_ObjectHideFlags: 0");
                sb.AppendLine("  m_Roots:");
                sb.AppendLine("  - {fileID: 200}");
            }

            return sb.ToString();
        }

        private static void AppendObject(StringBuilder sb, int goId, int transformId, int[] scripts, int father, int[] children)
        {
            sb.AppendLine($"--- !u!1 &{goId}");
            sb.AppendLine("GameObject:");
            sb.AppendLine("  m_ObjectHideFlags: 0");
            sb.AppendLine("  serializedVersion: 6");
            sb.AppendLine("  m_Component:");
            sb.AppendLine($"  - component: {{fileID: {transformId}}}");
            foreach (int script in scripts)
            {
                sb.AppendLine($"  - component: {{fileID: {script}}}");
            }

            sb.AppendLine("  m_Layer: 0");
            sb.AppendLine("  m_Name: X");
            sb.AppendLine("  m_IsActive: 1");
            sb.AppendLine($"--- !u!4 &{transformId}");
            sb.AppendLine("Transform:");
            sb.AppendLine("  m_ObjectHideFlags: 0");
            sb.AppendLine($"  m_GameObject: {{fileID: {goId}}}");
            sb.AppendLine("  m_LocalRotation: {x: 0, y: 0, z: 0, w: 1}");
            sb.AppendLine("  m_LocalPosition: {x: 0, y: 0, z: 0}");
            sb.AppendLine("  m_LocalScale: {x: 1, y: 1, z: 1}");
            sb.AppendLine(children.Length == 0 ? "  m_Children: []" : "  m_Children:");
            foreach (int child in children)
            {
                sb.AppendLine($"  - {{fileID: {child}}}");
            }

            sb.AppendLine($"  m_Father: {{fileID: {father}}}");
        }

        private static void AppendMissing(StringBuilder sb, int id, int goId)
        {
            sb.AppendLine($"--- !u!114 &{id}");
            sb.AppendLine("MonoBehaviour:");
            sb.AppendLine("  m_ObjectHideFlags: 0");
            sb.AppendLine($"  m_GameObject: {{fileID: {goId}}}");
            sb.AppendLine("  m_Enabled: 1");
            sb.AppendLine("  m_EditorHideFlags: 0");
            sb.AppendLine($"  m_Script: {{fileID: 11500000, guid: {NoSuchScriptGuid}, type: 3}}");
            sb.AppendLine("  m_Name: ");
            sb.AppendLine("  m_EditorClassIdentifier: ");
        }

        private static void WriteAsset(string path, string text)
        {
            File.WriteAllText(path, text);
            AssetDatabase.ImportAsset(path, ImportAssetOptions.ForceSynchronousImport);
        }

        private MissingScriptRoot OpenBrokenScene()
        {
            WriteAsset(ScenePath, HierarchyYaml(true));
            _scene = EditorSceneManager.OpenScene(ScenePath, OpenSceneMode.Additive);
            MissingScriptReport report = MissingScriptFinder.FindInScenes();
            return report.Roots.Single(r => r.Root.scene == _scene);
        }

        private static int MissingIn(Scene scene)
        {
            return MissingScriptFinder.FindInScenes().Roots.Where(r => r.Root.scene == scene).Sum(r => r.Entries.Count);
        }

        [Test]
        public void Scene_FindsEveryMissingScript_WithDisplayPaths()
        {
            MissingScriptRoot root = OpenBrokenScene();

            Assert.AreEqual(3, root.Entries.Count);
            CollectionAssert.AreEqual(new[] { "X #2", "X #3", "X/X #2" }, root.Entries.Select(e => e.DisplayPath).ToArray());
        }

        [Test]
        public void Scene_Totals_CountMissingAndSearchedObjects()
        {
            OpenBrokenScene();
            MissingScriptReport report = MissingScriptFinder.FindInScenes();

            Assert.GreaterOrEqual(report.MissingTotal, 3);
            Assert.GreaterOrEqual(report.SearchTotal, 2);
            Assert.AreEqual(report.Roots.Sum(r => r.Entries.Count), report.MissingTotal);
        }

        [Test]
        public void DisplayPath_ChildNamedLikeTheRoot_KeepsItsName()
        {
            // CoreUtils replaced the root's name inside the full path as text, so "X/X" became "X/" and lost the child.
            GameObject root = new GameObject("X");
            GameObject child = new GameObject("X");
            child.transform.SetParent(root.transform, false);
            try
            {
                Assert.AreEqual("X/X #2", MissingScriptFinder.DisplayPath(child, root, 1));
                Assert.AreEqual("X #1", MissingScriptFinder.DisplayPath(root, root, 0));
            }
            finally
            {
                Object.DestroyImmediate(root);
            }
        }

        [Test]
        public void FindInObjects_SkipsDestroyedAndNullRoots()
        {
            GameObject gone = new GameObject("Gone");
            Object.DestroyImmediate(gone);

            MissingScriptReport report = MissingScriptFinder.FindInObjects(new[] { gone, null! });

            Assert.AreEqual(0, report.SearchTotal);
            Assert.AreEqual(0, report.Roots.Count);
        }

        [Test]
        public void Scene_Remove_RemovesAllAndRecordsOneNamedUndoStep()
        {
            OpenBrokenScene();
            int before = Undo.GetCurrentGroup();

            int removed = MissingScriptRemover.RemoveFromScene(MissingScriptFinder.FindInScenes());

            Assert.AreEqual(3, removed);
            Assert.AreEqual(0, MissingIn(_scene));
            Assert.AreEqual(MissingScriptRemover.UndoName, Undo.GetCurrentGroupName());
            Assert.AreEqual(before + 1, Undo.GetCurrentGroup(), "exactly one undo group");
        }

        [Test]
        public void Scene_Undo_RestoresTheMissingScripts_Redo_RemovesThemAgain()
        {
            OpenBrokenScene();
            MissingScriptRemover.RemoveFromScene(MissingScriptFinder.FindInScenes());

            Undo.PerformUndo();
            Assert.AreEqual(3, MissingIn(_scene), "one undo restores all three");

            Undo.PerformRedo();
            Assert.AreEqual(0, MissingIn(_scene));
        }

        [Test]
        public void Scene_Remove_MarksTheSceneDirty()
        {
            OpenBrokenScene();
            EditorSceneManager.SaveScene(_scene);
            Assert.IsFalse(_scene.isDirty);

            MissingScriptRemover.RemoveFromScene(MissingScriptFinder.FindInScenes());

            Assert.IsTrue(_scene.isDirty);
        }

        [Test]
        public void Prefabs_FindsMissingScripts_WithAssetPath()
        {
            WriteAsset(PrefabPath, HierarchyYaml(false));

            MissingScriptReport report = MissingScriptFinder.FindInPrefabs(new[] { PrefabPath });

            Assert.AreEqual(1, report.Roots.Count);
            Assert.AreEqual(PrefabPath, report.Roots[0].AssetPath);
            Assert.AreEqual(3, report.MissingTotal);
            Assert.AreEqual(2, report.SearchTotal);
        }

        [Test]
        public void Prefabs_NonPrefabPath_IsSkippedWithoutError()
        {
            MissingScriptReport report = MissingScriptFinder.FindInPrefabs(new[] { Folder, "Assets/NoSuchFile.prefab" });

            Assert.AreEqual(0, report.SearchTotal);
            Assert.AreEqual(0, report.Roots.Count);
        }

        [Test]
        public void Prefabs_Remove_SavesThePrefabWithoutTheScripts()
        {
            WriteAsset(PrefabPath, HierarchyYaml(false));
            MissingScriptReport report = MissingScriptFinder.FindInPrefabs(new[] { PrefabPath });

            int removed = MissingScriptRemover.RemoveFromPrefabs(report, out List<string> skipped);

            Assert.AreEqual(3, removed);
            Assert.AreEqual(0, skipped.Count);
            Assert.AreEqual(0, MissingScriptFinder.FindInPrefabs(new[] { PrefabPath }).MissingTotal);
            StringAssert.DoesNotContain(NoSuchScriptGuid, File.ReadAllText(PrefabPath), "the saved file no longer points at the missing script");
        }

        [Test]
        public void Prefabs_Remove_LeavesPrefabsOutsideAssetsAlone()
        {
            GameObject go = new GameObject("PackagePrefab");
            try
            {
                MissingScriptReport report = new MissingScriptReport();
                MissingScriptRoot root = new MissingScriptRoot(go, "Packages/com.toolbox.tools/Nope.prefab");
                report.Roots.Add(root);

                int removed = MissingScriptRemover.RemoveFromPrefabs(report, out List<string> skipped);

                Assert.AreEqual(0, removed);
                CollectionAssert.AreEqual(new[] { "Packages/com.toolbox.tools/Nope.prefab" }, skipped);
            }
            finally
            {
                Object.DestroyImmediate(go);
            }
        }

        [Test]
        public void Prefabs_ProgressCancel_StopsAndFlagsTheReport()
        {
            WriteAsset(PrefabPath, HierarchyYaml(false));
            string[] paths = Enumerable.Repeat(PrefabPath, MissingScriptFinder.ProgressThreshold + 1).ToArray();
            int calls = 0;

            MissingScriptReport report = MissingScriptFinder.FindInPrefabs(paths, (i, total, name) =>
            {
                calls++;
                return true;
            });

            Assert.IsTrue(report.Cancelled);
            Assert.AreEqual(1, calls);
            Assert.AreEqual(1, report.Roots.Count);
        }
    }
}
