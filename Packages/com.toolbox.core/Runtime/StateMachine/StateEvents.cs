#nullable enable
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.Serialization;

namespace Toolbox.Core
{
    /// <summary>Turns a <see cref="State"/>'s enter and exit into UnityEvents. Derived from CoreUtils StateEvents.</summary>
    public class StateEvents : MonoBehaviour
    {
        [FormerlySerializedAs("m_State")]
        [SerializeField, AutoFill] private State? _state;

        public UnityEventBool StateActiveEvent = new UnityEventBool();
        public UnityEvent OnStateEntered = new UnityEvent();
        public UnityEvent OnStateExited = new UnityEvent();

        private bool _init;
        private State? _subscribedState;

        private void Awake()
        {
            Init();
        }

        public void Init()
        {
            if (_init)
            {
                return;
            }

            State? state = _state != null ? _state : GetComponent<State>();
            if (state == null)
            {
                Debug.LogWarning($"No State found next to {name}.", this);
                return;
            }

            _init = true;
            _subscribedState = state;
            state.OnEntered += RaiseOnStateEntered;
            state.OnExited += RaiseOnStateExited;
        }

        private void RaiseOnStateEntered()
        {
            OnStateEntered.Invoke();
            StateActiveEvent.Invoke(true);
        }

        private void RaiseOnStateExited()
        {
            OnStateExited.Invoke();
            StateActiveEvent.Invoke(false);
        }

        private void OnDestroy()
        {
            if (_subscribedState != null)
            {
                _subscribedState.OnEntered -= RaiseOnStateEntered;
                _subscribedState.OnExited -= RaiseOnStateExited;
            }

            _subscribedState = null;
            _init = false;
        }
    }
}
