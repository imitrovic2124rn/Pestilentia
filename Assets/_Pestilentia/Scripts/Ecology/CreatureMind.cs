using UnityEngine;
using Pestilentia.Survival;
using Pestilentia.Procedural;

namespace Pestilentia.Ecology
{
    public sealed class Meal : IInteractable
    {
        public Vector3 Point;
        public int Room;
        public float Amount=1,Recovery=.009f;
        public FoodKind Kind;
        public int Id;
        public float Max=1,Created,LastFed=-10;
        public Creature Body;
        public Transform Visual;
        public Ecosystem Owner;
        public bool Exhausted;
        public bool Remains=>Kind is FoodKind.Carrion or FoodKind.Detritus;
        public string Prompt(PlayerSurvival user)=>Owner!=null && !Exhausted && Amount>=.5f && user.Available?user.Biology.Prompt(this):null;
        public bool Use(PlayerSurvival user)=>Prompt(user)!=null && Owner.Harvest(this,user);
        public float Add(float units)
        {
            float gain=Mathf.Clamp(units,0,Max-Amount);
            Amount+=gain;return gain;
        }
        public float Eat(float units)
        {
            float taken=Mathf.Clamp(units,0,Amount);
            Amount-=taken;
            return taken;
        }
    }
    public sealed class CreatureMind
    {
        public readonly CreatureDefinition D;
        public readonly float Bold,Curious;
        public float Intrusion;
        public string Recognition;
        public float Bias;
        public float Hunger,Fear,Fatigue,Anger,Focus,Since,LastSeen,Heard,Injury,LastFood,Retry;
        public Vector3 Known,Sound,Threat,FoodPoint,Inspected;
        public Health Visible;
        public Relation Relation;
        public float Distance,Activity;
        public Meal Food;
        public Act Current=Act.Wander,Previous;
        public Act Winner;
        public string Event="spawn",Transition="spawn";
        public readonly float[] Scores=new float[(int)Act.Dead];
        public readonly string[] Rejected=new string[(int)Act.Dead];
        public CreatureMind(CreatureDefinition d,int seed,int id)
        {
            D=d;
            var r=new Stream(seed,(int)d.Kind,101,id);
            Bold=r.Range(.84f,1.16f); Curious=r.Range(.86f,1.14f);
            Hunger=d.Kind switch
            {
                Species.CeilingLurker or Species.MimicBloom=>r.Range(.31f,.6f),
                Species.Bloodweaver or Species.RiftHound=>r.Range(.39f,.68f),
                _=>r.Range(.46f,.88f)
            }; Fatigue=r.Range(.05f,.38f); Anger=d.Aggression;
        }
        public Health Abandoned;
        public float IgnoreUntil;
        public float Pressure;
        public void Age(float dt,bool moving,bool needs=true)
        {
            if(needs) Hunger=Mathf.Clamp01(Hunger+dt*D.HungerRate);
            Fear=Mathf.Clamp01(Fear-dt*.13f);
            if(needs) Fatigue=Mathf.Clamp01(Fatigue+dt*(Current==Act.Rest?-.14f:moving?D.FatigueRate:0));
            Anger=Mathf.MoveTowards(Anger,D.Aggression,dt*.06f);
            Since+=dt;
            if((Heard-=dt)<=0) Sound=default;
            if((LastSeen-=dt)<=0) Known=default;
            if((LastFood-=dt)<=0) FoodPoint=default;
            if((Injury-=dt)<=0 && Fear<=0) Threat=default;
            Retry-=dt;
        }
        public void Noise(Vector3 at,float strength)
        {
            if(strength<=.02f) return;
            Sound=at; Heard=D.Memory; Event="noise "+strength.ToString("F2");
            if(strength>.48f)
            {
                Threat=at; Fear=Mathf.Max(Fear,Mathf.Clamp01(strength*D.Sensitivity/Bold));
            }
        }
        public void Choose(float hp,float home,float intrusion,bool combat,bool ready,bool locked)
        {
            if(Current==Act.Dead) return;
            bool see=Visible && !Visible.Dead;
            bool hunt=see && D.Predator && Relation==Relation.Prey;
            bool guard=D.Territory>0;
            bool defend=guard && see && Relation is (Relation.Intruder or Relation.Prey) && intrusion<D.Warning && home<D.Leash;
            bool danger=Fear>.56f || Injury>0 && !guard;
            bool hurt=D.Predator && (see && Relation==Relation.Danger && Distance<4 || hp<.32f && (Injury>0 || see || LastSeen>0 || Fear>.16f) || Fear>.72f);
            float wait=Mathf.Clamp(.4f+Distance*.052f+(1-hp)+Fear-Hunger*.42f-Bold*.15f-Activity*.08f,.28f,2.5f);
            bool close=hunt && Focus>wait && (Distance<5 || Focus>wait+3.3f-Anger || Injury>0);
            if(D.Kind==Species.Spindlemaw && hunt)
            {
                close=Focus>wait && Distance>=4;
                if(Distance<4){hurt=true;Threat=Known;}
            }
            if(D.Kind==Species.Ripperback && hunt)
            {
                close=Focus>.42f && intrusion<D.Leash;
                if(intrusion>=D.Leash)hunt=false;
            }
            bool challenge=defend && Intrusion>2.3f && (intrusion<D.Defense || Injury>0);
            bool leave=guard && (home>D.Leash || !defend && home>D.Territory);
            float best=-1;
            Act win=Act.Wander;
            void Offer(Act a,bool ok,float score,string reason)
            {
                int i=(int)a;
                Rejected[i]=ok?null:reason;
                if(ok && a is Act.Observe or Act.Stalk or Act.Pursue) score+=Bias;
                Scores[i]=ok?score+(a==Current?D.Inertia:0):0;
                if(ok && Scores[i]>best){best=Scores[i];win=a;}
            }
            Offer(Act.Rest,true,.08f+Fatigue*.94f+(Current==Act.Rest && Fatigue>.12f?.28f:0),"");
            Offer(Act.Wander,true,.26f,"");
            Offer(Act.Explore,!guard && !D.Predator && Hunger>.42f,.23f+.24f*Hunger+Pressure*.21f,"local range / satiated");
            Offer(Act.Feed,Food!=null && (Hunger>.35f || Current==Act.Feed && Hunger>.12f),(D.Kind==Species.Bloodweaver?.84f:.24f)+Hunger*.91f+Pressure*.15f,"no edible colony or full");
            Offer(Act.Investigate,Heard>0 && (!guard || D.Kind==Species.Ripperback && home<D.Territory),.35f+D.Curiosity*Curious*.82f,"no recent sound / guarding");
            Offer(Act.Observe,see && (!guard || defend) && (!hunt || Focus<wait) && (!defend || Intrusion<.62f),hunt||guard?1.4f:.64f,"no unfamiliar stimulus");
            Offer(Act.Shelter,!D.Predator && !guard && Fear>.23f,.9f+Fear,"safe or incompatible");
            Offer(Act.Flee,!guard && !D.Predator && danger,3+Fear,"no immediate danger");
            Offer(Act.Patrol,D.Predator && Hunger>.35f,.39f,"not hunting");
            Offer(Act.Stalk,hunt && Focus>=wait && !close,1.5f+Anger,"no cautious approach");
            Offer(Act.Pursue,close || challenge && Distance>D.Attack.Reach+1,1.65f+Anger,"no exposed prey");
            Offer(Act.Attack,combat && ready && close && Distance<D.Attack.Reach+.65f,3,"out of reach / cooling / no prey");
            Offer(Act.Retreat,hurt,4,"no serious injury or threat");
            Offer(Act.Search,D.Predator && !see && LastSeen>0,1.28f,"no lost contact");
            Offer(Act.Warn,defend && Intrusion>=.62f,1.68f,"no sustained intrusion");
            Offer(Act.Charge,challenge && Distance<=D.Attack.Reach+1 && combat && ready,2.1f+Anger,"withdrawn / warning / cooling");
            Offer(Act.Return,leave,4,"within territory");
            Winner=win;
            if(locked && best<3.5f || win==Current) return;
            if(Since<D.Commit && Rejected[(int)Current]==null && best<1.22f) return;
            Previous=Current; Current=win; Since=0;
            Transition=Previous+" > "+win+" / "+Event;
        }
    }
}
