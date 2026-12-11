using UnityEngine;

namespace Toolbox.Tools.Tests.PlayMode
{
    /// <summary>Adding this adds a Rigidbody too, to test copying components that bring in required ones.</summary>
    [RequireComponent(typeof(Rigidbody))]
    public class TranscribeNeedsRigidbody : MonoBehaviour
    {
    }
}
