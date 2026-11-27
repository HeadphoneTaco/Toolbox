#nullable enable
namespace Toolbox.Core.Editor
{
    /// <summary>A progress bar split into a fixed number of equal steps.</summary>
    public class ProgressBarCounted : ProgressBar
    {
        private readonly int _numSteps;

        public ProgressBarCounted(string title, int numSteps, bool cancelable = false, bool silent = false)
            : base(title, cancelable, silent)
        {
            _numSteps = numSteps;
        }

        public ProgressBarCounted(ITask parent, int numSteps)
            : base(parent)
        {
            _numSteps = numSteps;
        }

        internal ProgressBarCounted(string title, int numSteps, bool cancelable, IProgressDisplay display)
            : base(title, cancelable, false, display)
        {
            _numSteps = numSteps;
        }

        public ITask StartStep(int step, string description)
        {
            return StartTask(description, step / (float)_numSteps, 1.0f / _numSteps);
        }
    }
}
