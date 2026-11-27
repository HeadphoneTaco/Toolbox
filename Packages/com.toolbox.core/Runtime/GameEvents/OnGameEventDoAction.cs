#nullable enable
using UnityEngine;
using UnityEngine.Events;

namespace Toolbox.Core
{
    /// <summary>Invokes a UnityEvent whenever the assigned game event is raised. Listens from Awake to OnDestroy, as the original did.</summary>
    public class OnGameEventDoAction : MonoBehaviour
    {
        [SerializeField] private BaseGameEvent? _gameEvent;

        public UnityEvent Action = new UnityEvent();

        private void Awake()
        {
            if (_gameEvent != null)
            {
                _gameEvent.GenericEvent += OnEvent;
            }
            else
            {
                Debug.LogWarning("GameEvent not set.", this);
            }
        }

        private void OnDestroy()
        {
            if (_gameEvent != null)
            {
                _gameEvent.GenericEvent -= OnEvent;
            }
        }

        private void OnEvent()
        {
            Action.Invoke();
        }
    }
}
