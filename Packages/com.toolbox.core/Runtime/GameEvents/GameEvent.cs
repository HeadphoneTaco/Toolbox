using UnityEngine;

namespace Toolbox.Core
{
    [CreateAssetMenu(menuName = "Toolbox/Game Event/Generic", order = (int)MenuOrder.EventGeneric)]
    public class GameEvent : BaseGameEvent
    {
        protected override void RaiseDefault()
        {
            RaiseGeneric();
        }
    }
}
