using System.Collections;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.TestTools;

namespace Toolbox.Core.Tests.PlayMode
{
    public class LifecycleDestroyHideTests
    {
        private GameObject _go;

        [TearDown]
        public void TearDown()
        {
            if (_go)
            {
                Object.DestroyImmediate(_go);
            }
        }

        [UnityTest]
        public IEnumerator DestroyAfterTime_DestroysAfterTheDelay_NotBefore()
        {
            _go = new GameObject("destroy-after");
            _go.AddComponent<DestroyAfterTime>().Seconds = 0.4f;

            yield return null;
            yield return null;
            Assert.IsTrue(_go, "still alive shortly after start");

            yield return new WaitForSeconds(0.6f);
            Assert.IsFalse(_go, "destroyed once the delay has passed");
        }

        [UnityTest]
        public IEnumerator DestroyOnAwake_DestroysTheObject()
        {
            _go = new GameObject("destroy-awake");
            _go.AddComponent<DestroyOnAwake>();

            yield return null;
            Assert.IsFalse(_go);
        }

        [UnityTest]
        public IEnumerator HideOnAwake_DeactivatesTheObject()
        {
            _go = new GameObject("hide-awake");
            _go.AddComponent<HideOnAwake>();

            yield return null;
            Assert.IsTrue(_go);
            Assert.IsFalse(_go.activeSelf);
        }

        [Test]
        public void DisableInRelease_StaysActiveInTheEditor()
        {
            // The editor reports Debug.isDebugBuild as true, so only the "stays active" branch can run here.
            Assert.IsTrue(Debug.isDebugBuild);
            _go = new GameObject("disable-release");
            _go.AddComponent<DisableInRelease>();

            Assert.IsTrue(_go.activeSelf);
        }

#if UNITY_EDITOR
        [Test]
        public void DisableInBuild_PostprocessDeactivatesEnabledComponents_AndSkipsDisabledOnes()
        {
            _go = new GameObject("disable-build");
            DisableInBuild enabledItem = _go.AddComponent<DisableInBuild>();
            GameObject other = new GameObject("disable-build-off");
            other.AddComponent<DisableInBuild>().enabled = false;
            try
            {
                Assert.IsTrue(enabledItem.enabled);
                DisableInBuild.OnPostprocessScene();

                Assert.IsFalse(_go.activeSelf, "enabled component's object is deactivated");
                Assert.IsTrue(other.activeSelf, "disabled component's object is left alone");
            }
            finally
            {
                Object.DestroyImmediate(other);
            }
        }
#endif
    }
}
