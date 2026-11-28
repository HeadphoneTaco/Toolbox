using System.Text.RegularExpressions;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.TestTools;

namespace Toolbox.Core.Tests.Editor
{
    public class SingletonEditTests
    {
        private class EditSingleton : Singleton<EditSingleton> { }

        private class EditSo : SingletonScriptableObject<EditSo>
        {
            internal static EditSo Get => Instance;
        }

        [SetUp]
        public void SetUp()
        {
            SingletonRegistry.ResetAll();
        }

        [TearDown]
        public void TearDown()
        {
            SingletonRegistry.ResetAll();
        }

        [Test]
        public void Instance_NotPlaying_ReturnsNullAndCreatesNothing()
        {
            LogAssert.Expect(LogType.Warning, new Regex("requested while not playing"));

            Assert.IsNull(EditSingleton.Instance);
            Assert.IsFalse(EditSingleton.Exists);
            Assert.AreEqual(0, Object.FindObjectsByType<EditSingleton>(FindObjectsSortMode.None).Length);
        }

        [Test]
        public void AppTracker_NotPlaying_ReportsNotPlaying()
        {
            Assert.IsFalse(AppTracker.IsPlaying);
        }

        [Test]
        public void ResetAll_ClearsQuittingFlagAndSubscribers()
        {
            int calls = 0;
            AppTracker.OnQuit += () => calls++;
            AppTracker.RaiseOnQuit();
            Assert.IsTrue(AppTracker.IsQuitting);
            Assert.AreEqual(1, calls);

            SingletonRegistry.ResetAll();
            Assert.IsFalse(AppTracker.IsQuitting);

            AppTracker.RaiseOnQuit();
            Assert.AreEqual(1, calls, "old subscriber must not survive a reset");
        }

        [Test]
        public void OnQuit_RaisedOnce_ThenSubscribersCleared()
        {
            int calls = 0;
            AppTracker.OnQuit += () => calls++;
            AppTracker.RaiseOnQuit();
            AppTracker.RaiseOnQuit();
            Assert.AreEqual(1, calls);
        }

        [Test]
        public void SingletonScriptableObject_CachesInstance_AndResetDropsIt()
        {
            EditSo first = EditSo.Get;
            Assert.IsNotNull(first);
            Assert.AreSame(first, EditSo.Get);

            // After a reset the cache is dropped, so the next get finds the live object again.
            SingletonRegistry.ResetAll();
            Assert.AreSame(first, EditSo.Get);

            // Once destroyed and reset, a fresh one is created rather than the stale reference.
            Object.DestroyImmediate(first);
            SingletonRegistry.ResetAll();
            EditSo second = EditSo.Get;
            Assert.IsNotNull(second);
            Assert.AreNotSame(first, second);
            Object.DestroyImmediate(second);
        }
    }
}
