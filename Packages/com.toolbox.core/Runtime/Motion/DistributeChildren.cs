#nullable enable
using UnityEngine;
using UnityEngine.Serialization;

namespace Toolbox.Core
{
    /// <summary>
    /// Spaces this object's children evenly along an axis, centred on this object. Derived from CoreUtils DistributeChildren;
    /// the change test mixed "&amp;&amp;" and "||" without brackets, so it ignored its own destroyed check.
    /// </summary>
    public class DistributeChildren : MonoBehaviour
    {
        [FormerlySerializedAs("m_Distance")]
        [SerializeField] private float _distance = 0.5f;

        [FormerlySerializedAs("m_Axis")]
        [SerializeField] private Vector3 _axis = Vector3.right;

        [FormerlySerializedAs("m_UpdateInEditor")]
        [SerializeField] private bool _updateInEditor;

        private int _lastCount;
        private float _lastDistance;
        private Vector3 _lastAxis;

        public bool HasChanged => this != null && (_lastCount != transform.childCount || !_distance.Approximately(_lastDistance) || !_lastAxis.Approximately(_axis));

        private void Update()
        {
            if (!HasChanged)
            {
                return;
            }

            Distribute();
        }

        public void Distribute()
        {
            _lastCount = transform.childCount;
            _lastDistance = _distance;
            _lastAxis = _axis;

            float halfDistance = _distance * (_lastCount - 1) / 2;
            Vector3 axis = _axis.normalized;

            for (int i = 0; i < _lastCount; i++)
            {
                transform.GetChild(i).localPosition = _distance * i * axis - axis * halfDistance;
            }
        }

        private void OnValidate()
        {
            if (_updateInEditor)
            {
                Distribute();
            }
        }
    }
}
