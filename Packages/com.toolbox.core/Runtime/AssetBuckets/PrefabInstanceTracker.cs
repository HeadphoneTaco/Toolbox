#nullable enable
using System;
using UnityEngine;

namespace Toolbox.Core
{
    /// <summary>Added to a bucket-tracked instance so the bucket hears when it is destroyed.</summary>
    public class PrefabInstanceTracker : MonoBehaviour
    {
        private string? _name;

        public string Name
        {
            get => _name ?? name;
            set => _name = value;
        }

        public event Action<string>? Destroyed;

        private void OnDestroy()
        {
            Destroyed?.Invoke(Name);
        }
    }
}
