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

        [Test]
        public void ForceCursorLock_StartsLocked_ToggleFlipsListedBehaviours()
        {
            _go = new GameObject("cursor");
            _go.SetActive(false);
            ForceCursorLock lockComponent = _go.AddComponent<ForceCursorLock>();
            Animator listed = _go.AddComponent<Animator>();
            lockComponent.EnableWhenLockedList = new Behaviour[] { listed, null };

            _go.SetActive(true);
            Assert.IsTrue(lockComponent.IsLocked);
            Assert.IsTrue(listed.enabled);

            lockComponent.Toggle();
            Assert.IsFalse(lockComponent.IsLocked);
            Assert.IsFalse(listed.enabled);
            Assert.IsTrue(Cursor.visible);

            lockComponent.Toggle();
            Assert.IsTrue(lockComponent.IsLocked);
            Assert.IsTrue(listed.enabled);
            Assert.IsFalse(Cursor.visible);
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
