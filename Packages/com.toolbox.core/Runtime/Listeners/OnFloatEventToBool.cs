#nullable enable
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.Serialization;

namespace Toolbox.Core
{
    /// <summary>Raises OnTrue or OnFalse as a float variable is at or above the mid point. Derived from CoreUtils OnFloatEventToBool.</summary>
    public class OnFloatEventToBool : MonoBehaviour
    {
        [FormerlySerializedAs("m_Float")]
        [SerializeField] private GameVariableFloat? _float;

        [FormerlySerializedAs("m_MidPoint")]
        [SerializeField, Range(0, 1)] private float _midPoint = 0.5f;

        public UnityEvent OnTrue = new UnityEvent();
        public UnityEvent OnFalse = new UnityEvent();

        private void OnEnable()
        {
            if (_float == null)
            {
                Debug.LogWarning($"No float variable assigned to {name}.", this);
                return;
            }

            _float.Changed += OnFloatChanged;
            OnFloatChanged(_float.Value);
        }

        private void OnDisable()
        {
            if (_float != null)
            {
                _float.Changed -= OnFloatChanged;
            }
        }

        private void OnFloatChanged(float value)
        {
            if (value >= _midPoint)
            {
                OnTrue.Invoke();
            }
            else
            {
                OnFalse.Invoke();
            }
        }
    }
}
