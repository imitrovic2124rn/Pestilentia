using Pestilentia.Core;
using Pestilentia.Debugging;
using Pestilentia.Rendering;
using UnityEngine;
using UnityEngine.InputSystem;

namespace Pestilentia.Player
{
    [RequireComponent(typeof(PlayerMotor),typeof(PlayerLook),typeof(PlayerViewEffects))]
    public sealed class PlayerController : MonoBehaviour
    {
        [SerializeField] private PlayerMovementProfile _human;
        public PlayerMovementProfile Settings { get; private set; }
        public string ProfileName => _human.name;
        public PlayerMotor Motor { get; private set; }
        public PlayerLook Look { get; private set; }
        public Camera View { get; private set; }
        public float FocusZoom { get; set; }
        private Survival.PlayerSurvival _survival;
        public Evolution.PlayerEvolution Biology {get;private set;}
        public Campaign.Voyage CampaignRun { get;internal set; }
        public bool Blocked=>CampaignRun && CampaignRun.Cinematic || _survival && (_survival.Blocked || Biology && Biology.Open);
        public bool Simulating => isActiveAndEnabled && !Blocked && _focused && _simulation.State==ApplicationState.Playing && Time.timeScale>0;
        public bool GameplayInput => Simulating && !Flying && _captured && (!_panel || !_panel.Visible);
        public bool Flying { get; private set; }
        private PlayerViewEffects _feedback;
        private Transform _effects;
        private Simulation _simulation;
        private DevelopmentPanel _panel;
        private PlayerSpawnPoint[] _points;
        private int _spawn,_station;
        private RetroView _retro;
        private InputActionMap _map;
        private InputAction _move,_look,_jump,_sprint,_crouch,_cancel;
        private bool _low,_focused=true,_captured;
        private float _flyPitch;

        public void Initialize(Simulation simulation,InputActionAsset actions,Camera camera,PlayerSpawnPoint[] points,DevelopmentPanel panel)
        {
            _simulation=simulation;
            _points=points;
            _panel=panel;
            View=camera;
            _retro=camera.GetComponent<RetroView>();
            Motor=GetComponent<PlayerMotor>();
            Look=GetComponent<PlayerLook>();
            _feedback=GetComponent<PlayerViewEffects>();
            Settings=Instantiate(_human);
            Settings.hideFlags=HideFlags.HideAndDontSave;
            Motor.Configure(Settings);
            var aim=transform.Find("CameraRoot");
            _effects=aim.Find("ViewEffectsRoot");
            camera.transform.SetParent(_effects,false);
            camera.nearClipPlane=.04f;
            _effects.Find("WeaponMount").SetParent(camera.transform,false);
            _feedback.Initialize(Motor,aim,_effects,camera,Settings);
            _map=actions.FindActionMap("Player",true);
            _move=_map.FindAction("Move",true);
            _look=_map.FindAction("Look",true);
            _jump=_map.FindAction("Jump",true);
            _sprint=_map.FindAction("Sprint",true);
            _crouch=_map.FindAction("Crouch",true);
            _cancel=actions.FindAction("UI/Cancel",true);
            _cancel.Enable();
            _map.Enable();
            if(TryGetComponent<Weapons.PlayerWeaponController>(out var weapons))
                weapons.Initialize(this,_map,panel);
            Respawn();
            _survival=GetComponent<Survival.PlayerSurvival>();
            if(_survival)
            {
                _survival.Initialize(this,_map.FindAction("Interact",true),panel);
                Biology=gameObject.AddComponent<Evolution.PlayerEvolution>();
                Biology.Init(this,_survival,_map,panel);
            }
            Capture(true);
        }

        public void Respawn(bool next=false)
        {
            if(next) _spawn=(_spawn+1)%_points.Length;
            for(int i=0;i<_points.Length;i++)
            {
                int index=(_spawn+i)%_points.Length;
                if(!_points[index] || !_points[index].Clear(Settings)) continue;
                _spawn=index;
                var point=_points[index].transform;
                if(Flying && _retro && _retro.HasStations)
                    while(_station++<3) _retro.NextStation();
                ReturnView();
                _low=false;
                Motor.Place(point);
                Look.Initialize(_effects.parent,point.eulerAngles.x);
                _feedback.ResetPose();
                if(_survival)
                {
                    _survival.ResetLife();
                    Biology?.Rebind();
                    _simulation.Resume();
                    _map.Enable();
                    Capture(_focused && (!_panel || !_panel.Visible));
                }
                return;
            }
            Debug.LogError("No clear player spawn in this scene.",this);
        }

        internal void Modal(bool open)
        {
            if(open && _panel) _panel.Close();
            Capture(!open && _focused);
        }

