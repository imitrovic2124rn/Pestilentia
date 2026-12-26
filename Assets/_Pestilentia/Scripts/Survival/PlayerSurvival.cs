using Pestilentia.Debugging;
using Pestilentia.Player;
using Pestilentia.Weapons;
using UnityEngine;
using UnityEngine.InputSystem;

namespace Pestilentia.Survival
{
    [RequireComponent(typeof(Health),typeof(SuitIntegrity),typeof(BiologicalExposure))]
    public sealed class PlayerSurvival : MonoBehaviour
    {
        [SerializeField] private PlayerSurvivalProfile _profile;
        [SerializeField] private ResourcePickup[] _resources;
        [SerializeField,Min(.1f)] private float _reach=2.5f;
        [SerializeField] private LayerMask _mask;
        public PlayerSurvivalProfile Profile=>_profile;
        public Health Vitals { get; private set; }
        public PlayerWeaponController Weapons { get; private set; }
        public Evolution.PlayerEvolution Biology=>_player?_player.Biology:null;
        public int Samples=>Biology?Biology.Total:0;
        public bool Blocked=>Vitals && (Vitals.Dead || _entry!=null);
        public bool Available=>isActiveAndEnabled && _player && _player.GameplayInput;
        public bool Falls=true;
        private PlayerController _player;
        private InputAction _interact;
        private DevelopmentPanel _panel;
        internal event System.Action<string> Feedback;
        private AudioSource _sound;
        private SurvivalHud _hud;
        internal SurvivalHud Hud=>_hud;
        private SurvivalDiagnostics _debug;
        private string _entry,_prompt;
        private bool _low,_breach;
        private ExposureBand _band;
        internal IInteractable Target { get; private set; }
        internal void Initialize(PlayerController player,InputAction interact,DevelopmentPanel panel)
        {
            _player=player;
            _interact=interact;
            _panel=panel;
            Vitals=GetComponent<Health>();
            Weapons=GetComponent<PlayerWeaponController>();
            _hud=new SurvivalHud(Vitals);
            Vitals.Changed+=_hud.HealthChanged;
            Vitals.Suit.Changed+=SuitChanged;
            Vitals.Exposure.Changed+=ExposureChanged;
            Vitals.Effects.Added+=Status;
            Vitals.Received+=Damage;
            Vitals.Healed+=Heal;
            Vitals.Died+=Die;
            player.Motor.Changed+=Move;
            if(panel)
            {
                _debug=new SurvivalDiagnostics(this,player,_resources);
                panel.DrawSections+=_debug.Draw;
            }
            ResetLife(true);
        }
        private void OnDestroy()
        {
            if(_panel && _debug!=null) _panel.DrawSections-=_debug.Draw;
            if(_player && _player.Motor) _player.Motor.Changed-=Move;
            if(!Vitals) return;
            Vitals.Changed-=_hud.HealthChanged;
            Vitals.Suit.Changed-=SuitChanged;
            Vitals.Exposure.Changed-=ExposureChanged;
            Vitals.Effects.Added-=Status;
            Vitals.Received-=Damage;
            Vitals.Healed-=Heal;
            Vitals.Died-=Die;
        }
        internal void ResetLife(bool initial=false)
        {
            _entry=_prompt=null;
            Target=null;
            Vitals.Modify(this,new Resistance(DamageType.Impact,_profile.FallResistance));
            Vitals.ResetLife(_profile.MaxHealth,initial?_profile.StartHealth:_profile.MaxHealth);
            Vitals.Suit.Configure(_profile);
            Vitals.Exposure.Configure(_profile);
            _low=_breach=false;
            _hud.Clear();
            if(!initial && Weapons) Weapons.ResetActions(_profile.RestoreAmmo);
        }
        private void Move(MovementSample sample)
        {
            if(!Falls || sample.Kind!=MovementEvent.Landed || sample.Impact<=_profile.SafeImpact) return;
            float amount=Mathf.Min(_profile.MaxFallDamage,(sample.Impact-_profile.SafeImpact)*_profile.DamagePerSpeed);
            Vitals.Apply(new DamageInfo(amount,DamageType.Impact,this,gameObject,transform.position,Vector3.down,Vector3.up,"Landing"));
        }
        private void LateUpdate()
        {
            if(!_player || !_player.Simulating) { _prompt=null; Target=null; return; }
            if(_profile.RegenPerSecond>0) Vitals.Heal(_profile.RegenPerSecond*Time.deltaTime);
            var eye=_player.View.transform;
            Target=_player.Flying?null:Interaction.Detect(new Ray(eye.position,eye.forward),_reach,_mask);
            if(Target==null && !_player.Flying && Ecology!=null) Target=Biology.Contact(new Ray(eye.position,eye.forward),_reach);
            _prompt=Available?Target?.Prompt(this):null;
            if(_prompt!=null && _interact.WasPressedThisFrame())
            {
                Target.Use(this);
                _prompt=null;
                Target=null;
            }
        }
        public void Read(string entry)
        {
            _entry=entry;
            _player.Modal(true);
            Play(_profile.Terminal);Feedback?.Invoke("Terminal");
        }
        public void Dismiss()
        {
            if(_entry==null || Vitals.Dead) return;
            _entry=null;
            _player.Modal(false);
        }
        internal Ecology.Ecosystem Ecology;
        internal bool Store(int count)=>Biology && Biology.Store(Evolution.Tissue.Marrow,count);
        internal void ClearSamples(){if(Biology) System.Array.Clear(Biology.State.Stock,0,Biology.State.Stock.Length);}
        internal void RefreshWorld()
        {
            _debug?.Refresh();
        }
        private void Play(AudioClip clip)
        {
            if(!clip)return;
            if(_player.CampaignRun)
            {
                var audio=_player.View.GetComponent<Campaign.Soundscape>();
                if(audio)audio.Suit(clip);
                return;
            }
            if(!_sound){_sound=gameObject.AddComponent<AudioSource>();_sound.playOnAwake=false;}
            _sound.PlayOneShot(clip);
        }
        public void Notify(string message,AudioClip clip=null)
        {
            _hud.Notice(message);
            Feedback?.Invoke(message.Contains("EXPOSURE")?"Warning":message.Contains("HEALTH")?"Heal":"Collect");
            Play(clip);
        }
        private void Heal(float amount)
        {
            if(Vitals.Current>Vitals.Maximum*.25f) _low=false;
            if(amount>=1) Notify("+  HEALTH RESTORED",_profile.Healing);
        }
        private void SuitChanged()
        {
            _hud.SuitChanged();
            if(Vitals.Suit.Condition>.2f) _breach=false;
        }
        private void ExposureChanged()
        {
            var exposure=Vitals.Exposure;
            _hud.ExposureChanged();
            if(exposure.Band>_band) Notify("EXPOSURE  /  "+exposure.Band,_profile.Exposure);
            _band=exposure.Band;
        }
        private void Status(StatusEffects.Entry status)=>Notify(status.Kind.ToString());
        private void Damage(DamageInfo hit,DamageResult result)
        {
            Play(_profile.Damage);Feedback?.Invoke("Damage");
            if(result.Absorbed>0) Play(_profile.SuitDamage);
            bool low=Vitals.Current<=Vitals.Maximum*.25f;
            bool breach=Vitals.Suit.Condition<=.2f;
            if(low && !_low) Play(_profile.CriticalHealth);
            if(breach && !_breach) Play(_profile.CriticalSuit);
            _low=low; _breach=breach;
            _hud.Hit(hit,result,transform.InverseTransformDirection(-hit.Direction));
        }
        private void Die()
        {
            _entry=_prompt=null;
            Target=null;
            _player.Modal(true);
            Play(_profile.Death);Feedback?.Invoke("Warning");
        }
        private void OnGUI()
        {
            if(!_player || _panel && _panel.Visible || _player.CampaignRun && (_player.CampaignRun.Cinematic || Vitals.Dead)) return;
            if(Blocked)
            {
                int decision=_hud.Modal(_entry,_panel);
                if(decision==1) { if(Vitals.Dead) _player.Respawn(); else Dismiss(); }
                if(decision==2) _panel.ReloadChamber();
                return;
            }
            if(!_player.Flying && Event.current.type==EventType.Repaint)
                _hud.Draw(Available?_prompt:null,_player.Settings.ReducedMotion || Weapons && Weapons.ReducedFlash);
        }
    }
}
