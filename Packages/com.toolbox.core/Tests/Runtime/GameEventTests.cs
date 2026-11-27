#nullable enable
using System.Collections;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.TestTools;

namespace Toolbox.Core.Tests.PlayMode
{
    public class GameEventTests
    {
        private readonly System.Collections.Generic.List<Object> _created = new System.Collections.Generic.List<Object>();

        [TearDown]
        public void TearDown()
        {
            foreach (Object o in _created)
            {
                if (o != null)
                {
                    Object.DestroyImmediate(o);
                }
            }

            _created.Clear();
        }

        private T Make<T>(string json = "{}") where T : ScriptableObject
        {
            T asset = ScriptableObject.CreateInstance<T>();
            JsonUtility.FromJsonOverwrite(json, asset);
            _created.Add(asset);
            return asset;
        }

        private GameVariableFloatRange MakeRange(float min, float max, float initial)
        {
            GameVariableFloatRange range = Make<GameVariableFloatRange>(
                "{\"m_MinValue\":" + min + ",\"m_MaxValue\":" + max + ",\"m_InitialValue\":" + initial + "}");
            range.ResetValue();
            return range;
        }

        [Test]
        public void Raise_ReachesTypedAndGenericListeners()
        {
            GameEventInt e = Make<GameEventInt>();
            int got = 0;
            int generic = 0;
            e.Event += v => got = v;
            e.GenericEvent += () => generic++;
            e.Raise(7);
            Assert.AreEqual(7, got);
            Assert.AreEqual(1, generic);
        }

        [Test]
        public void Raise_PlainEvent_ReachesListeners()
        {
            GameEvent e = Make<GameEvent>();
            int count = 0;
            e.GenericEvent += () => count++;
            e.Raise();
            Assert.AreEqual(1, count);
        }

        [Test]
        public void Variable_SettingValue_RaisesChanged()
        {
            GameVariableInt v = Make<GameVariableInt>();
            int got = -1;
            int generic = 0;
            v.Changed += x => got = x;
            v.GenericEvent += () => generic++;
            v.Value = 5;
            Assert.AreEqual(5, got);
            Assert.AreEqual(1, generic);
            Assert.AreEqual(5, v.Value);
        }

        [Test]
        public void Variable_SettingEqualValue_DoesNothing()
        {
            GameVariableInt v = Make<GameVariableInt>("{\"m_InitialValue\":3}");
            v.ResetValue();
            int count = 0;
            v.Changed += _ => count++;
            v.Value = 3;
            Assert.AreEqual(0, count);
        }

        [Test]
        public void FloatVariable_ApproximatelyEqual_DoesNothing()
        {
            GameVariableFloat v = Make<GameVariableFloat>("{\"m_InitialValue\":1}");
            v.ResetValue();
            int count = 0;
            v.Changed += _ => count++;
            v.Value = 1f + 1e-8f;
            Assert.AreEqual(0, count);
            v.Value = 1.5f;
            Assert.AreEqual(1, count);
        }

        [Test]
        public void Range_ClampsToLimits()
        {
            GameVariableFloatRange r = MakeRange(0, 10, 5);
            r.Value = 20;
            Assert.AreEqual(10f, r.Value);
            r.Value = -4;
            Assert.AreEqual(0f, r.Value);
        }

        [Test]
        public void Range_MinMaxReached_FireOnReachAndOvershoot()
        {
            GameVariableFloatRange r = MakeRange(0, 10, 5);
            int min = 0;
            int max = 0;
            r.MinReached += () => min++;
            r.MaxReached += () => max++;
            r.Value = 10;
            Assert.AreEqual(1, max);
            r.Value = 5;
            r.Value = 99;
            Assert.AreEqual(2, max, "overshoot past max must fire MaxReached");
            r.Value = 5;
            r.Value = -50;
            Assert.AreEqual(1, min, "overshoot past min must fire MinReached");
            r.Value = 0;
            Assert.AreEqual(1, min, "already at min: no change, no event");
            Assert.AreEqual(2, max);
        }

        [Test]
        public void Range_MidValue_FiresNoLimitEvents()
        {
            GameVariableFloatRange r = MakeRange(0, 10, 5);
            int fired = 0;
            r.MinReached += () => fired++;
            r.MaxReached += () => fired++;
            r.Value = 6;
            Assert.AreEqual(0, fired);
        }

        [UnityTest]
        public IEnumerator Sender_Awake_RaisesEvent()
        {
            GameEvent e = Make<GameEvent>();
            int count = 0;
            e.GenericEvent += () => count++;
            GameObject go = new GameObject("sender");
            _created.Add(go);
            go.SetActive(false);
            GameEventSender sender = go.AddComponent<GameEventSender>();
            JsonUtility.FromJsonOverwrite("{\"m_On\":1}", sender);
            SetEvent(sender, e);
            go.SetActive(true);
            yield return null;
            Assert.AreEqual(1, count);
        }

        [UnityTest]
        public IEnumerator Sender_Manual_SendRaisesEvent()
        {
            GameEvent e = Make<GameEvent>();
            int count = 0;
            e.GenericEvent += () => count++;
            GameObject go = new GameObject("sender");
            _created.Add(go);
            GameEventSender sender = go.AddComponent<GameEventSender>();
            SetEvent(sender, e);
            yield return null;
            Assert.AreEqual(0, count);
            sender.Send();
            Assert.AreEqual(1, count);
        }

        [UnityTest]
        public IEnumerator OnGameEventDoAction_InvokesUnityEvent()
        {
            GameEvent e = Make<GameEvent>();
            GameObject go = new GameObject("listener");
            _created.Add(go);
            go.SetActive(false);
            OnGameEventDoAction action = go.AddComponent<OnGameEventDoAction>();
            SetField(action, "m_GameEvent", e);
            int count = 0;
            action.Action.AddListener(() => count++);
            go.SetActive(true);
            yield return null;
            e.Raise();
            Assert.AreEqual(1, count);
            Object.Destroy(go);
            yield return null;
            e.Raise();
            Assert.AreEqual(1, count, "listener removed on destroy");
        }

        private static void SetEvent(GameEventSender sender, BaseGameEvent e)
        {
            SetField(sender, "m_Send", e);
        }

        private static void SetField(object target, string name, object value)
        {
            System.Reflection.FieldInfo? f = target.GetType().GetField(
                name, System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance);
            Assert.IsNotNull(f, name);
            f!.SetValue(target, value);
        }
    }
}
