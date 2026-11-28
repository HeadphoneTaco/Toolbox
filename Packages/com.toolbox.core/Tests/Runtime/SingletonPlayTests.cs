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
