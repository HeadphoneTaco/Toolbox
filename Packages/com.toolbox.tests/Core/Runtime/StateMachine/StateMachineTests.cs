#nullable enable
using System.Collections.Generic;
using System.Reflection;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.TestTools;

namespace Toolbox.Core.Tests.PlayMode
{
    /// <summary>Play-mode tests for the state machine components in Runtime/StateMachine.</summary>
    public class StateMachineTests
    {
        private readonly List<Object> _made = new List<Object>();

        [TearDown]
        public void TearDown()
        {
            foreach (Object o in _made)
            {
                if (o != null)
                {
                    Object.DestroyImmediate(o);
                }
            }

            _made.Clear();
        }

        private StateMachine Build(string defaultState, params string[] names)
        {
            GameObject root = new GameObject("machine");
            root.SetActive(false);
            _made.Add(root);
            StateMachine machine = root.AddComponent<StateMachine>();
            foreach (string n in names)
            {
                GameObject child = new GameObject(n);
                child.transform.SetParent(root.transform);
                child.AddComponent<State>();
            }

            if (defaultState.Length > 0)
            {
                machine.SetDefaultState(defaultState);
            }

            root.SetActive(true);
            return machine;
        }

        [Test]
        public void DefaultState_IsTheOnlyActiveChild()
        {
            StateMachine machine = Build("B", "A", "B", "C");

            Assert.AreEqual("B", machine.CurrentState!.name);
            Assert.IsFalse(machine.transform.GetChild(0).gameObject.activeSelf);
            Assert.IsTrue(machine.transform.GetChild(1).gameObject.activeSelf);
            Assert.IsFalse(machine.transform.GetChild(2).gameObject.activeSelf);
        }

        [Test]
        public void ChangeState_ByNameIndexAndObject_SwitchesAndExits()
        {
            StateMachine machine = Build("A", "A", "B", "C");

            machine.ChangeState("c");
            Assert.AreEqual("C", machine.CurrentState!.name);
            machine.ChangeState(1);
            Assert.AreEqual("B", machine.CurrentState!.name);
            machine.ChangeState(machine.transform.GetChild(0).gameObject);
            Assert.AreEqual("A", machine.CurrentState!.name);
            machine.ChangeState(-1);
            Assert.IsNull(machine.CurrentState);
            Assert.IsFalse(machine.transform.GetChild(0).gameObject.activeSelf);
        }

        [Test]
        public void NextAndPrevious_StopAtTheEnds()
        {
            StateMachine machine = Build("A", "A", "B");

            machine.Previous();
            Assert.AreEqual("A", machine.CurrentState!.name);
            machine.Next();
            machine.Next();
            Assert.AreEqual("B", machine.CurrentState!.name);
        }

        [Test]
        public void ChangeState_ToAnUnknownNameOrIndex_WarnsAndKeepsTheState()
        {
            StateMachine machine = Build("A", "A", "B");

            LogAssert.Expect(LogType.Warning, new System.Text.RegularExpressions.Regex("does not contain a state"));
            machine.ChangeState("nope");
            LogAssert.Expect(LogType.Warning, new System.Text.RegularExpressions.Regex("greater than the amount"));
            machine.ChangeState(7);

            Assert.AreEqual("A", machine.CurrentState!.name);
        }

        [Test]
        public void Regression_StateEnteredFiresOncePerChange_NotTwice()
        {
            // CoreUtils State subscribed to the machine in both Awake and Init, so every change was heard twice.
            StateMachine machine = Build("A", "A", "B");
            State b = machine.transform.GetChild(1).GetComponent<State>();
            int entered = 0;
            int exited = 0;
            b.OnEntered += () => entered++;
            b.OnExited += () => exited++;

            machine.ChangeState("B");
            machine.ChangeState("A");

            Assert.AreEqual(1, entered);
            Assert.AreEqual(1, exited);
        }

        [Test]
        public void Regression_StateEvents_StopFiringOnceDestroyed()
        {
            // CoreUtils StateEvents unsubscribed the UnityEvent's Invoke, not its own handlers, so it never let go.
            StateMachine machine = Build("A", "A", "B");
            GameObject b = machine.transform.GetChild(1).gameObject;
            StateEvents events = b.AddComponent<StateEvents>();
            int fired = 0;
            events.OnStateEntered.AddListener(() => fired++);

            machine.ChangeState("B");
            Assert.AreEqual(1, fired, "while the component exists it fires");
            machine.ChangeState("A");

            Object.DestroyImmediate(events);
            machine.ChangeState("B");

            Assert.AreEqual(1, fired, "after it is destroyed it stays silent");
        }

