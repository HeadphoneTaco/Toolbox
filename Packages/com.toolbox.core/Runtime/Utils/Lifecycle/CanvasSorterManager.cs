#nullable enable
using System.Collections.Generic;
using UnityEngine;

namespace Toolbox.Core
{
    /// <summary>
    /// Every frame, gives registered <see cref="CanvasSorter"/> canvases sorting orders by distance from the camera:
    /// the farthest gets 0 and the nearest the highest order, so nearer canvases draw on top.
    /// </summary>
    public class CanvasSorterManager : Singleton<CanvasSorterManager>
    {
        private readonly List<CanvasSorter> _sorters = new List<CanvasSorter>();

        private Transform? _target;

        /// <summary>The transform distances are measured from. Defaults to the main camera.</summary>
        internal Transform? Target
        {
            get => _target ? _target : UnityUtils.CameraTransform;
            set => _target = value;
        }

        internal int Count => _sorters.Count;

        private void Update()
        {
            Sort();
        }

        internal void Sort()
        {
            Transform? target = Target;
            if (!target)
            {
                return;
            }

            Vector3 origin = target!.position;
            _sorters.RemoveAll(s => !s);
            _sorters.Sort((a, b) => b.transform.position.SqrDistanceTo(origin).CompareTo(a.transform.position.SqrDistanceTo(origin)));
            _sorters.ForEach((s, i) => s.Order = i);
        }

        public static void Add(CanvasSorter sorter)
        {
            CanvasSorterManager? manager = Instance;
            if (manager && !manager!._sorters.Contains(sorter))
            {
                manager._sorters.Add(sorter);
            }
        }

        public static void Remove(CanvasSorter sorter)
        {
            // Do not create a manager just to remove from it (for example while the app is shutting down).
            if (Exists)
            {
                Instance._sorters.Remove(sorter);
            }
        }
    }
}
