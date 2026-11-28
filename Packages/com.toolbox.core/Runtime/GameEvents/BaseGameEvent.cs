#nullable enable
using System;
using UnityEngine;

namespace Toolbox.Core
{
    /// <summary>
    /// Base for game events: ScriptableObject assets other objects can raise and listen to.
    /// Derived from CoreUtils BaseGameEvent.
    /// </summary>
    public abstract class BaseGameEvent : ScriptableObject
    {
        [SerializeField] private string _eventName = "";
        [SerializeField, Multiline] protected string _eventDescription = "";
        [SerializeField] private bool _debugLog;

        /// <summary>Raised whenever the event is raised, whatever its payload.</summary>
        public event Action? GenericEvent;

        public string Name => _eventName.IsNullOrEmpty() ? name : _eventName;

        /// <summary>Text for the current value; empty for plain events. Plain events cannot be set from text.</summary>
        public virtual string ValueString
        {
            get => "";
            set => throw new NotSupportedException($"{GetType().Name} does not hold a value, so it cannot be set from text.");
        }

        protected string DataInfo { private get; set; } = "";

        protected virtual void OnEnable()
        {
            GameEventRegistry.Register(this);
            ResetState();
        }

        protected virtual void OnDisable()
        {
            GameEventRegistry.Unregister(this);
        }

        /// <summary>Drops all listeners (and for variables restores the initial value).</summary>
        internal void ResetState()
        {
            GenericEvent = null;
            ResetListeners();
            ResetValueState();
        }

        protected virtual void ResetListeners() { }

        protected virtual void ResetValueState() { }

        protected abstract void RaiseDefault();

        protected void RaiseGeneric()
        {
            if (_debugLog)
            {
                Debug.LogFormat(this, "Raise {0}{1}", name, DataInfo);
            }

            GenericEvent?.Invoke();
        }

        public void Raise()
        {
            RaiseDefault();
        }
    }

    /// <summary>A game event carrying a value of type <typeparamref name="T"/>.</summary>
    public abstract class BaseGameEvent<T> : BaseGameEvent
    {
        public event Action<T>? Event;

        protected override void ResetListeners()
        {
            Event = null;
        }

        protected override void RaiseDefault()
        {
            Raise(default!);
        }

        public void Raise(T value)
        {
            DataInfo = $"({(value == null ? "--null--" : value.ToString())})";
            RaiseGeneric();
            Event?.Invoke(value);
        }
    }
}
