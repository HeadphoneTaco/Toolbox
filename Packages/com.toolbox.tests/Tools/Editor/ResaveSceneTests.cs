#nullable enable
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using NUnit.Framework;
using Toolbox.Core.Editor;
using Toolbox.Tools.Editor.AssetResaver;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine.SceneManagement;

namespace Toolbox.Tools.Tests.Editor
{
    /// <summary>
    /// Resaves real scene files in a temporary folder under Assets/. Each test leaves the editor's open scenes and active
    /// scene as it found them.
    /// </summary>
    public class ResaveSceneTests
    {
        private const string SceneText = "%YAML 1.1\n%TAG !u! tag:unity3d.com,2011:\n--- !u!29 &1\nOcclusionCullingSettings:\n  m_ObjectHideFlags: 0\n  serializedVersion: 2\n--- !u!104 &2\nRenderSettings:\n  m_ObjectHideFlags: 0\n  serializedVersion: 10\n--- !u!157 &3\nLightmapSettings:\n  m_ObjectHideFlags: 0\n  serializedVersion: 13\n--- !u!196 &4\nNavMeshSettings:\n  serializedVersion: 2\n  m_ObjectHideFlags: 0\n";
        private static readonly DateTime OldTime = new DateTime(2001, 1, 1, 0, 0, 0, DateTimeKind.Utc);

        private string _root = "";
        private SceneSetup[] _setupBefore = new SceneSetup[0];
        private string _activeBefore = "";
        private int _countBefore;
        private readonly List<string> _readOnlyFiles = new List<string>();

        private sealed class FakePrompt : IScenePrompt
        {
            public int Asked;
            public bool Answer = true;
            public Action? OnSave;

            public bool SaveModifiedScenes()
            {
                Asked++;
                if (Answer)
                {
                    OnSave?.Invoke();
                }

                return Answer;
            }
        }

        private sealed class FakeFileOps : IResaveFileOps
        {
            public bool Answer = true;

            public bool MakeEditable(string assetPath)
            {
                return Answer;
            }
        }

        [SetUp]
        public void SetUp()
        {
            string name = "ResaveSceneTest" + Guid.NewGuid().ToString("N").Substring(0, 8);
            _root = AssetDatabase.GUIDToAssetPath(AssetDatabase.CreateFolder("Assets", name));
            _setupBefore = EditorSceneManager.GetSceneManagerSetup();
            _countBefore = SceneManager.sceneCount;
            _activeBefore = SceneManager.GetActiveScene().path + "|" + SceneManager.GetActiveScene().name;
        }

        [TearDown]
        public void TearDown()
        {
            // Close every scene the test opened (all of them live in the temporary folder), then check nothing else moved.
            for (int i = SceneManager.sceneCount - 1; i >= 0; i--)
            {
                Scene scene = SceneManager.GetSceneAt(i);
                if (scene.path.StartsWith(_root, StringComparison.Ordinal))
                {
                    EditorSceneManager.CloseScene(scene, true);
                }
            }

            foreach (string file in _readOnlyFiles)
            {
                if (File.Exists(file))
                {
                    File.SetAttributes(file, FileAttributes.Normal);
                }
            }

            AssetDatabase.DeleteAsset(_root);
            AssetDatabase.Refresh();

            Assert.That(SceneManager.sceneCount, Is.EqualTo(_countBefore), "the open scenes are as they were");
            Assert.That(SceneManager.GetActiveScene().path + "|" + SceneManager.GetActiveScene().name, Is.EqualTo(_activeBefore));
            SceneSetup[] after = EditorSceneManager.GetSceneManagerSetup();
            Assert.That(after.Select(s => s.path + s.isLoaded + s.isActive), Is.EqualTo(_setupBefore.Select(s => s.path + s.isLoaded + s.isActive)));
        }

        private string MakeScene(string name)
        {
            string path = _root + "/" + name + ".unity";
            File.WriteAllText(path, SceneText);
            AssetDatabase.ImportAsset(path);
            File.SetLastWriteTimeUtc(path, OldTime);
            return path;
        }

