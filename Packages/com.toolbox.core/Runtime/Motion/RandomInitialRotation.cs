#nullable enable
using UnityEngine;
using UnityEngine.Serialization;

namespace Toolbox.Core
{
    /// <summary>Gives this object a random rotation around an axis each time it is enabled. Derived from CoreUtils RandomInitialRotation.</summary>
    public class RandomInitialRotation : MonoBehaviour
    {
        [FormerlySerializedAs("m_Min")]
        [SerializeField, Range(0, 360)] private float _min;

        [FormerlySerializedAs("m_Max")]
        [SerializeField, Range(0, 360)] private float _max = 360;

        [FormerlySerializedAs("m_Local")]
        [SerializeField] private bool _local = true;

        [FormerlySerializedAs("m_Axis")]
        [SerializeField] private Vector3 _axis = Vector3.up;

        private void OnEnable()
        {
            Quaternion rotation = Quaternion.AngleAxis(Random.Range(_min, _max), _axis);

            if (_local)
            {
                transform.localRotation = rotation;
            }
            else
            {
                transform.rotation = rotation;
            }
        }
    }
}
