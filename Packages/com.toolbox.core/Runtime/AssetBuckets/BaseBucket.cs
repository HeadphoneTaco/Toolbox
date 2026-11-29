#nullable enable
using UnityEngine;

namespace Toolbox.Core
{
    /// <summary>A named list of items that game code reads by name. Derived from CoreUtils BaseBucket.</summary>
    public abstract class BaseBucket : ScriptableObject
    {
        [UnityEngine.Serialization.FormerlySerializedAs("m_BucketName")] [SerializeField] private string _bucketName = "";

        public string BucketName => _bucketName;

        public abstract string[] ItemNames { get; }

        public abstract bool Has(string itemName);

        /// <summary>Logs every item name.</summary>
        public virtual void ListOut()
        {
            foreach (string itemName in ItemNames)
            {
                Debug.Log(itemName);
            }
        }
    }
}
