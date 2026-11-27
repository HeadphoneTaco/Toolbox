#nullable enable
using System;
using System.Collections;
using System.Threading;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.TestTools;

namespace Toolbox.Core.Tests.PlayMode
{
    public class WaitTests
    {
        private float _savedTimeScale;

        [SetUp]
        public void SetUp()
        {
            _savedTimeScale = Time.timeScale;
        }

        [TearDown]
        public void TearDown()
        {
            Time.timeScale = _savedTimeScale;
        }

        [UnityTest]
        public IEnumerator Until_ResolvesWhenConditionTurnsTrue()
        {
            bool flag = false;
            bool done = false;
            Run(async () =>
            {
                await Wait.Until(() => flag, CancellationToken.None);
                done = true;
            });
            yield return null;
            yield return null;
            Assert.IsFalse(done);
            flag = true;
            yield return WaitFor(() => done);
            Assert.IsTrue(done);
        }

        [UnityTest]
        public IEnumerator Until_WithTimeLimit_ReturnsFalseOnTimeout()
        {
            bool? result = null;
            Run(async () => result = await Wait.Until(() => false, 0.2f, CancellationToken.None));
            yield return WaitFor(() => result.HasValue);
            Assert.IsTrue(result.HasValue, "wait never finished");
            Assert.IsFalse(result!.Value);
        }

        [UnityTest]
        public IEnumerator Until_WithTimeLimit_ReturnsTrueWhenMet()
        {
            bool flag = false;
            bool? result = null;
            Run(async () => result = await Wait.Until(() => flag, 10f, CancellationToken.None));
            yield return null;
            flag = true;
            yield return WaitFor(() => result.HasValue);
            Assert.IsTrue(result.HasValue, "wait never finished");
            Assert.IsTrue(result!.Value);
        }

        [UnityTest]
        public IEnumerator Frames_WaitsRequestedFrameCount()
        {
            int start = 0;
            int end = -1;
            Run(async () =>
            {
                start = Time.frameCount;
                await Wait.Frames(5, CancellationToken.None);
                end = Time.frameCount;
            });
            yield return WaitFor(() => end >= 0);
            Assert.AreEqual(5, end - start);
        }

        [UnityTest]
        public IEnumerator RealSeconds_CompletesWhileTimeScaleIsZero()
        {
            Time.timeScale = 0f;
            bool done = false;
            Run(async () =>
            {
                await Wait.RealSeconds(0.1f, CancellationToken.None);
                done = true;
            });
            yield return WaitFor(() => done);
            Assert.IsTrue(done);
        }

        [UnityTest]
        public IEnumerator Cancel_DestroyedGameObjectToken_Throws()
        {
            var go = new GameObject("WaitTestsCancel");
            CancellationToken token = go.AddComponent<WaitTestsHost>().destroyCancellationToken;
            Exception? caught = null;
            bool finished = false;
            Run(async () =>
            {
                try
                {
                    await Wait.Frames(1000, token);
                }
                catch (Exception e)
                {
                    caught = e;
                }

                finished = true;
            });
            yield return null;
            UnityEngine.Object.Destroy(go);
            yield return WaitFor(() => finished);
            Assert.IsInstanceOf<OperationCanceledException>(caught);
        }

        [UnityTest]
        public IEnumerator CompletionSource_ManualCompletionWorks()
        {
            var source = new AwaitableCompletionSource();
            bool done = false;
            Run(async () =>
            {
                await source.Awaitable;
                done = true;
            });
            yield return null;
            yield return null;
            Assert.IsFalse(done);
            source.SetResult();
            yield return WaitFor(() => done);
            Assert.IsTrue(done);
        }

        private static async void Run(Func<Awaitable> body)
        {
            await body();
        }

        private static IEnumerator WaitFor(Func<bool> condition)
        {
            float end = Time.realtimeSinceStartup + 10f;
            while (!condition() && Time.realtimeSinceStartup < end)
            {
                yield return null;
            }
        }

        private class WaitTestsHost : MonoBehaviour
        {
        }
    }
}
