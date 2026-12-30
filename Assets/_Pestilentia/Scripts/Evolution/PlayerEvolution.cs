using UnityEngine;
using UnityEngine.InputSystem;
using Pestilentia.Player;
using Pestilentia.Debugging;
using Pestilentia.Ecology;
using Pestilentia.Survival;

namespace Pestilentia.Evolution
{
    public sealed partial class PlayerEvolution : MonoBehaviour
    {
        // Single local astronaut. Reloading a scene reattaches a body to the same expedition.
        private static Progression _session;
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        private static void NewSession()=>_session=null;
        internal static void ExpeditionState(Progression data)=>_session=data;
        public Progression State=>_session;
        public EvolutionProfile Profile {get;private set;}
        public PlayerSurvival User {get;private set;}
        public PlayerController Pilot {get;private set;}
        public FieldResearch Science {get;private set;}
        public Factors Stats {get;private set;}
        public bool Open {get;private set;}
        private bool _requested;
        public float Travel {get;private set;}
        public bool Scanning=>_requested || Travel>0;
        public bool ScannerReady=>_requested && Travel>=1;
        public float Lowering=>Mathf.SmoothStep(0,1,Travel/.35f);
        public string InstrumentState=>!Scanning?"Holstered":!_requested?"Stowing":!ScannerReady?"Drawing":Science.Status;
        internal void CancelScanner()
        {
            Travel=0;_requested=false;Science?.Reset();
        }
        internal void ToggleScanner()
        {
            if(!_requested && (Attacking || Pilot.Motor.Dashing || !User.Weapons.CanSurvey))return;
            _requested=!_requested;
            if(!_requested)Science.Reset();
        }
        internal void EquipmentStep(float dt)
        {
            if(!Scanning)return;
            float duration=_requested?Profile.DrawSeconds:Profile.StowSeconds;
            Travel=Mathf.MoveTowards(Travel,_requested?1:0,dt/Mathf.Max(.12f,duration));
        }
        public float Noise=>Stats.Noise*(Pilot.Motor.IsSprinting && State.Has(Trait.Muscle)?1.25f:1);
        public int Total {get{int n=0;foreach(int i in State.Stock)n+=i;return n;}}
        public int Stage=>Profile.Stage(State.Assimilation);
        public float Max=>Mathf.Clamp(Profile.Capacity+Stats.Capacity,1,200);
        public event System.Action<string> AudioCue;
        public void Signal(string cue)=>AudioCue?.Invoke(cue);
        private DevelopmentPanel _panel;
        private InputActionMap _input;
        private readonly object[] _armor={new(),new(),new(),new(),new()};
        private bool _confirm;
        private string _change;
        private int _selection;
        private EvolutionRig _rig;
        internal void Init(PlayerController pilot,PlayerSurvival user,InputActionMap map,DevelopmentPanel panel)
        {
            Pilot=pilot;User=user;_panel=panel;_input=map;
            Profile=Instantiate(Resources.Load<EvolutionProfile>("Evolution/FieldKit"));
            _session??=new Progression{Energy=Profile.Capacity};
            Science=new FieldResearch(this);
            _rig=new EvolutionRig(this);
            if(panel) panel.DrawSections+=Developer;
            user.Vitals.Received+=Hit;
            Rebind();
            if(gameObject.scene.name=="Evolution_Lab") User.Notify("V   Scan     E   Gather     B   Analyze");
        }
        private void OnDestroy()
        {
            if(_panel) _panel.DrawSections-=Developer;
            if(User && User.Vitals) User.Vitals.Received-=Hit;
            EndArchive();_rig?.Dispose();if(Profile)Destroy(Profile);
        }
        internal void Rebind()
        {
            EndArchive();CancelScanner();Open=_confirm=false;_change=null;
            Science.Reset();
            CancelEffects();
            Apply();
        }
        public void Apply()
        {
            var f=Stats=State.Evaluate(Profile);
            var h=User.Vitals;
            h.Capacity(User.Profile.MaxHealth+f.Health);
            h.Modify(_armor[0],new Resistance(DamageType.Kinetic,f.Kinetic));
            h.Modify(_armor[1],new Resistance(DamageType.Impact,f.Impact));
            h.Modify(_armor[2],new Resistance(DamageType.Biological,f.Biological));
            h.Modify(_armor[3],new Resistance(DamageType.Corrosive,f.Corrosive));
            h.Modify(_armor[4],new Resistance(DamageType.Toxic,f.Toxic));
            h.Exposure.Adaptation=f.Exposure;
            Pilot.Motor.SetModifier(this,new MovementModifier(f.Speed,f.Jump,1,f.Air,f.Acceleration,f.Fall));
            Pilot.Motor.SprintScale=f.Sprint;
            State.Energy=Factors.Limit(State.Energy,0,Max);
            _rig.Build();
        }
        public bool Adopt(MutationDefinition d,bool confirmed,bool debug=false)
        {
            bool ok=Pilot.isActiveAndEnabled && !Pilot.Flying && !User.Blocked && Time.timeScale>0 &&
                (Open && _confirm || debug && Debug.isDebugBuild && _panel && _panel.Visible);
            if(!State.Integrate(d,Profile,ok,confirmed)) return false;
            _confirm=false;
            Apply();Signal("Integration");Signal("Acquired");
            if(State.PreviousStage!=Stage) Signal("Stage");
            _change=d.Title+" / "+Profile.Stages[Stage];
            return true;
        }
        public bool Store(Tissue t,int count)=>(uint)t<Profile.Samples.Length && State.Add(Profile.Samples[(int)t],count);
        public Tissue TypeOf(Meal f)=>f.Body?Profile.Species[(int)f.Body.D.Kind]:
            f.Kind==FoodKind.Crown?Tissue.Vessel:f.Remains?Tissue.Marrow:Tissue.Colony;
        public BiologicalSample Sample(Meal f)=>Profile.Samples[(int)TypeOf(f)];
        public IInteractable Contact(Ray ray,float reach)=>Science.Find(User.Ecology,ray,reach);
        public string Prompt(Meal f)
        {
            if(f.Kind==FoodKind.Elevated) return CanEat(f)?"[F] High colony / absorb":null;
            var d=Sample(f);
            return (State.Stock[(int)d.Id]<d.Limit?"[E] "+d.Title:"Full / "+d.Title)+(CanEat(f)?"   [F] Absorb":"");
        }
        internal void OpenAnalysis()
        {
            Open=true;CancelScanner();Pilot.Modal(true);
        }
        private void Close()
        {
            EndArchive();Open=_confirm=false;
            if(!User.Blocked)
            {
                Pilot.Modal(false);
                if(_change!=null) User.Notify(_change);
            }
            _change=null;
        }
        internal bool InputStep(bool cancel)
        {
            bool b=_input["Analysis"].WasPressedThisFrame();
            if(Open)
            {
                if(cancel || b || User.Blocked || Time.timeScale<=0) Close();
                return true;
            }
            if(!Pilot.GameplayInput)
            {
                if(Pilot.Flying || User.Vitals.Dead || User.Blocked && Time.timeScale>0)CancelScanner();return false;
            }
            if(b)
            {
                OpenAnalysis();return true;
            }
            if(_input["Scanner"].WasPressedThisFrame())
            {
                if(Pilot.CampaignRun && !Pilot.CampaignRun.Story.Completed.Contains("kit")) User.Notify("Retrieve the VF-4 from its field case");
                else ToggleScanner();
            }
            if(Scanning)
            {
                if(_input["CycleWeapon"].ReadValue<float>()!=0 || _input["Weapon1"].WasPressedThisFrame() ||
                    _input["Weapon2"].WasPressedThisFrame() || _input["Weapon3"].WasPressedThisFrame())
                {_requested=false;Science.Reset();}
                EquipmentStep(Time.deltaTime);
                return false;
            }
            for(int i=0;i<2;i++) if(_input[i==0?"Adaptation1":"Adaptation2"].WasPressedThisFrame()) Activate(State.Slots[i]);
            return false;
        }
        private void LateUpdate()
        {
            _specimen?.Tick();
            if(!Pilot) return;
            if(_panel && _panel.Visible && _scanTools && !Pilot.Blocked)EquipmentStep(Time.deltaTime);
            if(User.Vitals.Dead || Pilot.Flying){CancelEffects();CancelScanner();}
            if(Pilot.Blocked && Pilot.Motor.Dashing) Pilot.Motor.StopDash();
            if(!User.Vitals.Dead && !Pilot.Flying && Pilot.enabled && (Pilot.Simulating || Open || User.Blocked) && Time.timeScale>0)
            {
                var eye=Pilot.View.transform;
                var ray=new Ray(eye.position,eye.forward);
                if(ScannerReady && Pilot.GameplayInput) Science.Advance(ray,Time.deltaTime);
                if(Pilot.GameplayInput && _input["Metabolize"].WasPressedThisFrame()) Eat(Contact(ray,2.5f) as Meal);
                Advance(Time.deltaTime);
            }
            _rig.Show();
        }
    }
}
