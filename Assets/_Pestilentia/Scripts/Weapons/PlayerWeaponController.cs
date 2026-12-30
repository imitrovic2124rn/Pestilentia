using System;
using Pestilentia.Debugging;
using Pestilentia.Player;
using UnityEngine;
using UnityEngine.InputSystem;

namespace Pestilentia.Weapons
{
    public sealed class PlayerWeaponController : MonoBehaviour
    {
        [SerializeField] private WeaponDefinition[] _loadout;
        [SerializeField] private Material _particles;
        [SerializeField] private bool _reducedFlash;
        [SerializeField,Range(0,2)] private float _motion=1;
        public event Action<Vector3,string,double,float> Fired;
        public event Action<HitInfo> Impacted;
        public event Action<Cue,Vector3> AudioCue;
        internal WeaponInstance[] Loadout=>_guns;
        internal void FlashSetting(bool value)=>_reducedFlash=value;
        internal int[] Carried {get;private set;}
        internal void StockRack()
        {
            Carried=Array.Empty<int>();
            for(int i=0;i<_guns.Length;i++)
            {
                _guns[i].Sound-=Sound;
                var d=Instantiate(_loadout[i]);
                d.Capacity=d.Id=="M7"?12:d.Id=="K12"?24:5;
                d.StartingReserve=d.Id=="M7"?36:d.Id=="K12"?48:10;
                _guns[i]=new WeaponInstance(d);
                _guns[i].Sound+=Sound;
            }
            Model.Root.gameObject.SetActive(false);
        }
        internal bool Carry(int first,int second,int active=0)
        {
            if((uint)first>=3 || (uint)second>=3 || first==second || (uint)active>=2)return false;
            Model.Root.gameObject.SetActive(false);
            Carried=new[]{first,second};
            _slot=Carried[active];_lastSlot=-1;
            ResetActions(false);
            return true;
        }
        public WeaponInstance Current=>_guns[_slot];
        public int Slot=>Carried==null?_slot:Array.IndexOf(Carried,_slot);
        public float Focus { get; private set; }
        public Vector2 Recoil { get; private set; }
        public float Spread
        {
            get
            {
                var d=Current.Definition;
                var motor=_player.Motor;
                float multiplier=motor.Grounded?Mathf.Lerp(1,d.Moving,motor.Intensity):d.Airborne;
                return Mathf.Min(45,(Current.Spread*multiplier+_bloom)*Mathf.Lerp(1,d.FocusSpread,Focus));
            }
        }
        public HitInfo LastHit { get; private set; }
        private PlayerController _player;
        private WeaponInstance[] _guns;
        private WeaponViewmodel[] _models;
        private WeaponViewmodel Model=>_models[_slot];
        private WeaponEffects _effects;
        private AudioSource _audio;
        private DevelopmentPanel _panel;
        private PracticeTarget[] _targets;
        private InputAction _fire,_reload,_aim,_wheel,_mouse;
        private InputAction[] _slots;
        private Action _shot;
        private int _slot,_pending=-1,_afterSurvey=-1;
        internal bool CanSurvey=>_pending<0 && Current.State==WeaponState.Ready && !_queuedReload;
        private float _bloom,_hitTimer,_impulse;
        private bool _aiming,_infinite,_visualize,_info,_queuedReload,_requireRelease;
        private readonly Vector3[] _hitPoints=new Vector3[32];
        private readonly double[] _expires=new double[32];
        private int _cursor;
        private GUIStyle _header;
        private double _now;
        private GUIStyle _text;
        private string _status;
        private int _lastLoaded=-1,_lastReserve=-1,_lastSlot=-1;

