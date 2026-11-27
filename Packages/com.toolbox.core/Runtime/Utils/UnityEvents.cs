#nullable enable
using UnityEngine;
using UnityEngine.Events;

namespace Toolbox.Core
{
    /// <summary>Exposes enable and disable as UnityEvents so they can be wired in the Inspector.</summary>
    public class UnityEvents : MonoBehaviour
    {
        public UnityEvent OnEnableEvent = new UnityEvent();
        public UnityEvent OnDisableEvent = new UnityEvent();
        public UnityEventBool OnEnableChangedEvent = new UnityEventBool();

        private void OnEnable()
        {
            OnEnableEvent.Invoke();
            OnEnableChangedEvent.Invoke(true);
        }

        private void OnDisable()
        {
            OnDisableEvent.Invoke();
            OnEnableChangedEvent.Invoke(false);
        }
    }
}
