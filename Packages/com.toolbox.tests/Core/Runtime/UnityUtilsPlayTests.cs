#nullable enable
using System.Collections;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.TestTools;

namespace Toolbox.Core.Tests.PlayMode
{
    public class UnityUtilsPlayTests
    {
        [UnityTest]
        public IEnumerator DestroyObject_WhilePlaying_DefersTheDestroy()
        {
            GameObject go = new GameObject("Doomed");
            UnityUtils.DestroyObject(go.transform);

            Assert.IsTrue(go != null, "Destroy is deferred to the end of the frame in play mode");
            yield return null;
            Assert.IsTrue(go == null);
        }

        [UnityTest]
        public IEnumerator DestroyAllChildren_WhilePlaying_RemovesChildrenByEndOfFrame()
        {
            GameObject parent = new GameObject("Parent");
            new GameObject("A").transform.SetParent(parent.transform);
            new GameObject("B").transform.SetParent(parent.transform);

            parent.transform.DestroyAllChildren();
            yield return null;

            Assert.AreEqual(0, parent.transform.childCount);
            Object.Destroy(parent);
        }

        [UnityTest]
        public IEnumerator WaitUntil_RunsTheActionOnceTheTestPasses()
        {
            GameObject go = new GameObject("Waiter");
            MonoBehaviour runner = go.AddComponent<UnityEvents>();
            bool ready = false;
            bool ran = false;

            UnityUtils.WaitUntil(() => ready, () => ran = true, runner);
            yield return null;
            Assert.IsFalse(ran);

            ready = true;
            yield return null;
            yield return null;
            Assert.IsTrue(ran);

            Object.Destroy(go);
        }

        [UnityTest]
        public IEnumerator WaitWhile_RunsTheActionOnceTheTestFails()
        {
            GameObject go = new GameObject("Waiter");
            MonoBehaviour runner = go.AddComponent<UnityEvents>();
            bool waiting = true;
            bool ran = false;

            UnityUtils.WaitWhile(() => waiting, () => ran = true, runner);
            yield return null;
            Assert.IsFalse(ran);

            waiting = false;
            yield return null;
            yield return null;
            Assert.IsTrue(ran);

            Object.Destroy(go);
        }
    }
}