        private static void Drive(System.Collections.IEnumerator steps)
        {
            while (steps.MoveNext())
            {
            }
        }

        private static ResaveRunner Runner(IScenePrompt prompt, IResaveFileOps? ops = null, Action<int, int, string>? progress = null)
        {
            return new ResaveRunner(ResaveOptions.Defaults(), ops ?? new UnityResaveFileOps(), progress, prompt);
        }

        private static bool IsOpen(string path)
        {
            Scene scene = SceneManager.GetSceneByPath(path);
            return scene.IsValid() && scene.isLoaded;
        }

        [Test]
        public void Run_SceneThatIsNotOpen_IsOpenedSavedAndClosed()
        {
            string path = MakeScene("A");
            ResaveRunner runner = Runner(new FakePrompt());

            Drive(runner.Run(new[] { path }));

            Assert.That(File.GetLastWriteTimeUtc(path), Is.GreaterThan(OldTime), "the scene file was rewritten");
            Assert.That(IsOpen(path), Is.False, "a scene that was not open is closed again");
            Assert.That(runner.Result.ScenesResaved, Is.EqualTo(1));
            Assert.That(runner.Result.Resaved, Is.EqualTo(1));
            StringAssert.EndsWith("1 scene resaved.", runner.Result.ToString());
        }

        [Test]
        public void Run_SceneThatIsAlreadyOpen_StaysOpenAndActive()
        {
            string path = MakeScene("A");
            Scene open = EditorSceneManager.OpenScene(path, OpenSceneMode.Additive);
            Scene activeBefore = SceneManager.GetActiveScene();
            ResaveRunner runner = Runner(new FakePrompt());

            Drive(runner.Run(new[] { path }));

            Assert.That(File.GetLastWriteTimeUtc(path), Is.GreaterThan(OldTime));
            Assert.That(open.isLoaded, Is.True, "an open scene is not closed");
            Assert.That(SceneManager.GetActiveScene(), Is.EqualTo(activeBefore), "the active scene is unchanged");
            Assert.That(runner.Result.ScenesResaved, Is.EqualTo(1));
        }

        [Test]
        public void Run_ActiveSceneIsKept_WhenAnotherSceneIsResaved()
        {
            string openPath = MakeScene("Open");
            string otherPath = MakeScene("Other");
            Scene open = EditorSceneManager.OpenScene(openPath, OpenSceneMode.Additive);
            SceneManager.SetActiveScene(open);

            Drive(Runner(new FakePrompt()).Run(new[] { otherPath }));

            Assert.That(SceneManager.GetActiveScene(), Is.EqualTo(open));
            Assert.That(IsOpen(otherPath), Is.False);
            EditorSceneManager.CloseScene(open, true);
        }

        [Test]
        public void Run_ReadOnlySceneWithNoVersionControl_IsSkippedAsNotEditable()
        {
            string locked = MakeScene("Locked");
            File.SetAttributes(locked, FileAttributes.ReadOnly);
            _readOnlyFiles.Add(locked);
            FakePrompt prompt = new FakePrompt();
            ResaveRunner runner = Runner(prompt);

            Drive(runner.Run(new[] { locked }));

            Assert.That(runner.Result.SkippedNotEditable, Is.EqualTo(1));
            Assert.That(runner.Result.ScenesResaved, Is.EqualTo(0));
            Assert.That(File.GetLastWriteTimeUtc(locked), Is.EqualTo(OldTime));
            Assert.That(IsOpen(locked), Is.False);
            Assert.That(prompt.Asked, Is.EqualTo(0), "a scene that is skipped does not trigger the prompt");
        }

        [Test]
        public void DefaultSettings_StillSkipUnityFiles()
        {
            string path = MakeScene("A");

            List<string> paths = ResaveCollector.CollectSelection(new[] { _root }, ResaveOptions.Defaults());

            Assert.That(paths, Does.Not.Contain(path));
        }