        public void Initialize(PlayerController player,InputActionMap map,DevelopmentPanel panel)
        {
            _player=player;
            _panel=panel;
            _fire=map.FindAction("PrimaryFire",true);
            _aim=map.FindAction("SecondaryFire",true);
            _reload=map.FindAction("Reload",true);
            _mouse=map.FindAction("Look",true);
            _wheel=map.FindAction("CycleWeapon",true);
            _guns=new WeaponInstance[_loadout.Length];
            _models=new WeaponViewmodel[_guns.Length];
            _slots=new InputAction[_guns.Length];
            var mount=player.View.transform.Find("WeaponMount");
            _effects=new WeaponEffects(transform,_particles);
            _shot=Fire;
            for(int i=0;i<_guns.Length;i++)
            {
                _guns[i]=new WeaponInstance(_loadout[i]);
                _guns[i].Sound+=Sound;
                _models[i]=new WeaponViewmodel(_loadout[i],mount);
                _slots[i]=map.FindAction("Weapon"+(i+1));
            }
            player.Motor.Changed+=Motion;
            if(panel)
            {
                _targets=UnityEngine.Object.FindObjectsByType<PracticeTarget>(FindObjectsInactive.Include);
                panel.DrawSections+=Controls;
            }
            Draw(0);
        }

        public bool ReducedFlash=>_reducedFlash || Current.Definition.ReducedFlash;
        public WeaponInstance Find(string id)
        {
            for(int i=0;i<_guns.Length;i++) if(_guns[i].Definition.Id==id && (Carried==null || Array.IndexOf(Carried,i)>=0))return _guns[i];
            return null;
        }
        internal void ResetActions(bool restock)
        {
            _afterSurvey=-1;
            _player.Biology?.CancelScanner();
            Aim(false);
            _requireRelease=true;
            _queuedReload=false;
            _hitTimer=_player.FocusZoom=0;
            foreach(var gun in _guns) gun.ResetAction(restock);
            Draw(_slot);
        }

        private void Motion(MovementSample sample)
        {
            if(sample.Kind==MovementEvent.Landed) Model.Land(sample.Impact);
        }

        private void Sound(Cue cue)
        {
            if(cue==Cue.Dry) Model.Dry();
            var clip=Current.Definition.Clip(cue);
            if(clip && !_player.CampaignRun)
            {
                if(!_audio){_audio=gameObject.AddComponent<AudioSource>();_audio.playOnAwake=false;}
                _audio.PlayOneShot(clip);
            }
            AudioCue?.Invoke(cue,cue==Cue.Impact?LastHit.Position:Model.Muzzle.position);
        }

        private void Draw(int slot)
        {
            _slot=slot;
            _pending=-1;
            _bloom=_impulse=Focus=0;
            Recoil=Vector2.zero;
            Model.Root.gameObject.SetActive(true);
            Current.Draw(_now);
        }

        public void Select(int slot)
        {
            if(Carried!=null){if((uint)slot>=Carried.Length)return;slot=Carried[slot];}
            if(slot<0 || slot>=_guns.Length || (slot==_slot && _pending<0)) return;
            _queuedReload=false;
            _pending=slot;
            Current.Stow(_now);
            Aim(false);
        }

        private void Aim(bool enabled)
        {
            if(enabled==_aiming) return;
            _aiming=enabled;
            _player.Motor.SetModifier(this,enabled?new MovementModifier(speed:Current.Definition.FocusSpeed):(MovementModifier?)null);
        }

