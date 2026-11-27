#nullable enable
using System;
using UnityEngine;

namespace Toolbox.Core
{
    /// <summary>A float clamped between a minimum and maximum. Fires MinReached/MaxReached when the (requested) value reaches or passes a limit.</summary>
    [CreateAssetMenu(menuName = "Toolbox/Game Variable/Float Range", order = (int)MenuOrder.VariableFloatRange)]
    public class GameVariableFloatRange : GameVariableFloat
    {
        [SerializeField] private float m_MinValue;
        [SerializeField] private float m_MaxValue = 1;

        public event Action? MinReached;
        public event Action? MaxReached;

        public float Progress
        {
            get => (Value - m_MinValue) / (m_MaxValue - m_MinValue);
            set => Value = value * (m_MaxValue - m_MinValue) + m_MinValue;
        }

        protected override float Sanitize(float value)
        {
            return Mathf.Clamp(value, m_MinValue, m_MaxValue);
        }

        protected override void SetValue(float value)
        {
            base.SetValue(value);
            // value is already clamped, so "reached or passed" a limit means it equals the limit.
            if (value <= m_MinValue)
            {
                MinReached?.Invoke();
            }
            else if (value >= m_MaxValue)
            {
                MaxReached?.Invoke();
            }
        }

        protected override void ResetValueState()
        {
            MinReached = null;
            MaxReached = null;
            base.ResetValueState();
        }

        private void OnValidate()
        {
            m_MinValue = Mathf.Min(m_MinValue, m_MaxValue);
            m_InitialValue = Mathf.Clamp(m_InitialValue, m_MinValue, m_MaxValue);
        }
    }
}
