#nullable enable
using System;
using System.Collections.Generic;
using System.Reflection;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.TestTools;

namespace Toolbox.Core.Tests.PlayMode
{
    /// <summary>Play-mode tests for the event and variable listener components in Runtime/Listeners.</summary>
    public class ListenerTests
    {
        private readonly List<UnityEngine.Object> _made = new List<UnityEngine.Object>();

        [TearDown]
        public void TearDown()
        {
            foreach (UnityEngine.Object o in _made)
            {
                if (o != null)
                {
                    UnityEngine.Object.DestroyImmediate(o);
                }
            }

            _made.Clear();
            QuitEventHandler.QuitAction = UnityUtils.Quit;
        }

        private T Asset<T>() where T : ScriptableObject
        {
            T asset = ScriptableObject.CreateInstance<T>();
            _made.Add(asset);
            return asset;
        }

        private GameObject Host(string name)
        {
            GameObject go = UiTestUtils.Inactive(name);
            _made.Add(go);
            return go;
        }

        /// <summary>How many listeners are attached to a C# event on a game event/variable (backing field of the same name).</summary>
        private static int Subscribers(object source, string eventName)
        {
            Type? type = source.GetType();
            FieldInfo? field = null;
            while (type != null && field == null)
            {
                field = type.GetField(eventName, BindingFlags.Instance | BindingFlags.NonPublic | BindingFlags.Public | BindingFlags.DeclaredOnly);
                type = type.BaseType;
            }

            Assert.NotNull(field, $"no event field {eventName}");
            Delegate? d = (Delegate?)field!.GetValue(source);
            return d == null ? 0 : d.GetInvocationList().Length;
        }

        // ---- EnableOnBool

        [Test]
        public void EnableOnBool_FollowsVariable_AndInvertWorks()
        {
            GameVariableBool variable = Asset<GameVariableBool>();
            GameObject target = Host("target");
            GameObject go = Host("host");
            EnableOnBool comp = go.AddComponent<EnableOnBool>();
            UiTestUtils.Set(comp, "_target", target);
            UiTestUtils.Set(comp, "_bool", variable);
            go.SetActive(true);

            Assert.IsFalse(target.activeSelf, "starts with the variable's false");
            variable.Value = true;
            Assert.IsTrue(target.activeSelf);

            UiTestUtils.Set(comp, "_enableWhenFalse", true);
            variable.Value = false;
            Assert.IsTrue(target.activeSelf);
        }

        [Test]
        public void EnableOnBool_TargetIsSelf_CanBeShownAgainAfterHiding()
        {
            GameVariableBool variable = Asset<GameVariableBool>();
            GameObject go = Host("self");
            EnableOnBool comp = go.AddComponent<EnableOnBool>();
            UiTestUtils.Set(comp, "_target", go);
            UiTestUtils.Set(comp, "_bool", variable);
            variable.Value = true;
            go.SetActive(true);

            variable.Value = false;
            Assert.IsFalse(go.activeSelf);
            variable.Value = true;
            Assert.IsTrue(go.activeSelf, "a hidden object still hears the variable");
        }

        [Test]
        public void EnableOnBool_NoVariable_WarnsInsteadOfThrowing()
        {
            GameObject go = Host("none");
            go.AddComponent<EnableOnBool>();
            LogAssert.Expect(LogType.Warning, "EnableOnBool has no bool variable assigned.");
            go.SetActive(true);
            UnityEngine.Object.DestroyImmediate(go);
        }

        [Test]
        public void EnableOnBool_Destroy_RemovesItsListener()
        {
            GameVariableBool variable = Asset<GameVariableBool>();
            GameObject go = Host("gone");
            EnableOnBool comp = go.AddComponent<EnableOnBool>();
            UiTestUtils.Set(comp, "_bool", variable);
            go.SetActive(true);
            Assert.AreEqual(1, Subscribers(variable, "Changed"));

            UnityEngine.Object.DestroyImmediate(go);
            Assert.AreEqual(0, Subscribers(variable, "Changed"));
        }

