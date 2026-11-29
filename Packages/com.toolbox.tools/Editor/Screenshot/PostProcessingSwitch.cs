#nullable enable
using System.Reflection;
using UnityEngine;

namespace Toolbox.Tools.Editor
{
    /// <summary>
    /// Turns a camera's URP post-processing off for one render and back on afterwards. Found by reflection on the
    /// camera's UniversalAdditionalCameraData, so this package needs no URP reference; a camera without that
    /// component (the built-in pipeline) has nothing to switch, and <see cref="Find"/> returns null.
    /// </summary>
    internal sealed class PostProcessingSwitch
    {
        private const string CameraDataTypeName = "UniversalAdditionalCameraData";
        private const string PropertyName = "renderPostProcessing";

        private readonly Component _cameraData;
        private readonly PropertyInfo _property;
        private readonly bool _original;

        private PostProcessingSwitch(Component cameraData, PropertyInfo property)
        {
            _cameraData = cameraData;
            _property = property;
            _original = (bool)property.GetValue(cameraData);
        }

        /// <summary>Returns a switch for the camera's URP post-processing, or null when the camera has none.</summary>
        public static PostProcessingSwitch? Find(Camera camera)
        {
            foreach (Component component in camera.GetComponents<Component>())
            {
                if (component == null || component.GetType().Name != CameraDataTypeName)
                {
                    continue;
                }

                PropertyInfo? property = component.GetType().GetProperty(PropertyName, BindingFlags.Public | BindingFlags.Instance);
                if (property != null && property.PropertyType == typeof(bool) && property.CanWrite)
                {
                    return new PostProcessingSwitch(component, property);
                }

                Debug.LogWarning($"Instant Screenshot: {CameraDataTypeName} has no writable {PropertyName}; transparent shots may come out opaque.", camera);
            }

            return null;
        }

        public void Set(bool enabled)
        {
            _property.SetValue(_cameraData, enabled);
        }

        /// <summary>Puts back the value the camera had when <see cref="Find"/> ran.</summary>
        public void Restore()
        {
            if (_cameraData != null)
            {
                _property.SetValue(_cameraData, _original);
            }
        }
    }
}
