#nullable enable
using System;
using System.IO;
using UnityEngine;

namespace Toolbox.Tools.Editor
{
    /// <summary>Everything the Instant Screenshot window lets a person change.</summary>
    public class ScreenshotOptions
    {
        public const string DefaultNamePattern = "screen_{width}x{height}_{time}";
        public const int MaxMultiplier = 15;

        public int Width = 2560;
        public int Height = 1440;
        public int Multiplier = 1;
        public bool Transparent;
        public string Folder = "";
        public string NamePattern = DefaultNamePattern;

        public int OutputWidth => Width * Multiplier;
        public int OutputHeight => Height * Multiplier;
    }

    /// <summary>Renders a camera to a PNG. Plain code, no window, so it can be tested.</summary>
    public static class ScreenshotCapture
    {
        internal const string TempTextureName = "ToolboxScreenshotTemp";
        private const string TimeFormat = "yyyy-MM-dd_HH-mm-ss";

        /// <summary>Returns an error message for options that cannot be rendered, or null when they are fine.</summary>
        public static string? Validate(ScreenshotOptions options)
        {
            if (options.Width < 1 || options.Height < 1)
            {
                return "Width and height must be at least 1.";
            }

            if (options.Multiplier < 1 || options.Multiplier > ScreenshotOptions.MaxMultiplier)
            {
                return $"Multiplier must be between 1 and {ScreenshotOptions.MaxMultiplier}.";
            }

            int max = SystemInfo.maxTextureSize;
            if (options.OutputWidth > max || options.OutputHeight > max)
            {
                return $"{options.OutputWidth} x {options.OutputHeight} is larger than the GPU limit of {max} px.";
            }

            return null;
        }

        /// <summary>
        /// Renders the camera at width x height x multiplier. The camera's target texture, clear flags and
        /// background are put back afterwards, and the temporary render texture is released. A transparent shot
        /// renders with the camera's URP post-processing switched off, because it would replace the alpha.
        /// </summary>
        public static Texture2D Render(Camera camera, ScreenshotOptions options)
        {
            string? problem = Validate(options);
            if (problem != null)
            {
                throw new ArgumentException(problem);
            }

            int width = options.OutputWidth;
            int height = options.OutputHeight;
            RenderTexture? previousTarget = camera.targetTexture;
            CameraClearFlags previousFlags = camera.clearFlags;
            Color previousBackground = camera.backgroundColor;
            RenderTexture? previousActive = RenderTexture.active;
            PostProcessingSwitch? postProcessing = options.Transparent ? PostProcessingSwitch.Find(camera) : null;
            RenderTexture rt = new RenderTexture(width, height, 24, RenderTextureFormat.ARGB32) { name = TempTextureName };
            try
            {
                if (options.Transparent)
                {
                    Color clear = previousBackground;
                    clear.a = 0f;
                    camera.clearFlags = CameraClearFlags.SolidColor;
                    camera.backgroundColor = clear;

                    // URP's post-processing writes alpha 1 everywhere, so a transparent shot renders without it.
                    postProcessing?.Set(false);
                }

                camera.targetTexture = rt;
                camera.Render();
                RenderTexture.active = rt;
                Texture2D shot = new Texture2D(width, height, options.Transparent ? TextureFormat.RGBA32 : TextureFormat.RGB24, false);
                shot.ReadPixels(new Rect(0, 0, width, height), 0, 0);
                shot.Apply();
                return shot;
            }
            finally
            {
                camera.targetTexture = previousTarget;
                camera.clearFlags = previousFlags;
                camera.backgroundColor = previousBackground;
                postProcessing?.Restore();
                RenderTexture.active = previousActive;
                rt.Release();
                UnityEngine.Object.DestroyImmediate(rt);
            }
        }

        /// <summary>Builds the file name (with .png) from the pattern; {width}, {height} and {time} are replaced.</summary>
        public static string BuildFileName(ScreenshotOptions options, DateTime now)
        {
            string pattern = string.IsNullOrWhiteSpace(options.NamePattern) ? ScreenshotOptions.DefaultNamePattern : options.NamePattern;
            string name = pattern
                .Replace("{width}", options.OutputWidth.ToString())
                .Replace("{height}", options.OutputHeight.ToString())
                .Replace("{time}", now.ToString(TimeFormat));
            foreach (char bad in Path.GetInvalidFileNameChars())
            {
                name = name.Replace(bad, '_');
            }

            return name.EndsWith(".png", StringComparison.OrdinalIgnoreCase) ? name : name + ".png";
        }

        private static string Join(string folder, string fileName)
        {
            return Path.Combine(folder, fileName).Replace('\\', '/');
        }

        /// <summary>Picks a path in the folder that does not overwrite an existing file (adds _1, _2, ...).</summary>
        public static string UniquePath(string folder, string fileName)
        {
            string path = Join(folder, fileName);
            string stem = Path.GetFileNameWithoutExtension(fileName);
            int n = 1;
            while (File.Exists(path))
            {
                path = Join(folder, $"{stem}_{n}.png");
                n++;
            }

            return path;
        }

        /// <summary>Renders and saves a PNG. Creates the folder when missing. Returns the saved path, forward slashes only.</summary>
        public static string TakeAndSave(Camera camera, ScreenshotOptions options, DateTime now)
        {
            if (string.IsNullOrWhiteSpace(options.Folder))
            {
                throw new ArgumentException("Choose a save folder first.");
            }

            Texture2D shot = Render(camera, options);
            try
            {
                byte[] png = shot.EncodeToPNG();
                Directory.CreateDirectory(options.Folder);
                string path = UniquePath(options.Folder, BuildFileName(options, now));
                File.WriteAllBytes(path, png);
                return path;
            }
            finally
            {
                UnityEngine.Object.DestroyImmediate(shot);
            }
        }
    }
}