        // ---- OnFloatEventToBool

        [Test]
        public void OnFloatEventToBool_RaisesTrueAtOrAboveMidPoint_AndStopsWhenDisabled()
        {
            GameVariableFloat variable = Asset<GameVariableFloat>();
            GameObject go = Host("float");
            OnFloatEventToBool comp = go.AddComponent<OnFloatEventToBool>();
            UiTestUtils.Set(comp, "_float", variable);
            int trues = 0;
            int falses = 0;
            comp.OnTrue.AddListener(() => trues++);
            comp.OnFalse.AddListener(() => falses++);
            go.SetActive(true);
            Assert.AreEqual(1, falses, "initial 0 is below 0.5");

            variable.Value = 0.5f;
            Assert.AreEqual(1, trues);

            go.SetActive(false);
            Assert.AreEqual(0, Subscribers(variable, "Changed"), "disabled: no listener left");
            variable.Value = 0.1f;
            Assert.AreEqual(1, falses);

            go.SetActive(true);
            Assert.AreEqual(2, falses, "re-enabled: reports the current value again");
            Assert.AreEqual(1, Subscribers(variable, "Changed"), "re-enabled: exactly one listener");
        }

        [Test]
        public void OnFloatEventToBool_NoVariable_WarnsAboutAFloat()
        {
            GameObject go = Host("floatnone");
            go.AddComponent<OnFloatEventToBool>();
            LogAssert.Expect(LogType.Warning, "No float variable assigned to floatnone.");
            go.SetActive(true);
        }

        // ---- OnGameEventSetActive

        [Test]
        public void OnGameEventSetActive_ShowsAndHides_AndDestroyRemovesBothListeners()
        {
            GameEvent show = Asset<GameEvent>();
            GameEvent hide = Asset<GameEvent>();
            GameObject go = Host("shown");
            OnGameEventSetActive comp = go.AddComponent<OnGameEventSetActive>();
            UiTestUtils.Set(comp, "_showCommand", show);
            UiTestUtils.Set(comp, "_hideCommand", hide);
            go.SetActive(true);

            hide.Raise();
            Assert.IsFalse(go.activeSelf);
            show.Raise();
            Assert.IsTrue(go.activeSelf);

            UnityEngine.Object.DestroyImmediate(go);
            Assert.AreEqual(0, Subscribers(show, "GenericEvent"));
            Assert.AreEqual(0, Subscribers(hide, "GenericEvent"));
        }

        // ---- OnGameEventSetAnimator

        [Test]
        public void OnGameEventSetAnimator_NoAnimator_WarnsOnEventInsteadOfThrowing()
        {
            GameEvent evt = Asset<GameEvent>();
            GameObject go = Host("anim");
            OnGameEventSetAnimator comp = go.AddComponent<OnGameEventSetAnimator>();
            UiTestUtils.Set(comp, "_gameEvent", evt);
            LogAssert.Expect(LogType.Warning, "No animator found.");
            go.SetActive(true);

            LogAssert.Expect(LogType.Warning, "No animator to set a parameter on.");
            evt.Raise();
        }

        [Test]
        public void OnGameEventSetAnimator_Destroy_RemovesItsListener()
        {
            GameEvent evt = Asset<GameEvent>();
            GameObject go = Host("animgone");
            go.AddComponent<Animator>();
            OnGameEventSetAnimator comp = go.AddComponent<OnGameEventSetAnimator>();
            UiTestUtils.Set(comp, "_gameEvent", evt);
            go.SetActive(true);
            Assert.AreEqual(1, Subscribers(evt, "GenericEvent"));

            UnityEngine.Object.DestroyImmediate(go);
            Assert.AreEqual(0, Subscribers(evt, "GenericEvent"));
        }

        // ---- OnGameVariableSetActive

