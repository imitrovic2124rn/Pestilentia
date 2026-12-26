using UnityEngine;
using Pestilentia.Survival;
using Pestilentia.Ecology;
namespace Pestilentia.Evolution
{
    public sealed partial class PlayerEvolution
    {
        public bool Infinite,Visuals=true;
        public float CloudTime {get;private set;}
        public Vector3 CloudAt {get;private set;}
        public float CloudRadius {get;private set;}
        public float EchoTime {get;private set;}
        private float _quiet,_echoRange;
        private bool _healing;
        public float GuardTime {get;private set;}
        private readonly object[] _plates={new(),new(),new()};
        private static readonly DamageType[] GuardTypes={DamageType.Kinetic,DamageType.Impact,DamageType.Biological};
        private void Guard(MutationDefinition d=null)
        {
            GuardTime=d?d.Seconds:0;
            for(int i=0;i<_plates.Length;i++)
                User.Vitals.Modify(_plates[i],d?new Resistance(GuardTypes[i],Mathf.Clamp(d.Protection,0,.4f)):(Resistance?)null);
            Pilot.Motor.SetModifier(_plates,d?new Player.MovementModifier(speed:.65f):(Player.MovementModifier?)null);
        }
        private MutationDefinition _strike;
        private float _windup,_recovery;
        public bool Attacking=>_strike || _recovery>0;
        internal float Extension=>_strike?1-Mathf.Clamp01(_windup/_strike.Seconds):Mathf.Clamp01(_recovery/.27f);
        public bool Metabolic=>State.Has(Trait.Strike) || State.Has(Trait.Lunge) || State.Has(Trait.Guard) || State.Has(Trait.Snare) || State.Has(Trait.Repair) || State.Has(Trait.Muscle) || State.Has(Trait.Echo) || State.Has(Trait.Spores);
        private void Hit(DamageInfo hit,DamageResult result)
        {
            _quiet=0;Science.Reset();
            if(User.Vitals.Dead) CancelEffects();
        }
        private void CancelEffects()
        {
            if(GuardTime>0)Guard();
            _strike=null;_recovery=0;
            EchoTime=CloudTime=_quiet=0;_healing=false;
            Pilot.Motor.StopDash();
        }
        public bool CanEat(Meal f)=>f!=null && f.Owner!=null && !f.Exhausted && f.Amount>=.5f && Metabolic && State.Energy<Max &&
            (f.Kind==FoodKind.Veil || f.Remains && State.Has(Trait.Repair) ||
             f.Kind==FoodKind.Crown && State.Has(Trait.Tolerance) || f.Kind==FoodKind.Elevated && State.Has(Trait.Signature));
        internal bool Eat(Meal f)
        {
            if(!Pilot.GameplayInput || !CanEat(f) || f.Owner!=User.Ecology || !(Profile.Yield>0) || !f.Owner.Absorb(f)) return false;
            float before=State.Energy;
            State.Energy=Mathf.Min(Max,before+Profile.Yield*Stats.Recovery);
            User.Notify($"Absorbed   +{State.Energy-before:F1} energy");
            Signal("Consumption");return true;
        }
        public MutationDefinition Definition(Power power)=>System.Array.Find(Profile.Traits,d=>d.Ability==power);
        public bool Ready(Power power)
        {
            if(Attacking || power==Power.None || (uint)power>=State.Cooldown.Length || System.Array.IndexOf(State.Slots,power)<0 || System.Array.IndexOf(State.Slots,power)>=Profile.Slots || State.Cooldown[(int)power]>0) return false;
            var d=Definition(power);
            return d && State.Has(d.Id) && float.IsFinite(d.Energy+d.Seconds+d.Cooldown+d.Radius) && d.Energy>=0 && (Infinite || State.Energy>=d.Energy) &&
                d.Seconds>0 && d.Cooldown>=d.Seconds &&
                (power!=Power.Dash || !Pilot.Motor.Dashing && (Pilot.Motor.Grounded?Profile.GroundDash:Profile.AirDash));
        }
        private void Spend(float amount)
        {
            if(!Infinite && float.IsFinite(amount) && amount>0) State.Energy=Factors.Limit(State.Energy-amount,0,Max);
        }
        public bool Activate(Power power)
        {
            if(!Pilot.GameplayInput || !Ready(power)) return false;
            var d=Definition(power);
            switch(power)
            {
                case Power.Guard: Guard(d);break;
                case Power.Strike:
                case Power.Lunge:
                case Power.Snare:
                    if(Pilot.Motor.Dashing || Scanning)return false;
                    if(power==Power.Lunge)
                    {
                        if(!Pilot.Motor.Grounded)return false;
                        var move=_input["Move"].ReadValue<Vector2>();
                        var forward=move.sqrMagnitude>.01f?transform.TransformDirection(move.x,0,move.y).normalized:transform.forward;
                        Pilot.Motor.Dash(forward,d.Travel/d.Seconds,d.Seconds,d.Travel);
                    }
                    _strike=d;_windup=d.Seconds;
                    User.Ecology?.Pop.Noise(transform.position,Noise*.63f);
                    break;
                case Power.Dash:
                    var axis=_input["Move"].ReadValue<Vector2>();
                    var dir=Profile.Directional && axis.sqrMagnitude>.01f?transform.TransformDirection(axis.x,0,axis.y):transform.forward;
                    Pilot.Motor.Dash(dir,Profile.DashSpeed,d.Seconds,Profile.DashDistance);
                    User.Ecology?.Pop.Noise(transform.position,Noise);
                    break;
                case Power.Echo: EchoTime=d.Seconds;_echoRange=d.Radius;break;
                case Power.Spores: User.Notify("Spores released   /   retreat while they scatter");CloudTime=d.Seconds;CloudAt=transform.position;CloudRadius=d.Radius;break;
                default:return false;
            }
            Spend(d.Energy);
            State.Cooldown[(int)power]=d.Cooldown;
            Signal(power.ToString());return true;
        }
        public bool Detect(Creature a)=>EchoTime>0 && a && !a.Life.Dead && !a.Paused && a.Motor.Speed>.24f &&
            Vector3.Distance(Pilot.View.transform.position,a.Eye)<_echoRange && CreatureSenses.Clear(Pilot.View.transform.position,a.Eye);
        private void ResolveStrike()
        {
            var d=_strike;_strike=null;
            _recovery=d.Ability==Power.Lunge?.42f:.27f;
            var aim=Pilot.Look.Aim;
            if(!Physics.Raycast(aim.position,aim.forward,out var hit,d.Radius,CreatureMotor.Solid|(1<<10),QueryTriggerInteraction.Ignore))return;
            var target=hit.collider.GetComponentInParent<Creature>();
            if(!target || target.Life.Dead || target.Paused)return;
            if(d.Ability==Power.Snare)
            {
                target.Bound=d.SlowSeconds;
                target.Alarm(transform.position,.6f);
                User.Notify(target.D.Kind==Species.Carapace?"Binding resisted   /   slight slow":"Vessels bound   /   slowed");
            }
            else
            {
                target.Life.Apply(new DamageInfo(d.Damage,DamageType.Impact,this,gameObject,hit.point,aim.forward,hit.normal,d.Title));
                User.Notify(d.Title+"   /   contact");
            }
            Signal("Contact");
        }
        private void Advance(float dt)
        {
            if(dt<=0) return;
            if(GuardTime>0 && (GuardTime-=dt)<=0)Guard();
            _recovery=Mathf.Max(0,_recovery-dt);
            if(_strike && (_windup-=dt)<=0)ResolveStrike();
            for(int i=1;i<State.Cooldown.Length;i++) State.Cooldown[i]=Mathf.Max(0,State.Cooldown[i]-dt);
            EchoTime=Mathf.Max(0,EchoTime-dt);
            if(CloudTime>0 && User.Ecology!=null && !User.Ecology.Clock.Paused)
            {
                foreach(var a in User.Ecology.Pop.All)
                {
                    float fear=Profile.Fear[(int)a.D.Kind];
                    if(fear<=0 || a.Life.Dead || a.Paused || Vector3.Distance(CloudAt,a.At)>CloudRadius ||
                        !CreatureSenses.Clear(CloudAt+Vector3.up*.6f,a.Eye)) continue;
                    a.Mind.Threat=CloudAt;a.Mind.Fear=Mathf.Max(a.Mind.Fear,fear);
                    a.Mind.Event="defensive spores";
                }
            }
            CloudTime=Mathf.Max(0,CloudTime-dt);
            if(Pilot.Motor.IsSprinting && State.Has(Trait.Muscle)) Spend(dt*Profile.SprintDrain);
            Pilot.Motor.SprintScale=Infinite || State.Energy>0?Stats.Sprint:1;
            _quiet+=dt;
            var h=User.Vitals;
            if(State.Has(Trait.Repair) && _quiet>=Profile.HealDelay && Profile.HealCost>0)
            {
                float before=h.Current;
                dt=Mathf.Min(dt,_quiet-Profile.HealDelay);
                if(h.Heal(Mathf.Min(Profile.HealRate*dt,(Infinite?Max:State.Energy)/Profile.HealCost)))
                {
                    Spend((h.Current-before)*Profile.HealCost);
                    if(!_healing) Signal("Regeneration");
                    _healing=true;
                    return;
                }
            }
            _healing=false;
        }
    }
}
