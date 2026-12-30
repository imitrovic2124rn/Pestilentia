using System;
using Pestilentia.Player;
using Pestilentia.Rendering;
using Pestilentia.Core;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

namespace Pestilentia.Debugging
{
    public sealed class DevelopmentPanel : MonoBehaviour
    {
        public event Action DrawSections;
        public bool Visible => _visible;
        private InputActionMap _keys;
        private Simulation _simulation;
        private SceneLoader _loader;
        private Camera _camera;
        private RetroView _view;
        private PlayerController _player;
        public void Bind(PlayerController player) => _player=player;
        private Vector2 _scroll;
        private int _window;
        private readonly Vector2Int[] _testSizes={new(1280,720),new(1920,1080),new(2560,1440),new(3440,1440),new(1024,640)};
        private readonly string[] _sizes = { "720p", "540p", "360p" };
        private readonly int[] _heights = { 720,540,360 };
        private Vector3 _position;
        private Quaternion _rotation;
        private bool _overview, _visible, _cursorVisible;
        private CursorLockMode _lock;
        private float _elapsed;
        private Unity.Profiling.ProfilerRecorder _alloc,_draws;
        private double _since;
        private bool _performance;
        private string _sample="",_export="";
        private Procedural.WorldGenerationCoordinator _world;
        private int _frames;
        private string _stats = "Sampling...";
        private GUIStyle _header, _readout;

        public void Initialize(InputActionAsset actions, Simulation simulation, SceneLoader loader)
        {
            _simulation = simulation;
            _since=Time.realtimeSinceStartupAsDouble;
            _world=GetComponent<Procedural.WorldGenerationCoordinator>();
            _alloc=Unity.Profiling.ProfilerRecorder.StartNew(Unity.Profiling.ProfilerCategory.Memory,"GC Allocated In Frame");
            _draws=Unity.Profiling.ProfilerRecorder.StartNew(Unity.Profiling.ProfilerCategory.Render,"Draw Calls Count");
            _loader = loader;
            _camera = Camera.main;
            if (_camera) _view = _camera.GetComponent<RetroView>();
            _keys = actions.FindActionMap("Development", true).Clone();
            _keys.FindAction("ToggleDebugPanel", true).performed += Toggle;
            _keys.FindAction("ReloadTestScene", true).performed += Reload;
            _keys.FindAction("ToggleDebugCamera", true).performed += SwitchView;
            _keys.Enable();
        }

        public void Close()=>Show(false);
        public void ReloadChamber()=>_loader.LoadChamber();
        private void Toggle(InputAction.CallbackContext context)
        {
            if(!_player || !_player.Blocked && (!_player.CampaignRun || _player.CampaignRun.Live)) Show(!_visible);
        }
        private void Reload(InputAction.CallbackContext context) {if(!_player || !_player.CampaignRun) _loader.LoadChamber();}

        private void SwitchView(InputAction.CallbackContext context)
        {
            if (_player) { _player.SwitchView(); return; }
            if (!_camera) return;
            if (_view && _view.HasStations) { _view.NextStation(); return; }
            var view = _camera.transform;
            if (!_overview)
            {
                _position = view.position;
                _rotation = view.rotation;
                view.SetPositionAndRotation(new Vector3(0, 10, 20), Quaternion.Euler(23, 180, 0));
            }
            else view.SetPositionAndRotation(_position, _rotation);
            _overview = !_overview;
        }

        private void Show(bool show)
        {
            if (show == _visible) return;
            // With a player bound, one owner reconciles pause, focus and the overlay.
            if (_player) { _visible=show; return; }
            if (show)
            {
                _lock = Cursor.lockState;
                _cursorVisible = Cursor.visible;
            }
            Cursor.lockState = show ? CursorLockMode.None : _lock;
            Cursor.visible = show || _cursorVisible;
            _visible = show;
        }

        private void OnDisable()
        {
            Show(false);
            _keys?.Disable();
        }

        private void OnEnable() => _keys?.Enable();

        private void OnDestroy()
        {
            _alloc.Dispose();_draws.Dispose();
            if (_keys == null) return;
            _keys.FindAction("ToggleDebugPanel").performed -= Toggle;
            _keys.FindAction("ReloadTestScene").performed -= Reload;
            _keys.FindAction("ToggleDebugCamera").performed -= SwitchView;
            _keys.Dispose();
        }