        [Test]
        public void OnGameVariableSetActive_DefaultsToItself_AndFollowsVariable()
        {
            GameVariableBool variable = Asset<GameVariableBool>();
            variable.Value = true;
            GameObject go = Host("setactive");
            OnGameVariableSetActive comp = go.AddComponent<OnGameVariableSetActive>();
            UiTestUtils.Set(comp, "_toggleVariable", variable);
            go.SetActive(true);
            Assert.IsTrue(go.activeSelf);

            variable.Value = false;
            Assert.IsFalse(go.activeSelf);
            variable.Value = true;
            Assert.IsTrue(go.activeSelf);

            UnityEngine.Object.DestroyImmediate(comp);
            Assert.AreEqual(0, Subscribers(variable, "Changed"));
        }

        // ---- OnGameVariableSetEnabled

        [Test]
        public void OnGameVariableSetEnabled_EnablesOrInverts_AndWarnsWithoutComponent()
        {
            GameVariableBool variable = Asset<GameVariableBool>();
            GameObject go = Host("setenabled");
            Behaviour other = go.AddComponent<Animator>();
            OnGameVariableSetEnabled comp = go.AddComponent<OnGameVariableSetEnabled>();
            UiTestUtils.Set(comp, "_toggleVariable", variable);
            UiTestUtils.Set(comp, "_component", other);
            UiTestUtils.Set(comp, "_invert", true);
            go.SetActive(true);
            Assert.IsTrue(other.enabled, "false inverted is enabled");

            variable.Value = true;
            Assert.IsFalse(other.enabled);

            UiTestUtils.Set(comp, "_component", null);
            LogAssert.Expect(LogType.Warning, "No component assigned to enable or disable.");
            variable.Value = false;

            UnityEngine.Object.DestroyImmediate(comp);
            Assert.AreEqual(0, Subscribers(variable, "Changed"));
        }

        // ---- OnGameVariableToggle

        [Test]
        public void OnGameVariableToggle_RaisesEvents_AndDestroyRemovesListener()
        {
            GameVariableBool variable = Asset<GameVariableBool>();
            GameObject go = Host("toggle");
            OnGameVariableToggle comp = go.AddComponent<OnGameVariableToggle>();
            UiTestUtils.Set(comp, "_toggleVariable", variable);
            int trues = 0;
            int falses = 0;
            bool? last = null;
            comp.OnTrue.AddListener(() => trues++);
            comp.OnFalse.AddListener(() => falses++);
            comp.OnChanged.AddListener(v => last = v);
            go.SetActive(true);
            Assert.AreEqual(1, falses);
            Assert.AreEqual(false, last);

            variable.Value = true;
            Assert.AreEqual(1, trues);
            Assert.AreEqual(true, last);

            UnityEngine.Object.DestroyImmediate(go);
            Assert.AreEqual(0, Subscribers(variable, "Changed"));
        }

        // ---- OnVariableBoolEvents / Float / String

        [Test]
        public void OnVariableBoolEvents_RaisesEvents_AndDestroyRemovesListener()
        {
            GameVariableBool variable = Asset<GameVariableBool>();
            GameObject go = Host("boolevents");
            OnVariableBoolEvents comp = go.AddComponent<OnVariableBoolEvents>();
            UiTestUtils.Set(comp, "_bool", variable);
            int trues = 0;
            int falses = 0;
            int changes = 0;
            comp.OnTrue.AddListener(() => trues++);
            comp.OnFalse.AddListener(() => falses++);
            comp.OnVariableChanged.AddListener(_ => changes++);
            go.SetActive(true);
            Assert.AreEqual(1, falses);

            variable.Value = true;
            Assert.AreEqual(1, trues);
            Assert.AreEqual(2, changes);

            UnityEngine.Object.DestroyImmediate(go);
            Assert.AreEqual(0, Subscribers(variable, "Changed"));
        }

