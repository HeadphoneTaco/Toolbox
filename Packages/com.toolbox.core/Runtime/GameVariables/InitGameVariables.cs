#nullable enable
using UnityEngine;

namespace Toolbox.Core
{
    /// <summary>
    /// Makes sure every variable in a bucket is loaded and initialised when the scene wakes up.
    /// Derived from CoreUtils InitGameVariables. Core variables initialise themselves when the asset loads
    /// (there is no lazy TryInit), so this touches each variable to load it and reports a missing bucket.
    /// </summary>
    public class InitGameVariables : MonoBehaviour
    {
        [SerializeField, AutoFillAsset(DefaultName = "Game Variable Bucket")]
        private GameVariableBucket? _gameVariableBucket;

        private void Awake()
        {
            if (_gameVariableBucket == null)
            {
                Debug.LogError($"{nameof(InitGameVariables)} on '{name}' has no Game Variable Bucket assigned, so no variables were initialised. Assign one in the Inspector.", this);
                return;
            }

            foreach (BaseGameVariable gameVariable in _gameVariableBucket.Items)
            {
                if (gameVariable != null)
                {
                    // Reading the value loads the asset (its OnEnable has initialised it).
                    _ = gameVariable.BoxedValue;
                }
            }
        }
    }
}
