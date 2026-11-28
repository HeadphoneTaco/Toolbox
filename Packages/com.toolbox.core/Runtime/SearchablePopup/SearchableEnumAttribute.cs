using UnityEngine;

namespace Toolbox.Core
{
    /// <summary>
    /// Draws an enum field as a button that opens a searchable pop-up instead of the plain drop-down.
    /// Display names containing '/' become sub-menus. [Flags] enums keep Unity's own mask field.
    /// </summary>
    public class SearchableEnumAttribute : PropertyAttribute
    {
    }
}
