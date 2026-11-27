#nullable enable
using UnityEngine;

namespace Toolbox.Core
{
    /// <summary>A behaviour that registers itself with a <see cref="RuntimeSet{T}"/> while enabled.</summary>
    public abstract class RuntimeItem<TSelf> : MonoBehaviour where TSelf : RuntimeItem<TSelf>
    {
        protected abstract RuntimeSet<TSelf> GetRuntimeSet();

        private void OnEnable()
        {
            GetRuntimeSet().Add(this);
        }

        private void OnDisable()
        {
            GetRuntimeSet().Remove(this);
        }
    }
}