        [Test]
        public void Run_NothingUnsaved_AsksOnceForSeveralScenes()
        {
            string a = MakeScene("A");
            string b = MakeScene("B");
            FakePrompt prompt = new FakePrompt();
            ResaveRunner runner = Runner(prompt);

            Drive(runner.Run(new[] { a, b }));

            Assert.That(prompt.Asked, Is.EqualTo(1));
            Assert.That(runner.Result.ScenesResaved, Is.EqualTo(2));
            StringAssert.EndsWith("2 scenes resaved.", runner.Result.ToString());
        }

        [Test]
        public void Run_UnsavedChangesAndPromptSave_SavesThemAndResavesTheScenes()
        {
            string openPath = MakeScene("Open");
            string otherPath = MakeScene("Other");
            Scene open = EditorSceneManager.OpenScene(openPath, OpenSceneMode.Additive);
            EditorSceneManager.MarkSceneDirty(open);
            FakePrompt prompt = new FakePrompt { OnSave = () => EditorSceneManager.SaveScene(open) };
            ResaveRunner runner = Runner(prompt);

            Drive(runner.Run(new[] { otherPath }));

            Assert.That(prompt.Asked, Is.EqualTo(1));
            Assert.That(open.isDirty, Is.False, "the prompt saved the open scene");
            Assert.That(File.GetLastWriteTimeUtc(otherPath), Is.GreaterThan(OldTime));
            Assert.That(runner.Result.ScenesResaved, Is.EqualTo(1));
            EditorSceneManager.CloseScene(open, true);
        }

        [Test]
        public void Run_UnsavedChangesAndPromptCancel_LeavesThemAndSkipsTheScenes()
        {
            string openPath = MakeScene("Open");
            string otherPath = MakeScene("Other");
            Scene open = EditorSceneManager.OpenScene(openPath, OpenSceneMode.Additive);
            EditorSceneManager.MarkSceneDirty(open);
            FakePrompt prompt = new FakePrompt { Answer = false };
            ResaveRunner runner = Runner(prompt);

            Drive(runner.Run(new[] { otherPath, openPath }));

            Assert.That(prompt.Asked, Is.EqualTo(1));
            Assert.That(open.isLoaded && open.isDirty, Is.True, "the unsaved changes are still there");
            Assert.That(File.GetLastWriteTimeUtc(otherPath), Is.EqualTo(OldTime));
            Assert.That(File.GetLastWriteTimeUtc(openPath), Is.EqualTo(OldTime));
            Assert.That(IsOpen(otherPath), Is.False);
            Assert.That(runner.Result.ScenesResaved, Is.EqualTo(0));
            Assert.That(runner.Result.ScenesSkippedByPrompt, Is.EqualTo(2));
            StringAssert.EndsWith("0 scenes resaved, 2 scenes skipped because the save prompt was cancelled.", runner.Result.ToString());
            EditorSceneManager.CloseScene(open, true);
        }

        [Test]
        public void Run_DontSaveOnOpenDirtyScene_SkipsItAndLeavesTheFileUnchanged()
        {
            string openPath = MakeScene("Open");
            byte[] bytesBefore = File.ReadAllBytes(openPath);
            Scene open = EditorSceneManager.OpenScene(openPath, OpenSceneMode.Additive);
            SceneManager.MoveGameObjectToScene(new UnityEngine.GameObject("Unsaved"), open);
            EditorSceneManager.MarkSceneDirty(open);
            FakePrompt prompt = new FakePrompt();
            ResaveRunner runner = Runner(prompt);

            Drive(runner.Run(new[] { openPath }));

            Assert.That(prompt.Asked, Is.EqualTo(1));
            Assert.That(File.ReadAllBytes(openPath), Is.EqualTo(bytesBefore), "Don't Save means the file is not written");
            Assert.That(File.GetLastWriteTimeUtc(openPath), Is.EqualTo(OldTime));
            Assert.That(open.isLoaded && open.isDirty, Is.True, "the scene stays open with its unsaved changes");
            Assert.That(open.GetRootGameObjects().Select(o => o.name), Does.Contain("Unsaved"));
            Assert.That(runner.Result.ScenesResaved, Is.EqualTo(0));
            Assert.That(runner.Result.Resaved, Is.EqualTo(0));
            Assert.That(runner.Result.ScenesSkippedUnsaved, Is.EqualTo(1));
            StringAssert.EndsWith("0 scenes resaved, 1 scene skipped because its changes were not saved.", runner.Result.ToString());
            EditorSceneManager.CloseScene(open, true);
        }

