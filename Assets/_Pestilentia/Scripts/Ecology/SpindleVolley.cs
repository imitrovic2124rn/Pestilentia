using UnityEngine;
using Pestilentia.Survival;

namespace Pestilentia.Ecology
{
    internal sealed class SpindleVolley
    {
        private sealed class Dart
        {
            internal Creature Source;
            internal Vector3 Point,Direction;
            internal float Left,Damage;
            internal LineRenderer Trail;
        }
        private readonly Dart[] _pool=new Dart[12];
        private readonly RaycastHit[] _hits=new RaycastHit[32];
        public int Active {get;private set;}
        internal bool Threatens(Vector3 position)
        {
            if(Active==0)return false;
            var center=position+Vector3.up*.9f;
            foreach(var dart in _pool)
            {
                if(dart==null || dart.Left<=0)continue;
                float t=Mathf.Clamp(Vector3.Dot(center-dart.Point,dart.Direction),0,dart.Left);
                if((dart.Point+dart.Direction*t-center).sqrMagnitude<4)return true;
            }
            return false;
        }
        internal void Fire(Creature a,Vector3 direction)
        {
            if(Physics.CheckSphere(a.Eye,.065f,CreatureMotor.Solid,QueryTriggerInteraction.Ignore))return;
            for(int i=0;i<_pool.Length;i++)
            {
                if(_pool[i]==null)
                {
                    var go=new GameObject("Thorn");
                    go.transform.SetParent(a.Colony.World.Root.transform,false);
                    var line=go.AddComponent<LineRenderer>();
                    line.sharedMaterial=a.Colony.World.Profiles[a.Colony.World.ProfileIndex].Biome.Ember;
                    line.positionCount=2;line.startWidth=.18f;line.endWidth=.028f;
                    _pool[i]=new Dart{Trail=line};
                }
                var d=_pool[i];
                if(d.Left>0)continue;
                d.Source=a;d.Direction=direction;d.Point=a.Eye;d.Left=a.D.Attack.Reach+1;
                d.Damage=a.D.Attack.Damage*(1-.3f*a.Wounds.Blind);
                d.Trail.SetPosition(0,d.Point);d.Trail.SetPosition(1,d.Point);
                d.Trail.enabled=true;Active++;
                return;
            }
        }
        internal void Tick(float dt)
        {
            if(Active==0)return;
            foreach(var d in _pool)
            {
                if(d==null || d.Left<=0)continue;
                float length=Mathf.Min(dt*9,d.Left);
                int count=Physics.SphereCastNonAlloc(d.Point,.065f,d.Direction,_hits,length,~0,QueryTriggerInteraction.Ignore);
                Health target=null;
                float best=float.PositiveInfinity;
                for(int i=0;i<count;i++)
                {
                    var hit=_hits[i];
                    if(hit.distance>=best)continue;
                    var h=hit.collider.GetComponentInParent<Health>();
                    if(h && d.Source && h==d.Source.Life)continue;
                    if(!h && (CreatureMotor.Solid & (1<<hit.collider.gameObject.layer))==0)continue;
                    best=hit.distance;target=h;
                }
                if(count==_hits.Length || !d.Source || !d.Source.Colony.Combat || !d.Source.Colony.Eco.Predation)d.Left=0;
                else if(best<=length)
                {
                    d.Left=0;
                    if(target && !target.Dead && !(target==d.Source.Colony.Human && d.Source.Colony.Eco.Observer))
                    {
                        var point=d.Point+d.Direction*best;
                        var result=target.Apply(new DamageInfo(d.Damage,DamageType.Biological,d.Source,d.Source.gameObject,
                            point,d.Direction,-d.Direction,"spindle"));
                        if(!result.Rejected)d.Source.Colony.Eco.Disturb(d.Source.Region,.15f,"thorn",point);
                    }
                }
                else
                {
                    d.Left-=length;
                    d.Point+=d.Direction*length;
                    d.Trail.SetPosition(0,d.Point);d.Trail.SetPosition(1,d.Point-d.Direction*.86f);
                }
                if(d.Left<=0){d.Trail.enabled=false;Active--;}
            }
        }
    }
}
