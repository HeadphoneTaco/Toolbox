#nullable enable
using System;
using UnityEngine;
using UnityEngine.Events;

namespace Toolbox.Core
{
    [Serializable]
    public class UnityEventGameObject : UnityEvent<GameObject> { }
}
