#nullable enable
using System;
using System.Linq;
using UnityEngine;

namespace Toolbox.Core
{
    /// <summary>A bucket holding a plain array of items.</summary>
    public abstract class GenericBucket<T> : BaseBucket where T : class
    {
        [UnityEngine.Serialization.FormerlySerializedAs("m_Items")] [SerializeField] protected T[]? _items;

        public T[] Items => UnityUtils.GetOrSet(ref _items, () => new T[0])!;

        public override bool Has(string itemName)
        {
            return Items.Any(item => item != null && string.Equals(item.ToString(), itemName, StringComparison.OrdinalIgnoreCase));
        }
    }
}
