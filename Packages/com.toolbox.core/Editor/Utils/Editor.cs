#nullable enable
using System.Linq;
using Object = UnityEngine.Object;

namespace Toolbox.Core.Editor
{
    /// <summary>An editor whose target is already cast to <typeparamref name="T"/>.</summary>
    public class Editor<T> : UnityEditor.Editor where T : Object
    {
        private T? _typedTarget;
        private T[]? _typedTargets;

        protected T Target => UnityUtils.GetOrSet(ref _typedTarget, () => (target as T)!)!;

        protected T[] Targets => UnityUtils.GetOrSet(ref _typedTargets, () => targets.Cast<T>().ToArray())!;
    }
}
