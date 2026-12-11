#nullable enable
using UnityEngine;

namespace Toolbox.Core.Tests.Editor
{
    /// <summary>A field with [AutoFillAsset], for building the real Auto Fill drawer in tests.</summary>
    public class AutoFillDrawerTestData : ScriptableObject
    {
        [AutoFillAsset(CanBeNull = true)] public TestAssetData? Pick;
    }
}
