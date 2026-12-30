using UnityEngine;
using Pestilentia.Survival;

namespace Pestilentia.Ecology
{
    public static class CreatureSenses
    {
        public static bool Clear(Vector3 from,Vector3 to)=>!Physics.Linecast(from,to,CreatureMotor.Solid,QueryTriggerInteraction.Ignore);
        public static bool Sees(Creature a,Vector3 p)
        {
            var delta=p-a.Eye;
            float distance=delta.magnitude;
            delta.y=0;
            if(a.D.Kind==Species.CeilingLurker)return distance<=a.D.Sight*(1-a.Wounds.Blind*.5f) && p.y<a.Eye.y && Clear(a.Eye,p);
            return distance<=a.D.Sight*(1-a.Wounds.Blind*.52f) && (distance<=a.D.Near ||
                Vector3.Dot(a.transform.forward,delta.normalized)>=Mathf.Cos(a.D.Fov*Mathf.Deg2Rad*.5f)) && Clear(a.Eye,p);
        }
        public static void Scan(Creature a,float elapsed)
        {
            var m=a.Mind;var d=a.D;
            Health found=null;
            float best=float.MinValue;
            Relation rel=Relation.Ignore;
            Vector3 seen=default;
            m.Bias=0;
            void Check(Health h,Species k,Vector3 point)
            {
                var eco=a.Colony.Eco;
                var r=d.Relations[(int)k];
                if(!h || h.Dead || !Sees(a,point)) return;
                float bias=0;
                if(h==a.Colony.Human)
                {
                    if(eco.PlayerRelation!=null) r=eco.PlayerRelation(a,r);
                    r=a.Colony.World.Player.Biology.Recognize(a,r,out bias);
                }
                if(d.Kind==Species.Ripperback && r==Relation.Prey && m.Hunger<eco.Profile.HuntThreshold &&
                    Vector3.Distance(a.Home,point)<d.Warning)r=Relation.Intruder;
                if(r==Relation.Prey)
                {
                    if(h==m.Visible && m.Focus>12*m.Bold)
                    {
                        m.Abandoned=h;m.IgnoreUntil=eco.Clock.Now+d.Memory;
                    }
                    if(!eco.Predation || m.Hunger<eco.Profile.HuntThreshold ||
                       h==m.Abandoned && eco.Clock.Now<m.IgnoreUntil) return;
                }
                if(d.Kind==Species.Bloodweaver && r==Relation.Watch && h.Current<h.Maximum*.38f)
                {
                    m.Sound=point;m.Heard=1.1f;m.Event="weak movement";return;
                }
                if(r==Relation.Ignore) return;
                float dist=Vector3.Distance(a.At,h.transform.position);
                float value=(r==Relation.Danger?32:r==Relation.Prey?24:12)-dist;
                if(d.Predator) value+=eco.Profile.PreyPriority[(int)k];
                value+=bias;
                if(value<=best) return;
                m.Bias=bias;best=value;found=h;seen=h.transform.position;rel=r;m.Distance=dist;
            }
            m.Food=null;
            if(a.Colony.Perception)
            {
                var w=a.Colony.World;
                if(!w.Player.Flying && !w.Graph.Nodes[0].Bounds.Contains(w.Player.transform.position+Vector3.up*.35f))
                    Check(a.Colony.Human,Species.Human,w.Player.transform.position+Vector3.up*.88f);
                foreach(var other in a.Colony.All)
                    if(other!=a && !other.Life.Dead)
                    {
                        if(other.D==d && !d.Predator && d.Territory==0 && other.Mind.Current==Act.Flee &&
                           (other.At-a.At).sqrMagnitude<12 && m.Fear<.23f && Sees(a,other.Eye))
                        {
                            m.Fear=.38f;
                            m.Event="nearby flight";
                        }
                        Check(other.Life,other.D.Kind,other.Eye);
                    }
                float priority=0;
                foreach(var f in a.Colony.Foods)
                    {
                        float dist=Vector3.Distance(a.At,f.Point);
                        if(d.Territory>0 && Vector3.Distance(a.Home,f.Point)>d.Territory) continue;
                        float score=a.Colony.Eco.Appeal(a,f)/(1+dist*.24f);
                        if(score<=priority || dist>d.Sight ||
                           !Clear(a.Eye,f.Point+Vector3.up*.15f)) continue;
                        m.Food=f;priority=score;m.FoodPoint=f.Point;m.LastFood=d.Memory;
                    }
            }
            if(found)
            {
                bool same=found==m.Visible;
                m.Intrusion=d.Territory>0 && same && Vector3.Distance(a.Home,seen)<d.Warning?m.Intrusion+elapsed:0;
                m.Activity=same?Vector3.Distance(seen,m.Known)/Mathf.Max(.01f,elapsed):0;
                m.Focus=same?m.Focus+elapsed:0;
                m.LastSeen=d.Memory;m.Known=seen;
                if(!same) m.Event="sight "+found.name;
                if(!same && rel==Relation.Prey) a.Colony.Eco.Data.Log("Pursuit",a.Region,a,found.name);
                if(rel==Relation.Danger || rel==Relation.Watch && (m.Distance<3.3f || m.Activity>3))
                {
                    m.Threat=seen;
                    m.Fear=Mathf.Max(m.Fear,Mathf.Clamp01(d.Sensitivity/m.Bold*(rel==Relation.Danger?1:.85f)));
                }
                if(rel==Relation.Intruder || rel==Relation.Prey) m.Anger=Mathf.Clamp01(m.Anger+elapsed*.14f);
            }
            else
            {
                if(m.Visible) m.Event="lost contact";
                m.Intrusion=0;m.Focus=0;
            }
            m.Visible=found;m.Relation=rel;
        }
    }
}
