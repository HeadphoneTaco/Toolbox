#nullable enable
using System;
using System.Collections;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.TestTools;
using UnityEngine.UI;

namespace Toolbox.Core.Tests.PlayMode
{
    /// <summary>Play-mode tests for FadeCanvasGroup and TextFade: they finish over time, can be cancelled, and leave no running wait.</summary>
    public class FadeTests
    {
        private GameObject? _go;

        [TearDown]
        public void TearDown()
        {
            if (_go != null)
            {
                UnityEngine.Object.Destroy(_go);
            }
        }

        private (FadeCanvasGroup fade, CanvasGroup group) MakeCanvasFade(bool fadeOnEnable = false, string direction = "In", float duration = 0.3f)
        {
            _go = UiTestUtils.Inactive("fade");
            CanvasGroup group = _go.AddComponent<CanvasGroup>();
            FadeCanvasGroup fade = _go.AddComponent<FadeCanvasGroup>();
            UiTestUtils.Set(fade, "_canvasGroup", group);
            UiTestUtils.Set(fade, "_fadeOnEnable", fadeOnEnable);
            UiTestUtils.Set(fade, "_fadeDuration", duration);
            UiTestUtils.Set(fade, "_direction", Enum.Parse(fade.GetType().GetNestedType("FadeDirection", System.Reflection.BindingFlags.NonPublic)!, direction));
            _go.SetActive(true);
            return (fade, group);
        }

        private static IEnumerator WaitFor(Func<bool> condition)
        {
            float end = Time.realtimeSinceStartup + 10f;
            while (!condition() && Time.realtimeSinceStartup < end)
            {
                yield return null;
            }
        }

        [UnityTest]
        public IEnumerator CanvasGroup_StartsHiddenAndFadesInOverTime()
        {
            (FadeCanvasGroup fade, CanvasGroup group) = MakeCanvasFade();
            Assert.AreEqual(0f, group.alpha);

            bool? result = null;
            Awaitable<bool> pending = fade.In(0.3f, AnimationCurve.Linear(0, 0, 1, 1));
            Capture(pending, r => result = r);
            yield return null;
            yield return null;
            Assert.IsTrue(fade.IsFading);
            Assert.IsNull(result);
            Assert.Greater(group.alpha, 0f);
            Assert.Less(group.alpha, 1f);

            yield return WaitFor(() => result.HasValue);
            Assert.IsTrue(result);
            Assert.AreEqual(1f, group.alpha);
            Assert.IsFalse(fade.IsFading, "no wait left running");
        }

        [UnityTest]
        public IEnumerator CanvasGroup_FadesOut()
        {
            (FadeCanvasGroup fade, CanvasGroup group) = MakeCanvasFade();
            group.alpha = 1;
            bool? result = null;
            Capture(fade.Out(0.2f, AnimationCurve.Linear(0, 0, 1, 1)), r => result = r);
            yield return WaitFor(() => result.HasValue);
            Assert.IsTrue(result);
            Assert.AreEqual(0f, group.alpha);
            Assert.IsFalse(fade.IsFading);
        }

        [UnityTest]
        public IEnumerator CanvasGroup_CancelStopsWhereItIs()
        {
            (FadeCanvasGroup fade, CanvasGroup group) = MakeCanvasFade();
            bool? result = null;
            Capture(fade.In(5f, AnimationCurve.Linear(0, 0, 1, 1)), r => result = r);
            yield return null;
            yield return null;
            fade.Cancel();
            Assert.IsFalse(fade.IsFading);
            yield return WaitFor(() => result.HasValue);
            Assert.IsFalse(result, "a cancelled fade reports false");
            float stopped = group.alpha;
            yield return null;
            yield return null;
            Assert.AreEqual(stopped, group.alpha, "alpha no longer moves");
            Assert.Less(stopped, 1f);
        }

        [UnityTest]
        public IEnumerator CanvasGroup_NewFadeReplacesOldOne()
        {
            (FadeCanvasGroup fade, CanvasGroup group) = MakeCanvasFade();
            bool? first = null;
            bool? second = null;
            Capture(fade.In(5f, AnimationCurve.Linear(0, 0, 1, 1)), r => first = r);
            yield return null;
            Capture(fade.In(0.1f, AnimationCurve.Linear(0, 0, 1, 1)), r => second = r);
            yield return WaitFor(() => second.HasValue);
            Assert.IsTrue(second);
            yield return WaitFor(() => first.HasValue);
            Assert.IsFalse(first);
            Assert.AreEqual(1f, group.alpha);
            Assert.IsFalse(fade.IsFading);
        }

        [UnityTest]
        public IEnumerator CanvasGroup_HideSetsZeroAtOnceAndCancelsFade()
        {
            (FadeCanvasGroup fade, CanvasGroup group) = MakeCanvasFade();
            Capture(fade.In(5f, AnimationCurve.Linear(0, 0, 1, 1)), _ => { });
            yield return null;
            bool? result = null;
            Capture(fade.Hide(), r => result = r);
            Assert.AreEqual(0f, group.alpha);
            Assert.IsFalse(fade.IsFading);
            yield return WaitFor(() => result.HasValue);
            Assert.IsTrue(result);
        }

