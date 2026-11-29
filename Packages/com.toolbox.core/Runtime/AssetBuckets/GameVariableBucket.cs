#nullable enable
using UnityEngine;

namespace Toolbox.Core
{
    /// <summary>A bucket of game variables.</summary>
    [CreateAssetMenu(fileName = "Game Variable Bucket", menuName = "Toolbox/Bucket/Game Variable Bucket", order = (int)MenuOrder.Bucket)]
    public class GameVariableBucket : GenericAssetBucket<BaseGameVariable>
    {
    }
}
