#nullable enable
using UnityEngine;
using UnityEngine.Serialization;

namespace Toolbox.Core
{
    /// <summary>Destroys this game object a number of seconds (scaled game time) after it starts.</summary>
    public class DestroyAfterTime : MonoBehaviour
    {
        [SerializeField, FormerlySerializedAs("m_Time")] private float _time = 1;

        /// <summary>Seconds to wait before destroying. Read at Start, so set it before the first frame.</summary>
        public float Seconds
        {
            get => _time;
            set => _time = value;
        }

        private void Start()
        {
            UnityUtils.DestroyObject(this, _time);
        }
    }
}
