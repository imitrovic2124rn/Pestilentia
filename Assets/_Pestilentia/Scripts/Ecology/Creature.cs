using UnityEngine;
using Pestilentia.Survival;
using Pestilentia.Procedural;

namespace Pestilentia.Ecology
{
    public sealed class Creature : MonoBehaviour, IInteractable
    {
        public int Id,Region,Destination=-1;
        internal CanopyRoute Canopy;
        internal int Allies;
        internal bool Hold;
        public float Bound;
        public Injuries Wounds=new();
        public Organ LastRegion;
        public float Reaction,Pattern;
        public bool Displaying=>Strike.Locked || Mind.Current is Act.Warn or Act.Attack || Flinch>0;
        internal void DisableBody()
        {
            foreach(var c in GetComponentsInChildren<Collider>()) c.enabled=false;
        }
        public float Age,Eaten,NextBirth,NextMove,Fasting,Pollen,TerritorySince,Started;
        public Diet Diet;
        private DamageInfo _lastHit;
        public CreatureDefinition D;
        [System.NonSerialized] public CreatureMind Mind;
        [System.NonSerialized] public CreatureMotor Motor;
        [System.NonSerialized] public Population Colony;
        public Health Life;
        public Vector3 Home,ProgressPoint,LoadedAt;
        public float ProgressTime,Flinch,DeathTime;
        public bool Paused,Reduced;
        public Vector3 At=>transform.position;
        public Vector3 Eye=>At+Vector3.up*(D.Height*.62f);
        internal Stream Random;
        private bool _feeding;
        private int _samples;
        private float _next,_last,_stride,_pose;
        public readonly CreatureCombat Strike=new();
        public void Alarm(Vector3 at,float strength)
        {
            Mind.Noise(at,strength);
            if(strength>.55f) _next=0;
        }
        private CreatureRig _rig;
        public void Init(Population population,CreatureDefinition d,RegionNode n,int id)
        {
            Colony=population;D=d;Id=id;Home=At;
            Random=population.World.Graph.Random(105,id);
            var variation=population.World.Graph.Random(205+(int)d.Kind,id);
            Pattern=variation.Range(0,1);
            transform.localScale=Vector3.one*variation.Range(.94f,1.045f);
            Mind=new CreatureMind(d,population.World.Seed,id);
            Motor=new CreatureMotor(this,n);
            _last=Colony.Eco.Clock.Now;_next=_last+Random.Range(0,d.Interval);
            gameObject.AddComponent<BiologicalExposure>().Configure(population.Exposure);
            Life=gameObject.AddComponent<Health>();Life.ResetLife(d.Vitality,d.Vitality);
            foreach(var armor in d.Armor) Life.Modify(armor.Type,armor);
            var hit=gameObject.AddComponent<CapsuleCollider>();
            hit.radius=Mathf.Min(d.Radius,d.Height*.38f);hit.height=d.Height*.77f;
            hit.center=Vector3.up*(hit.height*.5f);
            Physics.IgnoreCollision(hit,population.World.Player.GetComponent<CharacterController>());
            Life.Received+=Hurt;
            Life.Died+=Die;
            _rig=new CreatureRig(this);
            if(d.Kind==Species.CeilingLurker)Canopy=new CanopyRoute(this);
        }
        public string Prompt(PlayerSurvival user)=>"Observe "+D.Title;
        public bool Use(PlayerSurvival user)
        {
            if(!user.Available || Life.Dead) return false;
            user.Notify(D.Title+"  /  "+D.Ecology);
            return true;
        }
        internal float NextRustle,NextCry;
        public void Play(AudioClip clip,string cue)
        {
            var audio=Colony.World.Audio;
            if(audio)audio.Animal(this,cue,clip);
        }
        private void Hurt(DamageInfo hit,DamageResult result)
        {
            _lastHit=hit;
            if(hit.Id is "Starvation" or "decomposition") return;
            if(hit.Source is EnvironmentalHazard) Colony.Eco.Disturb(Region,.12f,"hazard",At);
            Flinch=.24f; Mind.Injury=2; Mind.Threat=hit.Instigator?hit.Instigator.transform.position:At-hit.Direction;
            Mind.Fear=Mathf.Clamp01(Mind.Fear+D.Sensitivity*.8f);
            Mind.Anger=1;Mind.Event="hurt "+hit.Id;_next=0;Play(D.Hurt,"Hurt");
        }
        private void Die()
        {
            Strike.Cancel();Mind.Current=Act.Dead;Mind.Visible=null;DeathTime=Colony.Eco.Clock.Now; Motor.Stop();
            DisableBody();
            if(_lastHit.Id!="decomposition")Play(D.Death,"Death");
            Colony.Eco.Death(this,_lastHit);
        }
        private void Navigate(Act act,bool changed)
        {
            var m=Mind;var room=Motor.Room;
            Vector3 Rise(Vector3 p)=>p+Vector3.up*D.Altitude;
            switch(act)
            {
                case Act.Rest:case Act.Observe:case Act.Warn:Motor.Stop();break;
                case Act.Attack:case Act.Charge:Motor.Stop();break;
                case Act.Pursue:
                    var goal=D.Kind==Species.RiftHound?HuntCircle.Aim(this):m.Known;
                    if(D.Kind==Species.Spindlemaw && m.Distance<9)
                        goal=At+transform.right*(Id%2==0?2:-2)+(At-m.Known).normalized;
                    if(D.Kind==Species.SiphonWraith)
                        goal.y=room.Center.y+(m.Distance<4?1.12f:2.7f+.5f*Mathf.Sin(Colony.Eco.Clock.Now));
                    if(D.Territory>0)goal=Vector3.MoveTowards(Home,goal,D.Leash);
                    Motor.Aim(goal,changed);break;
                case Act.Search:
                    if(changed) Motor.Aim(m.Known,true);
                    else if(Motor.Path.Count==0 && _samples<3)
                    {
                        _samples++;
                        Motor.Aim(m.Known+Quaternion.Euler(0,Random.Range(0,360),0)*Vector3.forward*1.7f,true);
                    }
                    break;
                case Act.Stalk:
                    var approach=Vector3.MoveTowards(At,m.Known,3);
                    var side=Vector3.Cross(Vector3.up,(m.Known-At).normalized);
                    for(int j=0;j<4;j++)
                    {
                        var candidate=approach+side*(j%2==0?1:-1)*(j<2?1.2f:2.25f);
                        if(CreatureMotor.Fit(D,candidate,out var flank) &&
                            CreatureSenses.Clear(Eye,flank+Vector3.up*.55f) &&
                            !CreatureSenses.Clear(flank+Vector3.up*.32f,m.Known+Vector3.up*.5f))
                        { approach=flank;break; }
                    }
                    Motor.Aim(approach,changed);break;
                case Act.Feed:Motor.Aim(m.Food.Point,changed);break;
                case Act.Investigate:
                    if(Vector3.Distance(At,m.Sound)<1.5f){m.Inspected=m.Sound;m.Heard=0;}
                    else
                    {
                        var heard=Rise(new Vector3(m.Sound.x,room.Center.y,m.Sound.z));
                        Motor.Aim(D.Territory>0?Vector3.MoveTowards(Home,heard,D.Territory):heard,changed);
                    }
                    break;
                case Act.Return:case Act.Shelter:Motor.Aim(Home,changed);break;
                case Act.Flee:case Act.Retreat:
                    var away=At-m.Threat;away.y=0;
                    var point=At+away.normalized*4;
                    if(Vector3.Dot(Home-At,away)>1 && CreatureSenses.Clear(Eye,Home+Vector3.up*.26f))
                        point=Home;
                    if(!room.Bounds.Contains(point+Vector3.up*.1f)) point=room.Center;
                    point.y=room.Center.y+(D.Altitude>0?3.1f:0);
                    Motor.Aim(point,changed);break;
                default:
                    if(Motor.Path.Count>0) break;
                    
                    var p=room.Center+new Vector3(Random.Range(-room.X,room.X),0,Random.Range(-room.Z,room.Z))*.59f;
                    if(D.Territory>0) p=Vector3.MoveTowards(Home,p,D.Territory*.85f);
                    if(D.Altitude>0) p.y+=D.Altitude+Random.Range(-.52f,.52f);
                    Motor.Aim(p,true);break;
            }
        }
        public void Tick(float dt)
        {
            if(Life.Dead)
            {
                if((D.Altitude>0 || D.Kind==Species.CeilingLurker) && Physics.Raycast(At+Vector3.up*.12f,Vector3.down,out var floor,16,CreatureMotor.Solid))
                    transform.position=Vector3.MoveTowards(At,floor.point,dt*3);
                if(Colony.Eco.Clock.Now-DeathTime<.7f) _rig.Pose(dt);
                return;
            }
            if(Paused){_last=Colony.Eco.Clock.Now;return;}
            Wounds.Recover(dt);
            var m=Mind;
            m.Age(dt,Motor.Speed>.1f,false);
            Flinch=Mathf.Max(0,Flinch-dt);
            if(Colony.Eco.Clock.Now>=_next)
            {
                CreatureSenses.Scan(this,Colony.Eco.Clock.Now-_last);
                _last=Colony.Eco.Clock.Now;_next=_last+D.Interval*(Reduced?2:1);
                var old=m.Current;
                if(D.Kind==Species.RiftHound)HuntCircle.Assess(this);
                bool traveling=Destination>=0 && m.Fear<.68f && m.Injury<=0;
                if(Canopy!=null || D.Kind==Species.MimicBloom)Motor.Stop();
                else if(!traveling)
                {
                    m.Choose(Life.Current/D.Vitality,Vector3.Distance(Home,At),Vector3.Distance(Home,m.Known),Colony.Combat,Strike.Cooldown<=0 && !Hold,Strike.Locked);
                    if(old!=m.Current)
                    {
                        _samples=0;
                        Motor.Stop();
                        if(m.Current==Act.Warn) Colony.Eco.Data.Log("Intrusion",Region,this);
                        if(m.Current==Act.Warn || m.Current==Act.Flee) Play(D.Alert,"Alert");
                    }
                    if(m.Retry>0 && !Strike.Locked && m.Current is not (Act.Flee or Act.Retreat or Act.Return))
                    {
                        if(Motor.Path.Count==0) Motor.Aim(Vector3.MoveTowards(At,Motor.Room.Center,2)+transform.right*Random.Range(-2,2),true);
                    }
                    else if(!Strike.Locked) Navigate(m.Current,old!=m.Current);
                }
                else {m.Current=Act.Explore;m.Food=null;}
            }
            if(D.Kind==Species.MimicBloom)
            {
                if(!Strike.Locked)
                    m.Current=m.Visible && m.Distance<=D.Attack.Reach && Strike.Cooldown<=0 && m.Relation==Relation.Intruder
                        ?m.Focus>.42f?Act.Attack:Act.Warn:Act.Rest;
                if(m.Visible)Motor.Face(m.Known-At,dt);
                Strike.Tick(this,dt);Motor.Stop();_rig.Pose(dt);
                Bound=Mathf.Max(0,Bound-dt);return;
            }
            if(Canopy!=null){Canopy.Tick(dt*(Bound>0?.5f:1));Bound=Mathf.Max(0,Bound-dt);_rig.Pose(dt);return;}
            if(m.Current==Act.Feed && m.Food!=null && Vector3.Distance(At,m.Food.Point)<.62f)
            {
                Motor.Stop();
                Colony.Eco.Feed(this,m.Food,dt);
                if(!_feeding) Play(D.Meal,"Meal");
                _feeding=true;
            }
            else _feeding=false;
            
            if(m.Current==Act.Observe || m.Current==Act.Warn) Motor.Face(m.Known-At,dt);
            Strike.Tick(this,dt);
            double began=Time.realtimeSinceStartupAsDouble;
            Bound=Mathf.Max(0,Bound-dt);
            Motor.Move(dt*(1-Wounds.Limp*.49f)*(Bound<=0?1:D.Kind==Species.Carapace?.8f:.37f),Strike.Stage==StrikeStage.Active?D.Run:D.Kind==Species.Ripperback && m.Current==Act.Pursue?D.Run*.62f:m.Current==Act.Stalk?D.Stalking:m.Current is Act.Flee or Act.Retreat or Act.Pursue?D.Run:D.Walk);
            Colony.Eco.MovementMs+=(float)(Time.realtimeSinceStartupAsDouble-began)*1000;
            _stride+=Motor.Speed*dt;
            if(_stride>D.Stride)
            {
                _stride=0;Play(D.Step,"Step");
                Colony.Noise(At,D.Radius*.28f,this);
            }
            _pose+=dt;
            if(!Reduced || _pose>.1f){_rig.Pose(_pose);_pose=0;}
        }
    }
}
