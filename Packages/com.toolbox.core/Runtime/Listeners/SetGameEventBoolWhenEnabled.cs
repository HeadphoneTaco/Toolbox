#nullable enable
using UnityEngine;
using UnityEngine.Serialization;

namespace Toolbox.Core
{
    /// <summary>
    /// Sets a bool variable to a value when enabled and, when a check rate of zero or more is given, keeps putting it
    /// back every that many seconds. Derived from CoreUtils SetGameEventBoolWhenEnabled.
    /// </summary>
    public class SetGameEventBoolWhenEnabled : MonoBehaviour
    {
        [FormerlySerializedAs("m_Bool")]
        [SerializeField] private GameVariableBool? _bool;

        [FormerlySerializedAs("m_Value")]
        [SerializeField] private bool _value;

        [FormerlySerializedAs("m_CheckRate")]
        [SerializeField] private float _checkRate = -1;

        private float _nextCheck;

        private void OnEnable()
        {
            if (_bool == null)
            {
                Debug.LogWarning("SetGameEventBoolWhenEnabled has no bool variable assigned.", this);
                return;
            }

            _bool.Value = _value;
            _nextCheck = Time.time + _checkRate;
        }

        private void Update()
        {
            if (_bool == null || _checkRate < 0 || _nextCheck > Time.time)
            {
                return;
            }

            _nextCheck = Time.time + _checkRate;

            if (_bool.Value != _value)
            {
                _bool.Value = _value;
            }
        }
    }
}
