#nullable enable
#if UNITY_EDITOR
using System.Collections;
using System.Reflection;
using NUnit.Framework;
using UnityEditor;
using UnityEditor.Animations;
using UnityEngine;
using UnityEngine.TestTools;

namespace Toolbox.Core.Tests.PlayMode
{
    /// <summary>
    /// PlayMode tests for ForceAnimState, RandomAnim, SetAnimatorBool and SetAnimatorInt. They run in the editor
    /// because the test controller and clips are built in memory with the editor animation API; nothing is saved
    /// to disk and nothing ships in a build.
    /// </summary>
    public class AnimatorHelperTests
    {
        private const BindingFlags AnyField = BindingFlags.Instance | BindingFlags.NonPublic;

        private GameObject? _root;
        private AnimatorController? _controller;

        [TearDown]
        public void TearDown()
        {
            if (_root != null)
            {
                Object.DestroyImmediate(_root);
            }

            if (_controller != null)
            {
                Object.DestroyImmediate(_controller);
            }
        }

        // ForceAnimState

        [UnityTest]
        public IEnumerator ForceAnimState_SamplesTheClipAtTheTime()
        {
            ForceAnimState force = MakeForce(RampClip(), 0.5f);
            yield return null;
            Assert.AreEqual(0.5f, force.transform.localPosition.x, 0.001f);
        }

        [UnityTest]
        public IEnumerator ForceAnimState_WrapsTimePastTheEndAndBelowZero()
        {
            AnimationClip clip = RampClip();
            ForceAnimState force = MakeForce(clip, 1.25f);
            yield return null;
            Assert.AreEqual(0.25f, force.transform.localPosition.x, 0.001f, "past the end wraps");

            SetField(force, "_time", -0.25f);
            yield return null;
            Assert.AreEqual(0.75f, force.transform.localPosition.x, 0.001f, "negative wraps");
        }

        [UnityTest]
        public IEnumerator ForceAnimState_DisabledDoesNothing()
        {
            ForceAnimState force = MakeForce(RampClip(), 0.5f);
            force.enabled = false;
            force.transform.localPosition = new Vector3(9f, 0f, 0f);
            yield return null;
            Assert.AreEqual(9f, force.transform.localPosition.x, 0.001f);
        }

        [UnityTest]
        public IEnumerator ForceAnimState_NoClipDoesNothing()
        {
            ForceAnimState force = MakeForce(null, 0.5f);
            force.transform.localPosition = new Vector3(9f, 0f, 0f);
            yield return null;
            Assert.AreEqual(9f, force.transform.localPosition.x, 0.001f);
        }

        // Bug fix: a one-key clip has length 0, and Mod by 0 is NaN, so the original never applied it.
        [UnityTest]
        public IEnumerator ForceAnimState_SingleKeyClipIsApplied()
        {
            AnimationClip clip = new AnimationClip();
            AnimationUtility.SetEditorCurve(
                clip,
                EditorCurveBinding.FloatCurve(string.Empty, typeof(Transform), "localPosition.x"),
                new AnimationCurve(new Keyframe(0f, 5f)));
            Assert.AreEqual(0f, clip.length, "test setup: the clip should have length 0");

            ForceAnimState force = MakeForce(clip, 3f);
            yield return null;
            Assert.AreEqual(5f, force.transform.localPosition.x, 0.001f);
        }

        // RandomAnim

        [UnityTest]
        public IEnumerator RandomAnim_PlaysTheClipOnTheAnimator()
        {
            GameObject go = NewRoot();
            Animator animator = go.AddComponent<Animator>();
            AnimationClip clip = RampClip();
            RandomAnim random = MakeRandom(go, animator, new[] { clip });

            Assert.IsTrue(random.IsPlaying);
            Assert.AreSame(clip, random.CurrentClip);
            float start = Time.time;
            yield return new WaitUntil(() => Time.time - start > 0.3f);
            float x = go.transform.localPosition.x;
            Assert.Greater(x, 0.05f, "the clip should have moved the object");
            Assert.LessOrEqual(x, 1.0001f);
        }

        [UnityTest]
        public IEnumerator RandomAnim_ChoosesOnlyFromTheList()
        {
            GameObject go = NewRoot();
            Animator animator = go.AddComponent<Animator>();
            AnimationClip a = RampClip();
            AnimationClip b = RampClip();
            RandomAnim random = MakeRandom(go, animator, new[] { a, b });
            bool sawA = false;
            bool sawB = false;
            for (int i = 0; i < 40; i++)
            {
                random.enabled = false;
                random.enabled = true;
                Assert.IsTrue(random.CurrentClip == a || random.CurrentClip == b);
                sawA |= random.CurrentClip == a;
                sawB |= random.CurrentClip == b;
            }

            Assert.IsTrue(sawA && sawB, "40 enables should pick both clips");
            yield return null;
        }

