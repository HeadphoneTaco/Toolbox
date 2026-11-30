#nullable enable
using UnityEngine;
using UnityEngine.Serialization;

namespace Toolbox.Core
{
    /// <summary>Raises OnVariableChanged with a float variable's value, once at start and on every change. Derived from CoreUtils OnVariableFloatEvents.</summary>
    public class OnVariableFloatEvents : MonoBehaviour
    {
        [FormerlySerializedAs("m_Float")]
        [SerializeField] private GameVariableFloat? _float;

        public UnityEventFloat OnVariableChanged = new UnityEventFloat();

        private void Awake()
        {
            if (_float == null)
            {
                Debug.LogWarning($"No float assigned to {name}.", this);
                return;
            }

            OnVariableChanged.Invoke(_float.Value);
            _float.Changed += OnChanged;
        }

        private void OnDestroy()
        {
            if (_float != null)
            {
                _float.Changed -= OnChanged;
            }
        }

        private void OnChanged(float value)
        {
            OnVariableChanged.Invoke(value);
        }
    }
}
