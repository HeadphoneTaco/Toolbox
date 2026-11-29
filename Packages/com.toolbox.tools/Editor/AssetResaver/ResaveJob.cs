#nullable enable
using System;
using System.Collections;
using System.Collections.Generic;
using Toolbox.Core.Editor;
using UnityEditor;
using UnityEngine;

namespace Toolbox.Tools.Editor.AssetResaver
{
    /// <summary>
    /// Steps a <see cref="ResaveRunner"/> once per editor update behind a cancelable core progress bar, then logs the
    /// result. Only one job runs at a time.
    /// </summary>
    public sealed class ResaveJob
    {
        private const string Title = "Asset Resaver";

        private readonly ResaveRunner _runner;
        private readonly ProgressBarCounted _bar;
        private IEnumerator? _steps;

        private ResaveJob(IReadOnlyList<string> paths, ResaveOptions options)
        {
            _bar = new ProgressBarCounted(Title, Math.Max(1, paths.Count), cancelable: true);
            _runner = new ResaveRunner(options, new UnityResaveFileOps(), Report);
            _steps = _runner.Run(paths);
        }

        public static ResaveJob? Current { get; private set; }

        public static bool IsRunning => Current != null;

        /// <summary>Starts a job. Returns null when one is already running.</summary>
        public static ResaveJob? Start(IReadOnlyList<string> paths, ResaveOptions options)
        {
            if (Current != null)
            {
                return null;
            }

            Current = new ResaveJob(paths, options);
            EditorApplication.update += Current.Tick;
            return Current;
        }

        private void Report(int index, int total, string text)
        {
            _bar.StartStep(Math.Min(index, Math.Max(0, total - 1)), text);
        }

        private void Tick()
        {
            try
            {
                if (_steps != null && _steps.MoveNext())
                {
                    return;
                }
            }
            catch (Exception exception)
            {
                Debug.LogException(exception);
            }

            Finish();
        }

        private void Finish()
        {
            EditorApplication.update -= Tick;
            _steps = null;
            _bar.Done();
            Current = null;
            Debug.Log(_runner.Result.ToString());
        }
    }
}