        private void LateUpdate()
        {
            if(!_player) return;
            bool fly=_player.Flying || _player.Blocked;
            var biology=_player.Biology;
            bool hide=fly || biology && biology.Lowering>=1;
            if(Model.Root.gameObject.activeSelf==hide)Model.Root.gameObject.SetActive(!hide);
            if(fly)_afterSurvey=-1;
            if(!_player.Simulating || fly)
            {
                _requireRelease=true;
                if(fly) Aim(false);
                return;
            }
            float dt=Time.deltaTime;
            _now+=dt;
            Current.Advance(_now);
            if(Current.State==WeaponState.Unequipped && _pending>=0)
            {
                Model.Root.gameObject.SetActive(false);
                Draw(_pending);
            }
            bool active=_player.GameplayInput && !(_player.Biology && (_player.Biology.Scanning || _player.Biology.Attacking));
            if(biology && biology.Scanning && _player.GameplayInput)
            {
                int size=Carried?.Length??_guns.Length;
                for(int i=0;i<size;i++)if(_slots[i]?.WasPressedThisFrame()==true)_afterSurvey=i;
                float wheel=_wheel.ReadValue<float>();
                if(wheel!=0 && size>0)_afterSurvey=(Slot+(wheel>0?-1:1)+size)%size;
            }
            if(active && _afterSurvey>=0){Select(_afterSurvey);_afterSurvey=-1;}
            if(!active) _requireRelease=true;
            else if(!_fire.IsPressed()) _requireRelease=false;
            if(active)
            {
                for(int i=0;i<_slots.Length;i++) if(_slots[i]?.WasPressedThisFrame()==true) Select(i);
                float scroll=_wheel.ReadValue<float>();
                if(scroll!=0)
                {
                    int count=Carried?.Length??_guns.Length;
                    int at=_pending<0?Slot:Carried==null?_pending:Array.IndexOf(Carried,_pending);
                    if(count>0)Select((at+(scroll>0?-1:1)+count)%count);
                }
                if(_reload.WasPressedThisFrame() && _pending<0 && Current.State!=WeaponState.Reloading)
                    _queuedReload=true;
            }
            if(_queuedReload && Current.State==WeaponState.Ready)
            {
                Current.Reload(_now);
                _queuedReload=false;
            }
            var d=Current.Definition;
            Aim(active && d.Focus && _aim.IsPressed() && _pending<0 &&
                Current.State!=WeaponState.Reloading && Current.State!=WeaponState.Equipping);
            Focus=Mathf.MoveTowards(Focus,_aiming?1:0,dt*7);
            _player.FocusZoom=Focus*d.Zoom;
            float decay=Mathf.Exp(-d.Recovery*dt);
            Recoil*=decay;
            _bloom*=Mathf.Exp(-d.Recovery*.58f*dt);
            _impulse*=Mathf.Exp(-25*dt);
            _hitTimer-=dt;
            Model.Motion=_motion;
            Model.Pose(Current,_player,active?_mouse.ReadValue<Vector2>():Vector2.zero,Focus,dt,_now);
            if(biology && biology.Scanning)
            {
                Model.Root.localPosition+=new Vector3(.068f,-.56f,-.05f)*biology.Lowering;
                Model.Root.localRotation*=Quaternion.Slerp(Quaternion.identity,Quaternion.Euler(34,16,-18),biology.Lowering);
            }
            bool trigger=active && !_requireRelease;
            Current.Trigger(_now,trigger && _fire.WasPressedThisFrame(),trigger && _fire.IsPressed(),_infinite,_shot);
            float impulse=_player.Settings.ReducedMotion?0:_impulse*_player.Settings.Effects;
            _player.View.transform.localRotation=Quaternion.Euler(-Recoil.y-impulse,Recoil.x,0);
        }

