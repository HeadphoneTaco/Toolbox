using NUnit.Framework;
using UnityEngine;

namespace Toolbox.Core.Tests.PlayMode
{
    public class PauseOnEnableTests
    {
        private GameObject _a;
        private GameObject _b;

        [SetUp]
        public void SetUp()
        {
            Time.timeScale = 1;
        }

        [TearDown]
        public void TearDown()
        {
            if (_a)
            {
                Object.DestroyImmediate(_a);
            }

            if (_b)
            {
                Object.DestroyImmediate(_b);
            }

            Time.timeScale = 1;
        }

        [Test]
        public void Enable_SetsTimeScale_AndDisableRestoresIt()
        {
            _a = new GameObject("pause-a");
            _a.SetActive(false);
            _a.AddComponent<PauseOnEnable>().PauseSpeed = 0.25f;

            _a.SetActive(true);
            Assert.AreEqual(0.25f, Time.timeScale, 1e-6f);

            _a.SetActive(false);
            Assert.AreEqual(1f, Time.timeScale, 1e-6f);
        }

        [Test]
        public void StackedPauses_NewestWins_AndRemovingOldestKeepsNewest()
        {
            _a = new GameObject("pause-a");
            _a.SetActive(false);
            _a.AddComponent<PauseOnEnable>().PauseSpeed = 0.5f;
            _b = new GameObject("pause-b");
            _b.SetActive(false);
            _b.AddComponent<PauseOnEnable>().PauseSpeed = 0.1f;

            _a.SetActive(true);
            _b.SetActive(true);
            Assert.AreEqual(0.1f, Time.timeScale, 1e-6f);

            _a.SetActive(false);
            Assert.AreEqual(0.1f, Time.timeScale, 1e-6f, "newest pause still holds");

            _b.SetActive(false);
            Assert.AreEqual(1f, Time.timeScale, 1e-6f);
        }

        [Test]
        public void DestroyedWhileEnabled_RestoresTimeScale()
        {
            _a = new GameObject("pause-a");
            _a.SetActive(false);
            _a.AddComponent<PauseOnEnable>().PauseSpeed = 0f;
            _a.SetActive(true);
            Assert.AreEqual(0f, Time.timeScale);

            Object.DestroyImmediate(_a);
            Assert.AreEqual(1f, Time.timeScale, 1e-6f);
        }
    }
}
