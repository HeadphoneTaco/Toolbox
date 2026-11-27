#nullable enable
using System;

namespace Toolbox.Core.Editor
{
    /// <summary>
    /// Base of the pop-up progress bars. Steps map onto a 0..1 range; nested bars take a parent task and
    /// fill only that task's slice. Call <see cref="Done"/> to close the pop-up.
    /// </summary>
    public abstract class ProgressBar
    {
        private const double MinUpdatePeriod = 0.1;

        /// <summary>A slice of the overall bar.</summary>
        public interface ITask
        {
            string Title { get; }
            float Start { get; }
            float Length { get; }
            void DisplayProgressBar(string title, string info, float progress);
            void Done();
        }

        /// <summary>Thrown from a progress update when the user cancels.</summary>
        public class UserCancelledException : Exception
        {
        }

        private sealed class SubTask : ITask
        {
            private readonly ProgressBar _progressBar;

            public SubTask(ProgressBar progressBar, string description, float start, float length)
            {
                _progressBar = progressBar;
                Description = description;
                Start = start;
                Length = length;
            }

            public string Title => _progressBar.Parent.Title;
            public float Start { get; }
            public float Length { get; }
            private string Description { get; }

            public void DisplayProgressBar(string title, string info, float progress)
            {
                _progressBar.Parent.DisplayProgressBar(title, info, progress);
            }

            public void Done()
            {
                DisplayProgressBar(Title, Description, Start + Length);
            }
        }

        private sealed class RootTask : ITask
        {
            private readonly IProgressDisplay _display;
            private readonly bool _cancelable;
            private double _lastUpdateTime = double.NegativeInfinity;

            public RootTask(IProgressDisplay display, string title, bool cancelable)
            {
                _display = display;
                Title = title;
                _cancelable = cancelable;
            }

            public string Title { get; }
            public float Start => 0.0f;
            public float Length => 1.0f;

            public void DisplayProgressBar(string title, string info, float progress)
            {
                if (_display.Now < _lastUpdateTime + MinUpdatePeriod)
                {
                    return;
                }

                _lastUpdateTime = _display.Now;
                if (_display.Show(title, info, progress, _cancelable))
                {
                    throw new UserCancelledException();
                }
            }

            public void Done()
            {
                _display.Clear();
            }
        }

        private sealed class SilentRootTask : ITask
        {
            public string Title => "";
            public float Start => 0.0f;
            public float Length => 1.0f;

            public void DisplayProgressBar(string title, string info, float progress)
            {
            }

            public void Done()
            {
            }
        }

        protected ProgressBar(string description, bool cancelable, bool silent)
            : this(description, cancelable, silent, EditorProgressDisplay.Instance)
        {
        }

        internal ProgressBar(string description, bool cancelable, bool silent, IProgressDisplay display)
        {
            Parent = silent ? new SilentRootTask() : new RootTask(display, description, cancelable);
        }

        protected ProgressBar(ITask parent)
        {
            Parent = parent;
        }

        private ITask Parent { get; }

        protected ITask StartTask(string description, float start, float length)
        {
            float globalStart = Parent.Start + start * Parent.Length;
            float globalLength = length * Parent.Length;
            Parent.DisplayProgressBar(Parent.Title, description, globalStart);
            return new SubTask(this, description, globalStart, globalLength);
        }

        public void Done()
        {
            Parent.Done();
        }
    }
}
