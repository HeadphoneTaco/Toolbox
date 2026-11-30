#nullable enable
using UnityEngine;
using UnityEngine.Serialization;

namespace Toolbox.Core
{
    /// <summary>Raises a game event when a collider enters this object's trigger. Derived from CoreUtils SendGameEventOnEnter.</summary>
    public class SendGameEventOnEnter : MonoBehaviour
    {
        [FormerlySerializedAs("m_Send")]
        [SerializeField] private GameEvent? _send;

        private void OnTriggerEnter(Collider other)
        {
            Send();
        }

        internal void Send()
        {
            if (_send != null)
            {
                _send.Raise();
            }
        }
    }
}
