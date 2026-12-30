using UnityEngine;
using UnityEngine.UI;
using UnityEngine.Rendering.Universal;

namespace Pestilentia.Rendering
{
    [DisallowMultipleComponent, RequireComponent(typeof(Camera))]
    public sealed class RetroView : MonoBehaviour
    {
        [SerializeField] private RetroRenderProfile[] _profiles;
        [SerializeField] private Shader _shader;
        [SerializeField] private Transform[] _stations;
        private Camera _world;
        private GameObject _output;
        private RawImage _image;
        private Material _grade;
        private RenderTexture _target;
        private int _index, _station;
        private bool _fog, _msaa;
        private FogMode _mode;
        private float _density;
        private Color _mist;
        private AntialiasingMode _aa;
        private readonly Vector4[] _ramp = new Vector4[4];
        public RetroRenderProfile Settings { get; private set; }
        public string ProfileName => _profiles[_index].name;
        public RenderTexture Target => _target;
        public Material Grade => _grade;
        public bool HasStations => _stations != null && _stations.Length > 0;

        public void Select(int index)
        {
            _index = index % _profiles.Length;
            if (Settings) Destroy(Settings);
            Settings = Instantiate(_profiles[_index]);
            Settings.hideFlags = HideFlags.HideAndDontSave;
        }

        public void NextProfile() => Select(_index+1);
        public void ResetProfile() => Select(_index);
        public void NextStation()
        {
            _station = (_station+1)%_stations.Length;
            var pose = _stations[_station];
            transform.SetPositionAndRotation(pose.position,pose.rotation);
        }

        private void OnEnable()
        {
            _world = GetComponent<Camera>();
            _world.cullingMask &= ~(1<<30);
            _msaa = _world.allowMSAA;
            _aa = _world.GetUniversalAdditionalCameraData().antialiasing;
            _fog = RenderSettings.fog;
            _mode = RenderSettings.fogMode;
            _mist = RenderSettings.fogColor;
            _density = RenderSettings.fogDensity;
            Select(0);
            _grade = new Material(_shader);
            // Only this clear camera targets the display. It never draws scene geometry.
            _output = new GameObject("Presentation");
            _output.transform.SetParent(transform,false);
            var clear = _output.AddComponent<Camera>();
            clear.cullingMask = 0;
            clear.clearFlags = CameraClearFlags.SolidColor;
            clear.backgroundColor = Color.black;
            clear.allowHDR = clear.allowMSAA = false;
            clear.depth = _world.depth+1;
            var data = clear.GetUniversalAdditionalCameraData();
            data.renderShadows = data.requiresColorTexture = data.requiresDepthTexture = false;
            var canvas = new GameObject("World output",typeof(Canvas)).GetComponent<Canvas>();
            canvas.transform.SetParent(_output.transform,false);
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            canvas.sortingOrder = -30000;
            _image = new GameObject("Point presentation",typeof(RawImage)).GetComponent<RawImage>();
            _image.transform.SetParent(canvas.transform,false);
            _image.raycastTarget = false;
            _image.material = _grade;
            LateUpdate();
        }

        public static Vector2Int Size(int w,int h,RetroRenderProfile p)
        {
            int y = p.Pixelation && p.Processing ? p.Resolution switch { ResolutionPreset.EnhancedRetro=>720, ResolutionPreset.Sharp=>540, _=>360 } : h;
            return new Vector2Int(Mathf.Max(1,Mathf.RoundToInt((float)w*y/h)), y);
        }

        public float RegionalDensity { get; set; }=1;
        public Color RegionalTint { get; set; }=Color.white;
        private void LateUpdate() => Apply(Mathf.Max(1,Screen.width),Mathf.Max(1,Screen.height));

        public void Apply(int width,int height)
        {
            var p = Settings;
            if (!p.Processing)
            {
                if (_output.activeSelf) Restore();
                return;
            }
            var size = Size(width,height,p);
            if (!_target || _target.width != size.x || _target.height != size.y || !_target.IsCreated())
            {
                Release();
                _target = new RenderTexture(size.x,size.y,24,RenderTextureFormat.ARGB32)
                {
                    name = "Pestilentia world", filterMode = FilterMode.Point, wrapMode = TextureWrapMode.Clamp
                };
                _target.Create();
                _world.targetTexture = _target;
                _world.allowMSAA = false;
                _world.GetUniversalAdditionalCameraData().antialiasing = AntialiasingMode.None;
                _image.texture = _target;
                _output.SetActive(true);
            }
            int scale = Mathf.Min(width/size.x,height/size.y);
            _image.rectTransform.sizeDelta = p.IntegerScale && scale>0 ? new Vector2(size.x*scale,size.y*scale) : new Vector2(width,height);
            RenderSettings.fog = p.Fog;
            RenderSettings.fogMode = FogMode.ExponentialSquared;
            RenderSettings.fogDensity = p.Density*RegionalDensity;
            RenderSettings.fogColor = p.Mist*RegionalTint;
            _grade.SetVector("_Tone",new Vector4(p.Saturation,p.Contrast,Mathf.Pow(2,p.Exposure),
                p.LimitedPalette ? -1 : p.Quantize ? p.Levels-1 : 0));
            _grade.SetVector("_Shadow",p.Shadows);
            _grade.SetVector("_LightTint",p.Highlights);
            _grade.SetVector("_Effects",new Vector4(p.Dither ? p.Intensity : 0,p.PatternSize,p.Vignette,p.Grain));
            if (p.LimitedPalette)
            {
                _ramp[0]=p.Black; _ramp[1]=p.Low; _ramp[2]=p.High; _ramp[3]=p.White;
                _grade.SetVectorArray("_Ramp",_ramp);
            }
        }

        private void Release()
        {
            if (!_target) return;
            _world.targetTexture = null;
            _image.texture = null;
            _target.Release();
            Destroy(_target);
            _target = null;
        }

        private void Restore()
        {
            Release();
            _output.SetActive(false);
            _world.allowMSAA = _msaa;
            _world.GetUniversalAdditionalCameraData().antialiasing = _aa;
            RenderSettings.fog = _fog;
            RenderSettings.fogMode = _mode;
            RenderSettings.fogDensity = _density;
            RenderSettings.fogColor = _mist;
        }

        private void OnDisable()
        {
            Restore();
            Destroy(_output);
            Destroy(_grade);
            Destroy(Settings);
        }
    }
}
