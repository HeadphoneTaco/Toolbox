#nullable enable
using UnityEngine;

namespace Toolbox.Core
{
    /// <summary>Registers this canvas with the <see cref="CanvasSorterManager"/>, which orders canvases by camera distance.</summary>
    [RequireComponent(typeof(Canvas))]
    public class CanvasSorter : MonoBehaviour
    {
        private Canvas? _canvas;

        public int Order
        {
            get => _canvas ? _canvas!.sortingOrder : 0;
            set
            {
                if (_canvas)
                {
                    _canvas!.sortingOrder = value;
                }
            }
        }

        private void OnEnable()
        {
            _canvas = GetComponent<Canvas>();
            CanvasSorterManager.Add(this);
        }

        private void OnDisable()
        {
            CanvasSorterManager.Remove(this);
        }
    }
}