        private void Fire()
        {
            var gun=Current;
            var d=gun.Definition;
            Transform aim=_player.Look.Aim;
            Quaternion orientation=aim.rotation*Quaternion.Euler(-Recoil.y,Recoil.x,0);
            // Physical obstruction origin is independent of cosmetic sway and pump travel.
            Vector3 muzzle=aim.position+orientation*new Vector3(d.Hold.x*(1-Focus),-.09f,d.Hold.z+Model.Muzzle.localPosition.z);
            Fired?.Invoke(aim.position,d.Id,gun.LastShot,d.Noise);
            bool blocked=Physics.Linecast(aim.position,muzzle,d.HitMask,QueryTriggerInteraction.Ignore);
            if(!blocked) _effects.Muzzle(Model.Muzzle,d.Flash,_reducedFlash || d.ReducedFlash || _player.Settings.ReducedMotion);
            for(int i=0;i<d.Pellets;i++)
            {
                var ray=WeaponHitResolver.Direction(orientation,Spread);
                if(!WeaponHitResolver.Trace(gameObject,gun,aim.position,muzzle,ray,out var hit)) continue;
                LastHit=hit;
                if(hit.Confirmed) _hitTimer=.14f;
                _effects.Impact(hit,d.Impact);
                Impacted?.Invoke(hit);
                Sound(Cue.Impact);
                if(_visualize)
                {
                    _hitPoints[_cursor]=hit.Position;
                    _expires[_cursor]=_now+2;
                    _cursor=(_cursor+1)%_hitPoints.Length;
                    Debug.DrawLine(aim.position,hit.Position,Color.yellow,2);
                }
            }
            float scale=Mathf.Lerp(1,.65f,Focus);
            Recoil=Vector2.ClampMagnitude(Recoil+new Vector2(UnityEngine.Random.Range(-d.Horizontal,d.Horizontal),gun.Kick)*scale,12);
            _bloom=Mathf.Min(6,_bloom+d.Bloom*scale);
            _impulse=gun.Kick*.13f;
            Model.Fire(!blocked,_reducedFlash || d.ReducedFlash || _player.Settings.ReducedMotion);
        }

        private void OnDestroy()
        {
            if(_panel) _panel.DrawSections-=Controls;
            if(_player && _player.Motor)
            {
                _player.Motor.Changed-=Motion;
                _player.Motor.SetModifier(this,null);
                _player.FocusZoom=0;
            }
            if(Carried!=null)foreach(var item in _guns)Destroy(item.Definition);
            if(_guns!=null) foreach(var gun in _guns) if(gun!=null) gun.Sound-=Sound;
        }

        private void OnGUI()
        {
            if(!_player || _player.Biology && _player.Biology.Scanning || _player.Blocked || _player.Flying || (_panel && _panel.Visible) || Event.current.type!=EventType.Repaint) return;
            var gun=Current;
            if(_lastLoaded!=gun.Loaded || _lastReserve!=gun.Reserve || _lastSlot!=_slot)
            {
                _lastLoaded=gun.Loaded;
                _lastReserve=gun.Reserve;
                _lastSlot=_slot;
                _status=$"[{Slot+1}]  {gun.Definition.DisplayName}     {gun.Loaded:00}  /  {gun.Reserve:000}";
            }
            Pestilentia.Campaign.FieldUI.Apply();
            _text??=new GUIStyle(GUI.skin.label){fontStyle=FontStyle.Bold,alignment=TextAnchor.MiddleCenter};
            _text.fontSize=Mathf.Clamp(Screen.height/48,13,22);
            var box=new Rect(Screen.width-332,Screen.height-68,314,46);
            GUI.color=new Color(.03f,.04f,.04f,.86f);
            GUI.DrawTexture(box,Texture2D.whiteTexture);
            GUI.color=new Color(1,.75f,.38f);
            GUI.Label(box,_infinite?_status+"  INF":_status,_text);
            if(gun.State==WeaponState.Reloading)
                GUI.DrawTexture(new Rect(box.x,box.y-4,box.width*gun.Progress(_now),3),Texture2D.whiteTexture);
            float x=Screen.width*.5f,y=Screen.height*.5f;
            float r=Mathf.Max(4,y*Mathf.Tan(Spread*Mathf.Deg2Rad)/Mathf.Tan(_player.View.fieldOfView*.5f*Mathf.Deg2Rad));
            GUI.color=new Color(.025f,.025f,.022f,.88f);
            for(int i=-1;i<=1;i+=2)
            {
                GUI.DrawTexture(new Rect(x+i*(r+3)-4,y-2,8,4),Texture2D.whiteTexture);
                GUI.DrawTexture(new Rect(x-2,y+i*(r+3)-4,4,8),Texture2D.whiteTexture);
            }
            GUI.color=_hitTimer>0?new Color(1,.5f,.15f):new Color(.95f,.92f,.78f,.92f);
            for(int i=-1;i<=1;i+=2)
            {
                GUI.DrawTexture(new Rect(x+i*(r+3)-3,y-1,6,2),Texture2D.whiteTexture);
                GUI.DrawTexture(new Rect(x-1,y+i*(r+3)-3,2,6),Texture2D.whiteTexture);
                if(_hitTimer>0) for(int j=-1;j<=1;j+=2)
                    GUI.DrawTexture(new Rect(x+i*6-2,y+j*6-2,4,4),Texture2D.whiteTexture);
            }
            if(_visualize)
            {
                GUI.color=Color.cyan;
                for(int i=0;i<_expires.Length;i++)
                {
                    if(_expires[i]<=_now) continue;
                    var uv=_player.View.WorldToViewportPoint(_hitPoints[i]);
                    if(uv.z>0) GUI.DrawTexture(new Rect(uv.x*Screen.width-2,(1-uv.y)*Screen.height-2,5,5),Texture2D.whiteTexture);
                }
            }
            GUI.color=Color.white;
        }

