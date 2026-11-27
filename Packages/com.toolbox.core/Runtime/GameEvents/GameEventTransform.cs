using UnityEngine;

namespace Toolbox.Core
{
    [CreateAssetMenu(menuName = "Toolbox/Game Event/Transform", order = (int)MenuOrder.EventObject)]
    public class GameEventTransform : BaseGameEvent<Transform> { }
}
