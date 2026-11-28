#nullable enable
namespace Toolbox.Core
{
    /// <summary>Sets a named bool parameter on an Animator, for UnityEvent hooks.</summary>
    public class SetAnimatorBool : SetAnimatorBase
    {
        public void SetTrue(string boolName)
        {
            SetInternal(() => GetAnimator()?.SetBool(boolName, true));
        }

        public void SetFalse(string boolName)
        {
            SetInternal(() => GetAnimator()?.SetBool(boolName, false));
        }
    }
}
