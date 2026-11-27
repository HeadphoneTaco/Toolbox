#nullable enable
using System;

namespace Toolbox.Core.Editor
{
    /// <summary>Labels an enum member as a progress step, with a relative weight (default 1).</summary>
    [AttributeUsage(AttributeTargets.Field)]
    public sealed class ProgressStepAttribute : Attribute
    {
        public ProgressStepAttribute(string description, float weight = 1.0f)
        {
            Description = description;
            Weight = weight;
        }

        public string Description { get; }

        public float Weight { get; }
    }
}