        private void Update()
        {
            if (!_visible) return;
            _elapsed += Time.unscaledDeltaTime;
            _frames++;
            if (_elapsed < 0.2f) return;
            var view = _camera ? _camera.transform : null;
            _stats = $"{_frames / _elapsed:F1} FPS     {_elapsed * 1000 / _frames:F2} ms     {Time.realtimeSinceStartupAsDouble:F1} s\n" +
                $"{SceneManager.GetActiveScene().name}     {_simulation.State}     {Time.timeScale:F2}x\n" +
                $"Unity {Application.unityVersion}\nPOS   {view?.position}\nROT   {view?.eulerAngles}";
            var pop=_world?_world.Residents:null;
            _sample=$"Frame {Time.unscaledDeltaTime*1000:F2} ms   Managed {System.GC.GetTotalMemory(false)/1048576} MiB\n"+
                $"GC bytes {(_alloc.Valid?_alloc.LastValue.ToString():"n/a")}   Draws {(_draws.Valid?_draws.LastValue.ToString():"n/a")}";
            if(pop!=null)_sample+=$"\nSeed {_world.Seed}   {_world.Profiles[_world.ProfileIndex].name}\n{_world.EcologyPreset}   {_world.Environment.Tier}   {(int)_view.Settings.Resolution}p\n"+
                $"Residents {pop.All.Count}   AI {pop.Milliseconds:F3} ms\nEco tick {pop.Eco.TickMs:F3} ms   Motor {pop.Eco.MovementMs:F3} ms\n"+
                $"Generation {_world.DurationMs:F1} ms   Dust {_world.Environment.ParticleCount}";
            _elapsed = 0;
            _frames = 0;
        }

        private static float Slider(string label,float value,float min,float max)=>Pestilentia.Campaign.FieldUI.Row(label,value,min,max);

        private void MovementControls()
        {
            var m=_player.Motor;
            var p=_player.Settings;
            var f=m.Factors;
            GUILayout.Label("PLAYER MOVEMENT   /   "+_player.ProfileName,_header);
            GUILayout.Label($"{m.State}    {_player.transform.position:F2}\nSpeed {m.Speed:F2}   Vertical {m.VerticalVelocity:F2} m/s\nGround {m.Grounded}   Slope {m.GroundAngle:F1} deg\nSprint {m.IsSprinting}   Crouch {m.IsCrouching}\nVertical FOV {_camera.fieldOfView:F1}   Fly {_player.Flying}\nEffective walk {p.Walk*f.Speed:F1}   Sprint {p.Sprint*f.Speed:F1}\nJump {p.JumpHeight*f.Jump:F2}   Gravity {p.Gravity*f.Gravity:F1}",_readout);
            GUILayout.BeginHorizontal();
            if(GUILayout.Button("Respawn")) _player.Respawn();
            if(GUILayout.Button("Next spawn")) _player.Respawn(true);
            if(GUILayout.Button("Reset tuning")) _player.ResetSettings();
            GUILayout.EndHorizontal();
            p.Walk=Slider("Walk",p.Walk,1,12);
            p.Sprint=Slider("Sprint",p.Sprint,2,18);
            p.JumpHeight=Slider("Jump",p.JumpHeight,.1f,4);
            p.Gravity=Slider("Gravity",p.Gravity,-60,-5);
            p.Air=Slider("Air control",p.Air,0,50);
            p.Sensitivity=Slider("Sensitivity",p.Sensitivity,.01f,.5f);
            p.Fov=Slider("Vertical FOV",p.Fov,50,110);
            p.Effects=Slider("Effects",p.Effects,0,2);
            p.FlySpeed=Slider("Fly speed",p.FlySpeed,1,30);
            p.ToggleCrouch=GUILayout.Toggle(p.ToggleCrouch,"Toggle crouch");
            p.ReducedMotion=GUILayout.Toggle(p.ReducedMotion,"Reduced motion");
            p.ExpandFov=GUILayout.Toggle(p.ExpandFov,"Sprint FOV");
        }

        private void RenderingControls()
        {
            GUILayout.Label("RENDERING    /    " + _view.ProfileName,_header);
            var rt = _view.Target;
            GUILayout.Label($"{Screen.width} x {Screen.height}   /   {(rt ? rt.width : Screen.width)} x {(rt ? rt.height : Screen.height)} world",_readout);
            GUILayout.BeginHorizontal();
            if (GUILayout.Button("Next profile")) _view.NextProfile();
            if (GUILayout.Button("Reset profile")) _view.ResetProfile();
            GUILayout.EndHorizontal();
            var p = _view.Settings;
            p.Processing = GUILayout.Toggle(p.Processing,"Retro rendering");
            if (!p.Processing) return;
            GUILayout.BeginHorizontal();
            p.Pixelation = GUILayout.Toggle(p.Pixelation,"Pixelation");
            p.IntegerScale = GUILayout.Toggle(p.IntegerScale,"Integer scale");
            GUILayout.EndHorizontal();
            int choice = Pestilentia.Campaign.FieldUI.Segments(Array.IndexOf(_heights,(int)p.Resolution),_sizes);
            GUILayout.Label("Slider row 31   Thumb 10 × 16   Track 4");
            if(GUILayout.Button("Window test   /   "+_testSizes[_window]))
            {
                var size=_testSizes[_window];Screen.SetResolution(size.x,size.y,false);
                _window=(_window+1)%_testSizes.Length;
            }
            if (choice >= 0) p.Resolution = (ResolutionPreset)_heights[choice];
            p.LimitedPalette = GUILayout.Toggle(p.LimitedPalette,"Four-color palette");
            if (!p.LimitedPalette)
            {
                p.Quantize = GUILayout.Toggle(p.Quantize,"Quantization");
                if (p.Quantize) p.Levels = Mathf.RoundToInt(Slider("Levels",p.Levels,4,64));
            }
            p.Dither = GUILayout.Toggle(p.Dither,"Ordered dithering");
            if (p.Dither)
            {
                p.Intensity = Slider("Intensity",p.Intensity,0,1);
                p.PatternSize = Mathf.RoundToInt(Slider("Cell size",p.PatternSize,1,4));
            }
            p.Saturation = Slider("Saturation",p.Saturation,0,2);
            p.Contrast = Slider("Contrast",p.Contrast,.5f,1.5f);
            p.Exposure = Slider("Exposure",p.Exposure,-2,2);
            p.Fog = GUILayout.Toggle(p.Fog,"Distance fog");
            if (p.Fog) p.Density = Slider("Density",p.Density,0,.15f);
            p.Vignette = Slider("Vignette",p.Vignette,0,.55f);
            p.Grain = Slider("Grain",p.Grain,0,.08f);
        }

