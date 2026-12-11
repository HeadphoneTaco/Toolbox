using UnityEngine;

namespace Toolbox.Tools.Tests.PlayMode
{
    /// <summary>Holds a value and references of each kind, for the Transcribe Components tests.</summary>
    public class TranscribeTestBehaviour : MonoBehaviour
    {
        public int Value;
        public GameObject ObjectRef;
        public Transform TransformRef;
        public TranscribeTestBehaviour BehaviourRef;
        public GameObject[] ObjectList;
    }
}
