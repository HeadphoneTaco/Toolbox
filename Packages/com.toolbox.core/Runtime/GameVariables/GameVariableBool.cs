#nullable enable
using UnityEngine;

namespace Toolbox.Core
{
    [CreateAssetMenu(menuName = "Toolbox/Game Variable/Bool", order = (int)MenuOrder.VariableBool)]
    public class GameVariableBool : BaseGameVariable<bool> 
    {
        /// <summary>Empty text gives the initial value (as CoreUtils did); anything other than true/false is rejected.</summary>
        protected override bool TryParse(string? text, out bool result)
        {
            if (string.IsNullOrEmpty(text))
            {
                result = _initialValue;
                return true;
            }

            return bool.TryParse(text, out result);
        }
    }
}
