#nullable enable
using UnityEngine;
using UnityEngine.Serialization;

namespace Toolbox.Core
{
    /// <summary>
    /// Shows or hides a target object to follow a bool variable. Listens from Awake to OnDestroy (not OnEnable/OnDisable)
    /// because the target is often this very object: once hidden, it must still hear the variable to be shown again.
    /// Derived from CoreUtils EnableOnBool.
    /// </summary>
    public class EnableOnBool : MonoBehaviour
    {
        [FormerlySerializedAs("m_Target")]
        [SerializeField, AutoFill] private GameObject? _target;

        [FormerlySerializedAs("m_Bool")]
        [SerializeField, AutoFillAsset] private GameVariableBool? _bool;

        [FormerlySerializedAs("m_EnableWhenFalse")]
        [SerializeField] private bool _enableWhenFalse;

        private void Reset()
        {
            _target = gameObject;
        }

        private void Awake()
        {
            if (_bool == null)
            {
                Debug.LogWarning("EnableOnBool has no bool variable assigned.", this);
                return;
            }

            _bool.Changed += OnBoolChanged;
            OnBoolChanged(_bool.Value);
        }

        private void OnDestroy()
        {
            if (_bool != null)
            {
                _bool.Changed -= OnBoolChanged;
            }
        }

        private void OnBoolChanged(bool value)
        {
            GameObject target = _target != null ? _target : gameObject;
            target.SetActive(_enableWhenFalse ? !value : value);
        }
    }
}