        [Test]
        public void StateEvents_ReportActiveFlag()
        {
            StateMachine machine = Build("A", "A", "B");
            StateEvents events = machine.transform.GetChild(1).gameObject.AddComponent<StateEvents>();
            List<bool> seen = new List<bool>();
            events.StateActiveEvent.AddListener(seen.Add);

            machine.ChangeState("B");
            machine.ChangeState("A");

            CollectionAssert.AreEqual(new[] { true, false }, seen);
        }

        [Test]
        public void Regression_StateMachineEvents_WithNoMachine_DoesNotThrow()
        {
            // CoreUtils StateMachineEvents threw a NullReferenceException in OnEnable when no machine was found.
            GameObject go = new GameObject("lonely");
            _made.Add(go);
            go.SetActive(false);
            go.AddComponent<StateMachineEvents>();

            LogAssert.Expect(LogType.Warning, new System.Text.RegularExpressions.Regex("No StateMachine found"));
            Assert.DoesNotThrow(() => go.SetActive(true));
            Assert.DoesNotThrow(() => go.SetActive(false));
        }

        [Test]
        public void StateMachineEvents_RaiseEnterExitAndEndsThenStopWhenDisabled()
        {
            StateMachine machine = Build("A", "A", "B");
            StateMachineEvents events = machine.gameObject.AddComponent<StateMachineEvents>();
            List<string> seen = new List<string>();
            events.OnStateEntered.AddListener(g => seen.Add("in " + g.name));
            events.OnStateExited.AddListener(g => seen.Add("out " + g.name));
            events.OnLastStateEntered.AddListener(() => seen.Add("last"));

            machine.ChangeState("B");
            CollectionAssert.AreEqual(new[] { "out A", "last", "in B" }, seen);

            events.enabled = false;
            machine.ChangeState("A");
            Assert.AreEqual(3, seen.Count, "disabled means no more events");
        }

        [Test]
        public void Regression_IsLast_OnAStateWithNoParent_DoesNotThrow()
        {
            // CoreUtils State.IsLast dereferenced transform.parent.
            GameObject go = new GameObject("orphan");
            _made.Add(go);
            go.SetActive(false);
            State state = go.AddComponent<State>();

            Assert.IsFalse(state.IsLast);
        }

        [Test]
        public void Regression_SetDefaultState_WithAnUnknownName_DoesNotThrow()
        {
            // CoreUtils SetDefaultState dereferenced the missing transform.
            StateMachine machine = Build("A", "A", "B");

            LogAssert.Expect(LogType.Warning, new System.Text.RegularExpressions.Regex("default state was not changed"));
            Assert.DoesNotThrow(() => machine.SetDefaultState("nope"));
            Assert.AreEqual("A", machine.DefaultState!.name);
        }

        [Test]
        public void StateMethods_ChangeTheirMachine()
        {
            StateMachine machine = Build("A", "A", "B", "C");
            State b = machine.transform.GetChild(1).GetComponent<State>();

            b.SetState();
            Assert.AreEqual("B", machine.CurrentState!.name);
            b.Next();
            Assert.AreEqual("C", machine.CurrentState!.name);
            b.Previous();
            Assert.AreEqual("B", machine.CurrentState!.name);
            b.Exit();
            Assert.IsNull(machine.CurrentState);
        }

        [Test]
        public void Regression_OnStateChangeEvents_SendsExitOnExit_NotOnEveryUpdate()
        {
            // CoreUtils sent the exit event from OnStateUpdate, so it fired every frame the state was running.
            GameObject go = new GameObject("animated");
            _made.Add(go);
            Animator animator = go.AddComponent<Animator>();
            EventReceiver receiver = go.AddComponent<EventReceiver>();
            OnStateChangeEvents behaviour = ScriptableObject.CreateInstance<OnStateChangeEvents>();
            _made.Add(behaviour);
            Set(behaviour, "_sendEventOnEnter", "enter");
            Set(behaviour, "_sendEventOnExit", "exit");

            behaviour.OnStateEnter(animator, default, 0);
            behaviour.OnStateUpdate(animator, default, 0);
            behaviour.OnStateUpdate(animator, default, 0);
            CollectionAssert.AreEqual(new[] { "enter" }, receiver.Received);

            behaviour.OnStateExit(animator, default, 0);
            CollectionAssert.AreEqual(new[] { "enter", "exit" }, receiver.Received);
        }

        private static void Set(object target, string field, string value)
        {
            target.GetType().GetField(field, BindingFlags.Instance | BindingFlags.NonPublic)!.SetValue(target, value);
        }

        private class EventReceiver : MonoBehaviour
        {
            public readonly List<string> Received = new List<string>();

            // Called by the Animator's SendMessage("SendEvent", name).
            private void SendEvent(string eventName)
            {
                Received.Add(eventName);
            }
        }
    }
}
