#nullable enable
using System;
using UnityEngine;
using UnityEngine.Serialization;

namespace Toolbox.Core
{
    /// <summary>
    /// Lays this object's children out in a grid on the local XZ plane, centred on this object. Derived from CoreUtils
    /// DistributeChildrenInGrid, with two fixes: the change test mixed "&amp;&amp;" and "||" without brackets, and the grid was
    /// centred on the requested row count rather than the rows actually used (5 children in 4 rows fill 3 rows, so it sat off-centre).
    /// </summary>
    public class DistributeChildrenInGrid : MonoBehaviour
    {
        [FormerlySerializedAs("m_Distance")]
        [SerializeField] private float _distance = 0.5f;

        [FormerlySerializedAs("m_Rows")]
        [SerializeField] private int _rows = 1;

        [FormerlySerializedAs("m_UpdateInEditor")]
        [SerializeField] private bool _updateInEditor = true;

        private int _lastCount;
        private int _lastRows;
        private float _lastDistance;

        private bool HasChanged => this != null && (_lastCount != transform.childCount || !_distance.Approximately(_lastDistance) || _lastRows != _rows);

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
            _lastRows = _rows;

            if (_lastCount == 0)
            {
                return;
            }

            int rows = Math.Max(1, _rows);
            int columnCount = (int)Math.Ceiling(_lastCount * 1f / rows);
            int rowCount = (int)Math.Ceiling(_lastCount * 1f / columnCount);
            float halfDistanceColumn = _distance * (columnCount - 1) / 2;
            float halfDistanceRow = _distance * (rowCount - 1) / 2;

            for (int i = 0; i < _lastCount; i++)
            {
                int row = i / columnCount;
                int column = i % columnCount;
                transform.GetChild(i).localPosition = new Vector3(column * _distance - halfDistanceColumn, 0, row * _distance - halfDistanceRow);
            }
        }

        private void OnValidate()
        {
            _rows = Math.Max(1, _rows);
            _distance = Math.Max(0, _distance);
            if (_updateInEditor)
            {
                Distribute();
            }
        }
    }
}
