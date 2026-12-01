#nullable enable
using UnityEngine;
using UnityEngine.Serialization;

namespace Toolbox.Core
{
    /// <summary>Raises OnEvent with a string variable's value, when enabled and on every change while enabled. Derived from CoreUtils OnVariableStringEvents.</summary>
    public class OnVariableStringEvents : MonoBehaviour
    {
        [FormerlySerializedAs("m_StringVariable")]
        [SerializeField, AutoFillAsset] private GameVariableString? _stringVariable;

        public UnityEventString OnEvent = new UnityEventString();

        private void OnEnable()
        {
            if (_stringVariable == null)
            {
                Debug.LogWarning($"No variable assigned to {name}.", this);
                return;
            }

            OnEvent.Invoke(_stringVariable.Value);
            _stringVariable.Changed += OnChanged;
        }

        private void OnDisable()
        {
            if (_stringVariable != null)
            {
                _stringVariable.Changed -= OnChanged;
            }
        }

        private void OnChanged(string value)
        {
            OnEvent.Invoke(value);
        }
    }
}