        private void OnGUI()
        {
            if (!_visible) return;
            _header ??= new GUIStyle(GUI.skin.label) { fontStyle = FontStyle.Bold, normal = { textColor = new Color(1, .69f, .28f) } };
            _readout ??= new GUIStyle(GUI.skin.label) { normal = { textColor = new Color(.78f, .87f, .83f) } };
            var area = new Rect(12, 12, Mathf.Min(338,Screen.width-24), Mathf.Min(_view ? 710 : 264,Screen.height-24));
            GUI.DrawTexture(area, Texture2D.whiteTexture, ScaleMode.StretchToFill, true, 0, new Color(.04f,.06f,.07f,.96f), 0, 0);
            GUILayout.BeginArea(new Rect(24, 20, area.width-24, area.height-16));
            _scroll = GUILayout.BeginScrollView(_scroll);
            GUILayout.Label("PESTILENTIA   /   DIAGNOSTICS      [F1]", _header);
            GUILayout.Label(_stats, _readout);
            _performance=GUILayout.Toggle(_performance,"PERFORMANCE");
            if(_performance)
            {
                GUILayout.Label(_sample);
                if(GUILayout.Button("Export snapshot"))
                {
                    try
                    {
                        var file=System.IO.Path.Combine(Application.persistentDataPath,"performance.txt");
                        System.IO.File.WriteAllText(file,$"{SystemInfo.processorType} / {SystemInfo.graphicsDeviceName}\n{Time.realtimeSinceStartupAsDouble-_since:F2}s in scene\n{_stats}\n{_sample}\n"+_world?.Report);
                        _export=file;
                    }
                    catch(System.Exception ex){_export=ex.Message;}
                }
                GUILayout.Label(_export);
            }
            GUILayout.BeginHorizontal();
            if (_simulation.State == ApplicationState.Paused)
            {
                if (GUILayout.Button("Resume")) _simulation.Resume();
            }
            else if (GUILayout.Button("Pause")) _simulation.Pause();
            if ((!_player || !_player.CampaignRun) && GUILayout.Button("Reload   F5")) _loader.LoadChamber();
            GUILayout.EndHorizontal();
            _simulation.SetSpeed(Pestilentia.Campaign.FieldUI.Row("Sim speed",_simulation.Speed, .1f, 2f));
            if (GUILayout.Button("Reset speed to 1x")) _simulation.SetSpeed(1);
            GUILayout.Label("F6   /   Switch observation view", _readout);
            if((SceneManager.GetActiveScene().name==SceneLoader.Chamber || SceneManager.GetActiveScene().name=="Evolution_Lab" || SceneManager.GetActiveScene().name=="Ecology_Sandbox" || SceneManager.GetActiveScene().name=="Ecosystem_Lab") && GUILayout.Button("Explore Spore Hollows"))
                _loader.Load(SceneLoader.World);
            if(SceneManager.GetActiveScene().name!="Ecology_Sandbox" && GUILayout.Button("Ecology Sandbox"))
                _loader.Load("Ecology_Sandbox");
            if(SceneManager.GetActiveScene().name!="Ecosystem_Lab" && GUILayout.Button("Ecosystem Lab")) _loader.Load("Ecosystem_Lab");
            if(SceneManager.GetActiveScene().name!="Evolution_Lab" && GUILayout.Button("Evolution Lab")) _loader.Load("Evolution_Lab");
            DrawSections?.Invoke();
            if (_player) MovementControls();
            if (_view) RenderingControls();

            GUILayout.EndScrollView();
            GUILayout.EndArea();
        }
    }
}
