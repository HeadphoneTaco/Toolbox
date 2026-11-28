#nullable enable
using UnityEngine;

namespace Toolbox.Core.Tests.Editor
{
    /// <summary>Base class holding a private field, to test reflection through base classes.</summary>
    public class InspectorTestBase : ScriptableObject
    {
        [SerializeField] private int _basePrivate = 7;
    }
}