        [Test]
        public void OnVariableFloatEvents_RaisesWithValue_AndDestroyRemovesListener()
        {
            GameVariableFloat variable = Asset<GameVariableFloat>();
            variable.Value = 2f;
            GameObject go = Host("floatevents");
            OnVariableFloatEvents comp = go.AddComponent<OnVariableFloatEvents>();
            UiTestUtils.Set(comp, "_float", variable);
            List<float> seen = new List<float>();
            comp.OnVariableChanged.AddListener(seen.Add);
            go.SetActive(true);

            variable.Value = 3f;
            CollectionAssert.AreEqual(new[] { 2f, 3f }, seen);

            UnityEngine.Object.DestroyImmediate(go);
            Assert.AreEqual(0, Subscribers(variable, "Changed"));
        }

        [Test]
        public void OnVariableStringEvents_RaisesWhileEnabledOnly()
        {
            GameVariableString variable = Asset<GameVariableString>();
            variable.Value = "a";
            GameObject go = Host("stringevents");
            OnVariableStringEvents comp = go.AddComponent<OnVariableStringEvents>();
            UiTestUtils.Set(comp, "_stringVariable", variable);
            List<string> seen = new List<string>();
            comp.OnEvent.AddListener(seen.Add);
            go.SetActive(true);

            variable.Value = "b";
            go.SetActive(false);
            Assert.AreEqual(0, Subscribers(variable, "Changed"));
            variable.Value = "c";
            go.SetActive(true);

            CollectionAssert.AreEqual(new[] { "a", "b", "c" }, seen);
            Assert.AreEqual(1, Subscribers(variable, "Changed"));
        }

        // ---- QuitEventHandler

        [Test]
        public void QuitEventHandler_QuitsOnEvent_AndStopsListeningWhenDisabled()
        {
            GameEvent evt = Asset<GameEvent>();
            int quits = 0;
            QuitEventHandler.QuitAction = () => quits++;
            GameObject go = Host("quit");
            QuitEventHandler comp = go.AddComponent<QuitEventHandler>();
            UiTestUtils.Set(comp, "_quitEvent", evt);
            go.SetActive(true);

            evt.Raise();
            Assert.AreEqual(1, quits);

            go.SetActive(false);
            evt.Raise();
            Assert.AreEqual(1, quits);
            Assert.AreEqual(0, Subscribers(evt, "GenericEvent"));
        }

        [Test]
        public void QuitEventHandler_NoEvent_WarnsInsteadOfThrowing()
        {
            GameObject go = Host("quitnone");
            go.AddComponent<QuitEventHandler>();
            LogAssert.Expect(LogType.Warning, "QuitEventHandler has no quit event assigned.");
            go.SetActive(true);
        }

        // ---- SendGameEventOnEnter

        [Test]
        public void SendGameEventOnEnter_RaisesItsEvent_AndToleratesNone()
        {
            GameEvent evt = Asset<GameEvent>();
            int raised = 0;
            evt.GenericEvent += () => raised++;
            GameObject go = Host("enter");
            SendGameEventOnEnter comp = go.AddComponent<SendGameEventOnEnter>();
            comp.Send();
            Assert.AreEqual(0, raised, "no event assigned: nothing, no throw");

            UiTestUtils.Set(comp, "_send", evt);
            comp.Send();
            Assert.AreEqual(1, raised);
        }

        // ---- SetBoolOnEnable / SetGameEventBoolWhenEnabled

        [Test]
        public void SetBoolOnEnable_TrueWhileEnabled_FalseWhenDisabled()
        {
            GameVariableBool variable = Asset<GameVariableBool>();
            GameObject go = Host("setbool");
            SetBoolOnEnable comp = go.AddComponent<SetBoolOnEnable>();
            UiTestUtils.Set(comp, "_bool", variable);
            go.SetActive(true);
            Assert.IsTrue(variable.Value);
            go.SetActive(false);
            Assert.IsFalse(variable.Value);
        }

        [Test]
        public void SetBoolOnEnable_NoVariable_WarnsInsteadOfThrowing()
        {
            GameObject go = Host("setboolnone");
            go.AddComponent<SetBoolOnEnable>();
            LogAssert.Expect(LogType.Warning, "SetBoolOnEnable has no bool variable assigned.");
            go.SetActive(true);
            LogAssert.Expect(LogType.Warning, "SetBoolOnEnable has no bool variable assigned.");
            go.SetActive(false);
        }

