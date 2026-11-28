#nullable enable
using System;
using UnityEngine;

namespace Toolbox.Core
{
    /// <summary>A game event that also holds a value. Derived from CoreUtils BaseGameVariable.</summary>
    public abstract class BaseGameVariable : BaseGameEvent
    {
        public abstract void ResetValue();

        /// <summary>The type of the held value (used by the Inspector to pick a field).</summary>
        public abstract Type ValueType { get; }

        /// <summary>The runtime value, boxed. Setting it goes through <c>Value</c>, so listeners are notified.</summary>
        public abstract object? BoxedValue { get; set; }
    }

    public abstract class BaseGameVariable<T> : BaseGameVariable
    {
        [SerializeField] protected T _initialValue = default!;
        [NonSerialized] protected T _currentValue = default!;
        [NonSerialized] private T _lastSeenValue = default!;

        public override Type ValueType => typeof(T);

        public override object? BoxedValue
        {
            get => GetValue();
            set => Value = value == null ? default! : (T)value;
        }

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

        /// <summary>
        /// The value as text ("--null--" when null). Setting it parses the text with <see cref="Parse"/> and
        /// assigns <c>Value</c>, so listeners are notified. Bad text throws and leaves the value unchanged.
        /// </summary>
        public override string ValueString
        {
            get => ToText(GetValue());
            set => Value = Parse(value);
        }

        /// <summary>Converts text to a value. Numbers use the invariant culture. Throws <see cref="FormatException"/> on bad text.</summary>
        public T Parse(string text)
        {
            if (TryParse(text, out T result))
            {
                return result;
            }

            throw new FormatException($"'{text}' is not a valid {typeof(T).Name} for {name}.");
        }

        /// <summary>Converts text to a value without throwing; false when the text is not valid.</summary>
        protected abstract bool TryParse(string? text, out T result);

        /// <summary>Converts a value to text. Numbers use the invariant culture.</summary>
        protected virtual string ToText(T value) => value == null ? "--null--" : value.ToString();

        /// <summary>Restores the initial value without raising anything.</summary>
        public override void ResetValue()
        {
            _currentValue = Sanitize(_initialValue);
            _lastSeenValue = _currentValue;
        }

        /// <summary>
        /// Live Inspector editing: when the current value was changed behind our back during Play,
        /// notify listeners once. Does nothing outside Play mode.
        /// </summary>
        protected virtual void OnValidate()
        {
            if (!Application.isPlaying || AreEqual(_currentValue, _lastSeenValue))
            {
                return;
            }

            Raise();
        }

        protected virtual T Sanitize(T value) => value;

        protected virtual void SetValue(T value)
        {
            _currentValue = value;
        }

        protected virtual T GetValue() => _currentValue;

        protected virtual bool AreEqual(T a, T b) => Equals(a, b);

        protected override void ResetValueState()
        {
            Changed = null;
            ResetValue();
        }

        protected override void RaiseDefault()
        {
            _lastSeenValue = GetValue();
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
