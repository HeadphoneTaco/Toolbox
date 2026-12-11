#nullable enable
using NUnit.Framework;
using UnityEngine;

namespace Toolbox.Core.Tests.PlayMode
{
    public class UnityEventsTests
    {
        [Test]
        public void EnableAndDisable_RaiseTheirEvents()
        {
            GameObject go = new GameObject("Events");
            go.SetActive(false);
            UnityEvents events = go.AddComponent<UnityEvents>();

            int enabled = 0;
            int disabled = 0;
            bool lastChanged = false;
            events.OnEnableEvent.AddListener(() => enabled++);
            events.OnDisableEvent.AddListener(() => disabled++);
            events.OnEnableChangedEvent.AddListener(value => lastChanged = value);

            go.SetActive(true);
            Assert.AreEqual(1, enabled);
            Assert.IsTrue(lastChanged);

            go.SetActive(false);
            Assert.AreEqual(1, disabled);
            Assert.IsFalse(lastChanged);

            Object.Destroy(go);
        }

        [Test]
        public void TypedEvents_PassTheirArguments()
        {
            GameObject target = new GameObject("Target");
            int intValue = 0;
            float floatValue = 0;
            string stringValue = "";
            GameObject? goValue = null;

            UnityEventInt intEvent = new UnityEventInt();
            intEvent.AddListener(v => intValue = v);
            intEvent.Invoke(4);

            UnityEventFloat floatEvent = new UnityEventFloat();
            floatEvent.AddListener(v => floatValue = v);
            floatEvent.Invoke(1.5f);

            UnityEventString stringEvent = new UnityEventString();
            stringEvent.AddListener(v => stringValue = v);
            stringEvent.Invoke("hi");

            UnityEventGameObject goEvent = new UnityEventGameObject();
            goEvent.AddListener(v => goValue = v);
            goEvent.Invoke(target);

            Assert.AreEqual(4, intValue);
            Assert.AreEqual(1.5f, floatValue);
            Assert.AreEqual("hi", stringValue);
            Assert.AreSame(target, goValue);

            Object.Destroy(target);
        }
    }
}