        [UnityTest]
        public IEnumerator CanvasGroup_ZeroDurationOutHides()
        {
            (FadeCanvasGroup fade, CanvasGroup group) = MakeCanvasFade();
            group.alpha = 1;
            bool? result = null;
            Capture(fade.Out(0f, AnimationCurve.Linear(0, 0, 1, 1)), r => result = r);
            Assert.AreEqual(0f, group.alpha);
            yield return WaitFor(() => result.HasValue);
            Assert.IsTrue(result);
        }

        [UnityTest]
        public IEnumerator CanvasGroup_DisablingCancelsTheWait()
        {
            (FadeCanvasGroup fade, CanvasGroup _) = MakeCanvasFade();
            Capture(fade.In(5f, AnimationCurve.Linear(0, 0, 1, 1)), _ => { });
            yield return null;
            Assert.IsTrue(fade.IsFading);
            fade.enabled = false;
            Assert.IsFalse(fade.IsFading);
            yield return null;
        }

        [UnityTest]
        public IEnumerator CanvasGroup_FadeOnEnableRunsAndFinishes()
        {
            (FadeCanvasGroup fade, CanvasGroup group) = MakeCanvasFade(fadeOnEnable: true, direction: "In", duration: 0.2f);
            Assert.IsTrue(fade.IsFading);
            yield return WaitFor(() => !fade.IsFading);
            Assert.AreEqual(1f, group.alpha);
        }

        [UnityTest]
        public IEnumerator CanvasGroup_DestroyedMidFadeEndsTheWait()
        {
            (FadeCanvasGroup fade, CanvasGroup _) = MakeCanvasFade();
            bool? result = null;
            Capture(fade.In(5f, AnimationCurve.Linear(0, 0, 1, 1)), r => result = r);
            yield return null;
            UnityEngine.Object.Destroy(_go);
            yield return WaitFor(() => result.HasValue);
            Assert.IsTrue(result.HasValue, "the wait ended");
            Assert.IsFalse(result);
        }

        private (TextFade fade, Text text) MakeTextFade(string content, float speed = 100f, float duration = 0.02f)
        {
            _go = UiTestUtils.Inactive("textfade");
            Text text = _go.AddComponent<Text>();
            text.text = content;
            TextFade fade = _go.AddComponent<TextFade>();
            UiTestUtils.Set(fade, "_travelSpeed", speed);
            UiTestUtils.Set(fade, "_fadeDuration", duration);
            fade.SkipRequested = () => false;
            _go.SetActive(true);
            return (fade, text);
        }

        [UnityTest]
        public IEnumerator TextFade_StartsEmptyThenRevealsAllTextAndFiresOnComplete()
        {
            (TextFade fade, Text text) = MakeTextFade("hello");
            bool complete = false;
            fade.OnComplete.AddListener(() => complete = true);
            yield return null;
            Assert.AreEqual("", text.text, "empty before the fade starts");

            yield return WaitFor(() => complete);
            Assert.IsTrue(complete);
            Assert.AreEqual("hello", text.text, "markup removed at the end");
            Assert.IsFalse(fade.IsFading, "no wait left running");
        }

        [UnityTest]
        public IEnumerator TextFade_ShowsPartialTextWhileRunning()
        {
            (TextFade fade, Text text) = MakeTextFade("slowly revealed", speed: 2f, duration: 0.5f);
            yield return WaitFor(() => fade.IsFading);
            yield return null;
            yield return null;
            Assert.IsTrue(fade.IsFading);
            StringAssert.Contains("<color=#", text.text);
            fade.Cancel();
            Assert.IsFalse(fade.IsFading);
        }

        [UnityTest]
        public IEnumerator TextFade_CancelStopsTheFadeAndAwaiterGetsFalse()
        {
            (TextFade fade, Text text) = MakeTextFade("slowly revealed", speed: 2f, duration: 5f);
            yield return WaitFor(() => fade.IsFading);
            bool complete = false;
            fade.OnComplete.AddListener(() => complete = true);
            yield return null;
            fade.Cancel();
            string frozen = text.text;
            yield return null;
            yield return null;
            Assert.AreEqual(frozen, text.text);
            Assert.IsFalse(complete);
            Assert.IsFalse(fade.IsFading);
        }

        [UnityTest]
        public IEnumerator TextFade_SkipJumpsToFullText()
        {
            (TextFade fade, Text text) = MakeTextFade("skip me please", speed: 1f, duration: 5f);
            bool complete = false;
            fade.OnComplete.AddListener(() => complete = true);
            yield return WaitFor(() => fade.IsFading);
            fade.SkipRequested = () => true;
            yield return WaitFor(() => complete);
            Assert.IsTrue(complete);
            Assert.AreEqual("skip me please", text.text);
        }

        [UnityTest]
        public IEnumerator TextFade_DestroyedDuringStartDelayLeavesNothingRunning()
        {
            (TextFade fade, Text _) = MakeTextFade("bye");
            UnityEngine.Object.Destroy(_go);
            yield return null;
            yield return null;
            yield return new WaitForSeconds(0.4f);
            Assert.IsTrue(fade == null);
        }

        [UnityTest]
        public IEnumerator TextFade_DisableCancelsFade()
        {
            (TextFade fade, Text _) = MakeTextFade("disable me", speed: 1f, duration: 5f);
            yield return WaitFor(() => fade.IsFading);
            fade.enabled = false;
            Assert.IsFalse(fade.IsFading);
        }

        private static async void Capture(Awaitable<bool> pending, Action<bool> done)
        {
            done(await pending);
        }
    }
}
