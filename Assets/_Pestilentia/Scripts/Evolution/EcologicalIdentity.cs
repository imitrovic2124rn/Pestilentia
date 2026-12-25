using UnityEngine;
using Pestilentia.Ecology;

namespace Pestilentia.Evolution
{
    public sealed partial class PlayerEvolution
    {
        public float Alien=>Mathf.Clamp01(State.Assimilation*.008f+Stats.Affinity);
        public float Human=>1-State.Assimilation*.009f;
        public Relation Recognize(Creature a,Relation initial,out float bias)
        {
            var m=a.Mind;
            int k=(int)a.D.Kind;
            float familiar=Alien+(State.Has(Trait.Chitin) && k==2?.33f:0)+(State.Has(Trait.Echo) && k==0?.25f:0);
            float speed=Pilot.Motor.Speed;
            bool alarm=speed>3 || m.Injury>0 || m.Heard>0 && m.Fear>.2f;
            bool inside=a.D.Territory>0 && Vector3.Distance(a.Home,transform.position)<a.D.Defense;
            bool match=familiar>=Profile.Recognition[k];
            Relation result=initial;
            bias=0;
            if(match && initial!=Relation.Ignore)
            {
                if(a.D.Predator)
                {
                    if(State.Has(Trait.Chitin) && (m.Fear>.3f || m.Hunger<.48f)) result=Relation.Danger;
                    else if(initial==Relation.Prey) bias=.42f*familiar*m.Hunger;
                }
                else if(!alarm && !inside)
                {
                    if(a.D.Kind==Species.Carapace || speed<1.5f) result=Relation.Ignore;
                    else bias=-.24f*familiar;
                }
            }
            if(Debug.isDebugBuild) m.Recognition=$"Last sight / human {Human:F2} alien {Alien:F2} match {familiar:F2}\nNovelty {1-Mathf.Clamp01(familiar):F2} speed {speed:F1} alarm {alarm}\nFear {m.Fear:F2} injury {m.Injury:F1} defended {inside}\n{initial} > {result} priority / utility {bias:+0.00;-0.00;0}";
            return result;
        }
    }
}