        public void GoToRange()=>GoToPoint("Range start");
        public void GoToPoint(string label)
        {
            if(!Debug.isDebugBuild) return;
            for(int i=0;i<_points.Length;i++)
                if(_points[i].name==label) { _spawn=i; Respawn(); return; }
        }

        public void ResetSettings()
        {
            JsonUtility.FromJsonOverwrite(JsonUtility.ToJson(_human),Settings);
            _feedback.ResetPose();
        }

        private void ReturnView()
        {
            Flying=false;
            _station=0;
            View.transform.SetLocalPositionAndRotation(Vector3.zero,Quaternion.identity);
        }

        internal void Observe(Vector3 at,Vector3 point)
        {
            if(!Debug.isDebugBuild || Blocked) return;
            if(!Flying) SwitchView();
            View.transform.SetPositionAndRotation(at,Quaternion.LookRotation(point-at));
            _flyPitch=Mathf.DeltaAngle(0,View.transform.eulerAngles.x);
        }
        public void SwitchView()
        {
            if(!Debug.isDebugBuild || Blocked) return;
            Look.Clear();
            if(_retro && _retro.HasStations && _station<2)
            {
                _retro.NextStation();
                _station++;
            }
            else if(Flying)
            {
                if(_retro && _retro.HasStations) _retro.NextStation();
                ReturnView();
                return;
            }
            else View.transform.SetPositionAndRotation(new Vector3(0,10,20),Quaternion.Euler(23,180,0));
            _flyPitch=Mathf.DeltaAngle(0,View.transform.eulerAngles.x);
            Flying=true;
        }

        private void Capture(bool value)
        {
            _captured=value;
            Cursor.lockState=value?CursorLockMode.Locked:CursorLockMode.None;
            Cursor.visible=!value;
            Look.Clear();
        }

        private void OnApplicationFocus(bool focus)
        {
            _focused=focus;
            if(!focus && Look)
            {
                Capture(false);Look.Clear();
                if(!Application.isBatchMode && CampaignRun && CampaignRun.Live && !Blocked) _simulation.Pause();
            }
        }

        private void Update()
        {
            if(_simulation==null || CampaignRun && CampaignRun.Cinematic) return;
            if(Biology && Biology.InputStep(_cancel.WasPressedThisFrame())) return;
            if(Blocked)
            {
                if(_focused && _cancel.WasPressedThisFrame()) _survival.Dismiss();
                return;
            }
            bool panel=_panel && _panel.Visible;
            if(_focused && _cancel.WasPressedThisFrame() && CampaignRun && !CampaignRun.AllowEscape)
            {
                CampaignRun.Back();return;
            }
            if(_focused && _cancel.WasPressedThisFrame())
            {
                if(_simulation.State==ApplicationState.Playing) _simulation.Pause();
                else if(_simulation.State==ApplicationState.Paused) _simulation.Resume();
            }
            bool playing=_simulation.State==ApplicationState.Playing;
            bool active=playing && !panel && _focused;
            bool recapture=active!=_captured;
            if(recapture || (active && Cursor.lockState!=CursorLockMode.Locked)) Capture(active);
            if(!playing || !_focused) return;
            Vector2 mouse=active && !recapture?_look.ReadValue<Vector2>():Vector2.zero;
            Vector2 move=active?_move.ReadValue<Vector2>():Vector2.zero;
            if(Flying)
            {
                if(active)
                {
                    var t=View.transform;
                    _flyPitch=Mathf.Clamp(_flyPitch-mouse.y*Settings.Sensitivity,-89,89);
                    t.rotation=Quaternion.Euler(_flyPitch,t.eulerAngles.y+mouse.x*Settings.Sensitivity,0);
                    float lift=(_jump.IsPressed()?1:0)-(_crouch.IsPressed()?1:0);
                    t.position+=Vector3.ClampMagnitude(t.forward*move.y+t.right*move.x+Vector3.up*lift,1)
                        *Settings.FlySpeed*Time.unscaledDeltaTime;
                }
                return;
            }
            Look.Turn(mouse,Settings,Time.unscaledDeltaTime);
            if(Settings.ToggleCrouch)
            {
                if(active && _crouch.WasPressedThisFrame()) _low=!_low;
            }
            else if(active) _low=_crouch.IsPressed();
            Motor.Tick(move,active && _sprint.IsPressed(),_low,active && _jump.WasPressedThisFrame(),Time.deltaTime);
            _feedback.Tick(Time.deltaTime,FocusZoom);
            if(Debug.isDebugBuild && transform.position.y<_points[_spawn].RecoveryY) Respawn();
        }

        private void OnDisable()
        {
            _map?.Disable();
            _cancel?.Disable();
            if(Look) Capture(false);
        }

        private void OnEnable()
        {
            _map?.Enable();
            _cancel?.Enable();
        }

        private void OnDestroy()
        {
            if(Settings) Destroy(Settings);
        }
    }
}