        [Test]
        public void SetGameEventBoolWhenEnabled_SetsValueOnEnable_AndWarnsWithoutVariable()
        {
            GameVariableBool variable = Asset<GameVariableBool>();
            GameObject go = Host("setwhen");
            SetGameEventBoolWhenEnabled comp = go.AddComponent<SetGameEventBoolWhenEnabled>();
            UiTestUtils.Set(comp, "_bool", variable);
            UiTestUtils.Set(comp, "_value", true);
            go.SetActive(true);
            Assert.IsTrue(variable.Value);

            GameObject none = Host("setwhennone");
            none.AddComponent<SetGameEventBoolWhenEnabled>();
            LogAssert.Expect(LogType.Warning, "SetGameEventBoolWhenEnabled has no bool variable assigned.");
            none.SetActive(true);
        }

        // ---- TriggerSound

        private TriggerSound MakeSound(GameEvent? evt, out GameObject go)
        {
            go = Host("sound");
            AudioSource source = go.AddComponent<AudioSource>();
            source.playOnAwake = false;
            AudioClip clip = AudioClip.Create("clip", 100, 1, 44100, false);
            _made.Add(clip);
            source.clip = clip;
            TriggerSound sound = go.AddComponent<TriggerSound>();
            UiTestUtils.Set(sound, "_audioSource", source);
            UiTestUtils.Set(sound, "_optionalTriggerEvent", evt);
            go.SetActive(true);
            return sound;
        }

        [Test]
        public void TriggerSound_PlaysOnEvent_AndDestroyRemovesListener()
        {
            GameEvent evt = Asset<GameEvent>();
            TriggerSound sound = MakeSound(evt, out GameObject go);
            int triggered = 0;
            sound.OnSoundTriggered.AddListener(() => triggered++);

            evt.Raise();
            Assert.AreEqual(1, sound.PlayCount);
            Assert.AreEqual(1, triggered);

            UnityEngine.Object.DestroyImmediate(go);
            Assert.AreEqual(0, Subscribers(evt, "GenericEvent"));
        }

        [Test]
        public void TriggerSound_MinimumWaitSkipsRepeats_AndPlaySoundTypeMatchesNameIgnoringCase()
        {
            TriggerSound sound = MakeSound(null, out _);
            UiTestUtils.Set(sound, "_minimumWait", 100f);

            sound.PlaySoundType("SLAP");
            sound.PlaySoundType("slap");
            Assert.AreEqual(1, sound.PlayCount, "second call is inside the wait");

            UiTestUtils.Set(sound, "_minimumWait", 0f);
            sound.PlaySoundType("other");
            Assert.AreEqual(1, sound.PlayCount, "different name: no play");
            sound.PlaySoundType(null!);
            Assert.AreEqual(1, sound.PlayCount, "null name: no play, no throw");
        }

        [Test]
        public void TriggerSound_NoAudioSource_WarnsInsteadOfThrowing()
        {
            GameObject go = Host("nosource");
            TriggerSound sound = go.AddComponent<TriggerSound>();
            LogAssert.Expect(LogType.Warning, "TriggerSound needs an AudioSource.");
            go.SetActive(true);

            sound.PlaySound();
            sound.Stop();
            Assert.AreEqual(0, sound.PlayCount);
        }

        [Test]
        public void TriggerSound_NoClip_WarnsInsteadOfPlayingNull()
        {
            GameObject go = Host("noclip");
            AudioSource source = go.AddComponent<AudioSource>();
            source.playOnAwake = false;
            TriggerSound sound = go.AddComponent<TriggerSound>();
            go.SetActive(true);

            LogAssert.Expect(LogType.Warning, "TriggerSound has no clip to play.");
            sound.PlaySound();
            Assert.AreEqual(0, sound.PlayCount);
        }
    }
}
