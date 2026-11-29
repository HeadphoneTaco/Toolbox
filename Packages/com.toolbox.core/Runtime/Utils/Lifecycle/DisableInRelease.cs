#nullable enable
using UnityEngine;

namespace Toolbox.Core
{
    /// <summary>Deactivates this game object unless this is a development (debug) build or the editor.</summary>
    public class DisableInRelease : MonoBehaviour
    {
        private void Awake()
        {
            if (!Debug.isDebugBuild)
            {
                gameObject.SetActive(false);
            }
        }
    }
}
