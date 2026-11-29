namespace Toolbox.Core
{
    /// <summary>Create-asset menu ordering. Derived from CoreUtils MenuOrder (only the values in use).</summary>
    public enum MenuOrder
    {
        EventGeneric = -1000,
        VariableBool,
        VariableFloat,
        VariableFloatRange,
        VariableInt,
        VariableString,
        EventBool = -950,
        EventInt,
        EventString,
        EventObject = 10,
        VariableObject,
        Bucket
    }
}
