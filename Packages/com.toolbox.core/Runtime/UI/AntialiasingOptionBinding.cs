#nullable enable
using UnityEngine;
using UnityEngine.Serialization;

namespace Toolbox.Core
{
    /// <summary>Turns anti-aliasing on or off from a bool game variable, and reapplies it when the quality level changes. Derived from CoreUtils AntialiasingOptionBinding.</summary>
    public class AntialiasingOptionBinding : MonoBehaviour
    {
        [FormerlySerializedAs("m_GameVariable")]
        [SerializeField] private GameVariableBool? _gameVariable;

        [FormerlySerializedAs("m_QualityLevel")]
        [SerializeField] private GameVariableInt? _qualityLevel;

        /// <summary>The anti-aliasing sample count: 0 when off, else 4 above quality level 2 and 2 otherwise.</summary>
        internal static int AmountFor(bool on, int qualityLevel)
        {
            if (!on)
            {
                return 0;
            }

            return qualityLevel > 2 ? 4 : 2;
        }

        private void OnEnable()
        {
            if (_gameVariable == null)
            {
                Debug.LogWarning("AntialiasingOptionBinding has no variable.", this);
                return;
            }

            Apply();
            _gameVariable.Changed += OnChanged;
            if (_qualityLevel != null)
            {
                _qualityLevel.Changed += OnQualityChanged;
            }
        }

        private void OnDisable()
        {
            if (_gameVariable != null)
            {
                _gameVariable.Changed -= OnChanged;
            }

            if (_qualityLevel != null)
            {
                _qualityLevel.Changed -= OnQualityChanged;
            }
        }

        private void OnChanged(bool value)
        {
            Apply();
        }

        private void OnQualityChanged(int level)
        {
            Apply();
        }

        private void Apply()
        {
            if (_gameVariable != null)
            {
                QualitySettings.antiAliasing = AmountFor(_gameVariable.Value, QualitySettings.GetQualityLevel());
            }
        }
    }
}
