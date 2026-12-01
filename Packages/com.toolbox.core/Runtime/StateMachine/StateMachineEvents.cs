#nullable enable
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.Serialization;

namespace Toolbox.Core
{
    /// <summary>Turns a <see cref="StateMachine"/>'s changes into UnityEvents while this component is enabled. Derived from CoreUtils StateMachineEvents.</summary>
    public class StateMachineEvents : MonoBehaviour
    {
        [FormerlySerializedAs("m_StateMachine")]
        [SerializeField, AutoFill] private StateMachine? _stateMachine;

        public UnityEventGameObject OnStateEntered = new UnityEventGameObject();
        public UnityEventGameObject OnStateExited = new UnityEventGameObject();
        public UnityEvent OnFirstStateEntered = new UnityEvent();
        public UnityEvent OnFirstStateExited = new UnityEvent();
        public UnityEvent OnLastStateEntered = new UnityEvent();
        public UnityEvent OnLastStateExited = new UnityEvent();

        private StateMachine? _subscribedMachine;

        private void OnEnable()
        {
            StateMachine? machine = _stateMachine != null ? _stateMachine : GetComponent<StateMachine>();
            if (machine == null)
            {
                Debug.LogWarning($"No StateMachine found for {name}.", this);
                return;
            }

            _subscribedMachine = machine;
            machine.OnStateEntered += RaiseStateEntered;
            machine.OnStateExited += RaiseStateExited;
            machine.OnFirstStateEntered += RaiseFirstEntered;
            machine.OnFirstStateExited += RaiseFirstExited;
            machine.OnLastStateEntered += RaiseLastEntered;
            machine.OnLastStateExited += RaiseLastExited;
        }

        private void OnDisable()
        {
            if (_subscribedMachine == null)
            {
                return;
            }

            _subscribedMachine.OnStateEntered -= RaiseStateEntered;
            _subscribedMachine.OnStateExited -= RaiseStateExited;
            _subscribedMachine.OnFirstStateEntered -= RaiseFirstEntered;
            _subscribedMachine.OnFirstStateExited -= RaiseFirstExited;
            _subscribedMachine.OnLastStateEntered -= RaiseLastEntered;
            _subscribedMachine.OnLastStateExited -= RaiseLastExited;
            _subscribedMachine = null;
        }

        private void RaiseStateEntered(GameObject state) => OnStateEntered.Invoke(state);

        private void RaiseStateExited(GameObject state) => OnStateExited.Invoke(state);

        private void RaiseFirstEntered() => OnFirstStateEntered.Invoke();

        private void RaiseFirstExited() => OnFirstStateExited.Invoke();

        private void RaiseLastEntered() => OnLastStateEntered.Invoke();

        private void RaiseLastExited() => OnLastStateExited.Invoke();
    }
}
