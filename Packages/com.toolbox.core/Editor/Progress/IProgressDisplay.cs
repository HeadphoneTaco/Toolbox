#nullable enable
namespace Toolbox.Core.Editor
{
    /// <summary>Where progress is shown. Lets tests replace the real editor pop-up.</summary>
    internal interface IProgressDisplay
    {
        double Now { get; }

        /// <summary>Shows the bar. Returns true when the user pressed Cancel.</summary>
        bool Show(string title, string info, float progress, bool cancelable);

        void Clear();
    }
}
