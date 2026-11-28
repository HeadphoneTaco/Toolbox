using UnityEngine;
using Toolbox.Core;

public class AutofillTestMonoBehaviourScript : MonoBehaviour
{
    [AutoFillFromChildren] public Rigidbody body;
    [AutoFillAsset] public Material material;
    
   
}
