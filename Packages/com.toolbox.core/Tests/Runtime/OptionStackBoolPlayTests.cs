#nullable enable
using System.Collections;
using System.Reflection;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.TestTools;

namespace Toolbox.Core.Tests.PlayMode
{
    /// <summary>Option Stack Bool driven by components over several frames, and InitGameVariables on Awake.</summary>
    public class OptionStackBoolPlayTests
    {
        /// <summary>Pushes its value while enabled and pops it when disabled (destroying also disables it).</summary>
        private class StackPusher : MonoBehaviour
        {
            public OptionStackBool? Stack;
            public bool PushValue;

            private void OnEnable()
            {
                Stack!.AddOption(this, PushValue);
            }

            private void OnDisable()
            {
                Stack!.RemoveOption(this);
            }
        }

        private OptionStackBool _stack = null!;
        private int _raised;

        private static OptionStackBool MakeStack(bool initial)
        {
            OptionStackBool stack = ScriptableObject.CreateInstance<OptionStackBool>();
            stack.name = "PlayStack";
            JsonUtility.FromJsonOverwrite("{\"_initialValue\":" + (initial ? "true" : "false") + "}", stack);
            stack.ResetValue();
            return stack;
        }

        private StackPusher MakePusher(string name, bool value)
        {
            GameObject go = new GameObject(name);
            go.SetActive(false);
            StackPusher pusher = go.AddComponent<StackPusher>();
            pusher.Stack = _stack;
            pusher.PushValue = value;
            go.SetActive(true);
            return pusher;
        }

        [SetUp]
        public void SetUp()
        {
            _stack = MakeStack(false);
            _raised = 0;
            _stack.Changed += _ => _raised++;
        }

        [TearDown]
        public void TearDown()
        {
            foreach (StackPusher p in Object.FindObjectsByType<StackPusher>(FindObjectsInactive.Include, FindObjectsSortMode.None))
            {
                Object.DestroyImmediate(p.gameObject);
            }

            Object.DestroyImmediate(_stack);
        }

        [UnityTest]
        public IEnumerator ValueFollowsTheLatestEnabledPusherOverFrames()
        {
            StackPusher a = MakePusher("A", true);
            yield return null;
            Assert.IsTrue(_stack.Value);

            StackPusher b = MakePusher("B", false);
            yield return null;
            Assert.IsFalse(_stack.Value);

            b.enabled = false;
            yield return null;
            Assert.IsTrue(_stack.Value, "B popped, A shows again");

            b.enabled = true;
            yield return null;
            Assert.IsFalse(_stack.Value, "B pushed again, newest wins");

            a.enabled = false;
            yield return null;
            Assert.IsFalse(_stack.Value, "A removed from below B changes nothing");

            b.enabled = false;
            yield return null;
            Assert.IsFalse(_stack.Value, "empty stack, initial value");
            Assert.AreEqual(0, _stack.OptionCount);
        }

        [UnityTest]
        public IEnumerator DestroyedControllersLeaveTheStack()
        {
            StackPusher a = MakePusher("A", true);
            StackPusher b = MakePusher("B", false);
            yield return null;
            Assert.IsFalse(_stack.Value);

            Object.Destroy(b.gameObject);
            yield return null;
            Assert.IsTrue(_stack.Value);
            Assert.AreEqual(1, _stack.OptionCount);

            Object.Destroy(a.gameObject);
            yield return null;
            Assert.IsFalse(_stack.Value);
            Assert.AreEqual(0, _stack.OptionCount);
        }

        [UnityTest]
        public IEnumerator PlainObjectDestroyedWithoutPoppingIsPruned()
        {
            GameObject owner = new GameObject("Owner");
            _stack.AddOption(owner, true);
            yield return null;
            Assert.IsTrue(_stack.Value);

            Object.Destroy(owner);
            yield return null;
            Assert.AreEqual(0, _stack.OptionCount);

            StackPusher other = MakePusher("Other", false);
            yield return null;
            Assert.IsFalse(_stack.Value, "the next change re-evaluates and drops the destroyed entry");
            Assert.AreEqual(1, _stack.OptionCount);
            Assert.IsNotNull(other);
        }

        [UnityTest]
        public IEnumerator EventsAreRaisedOncePerRealChange()
        {
            MakePusher("A", false);
            yield return null;
            Assert.AreEqual(0, _raised, "false over false is no change");

            StackPusher b = MakePusher("B", true);
            yield return null;
            Assert.AreEqual(1, _raised);

            b.enabled = false;
            yield return null;
            Assert.AreEqual(2, _raised);
        }

        private static GameVariableBucket MakeBucket(params BaseGameVariable[] variables)
        {
            GameVariableBucket bucket = ScriptableObject.CreateInstance<GameVariableBucket>();
            foreach (BaseGameVariable v in variables)
            {
                bucket.AssetRefs.Add(new AssetReference(v, v.name, ""));
            }

            return bucket;
        }

        [UnityTest]
        public IEnumerator InitGameVariablesReadsEveryVariableOfTheBucketOnAwake()
        {
            OptionStackBool stack = MakeStack(true);
            GameVariableInt number = ScriptableObject.CreateInstance<GameVariableInt>();
            number.name = "Number";
            GameVariableBucket bucket = MakeBucket(stack, number);

            GameObject go = new GameObject("Init");
            go.SetActive(false);
            InitGameVariables init = go.AddComponent<InitGameVariables>();
            typeof(InitGameVariables).GetField("_gameVariableBucket", BindingFlags.NonPublic | BindingFlags.Instance)!.SetValue(init, bucket);
            go.SetActive(true);
            yield return null;

            Assert.IsTrue(stack.Value, "initial value in place after Awake");
            Assert.AreEqual(0, number.Value);

            Object.Destroy(go);
            Object.Destroy(bucket);
            Object.Destroy(stack);
            Object.Destroy(number);
        }

        [UnityTest]
        public IEnumerator InitGameVariablesWithoutBucketFailsLoudly()
        {
            GameObject go = new GameObject("Init");
            go.SetActive(false);
            go.AddComponent<InitGameVariables>();
            LogAssert.Expect(LogType.Error, "InitGameVariables on 'Init' has no Game Variable Bucket assigned, so no variables were initialised. Assign one in the Inspector.");
            go.SetActive(true);
            yield return null;

            Object.Destroy(go);
        }
    }
}
