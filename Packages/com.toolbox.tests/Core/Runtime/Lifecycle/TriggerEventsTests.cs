using System.Collections;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.TestTools;

namespace Toolbox.Core.Tests.PlayMode
{
    public class TriggerEventsTests
    {
        private GameObject _zone;
        private GameObject _mover;

        [TearDown]
        public void TearDown()
        {
            if (_zone)
            {
                Object.DestroyImmediate(_zone);
            }

            if (_mover)
            {
                Object.DestroyImmediate(_mover);
            }
        }

        [UnityTest]
        public IEnumerator EnteringAndLeavingTheTrigger_RaisesOnEnterAndOnExit()
        {
            _zone = new GameObject("zone");
            _zone.AddComponent<BoxCollider>().isTrigger = true;
            TriggerEvents events = _zone.AddComponent<TriggerEvents>();
            int enters = 0;
            int exits = 0;
            events.OnEnter.AddListener(() => enters++);
            events.OnExit.AddListener(() => exits++);

            _mover = new GameObject("mover");
            _mover.transform.position = new Vector3(10, 0, 0);
            _mover.AddComponent<SphereCollider>();
            Rigidbody body = _mover.AddComponent<Rigidbody>();
            body.isKinematic = true;
            yield return new WaitForFixedUpdate();

            _mover.transform.position = Vector3.zero;
            yield return new WaitForSeconds(0.2f);
            Assert.AreEqual(1, enters, "entered once");
            Assert.AreEqual(0, exits);

            _mover.transform.position = new Vector3(10, 0, 0);
            yield return new WaitForSeconds(0.2f);
            Assert.AreEqual(1, enters);
            Assert.AreEqual(1, exits, "left once");
        }
    }
}