        [UnityTest]
        public IEnumerator RandomAnim_DisableDestroysTheGraph()
        {
            GameObject go = NewRoot();
            Animator animator = go.AddComponent<Animator>();
            RandomAnim random = MakeRandom(go, animator, new[] { RampClip() });
            random.enabled = false;
            Assert.IsFalse(random.IsPlaying);
            Assert.IsNull(random.CurrentClip);
            yield return null;
        }

        // Bug fix: an empty list used to throw from AnimationClipPlayable.Create(null), and OnDisable then
        // destroyed a graph that was never created.
        [UnityTest]
        public IEnumerator RandomAnim_EmptyListWarnsAndDisablesCleanly()
        {
            GameObject go = NewRoot();
            Animator animator = go.AddComponent<Animator>();
            LogAssert.Expect(LogType.Warning, "RandomAnim has no animation clips to play.");
            RandomAnim random = MakeRandom(go, animator, new AnimationClip[0]);
            Assert.IsFalse(random.IsPlaying);
            random.enabled = false;
            yield return null;
        }

        [UnityTest]
        public IEnumerator RandomAnim_NullEntryWarnsAndDoesNotThrow()
        {
            GameObject go = NewRoot();
            Animator animator = go.AddComponent<Animator>();
            LogAssert.Expect(LogType.Warning, "RandomAnim has no animation clips to play.");
            RandomAnim random = MakeRandom(go, animator, new AnimationClip[] { null! });
            Assert.IsFalse(random.IsPlaying);
            yield return null;
        }

        [UnityTest]
        public IEnumerator RandomAnim_NoAnimatorWarns()
        {
            GameObject go = NewRoot();
            LogAssert.Expect(LogType.Warning, "RandomAnim has no Animator assigned.");
            RandomAnim random = MakeRandom(go, null, new[] { RampClip() });
            Assert.IsFalse(random.IsPlaying);
            yield return null;
        }

        // SetAnimatorBool / SetAnimatorInt

        [UnityTest]
        public IEnumerator SetAnimatorBool_SetsTrueAndFalseNow()
        {
            Animator animator = MakeAnimatorWithController();
            SetAnimatorBool setter = MakeSetter<SetAnimatorBool>(animator.gameObject, animator, 0f);

            setter.SetTrue("Flag");
            Assert.IsTrue(animator.GetBool("Flag"));
            setter.SetFalse("Flag");
            Assert.IsFalse(animator.GetBool("Flag"));
            yield return null;
        }

        [UnityTest]
        public IEnumerator SetAnimatorInt_SetsTheNamedParameter()
        {
            Animator animator = MakeAnimatorWithController();
            SetAnimatorInt setter = MakeSetter<SetAnimatorInt>(animator.gameObject, animator, 0f);
            SetField(setter, "_parameterName", "Count");

            setter.SetTo(7);
            Assert.AreEqual(7, animator.GetInteger("Count"));
            yield return null;
        }

        [UnityTest]
        public IEnumerator SetAnimatorBool_FindsAnimatorInChildrenWhenNoneAssigned()
        {
            Animator animator = MakeAnimatorWithController();
            GameObject parent = new GameObject("Parent");
            parent.SetActive(false);
            animator.transform.SetParent(parent.transform);
            SetAnimatorBool setter = parent.AddComponent<SetAnimatorBool>();
            parent.SetActive(true);

            setter.SetTrue("Flag");
            Assert.IsTrue(animator.GetBool("Flag"));
            Object.DestroyImmediate(parent);
            _root = null;
            yield return null;
        }

        [UnityTest]
        public IEnumerator SetAnimatorBool_DelayHoldsTheValueUntilTheTimeIsUp()
        {
            Animator animator = MakeAnimatorWithController();
            SetAnimatorBool setter = MakeSetter<SetAnimatorBool>(animator.gameObject, animator, 0.3f);

            setter.SetTrue("Flag");
            Assert.IsFalse(animator.GetBool("Flag"), "must not be set immediately");
            yield return new WaitForSeconds(0.1f);
            Assert.IsFalse(animator.GetBool("Flag"), "still waiting");
            yield return new WaitUntil(() => animator.GetBool("Flag"));
            Assert.IsTrue(animator.GetBool("Flag"));
        }