        private static float Slider(string label,float value,float max,float min=0)
        {
            return Pestilentia.Campaign.FieldUI.Row(label,value,min,max);
        }

        private void Controls()
        {
            var gun=Current;
            var d=gun.Definition;
            _header??=new GUIStyle(GUI.skin.label){fontStyle=FontStyle.Bold,normal={textColor=new Color(1,.69f,.28f)}};
            GUILayout.Label("WEAPONS   /   "+d.DisplayName,_header);
            if(_targets.Length>0 && GUILayout.Button("Go to shooting range")) _player.GoToRange();
            _info=GUILayout.Toggle(_info,"Telemetry and runtime overrides");
            if(!_info) return;
            string elapsed=double.IsNegativeInfinity(gun.LastShot)?"never":$"{_now-gun.LastShot:F2}s ago";
            GUILayout.Label($"{d.DisplayName}   {gun.State}   {gun.Loaded}/{gun.Reserve}\nSpread {Spread:F2}°  Recoil {Recoil:F2}\nFocus {_aiming}   Shot {elapsed}\nReload {(gun.State==WeaponState.Reloading?gun.Progress(_now):0):P0}");
            if(LastHit.Collider) GUILayout.Label($"Last: {LastHit.Collider.name}   {LastHit.Surface}\nApplied {LastHit.Result.Applied:F1} / {LastHit.Damage:F1} requested");
            for(int i=0;i<_guns.Length;i++) if(GUILayout.Button(_loadout[i].DisplayName)) Select(i);
            if(GUILayout.Button("Refill current")) gun.Refill();
            _infinite=GUILayout.Toggle(_infinite,"Infinite ammo");
            _reducedFlash=GUILayout.Toggle(_reducedFlash,"Reduced flash");
            _visualize=GUILayout.Toggle(_visualize,"Hit points and Scene rays");
            gun.Damage=Slider("Damage",gun.Damage,120);
            gun.Rpm=Slider("RPM",gun.Rpm,1200,30);
            gun.Kick=Slider("Recoil",gun.Kick,10);
            gun.Spread=Slider("Spread",gun.Spread,15);
            _motion=Slider("Weapon motion",_motion,2);
            if(GUILayout.Button("Reset weapon tuning")) { gun.ResetTuning(); _motion=1; _infinite=false; }
            if(_targets.Length==0) return;

            if(GUILayout.Button("Reset targets"))
            {
                foreach(var target in _targets) if(target) target.ClearHits();
                LastHit=default;
            }
            foreach(var target in _targets) if(target && target.Hits>0)
                GUILayout.Label($"{target.name}   {target.Hits} hits   {target.Total:F0} total   last {target.Last.Result.Applied:F1}");
        }
    }
}
