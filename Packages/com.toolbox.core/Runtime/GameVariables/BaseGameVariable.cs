#nullable enable
using System;
using UnityEngine;

namespace Toolbox.Core
{
    /// <summary>A game event that also holds a value. Derived from CoreUtils BaseGameVariable.</summary>
    public abstract class BaseGameVariable : BaseGameEvent
    {
        public abstract void ResetValue();
    }

    public abstract class BaseGameVariable<T> : BaseGameVariable
    {
        [SerializeField] protected T m_InitialValue = default!;
        [NonSerialized] protected T m_CurrentValue = default!;

        public event Action<T>? Changed;

        public T Value
        {
            get => GetValue();
            set
            {
                value = Sanitize(value);
                if (AreEqual(GetValue(), value))
                {
                    return;
                }

                SetValue(value);
                Raise();
            }
        }

        public override string ValueString => GetValue() == null ? "--null--" : GetValue()!.ToString();

        /// <summary>Restores the initial value without raising anything.</summary>
        public override void ResetValue()
        {
            m_CurrentValue = Sanitize(m_InitialValue);
        }

        protected virtual T Sanitize(T value) => value;

        protected virtual void SetValue(T value)
        {
            m_CurrentValue = value;
        }

        protected virtual T GetValue() => m_CurrentValue;

        protected virtual bool AreEqual(T a, T b) => Equals(a, b);

        protected override void ResetValueState()
        {
            Changed = null;
            ResetValue();
        }

        protected override void RaiseDefault()
        {
            DataInfo = $"({ValueString})";
            RaiseGeneric();
            if (Changed != null)
            {
                try
                {
                    Changed(GetValue());
                }
                catch (Exception e)
                {
                    Debug.LogException(e);
                }
            }
        }
    }
}