        [UnityTest]
        public IEnumerator SetAnimatorBool_NewCallCancelsThePendingOne()
        {
            Animator animator = MakeAnimatorWithController();
            SetAnimatorBool setter = MakeSetter<SetAnimatorBool>(animator.gameObject, animator, 0.3f);

            setter.SetTrue("Flag");
            yield return new WaitForSeconds(0.1f);
            setter.SetTrue("Other");
            yield return new WaitUntil(() => animator.GetBool("Other"));
            Assert.IsFalse(animator.GetBool("Flag"), "the first, cancelled call must never fire");
        }

        // Bug fix: a delayed call used to run after the component was disabled or destroyed.
        [UnityTest]
        public IEnumerator SetAnimatorBool_DisableCancelsThePendingCall()
        {
            Animator animator = MakeAnimatorWithController();
            SetAnimatorBool setter = MakeSetter<SetAnimatorBool>(animator.gameObject, animator, 0.2f);

            setter.SetTrue("Flag");
            setter.enabled = false;
            yield return new WaitForSeconds(0.5f);
            Assert.IsFalse(animator.GetBool("Flag"));
        }

        // Bug fix: destroying the animator before the delay ended threw a MissingReferenceException.
        [UnityTest]
        public IEnumerator SetAnimatorBool_AnimatorDestroyedBeforeTheDelayWarnsInsteadOfThrowing()
        {
            Animator animator = MakeAnimatorWithController();
            GameObject holder = new GameObject("Holder");
            holder.SetActive(false);
            SetAnimatorBool setter = MakeSetter<SetAnimatorBool>(holder, animator, 0.2f);

            setter.SetTrue("Flag");
            Object.Destroy(animator);
            LogAssert.Expect(LogType.Warning, "No animator to set a parameter on.");
            yield return new WaitForSeconds(0.5f);
            Object.Destroy(holder);
        }

        // Bug fix: with no animator the original threw a NullReferenceException.
        [UnityTest]
        public IEnumerator SetAnimatorInt_NoAnimatorWarnsInsteadOfThrowing()
        {
            GameObject go = NewRoot();
            go.SetActive(false);
            SetAnimatorInt setter = go.AddComponent<SetAnimatorInt>();
            LogAssert.Expect(LogType.Warning, "No animator found.");
            go.SetActive(true);

            LogAssert.Expect(LogType.Warning, "No animator to set a parameter on.");
            setter.SetTo(1);
            yield return null;
        }

        // helpers

        private GameObject NewRoot()
        {
            _root = new GameObject("AnimatorHelperTests");
            return _root;
        }

        private ForceAnimState MakeForce(AnimationClip? clip, float time)
        {
            GameObject go = NewRoot();
            go.SetActive(false);
            ForceAnimState force = go.AddComponent<ForceAnimState>();
            SetField(force, "_animation", clip);
            SetField(force, "_time", time);
            go.SetActive(true);
            return force;
        }

        private static RandomAnim MakeRandom(GameObject go, Animator? animator, AnimationClip[] clips)
        {
            go.SetActive(false);
            RandomAnim random = go.AddComponent<RandomAnim>();
            SetField(random, "_animator", animator);
            SetField(random, "_animations", clips);
            go.SetActive(true);
            return random;
        }

        private static T MakeSetter<T>(GameObject go, Animator animator, float delay) where T : SetAnimatorBase
        {
            go.SetActive(false);
            T setter = go.AddComponent<T>();
            typeof(SetAnimatorBase).GetField("_animator", AnyField)!.SetValue(setter, animator);
            typeof(SetAnimatorBase).GetField("_delay", AnyField)!.SetValue(setter, delay);
            go.SetActive(true);
            return setter;
        }

        private Animator MakeAnimatorWithController()
        {
            _controller = new AnimatorController();
            _controller.AddParameter("Flag", AnimatorControllerParameterType.Bool);
            _controller.AddParameter("Other", AnimatorControllerParameterType.Bool);
            _controller.AddParameter("Count", AnimatorControllerParameterType.Int);
            _controller.AddLayer("Base");
            _controller.layers[0].stateMachine.AddState("Idle");

            GameObject go = NewRoot();
            Animator animator = go.AddComponent<Animator>();
            animator.runtimeAnimatorController = _controller;
            return animator;
        }

        private static AnimationClip RampClip()
        {
            AnimationClip clip = new AnimationClip();
            AnimationUtility.SetEditorCurve(
                clip,
                EditorCurveBinding.FloatCurve(string.Empty, typeof(Transform), "localPosition.x"),
                AnimationCurve.Linear(0f, 0f, 1f, 1f));
            return clip;
        }

        private static void SetField(object target, string name, object? value)
        {
            FieldInfo? field = target.GetType().GetField(name, AnyField);
            Assert.IsNotNull(field, name + " field missing on " + target.GetType().Name);
            field!.SetValue(target, value);
        }
    }
}
#endif
