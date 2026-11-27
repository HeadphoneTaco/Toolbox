#nullable enable
using System;
using UnityEngine;

namespace Toolbox.Core
{
    /// <summary>A float clamped between a minimum and maximum. Fires MinReached/MaxReached when the (requested) value reaches or passes a limit.</summary>
    [CreateAssetMenu(menuName = "Toolbox/Game Variable/Float Range", order = (int)MenuOrder.VariableFloatRange)]
    public class GameVariableFloatRange : GameVariableFloat
    {
        [SerializeField] private float _minValue;
        [SerializeField] private float _maxValue = 1;

        public event Action? MinReached;
        public event Action? MaxReached;

        public float Progress
        {
            get => (Value - _minValue) / (_maxValue - _minValue);
            set => Value = value * (_maxValue - _minValue) + _minValue;
        }

        protected override float Sanitize(float value)
        {
            return Mathf.Clamp(value, _minValue, _maxValue);
        }

        protected override void SetValue(float value)
        {
            base.SetValue(value);
            // value is already clamped, so "reached or passed" a limit means it equals the limit.
            if (value <= _minValue)
            {
                MinReached?.Invoke();
            }
            else if (value >= _maxValue)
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

        protected override void OnValidate()
        {
            base.OnValidate();
            _minValue = Mathf.Min(_minValue, _maxValue);
            _initialValue = Mathf.Clamp(_initialValue, _minValue, _maxValue);
        }
    }
}
