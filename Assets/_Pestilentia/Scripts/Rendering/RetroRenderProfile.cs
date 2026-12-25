using UnityEngine;

namespace Pestilentia.Rendering
{
    public enum ResolutionPreset { Sharp = 540, Balanced = 360, Retro = 270, Extreme = 180 }

    [CreateAssetMenu(menuName = "Pestilentia/Retro render profile")]
    public sealed class RetroRenderProfile : ScriptableObject
    {
        [Header("World presentation")]
        public bool Processing = true;
        public bool Pixelation = true;
        public ResolutionPreset Resolution = ResolutionPreset.Balanced;
        [Tooltip("Center whole pixels with black borders when the display is not an exact multiple.")]
        public bool IntegerScale;
        [Header("Tone in display space")]
        [Range(0,2)] public float Saturation = .84f;
        [Range(.5f,1.5f)] public float Contrast = 1.08f;
        [Range(-2,2), Tooltip("Exposure in stops")] public float Exposure = .15f;
        public Color Shadows = new Color(.045f,.055f,.042f);
        public Color Highlights = new Color(1,.95f,.86f);
        public bool Quantize = true;
        [Range(4,64)] public int Levels = 32;
        [Tooltip("Use the four swatches below as a luminance ramp.")]
        public bool LimitedPalette;
        public Color Black = new Color(.045f,.048f,.06f), Low = new Color(.24f,.29f,.21f),
            High = new Color(.66f,.47f,.27f), White = new Color(1,.91f,.66f);
        [Header("Internal pixel effects")]
        public bool Dither = true;
        [Range(0,1)] public float Intensity = .38f;
        [Range(1,4)] public int PatternSize = 1;
        [Range(0,.55f)] public float Vignette = .17f;
        [Range(0,.08f)] public float Grain;
        [Header("Exponential distance fog")]
        public bool Fog = true;
        [Range(0,.15f)] public float Density = .036f;
        public Color Mist = new Color(.18f,.21f,.19f);
    }
}
