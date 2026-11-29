using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.SceneManagement;
using Object = UnityEngine.Object;

namespace Toolbox.Tools.Editor
{
    /// <summary>
    /// A frozen copy of the active scene's render settings and lighting settings. Holds values
    /// only (plus references to assets such as the skybox material), never a live link to the
    /// source scene, so it stays valid after the source scene is closed.
    /// </summary>
    public sealed class LightingSnapshot
    {
        private AmbientMode _ambientMode;
        private Color _ambientSkyColor;
        private Color _ambientEquatorColor;
        private Color _ambientGroundColor;
        private Color _ambientLight;
        private float _ambientIntensity;
        private SphericalHarmonicsL2 _ambientProbe;
        private Material _skybox;
        private Color _subtractiveShadowColor;
        private bool _fog;
        private Color _fogColor;
        private FogMode _fogMode;
        private float _fogDensity;
        private float _fogStartDistance;
        private float _fogEndDistance;
        private float _haloStrength;
        private float _flareFadeSpeed;
        private float _flareStrength;
        private DefaultReflectionMode _defaultReflectionMode;
        private int _defaultReflectionResolution;
        private int _reflectionBounces;
        private float _reflectionIntensity;
        private Texture _customReflection;
        private bool _hasLightingSettings;
        private string _lightingSettingsJson;

        /// <summary>True when the source scene had a lighting settings object to copy.</summary>
        public bool HasLightingSettings => _hasLightingSettings;

        /// <summary>Reads the active scene's settings.</summary>
        public static LightingSnapshot Capture()
        {
            var s = new LightingSnapshot
            {
                _ambientMode = RenderSettings.ambientMode,
                _ambientSkyColor = RenderSettings.ambientSkyColor,
                _ambientEquatorColor = RenderSettings.ambientEquatorColor,
                _ambientGroundColor = RenderSettings.ambientGroundColor,
                _ambientLight = RenderSettings.ambientLight,
                _ambientIntensity = RenderSettings.ambientIntensity,
                _ambientProbe = RenderSettings.ambientProbe,
                _skybox = RenderSettings.skybox,
                _subtractiveShadowColor = RenderSettings.subtractiveShadowColor,
                _fog = RenderSettings.fog,
                _fogColor = RenderSettings.fogColor,
                _fogMode = RenderSettings.fogMode,
                _fogDensity = RenderSettings.fogDensity,
                _fogStartDistance = RenderSettings.fogStartDistance,
                _fogEndDistance = RenderSettings.fogEndDistance,
                _haloStrength = RenderSettings.haloStrength,
                _flareFadeSpeed = RenderSettings.flareFadeSpeed,
                _flareStrength = RenderSettings.flareStrength,
                _defaultReflectionMode = RenderSettings.defaultReflectionMode,
                _defaultReflectionResolution = RenderSettings.defaultReflectionResolution,
                _reflectionBounces = RenderSettings.reflectionBounces,
                _reflectionIntensity = RenderSettings.reflectionIntensity,
                _customReflection = RenderSettings.customReflectionTexture,
            };

            if (Lightmapping.TryGetLightingSettings(out LightingSettings lighting))
            {
                s._hasLightingSettings = true;
                s._lightingSettingsJson = EditorJsonUtility.ToJson(lighting);
            }

            return s;
        }

        /// <summary>
        /// Writes this snapshot into the active scene as one undo step and marks the scene dirty.
        /// Throws, before changing anything, when a needed Unity member is missing.
        /// </summary>
        public void Apply()
        {
            // Resolve everything that can fail first, so a failure changes nothing.
            Object renderObject = LightingInternals.GetRenderSettingsObject();
            Object lightmapObject = LightingInternals.GetLightmapSettingsObject();

            Undo.IncrementCurrentGroup();
            int group = Undo.GetCurrentGroup();
            Undo.SetCurrentGroupName("Paste Lighting Settings");

            Undo.RecordObject(renderObject, "Paste Lighting Settings");
            ApplyRenderSettings();

            if (_hasLightingSettings)
            {
                ApplyLightingSettings(lightmapObject);
            }

            Undo.CollapseUndoOperations(group);
            EditorSceneManager.MarkSceneDirty(SceneManager.GetActiveScene());
            UnityEditorInternal.InternalEditorUtility.RepaintAllViews();
        }

        private void ApplyRenderSettings()
        {
            RenderSettings.ambientMode = _ambientMode;
            RenderSettings.ambientSkyColor = _ambientSkyColor;
            RenderSettings.ambientEquatorColor = _ambientEquatorColor;
            RenderSettings.ambientGroundColor = _ambientGroundColor;
            RenderSettings.ambientLight = _ambientLight;
            RenderSettings.ambientIntensity = _ambientIntensity;
            RenderSettings.ambientProbe = _ambientProbe;
            RenderSettings.skybox = _skybox;
            RenderSettings.subtractiveShadowColor = _subtractiveShadowColor;
            RenderSettings.fog = _fog;
            RenderSettings.fogColor = _fogColor;
            RenderSettings.fogMode = _fogMode;
            RenderSettings.fogDensity = _fogDensity;
            RenderSettings.fogStartDistance = _fogStartDistance;
            RenderSettings.fogEndDistance = _fogEndDistance;
            RenderSettings.haloStrength = _haloStrength;
            RenderSettings.flareFadeSpeed = _flareFadeSpeed;
            RenderSettings.flareStrength = _flareStrength;
            RenderSettings.defaultReflectionMode = _defaultReflectionMode;
            RenderSettings.defaultReflectionResolution = _defaultReflectionResolution;
            RenderSettings.reflectionBounces = _reflectionBounces;
            RenderSettings.reflectionIntensity = _reflectionIntensity;
            RenderSettings.customReflectionTexture = _customReflection;
        }

        private void ApplyLightingSettings(Object lightmapObject)
        {
            if (Lightmapping.TryGetLightingSettings(out LightingSettings target))
            {
                // The destination scene's own object is overwritten, keeping its name.
                Undo.RecordObject(target, "Paste Lighting Settings");
                string name = target.name;
                EditorJsonUtility.FromJsonOverwrite(_lightingSettingsJson, target);
                target.name = name;
                EditorUtility.SetDirty(target);
                return;
            }

            // The destination had none: give it a new one (not yet saved as an asset).
            var created = new LightingSettings();
            EditorJsonUtility.FromJsonOverwrite(_lightingSettingsJson, created);
            Undo.RegisterCreatedObjectUndo(created, "Paste Lighting Settings");
            Undo.RecordObject(lightmapObject, "Paste Lighting Settings");
            Lightmapping.lightingSettings = created;
        }
    }
}
