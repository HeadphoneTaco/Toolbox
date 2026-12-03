using System.Collections;
using System.Text.RegularExpressions;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.TestTools;

namespace Toolbox.Core.Tests.PlayMode
{
    public class CursorLockAndSceneLoaderTests
    {
        private GameObject _go;
        private Scene _extra;

        [TearDown]
        public void TearDown()
        {
            if (_go)
            {
                Object.DestroyImmediate(_go);
            }

            if (_extra.IsValid())
            {
                SceneManager.UnloadSceneAsync(_extra);
            }

            Cursor.lockState = CursorLockMode.None;
            Cursor.visible = true;
        }

        private ForceCursorLock MakeLock(bool? realLock, out Animator listed)
        {
            _go = new GameObject("cursor");
            _go.SetActive(false);
            ForceCursorLock lockComponent = _go.AddComponent<ForceCursorLock>();
            listed = _go.AddComponent<Animator>();
            lockComponent.EnableWhenLockedList = new Behaviour[] { listed, null };
            lockComponent.RealLockOverride = realLock;
            return lockComponent;
        }

        [Test]
        public void ForceCursorLock_WishIsLocked_ButCursorNotReallyLocked_ListedStaysDisabled()
        {
            ForceCursorLock lockComponent = MakeLock(false, out Animator listed);

            _go.SetActive(true);

            Assert.IsTrue(lockComponent.IsLocked, "the wish to lock is on");
            Assert.IsFalse(lockComponent.IsReallyLocked);
            Assert.IsFalse(listed.enabled, "not enabled before the cursor is really locked");
            Assert.IsTrue(Cursor.visible);
        }

        // Editor only: in the editor the cursor counts as locked only after a Game view click. A player has no Game
        // view and counts a locked cursor in a focused window as locked, so there the listed behaviour starts enabled.
        [Test]
        [UnityPlatform(RuntimePlatform.WindowsEditor, RuntimePlatform.OSXEditor, RuntimePlatform.LinuxEditor)]
        public void ForceCursorLock_NoOverride_ListedDisabledAtStart_EvenIfTickedBefore()
        {
            ForceCursorLock lockComponent = MakeLock(null, out Animator listed);
            Assert.IsTrue(listed.enabled, "ticked in edit mode");

            _go.SetActive(true);

            Assert.IsFalse(lockComponent.IsReallyLocked, "nothing has clicked a Game view");
            Assert.IsFalse(listed.enabled);
        }

        [UnityTest]
        public IEnumerator ForceCursorLock_ListedBehavioursFollowTheRealState()
        {
            ForceCursorLock lockComponent = MakeLock(false, out Animator listed);
            _go.SetActive(true);
            yield return null;
            Assert.IsFalse(listed.enabled);

            lockComponent.RealLockOverride = true;
            yield return null;
            Assert.IsTrue(listed.enabled, "enabled once the cursor is really locked");
            Assert.IsFalse(Cursor.visible);

            lockComponent.RealLockOverride = false;
            yield return null;
            Assert.IsFalse(listed.enabled, "disabled when Unity frees the cursor by itself");
            Assert.IsTrue(lockComponent.IsLocked, "the wish is unchanged");
        }

        [Test]
        public void ForceCursorLock_Toggle_FreesTheListedEvenWhileReallyLocked_AndRelocks()
        {
            ForceCursorLock lockComponent = MakeLock(true, out Animator listed);
            _go.SetActive(true);
            Assert.IsTrue(listed.enabled);

            lockComponent.Toggle();
            Assert.IsFalse(lockComponent.IsLocked);
            Assert.IsFalse(listed.enabled);
            Assert.IsTrue(Cursor.visible);

            lockComponent.Toggle();
            Assert.IsTrue(lockComponent.IsLocked);
            Assert.IsTrue(listed.enabled);
        }

        [Test]
        public void AdditiveSceneLoader_EmptyName_LoadsNothing()
        {
            _go = new GameObject("loader-empty");
            _go.SetActive(false);
            AdditiveSceneLoader loader = _go.AddComponent<AdditiveSceneLoader>();
            loader.SceneName = null;
            _go.SetActive(true);

            Assert.IsNull(loader.LoadOperation);
        }

        [Test]
        public void AdditiveSceneLoader_SceneAlreadyLoaded_DoesNotLoadAgain()
        {
            _extra = SceneManager.CreateScene("AlreadyLoadedTestScene");
            _go = new GameObject("loader-loaded");
            _go.SetActive(false);
            AdditiveSceneLoader loader = _go.AddComponent<AdditiveSceneLoader>();
            loader.SceneName = "SomeFolder/AlreadyLoadedTestScene";
            _go.SetActive(true);

            Assert.IsNull(loader.LoadOperation, "matched by the last path segment, so no load starts");
        }

        [Test]
        public void AdditiveSceneLoader_UnknownScene_AttemptsALoad()
        {
            LogAssert.Expect(LogType.Error, new Regex("NotARealScene"));
            _go = new GameObject("loader-missing");
            _go.SetActive(false);
            AdditiveSceneLoader loader = _go.AddComponent<AdditiveSceneLoader>();
            loader.SceneName = "NotARealScene";

            Assert.DoesNotThrow(() => _go.SetActive(true));
        }
    }
}
