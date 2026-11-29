#nullable enable
using UnityEngine;

namespace Toolbox.Core
{
    /// <summary>Deactivates this game object as soon as it wakes up.</summary>
    public class HideOnAwake : MonoBehaviour
    {
        private void Awake()
        {
            if (gameObject.activeInHierarchy)
            {
                gameObject.SetActive(false);
            }
        }
    }
}
