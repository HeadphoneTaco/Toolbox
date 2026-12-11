using System.Collections;
using System.Text.RegularExpressions;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.TestTools;

namespace Toolbox.Core.Tests.PlayMode
{
    public class SingletonPlayTests
    {
        private class PlaySingleton : Singleton<PlaySingleton> { }

        [SetUp]
        public void SetUp()
        {
            SingletonRegistry.ResetAll();
        }

        [TearDown]
        public void TearDown()
        {
            foreach (PlaySingleton s in Object.FindObjectsByType<PlaySingleton>(FindObjectsSortMode.None))
            {
                Object.DestroyImmediate(s.gameObject);
            }

            foreach (AppTracker t in Object.FindObjectsByType<AppTracker>(FindObjectsSortMode.None))
            {
                Object.DestroyImmediate(t.gameObject);
            }

            SingletonRegistry.ResetAll();
        }

        [Test]
        public void AppTracker_ReportsPlayingAndNotQuitting()
        {
            Assert.IsTrue(AppTracker.IsPlaying);
            Assert.IsFalse(AppTracker.IsQuitting);
        }

        [Test]
        public void Instance_CreatesOnceAndReturnsSame()
        {
            PlaySingleton a = PlaySingleton.Instance;
            Assert.IsNotNull(a);
            Assert.AreSame(a, PlaySingleton.Instance);
            Assert.IsTrue(PlaySingleton.Exists);
            Assert.AreEqual(1, Object.FindObjectsByType<PlaySingleton>(FindObjectsSortMode.None).Length);
        }

        [Test]
        public void Instance_FindsExistingSceneObject()
        {
            var go = new GameObject("existing");
            PlaySingleton existing = go.AddComponent<PlaySingleton>();
            SingletonRegistry.ResetAll();
            LogAssert.Expect(LogType.Log, new Regex("Using instance already created"));

            Assert.AreSame(existing, PlaySingleton.Instance);
        }

        [Test]
        public void Instance_NeverCreatesDuringQuit()
        {
            AppTracker.RaiseOnQuit();
            LogAssert.Expect(LogType.Warning, new Regex("already destroyed on application quit"));

            Assert.IsNull(PlaySingleton.Instance);
            Assert.IsFalse(PlaySingleton.Exists);
            Assert.AreEqual(0, Object.FindObjectsByType<PlaySingleton>(FindObjectsSortMode.None).Length);
        }

        private class PrefabSingleton : Singleton<PrefabSingleton> { }

#if UNITY_EDITOR
        // Editor only: the prefab is made in a temporary Assets/Resources folder and deleted afterwards, so
        // no test asset ships in a player build (Unity packs every Resources folder into builds).
        [Test]
        [UnityPlatform(RuntimePlatform.WindowsEditor, RuntimePlatform.OSXEditor, RuntimePlatform.LinuxEditor)]
        public void Instance_LoadsPrefabFromResourcesWithSameName()
        {
            const string folder = "Assets/Resources";
            const string path = folder + "/PrefabSingleton.prefab";
            bool madeFolder = !UnityEditor.AssetDatabase.IsValidFolder(folder);
            if (madeFolder)
            {
                UnityEditor.AssetDatabase.CreateFolder("Assets", "Resources");
            }

            PrefabSingleton instance = null;
            try
            {
                var template = new GameObject("PrefabSingleton");
                new GameObject("FromPrefabMarker").transform.SetParent(template.transform);
                UnityEditor.PrefabUtility.SaveAsPrefabAsset(template, path);
                Object.DestroyImmediate(template);

                instance = PrefabSingleton.Instance;

                Assert.IsNotNull(instance);
                Assert.AreEqual("PrefabSingleton (singleton)", instance.name);
                Assert.IsNotNull(instance.transform.Find("FromPrefabMarker"), "child from the prefab must be present");
            }
            finally
            {
                if (instance != null)
                {
                    Object.DestroyImmediate(instance.gameObject);
                }

                UnityEditor.AssetDatabase.DeleteAsset(path);
                if (madeFolder)
                {
                    UnityEditor.AssetDatabase.DeleteAsset(folder);
                }
            }
        }
#endif

        [Test]
        public void Duplicate_LogsErrorsForBothSingletons()
        {
            var first = new GameObject("first").AddComponent<PlaySingleton>();
            Assert.IsNotNull(first);

            LogAssert.Expect(LogType.Error, new Regex("Something went really wrong. Duplicate PlaySingleton singleton found"));
            LogAssert.Expect(LogType.Error, new Regex("Duplicate singleton: second"));
            var second = new GameObject("second").AddComponent<PlaySingleton>();

            Assert.IsNotNull(second);
            Assert.AreSame(first, PlaySingleton.Instance);
        }

        [Test]
        public void QuitHandler_WithLiveTracker_RaisesEventAndBlocksCreation()
        {
            // Application.quitting is subscribed to the same RaiseOnQuit handler called here.
            Assert.IsNotNull(AppTracker.Instance);
            int calls = 0;
            AppTracker.OnQuit += () => calls++;

            AppTracker.RaiseOnQuit();

            Assert.AreEqual(1, calls);
            Assert.IsTrue(AppTracker.IsQuitting);
            LogAssert.Expect(LogType.Warning, new Regex("already destroyed on application quit"));
            Assert.IsNull(PlaySingleton.Instance);
            Assert.AreEqual(0, Object.FindObjectsByType<PlaySingleton>(FindObjectsSortMode.None).Length);
        }

        [Test]
        public void Reset_AllowsCreatingAgainAfterQuit()
        {
            AppTracker.RaiseOnQuit();
            SingletonRegistry.ResetAll();

            Assert.IsFalse(AppTracker.IsQuitting);
            Assert.IsNotNull(PlaySingleton.Instance);
        }

        [Test]
        public void Reset_DropsStaleInstance()
        {
            PlaySingleton first = PlaySingleton.Instance;
            SingletonRegistry.ResetAll();
            Object.DestroyImmediate(first.gameObject);

            PlaySingleton second = PlaySingleton.Instance;
            Assert.IsNotNull(second);
            Assert.AreNotSame(first, second);
        }

        [UnityTest]
        public IEnumerator AppTrackerInstance_Destroyed_RaisesEventAndSetsQuitting()
        {
            int calls = 0;
            AppTracker tracker = AppTracker.Instance;
            Assert.IsNotNull(tracker);
            AppTracker.OnQuit += () => calls++;
            yield return null;

            Object.Destroy(tracker.gameObject);
            yield return null;

            Assert.IsTrue(AppTracker.IsQuitting);
            Assert.AreEqual(1, calls);
        }
    }
}
