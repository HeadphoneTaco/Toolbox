#nullable enable
using UnityEngine;
using UnityEngine.Events;

namespace Toolbox.Core
{
    /// <summary>Raises UnityEvents when a collider enters or leaves this object's trigger collider.</summary>
    public class TriggerEvents : MonoBehaviour
    {
        public UnityEvent OnEnter = new UnityEvent();
        public UnityEvent OnExit = new UnityEvent();

        private void OnTriggerEnter(Collider other)
        {
            OnEnter?.Invoke();
        }

        private void OnTriggerExit(Collider other)
        {
            OnExit?.Invoke();
        }
    }
}
