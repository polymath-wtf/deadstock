using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;

namespace TD.Presentation
{
    /// <summary>Sun, lamps, fog and picture of a theme, from full light to the blackout.</summary>
    public sealed class Atmosphere
    {
        static readonly int figureLightId = Shader.PropertyToID("_FigureLight");
        readonly LevelThemeDef t;
        readonly Light sun;
        readonly Camera cam;
        readonly List<Light> lamps = new List<Light>();
        readonly List<float> powers = new List<float>();
        readonly VolumeProfile profile;
        readonly Transform root;
        readonly Vignette vignette;

        public Atmosphere(Transform parent, LevelThemeDef theme, Light sunLight, Camera camera)
        {
            t = theme;
            sun = sunLight;
            cam = camera;
            root = BlockFactory.Group(parent, "Atmosphere");
            profile = ScriptableObject.CreateInstance<VolumeProfile>();
            var volume = root.gameObject.AddComponent<Volume>();
            volume.isGlobal = true;
            volume.sharedProfile = profile;

            profile.Add<Tonemapping>().mode.Override(TonemappingMode.Neutral);
            var bloom = profile.Add<Bloom>();
            bloom.intensity.Override(t.bloom);
            bloom.threshold.Override(1);
            bloom.scatter.Override(0.65f);
            var color = profile.Add<ColorAdjustments>();
            color.postExposure.Override(t.exposure);
            color.contrast.Override(t.contrast);
            color.saturation.Override(t.saturation);
            color.colorFilter.Override(t.filter);
            vignette = profile.Add<Vignette>();
            vignette.smoothness.Override(0.5f);

            sun.color = t.sunColor;
            sun.transform.rotation = Quaternion.Euler(t.sunAngles);
            RenderSettings.ambientMode = AmbientMode.Flat;
            RenderSettings.fog = true;
            RenderSettings.fogMode = FogMode.Linear;
            cam.GetUniversalAdditionalCameraData().renderPostProcessing = true;
            Render(0, 19, 0);
        }

        /// <summary>A ceiling lamp that goes out with the core.</summary>
        public Light Lamp(Vector3 pos, float range, float power = 1)
        {
            var l = new GameObject("Lamp").AddComponent<Light>();
            l.transform.SetParent(root, false);
            l.transform.localPosition = pos;
            l.type = LightType.Point;
            l.color = t.lampColor;
            l.range = range;
            l.intensity = t.lampIntensity * power;
            lamps.Add(l);
            powers.Add(power);
            return l;
        }

        public void Render(float dark, float distance, float time)
        {
            sun.intensity = Mathf.Lerp(t.sunIntensity, t.darkSunIntensity, dark);
            RenderSettings.ambientLight = Color.Lerp(t.ambient, t.darkAmbient, dark);
            Shader.SetGlobalColor(figureLightId, t.figureLight * Mathf.Lerp(1, 0.45f, dark));
            RenderSettings.fogColor = cam.backgroundColor = Color.Lerp(t.fog, t.darkFog, dark);
            RenderSettings.fogStartDistance = distance + 9;
            RenderSettings.fogEndDistance = distance + 42;
            vignette.intensity.Override(Mathf.Lerp(t.vignette, Mathf.Max(t.vignette, 0.42f), dark));
            for (int i = 0; i < lamps.Count; i++)
            {
                // Lamps do not die at once: they flicker one by one.
                float k = Mathf.Clamp01(1 - dark * (1.4f + i % 3 * 0.4f));
                if (dark > 0 && dark < 1) k *= Mathf.PerlinNoise(time * 14, i * 3.7f) > 0.45f ? 1 : 0.2f;
                lamps[i].intensity = t.lampIntensity * powers[i] * k;
                lamps[i].enabled = k > 0.01f;
            }
        }

        public void Dispose()
        {
            if (profile != null) Object.Destroy(profile);
        }
    }
}