        [Test]
        public void Run_DontSaveOnOpenDirtyScene_StillResavesASceneThatIsNotOpen()
        {
            string openPath = MakeScene("Open");
            string otherPath = MakeScene("Other");
            Scene open = EditorSceneManager.OpenScene(openPath, OpenSceneMode.Additive);
            EditorSceneManager.MarkSceneDirty(open);
            ResaveRunner runner = Runner(new FakePrompt());

            Drive(runner.Run(new[] { openPath, otherPath }));

            Assert.That(File.GetLastWriteTimeUtc(openPath), Is.EqualTo(OldTime));
            Assert.That(File.GetLastWriteTimeUtc(otherPath), Is.GreaterThan(OldTime));
            Assert.That(IsOpen(otherPath), Is.False);
            Assert.That(runner.Result.ScenesResaved, Is.EqualTo(1));
            StringAssert.EndsWith("1 scene resaved, 1 scene skipped because its changes were not saved.", runner.Result.ToString());
            EditorSceneManager.CloseScene(open, true);
        }

        [Test]
        public void Run_DontSaveOnTwoOpenDirtyScenes_SummaryIsPlural()
        {
            string a = MakeScene("A");
            string b = MakeScene("B");
            Scene sceneA = EditorSceneManager.OpenScene(a, OpenSceneMode.Additive);
            Scene sceneB = EditorSceneManager.OpenScene(b, OpenSceneMode.Additive);
            EditorSceneManager.MarkSceneDirty(sceneA);
            EditorSceneManager.MarkSceneDirty(sceneB);
            ResaveRunner runner = Runner(new FakePrompt());

            Drive(runner.Run(new[] { a, b }));

            Assert.That(runner.Result.ScenesSkippedUnsaved, Is.EqualTo(2));
            StringAssert.EndsWith("0 scenes resaved, 2 scenes skipped because their changes were not saved.", runner.Result.ToString());
            EditorSceneManager.CloseScene(sceneA, true);
            EditorSceneManager.CloseScene(sceneB, true);
        }

        [Test]
        public void Run_OpenSceneWithNoUnsavedChanges_IsStillResaved()
        {
            string path = MakeScene("A");
            Scene open = EditorSceneManager.OpenScene(path, OpenSceneMode.Additive);
            ResaveRunner runner = Runner(new FakePrompt());

            Drive(runner.Run(new[] { path }));

            Assert.That(File.GetLastWriteTimeUtc(path), Is.GreaterThan(OldTime));
            Assert.That(runner.Result.ScenesSkippedUnsaved, Is.EqualTo(0));
            EditorSceneManager.CloseScene(open, true);
        }

        [Test]
        public void Run_CancelFromTheProgressBar_StopsBetweenScenesAndRestoresTheOpenScenes()
        {
            string openPath = MakeScene("Open");
            string first = MakeScene("First");
            string second = MakeScene("Second");
            Scene open = EditorSceneManager.OpenScene(openPath, OpenSceneMode.Additive);
            SceneManager.SetActiveScene(open);
            ResaveRunner runner = Runner(new FakePrompt(), null, (index, total, text) =>
            {
                if (index == 1)
                {
                    throw new ProgressBar.UserCancelledException();
                }
            });

            Drive(runner.Run(new[] { first, second }));

            Assert.That(runner.Result.Cancelled, Is.True);
            Assert.That(runner.Result.ScenesResaved, Is.EqualTo(1));
            Assert.That(File.GetLastWriteTimeUtc(first), Is.GreaterThan(OldTime), "the scene before the cancel is complete");
            Assert.That(File.GetLastWriteTimeUtc(second), Is.EqualTo(OldTime));
            Assert.That(IsOpen(first), Is.False);
            Assert.That(IsOpen(second), Is.False);
            Assert.That(open.isLoaded, Is.True);
            Assert.That(SceneManager.GetActiveScene(), Is.EqualTo(open));
            EditorSceneManager.CloseScene(open, true);
        }
    }
}
