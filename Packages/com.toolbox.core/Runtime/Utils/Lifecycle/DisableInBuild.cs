#nullable enable
using UnityEngine;
#if UNITY_EDITOR
using UnityEditor.Callbacks;
#endif

namespace Toolbox.Core
{
    /// <summary>
    /// Marks an object that exists only in the editor: when a scene is processed for a build, the game object is
    /// deactivated. If this ever runs in a build, something went wrong and an error is logged.
    /// </summary>
    public class DisableInBuild : MonoBehaviour
    {
        private void Start()
        {
            Debug.LogError("DisableInBuild ran...? This should never happen.", this);
        }

#if UNITY_EDITOR
        [PostProcessScene]
        public static void OnPostprocessScene()
        {
            foreach (DisableInBuild item in FindObjectsByType<DisableInBuild>(FindObjectsInactive.Exclude, FindObjectsSortMode.None))
            {
                if (item.enabled)
                {
                    item.gameObject.SetActive(false);
                }
            }
        }
#endif
    }
}
