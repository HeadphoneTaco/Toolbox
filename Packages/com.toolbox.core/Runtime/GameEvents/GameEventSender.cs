#nullable enable
using UnityEngine;

namespace Toolbox.Core
{
    /// <summary>Raises a game event on a chosen lifecycle moment, or manually via <see cref="Send"/>.</summary>
    public class GameEventSender : MonoBehaviour
    {
        [SerializeField] private BaseGameEvent? _send;
        [SerializeField] private SendOn _on;

        private enum SendOn
        {
            Manual,
            Awake,
            Enable,
            Disable,
            Start,
            Destroy
        }

        private void Awake()
        {
            if (_on == SendOn.Awake)
            {
                Send();
            }
        }

        private void Start()
        {
            if (_on == SendOn.Start)
            {
                Send();
            }
        }

        private void OnEnable()
        {
            if (_on == SendOn.Enable)
            {
                Send();
            }
        }

        private void OnDisable()
        {
            if (_on == SendOn.Disable)
            {
                Send();
            }
        }

        private void OnDestroy()
        {
            if (_on == SendOn.Destroy)
            {
                Send();
            }
        }

        public void Send()
        {
            if (_send != null)
            {
                _send.Raise();
            }
        }
    }
}
