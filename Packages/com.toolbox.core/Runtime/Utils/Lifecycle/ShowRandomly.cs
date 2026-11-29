#nullable enable
using UnityEngine;
using UnityEngine.Serialization;

namespace Toolbox.Core
{
    /// <summary>Shows or hides this game object at random when it starts.</summary>
    public class ShowRandomly : MonoBehaviour
    {
        [SerializeField, Range(0, 1), FormerlySerializedAs("m_Chance")] private float _chance = 0.5f;

        /// <summary>Chance from 0 to 1 that the object stays shown. Read at Start.</summary>
        public float Chance
        {
            get => _chance;
            set => _chance = Mathf.Clamp01(value);
        }

        private void Start()
        {
            // Random.value can return exactly 1, so a chance of 1 is handled explicitly.
            gameObject.SetActive(_chance >= 1f || Random.value < _chance);
        }
    }
}
