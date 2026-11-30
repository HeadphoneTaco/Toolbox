#nullable enable
using UnityEngine;
using UnityEngine.Serialization;

namespace Toolbox.Core
{
    /// <summary>Sets a bool variable true while this component is enabled, false when it is disabled. Derived from CoreUtils SetBoolOnEnable.</summary>
    public class SetBoolOnEnable : MonoBehaviour
    {
        [FormerlySerializedAs("m_Bool")]
        [SerializeField] private GameVariableBool? _bool;

        private void OnEnable()
        {
            Apply(true);
        }

        private void OnDisable()
        {
            Apply(false);
        }

        private void Apply(bool value)
        {
            if (_bool == null)
            {
                Debug.LogWarning("SetBoolOnEnable has no bool variable assigned.", this);
                return;
            }

            _bool.Value = value;
        }
    }
}
