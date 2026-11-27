#nullable enable
using System;
using System.Threading;
using UnityEngine;

namespace Toolbox.Core
{
    /// <summary>
    /// Async wait helpers built on Unity 6 <see cref="Awaitable"/>. Replaces the CoreUtils Delay classes.
    /// </summary>
    /// <remarks>
    /// Mapping from CoreUtils:
    /// <list type="bullet">
    /// <item><c>Delay.For(3, this)</c> becomes <c>await Awaitable.WaitForSecondsAsync(3, destroyCancellationToken)</c>
    /// (scaled time; use <see cref="RealSeconds"/> for unscaled).</item>
    /// <item><c>Delay.Manual</c> becomes <c>AwaitableCompletionSource</c>: create one, <c>await source.Awaitable</c>
    /// where you wait, call <c>source.SetResult()</c> to finish it (or <c>SetCanceled()</c> / <c>SetException(e)</c>).</item>
    /// <item>Chained <c>.Then(...)</c> becomes sequential <c>await</c> statements in one async method.</item>
    /// </list>
    /// All methods throw <see cref="OperationCanceledException"/> when the token is cancelled.
    /// </remarks>
    public static class Wait
    {
        /// <summary>Waits until <paramref name="condition"/> returns true, checked once per frame (and once immediately).</summary>
        public static async Awaitable Until(Func<bool> condition, CancellationToken token)
        {
            while (!condition())
            {
                token.ThrowIfCancellationRequested();
                await Awaitable.NextFrameAsync(token);
            }
        }

        /// <summary>
        /// Waits until <paramref name="condition"/> is true or <paramref name="timeLimitSeconds"/> of real (unscaled) time pass.
        /// </summary>
        /// <returns>True if the condition was met, false if the limit ran out.</returns>
        public static async Awaitable<bool> Until(Func<bool> condition, float timeLimitSeconds, CancellationToken token)
        {
            float end = Time.realtimeSinceStartup + timeLimitSeconds;
            while (!condition())
            {
                token.ThrowIfCancellationRequested();
                if (Time.realtimeSinceStartup >= end)
                {
                    return false;
                }

                await Awaitable.NextFrameAsync(token);
            }

            return true;
        }

        /// <summary>Waits for <paramref name="count"/> frames.</summary>
        public static async Awaitable Frames(int count, CancellationToken token)
        {
            for (int i = 0; i < count; i++)
            {
                token.ThrowIfCancellationRequested();
                await Awaitable.NextFrameAsync(token);
            }
        }

        /// <summary>Waits for <paramref name="seconds"/> of real time; keeps counting while <c>Time.timeScale</c> is 0.</summary>
        public static async Awaitable RealSeconds(float seconds, CancellationToken token)
        {
            float end = Time.realtimeSinceStartup + seconds;
            while (Time.realtimeSinceStartup < end)
            {
                token.ThrowIfCancellationRequested();
                await Awaitable.NextFrameAsync(token);
            }
        }
    }
}
