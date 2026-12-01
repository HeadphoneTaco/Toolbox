#nullable enable
using System;
using JetBrains.Annotations;
using UnityEngine;
using UnityEngine.Serialization;

namespace Toolbox.Core
{
    /// <summary>One state of a <see cref="StateMachine"/>: a child object that is active only while it is the current state. Derived from CoreUtils State.</summary>
    public class State : MonoBehaviour
    {
        [FormerlySerializedAs("m_StateMachine")]
        [SerializeField, AutoFillFromParent] private StateMachine? _stateMachine;

        private bool _init;
        private bool _subscribed;
        private StateMachine? _subscribedMachine;

        public event Action? OnEntered;
        public event Action? OnExited;

        public bool IsFirst => transform.GetSiblingIndex() == 0;

        public bool IsLast => transform.parent != null && transform.GetSiblingIndex() == transform.parent.childCount - 1;

        /// <summary>The machine this state belongs to: the assigned one, else the parent's. Logs an error and returns null when there is none.</summary>
        public StateMachine? StateMachine
        {
            get
            {
                if (_stateMachine != null)
                {
                    return _stateMachine;
                }

                if (transform.parent != null)
                {
                    _stateMachine = transform.parent.GetComponent<StateMachine>();
                }

                if (_stateMachine == null)
                {
                    Debug.LogError("States must be the child of a StateMachine to operate.", this);
                    return null;
                }

                return _stateMachine;
            }
        }

        private void Awake()
        {
            Subscribe();
        }

        private void OnDestroy()
        {
            // Unsubscribe from the machine we subscribed to, even if the reference was cleared since.
            if (_subscribed && _subscribedMachine != null)
            {
                _subscribedMachine.OnStateEntered -= HandleStateEntered;
                _subscribedMachine.OnStateExited -= HandleStateExited;
            }

            _subscribed = false;
            _subscribedMachine = null;
        }

        /// <summary>Called by the machine before it picks the first state. Safe to call more than once.</summary>
        public void Init()
        {
            if (_init)
            {
                return;
            }

            _init = true;
            Subscribe();

            StateEvents? events = GetComponent<StateEvents>();
            if (events != null)
            {
                events.Init();
            }

            RaiseOnExited();
        }

        // Awake and Init both call this; the guard keeps a state from hearing every change twice.
        private void Subscribe()
        {
            if (_subscribed)
            {
                return;
            }

            StateMachine? machine = StateMachine;
            if (machine == null)
            {
                return;
            }

            _subscribed = true;
            _subscribedMachine = machine;
            machine.OnStateEntered += HandleStateEntered;
            machine.OnStateExited += HandleStateExited;
        }

        [UsedImplicitly]
        public void SetState()
        {
            StateMachine?.ChangeState(name);
        }

        [UsedImplicitly]
        public void ChangeState(int childIndex)
        {
            StateMachine?.ChangeState(childIndex);
        }

        [UsedImplicitly]
        public void ChangeState(GameObject state)
        {
            StateMachine?.ChangeState(state);
        }

        [UsedImplicitly]
        public void ChangeState(string state)
        {
            StateMachine?.ChangeState(state);
        }

        [UsedImplicitly]
        public void Next()
        {
            StateMachine?.Next();
        }

        [UsedImplicitly]
        public void Previous()
        {
            StateMachine?.Previous();
        }

        [UsedImplicitly]
        public void Exit()
        {
            StateMachine?.Exit();
        }

        private void HandleStateEntered(GameObject obj)
        {
            if (obj == gameObject)
            {
                RaiseOnEntered();
            }
        }

        private void HandleStateExited(GameObject obj)
        {
            if (obj == gameObject)
            {
                RaiseOnExited();
            }
        }

        protected virtual void RaiseOnEntered()
        {
            OnEntered?.Invoke();
        }

        protected virtual void RaiseOnExited()
        {
            OnExited?.Invoke();
        }
    }
}
