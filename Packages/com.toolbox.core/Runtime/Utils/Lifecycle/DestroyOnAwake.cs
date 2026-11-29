#nullable enable
using UnityEngine;

namespace Toolbox.Core
{
    /// <summary>Destroys this game object as soon as it wakes up.</summary>
    public class DestroyOnAwake : MonoBehaviour
    {
        private void Awake()
        {
            UnityUtils.DestroyObject(this);
        }
    }
}
