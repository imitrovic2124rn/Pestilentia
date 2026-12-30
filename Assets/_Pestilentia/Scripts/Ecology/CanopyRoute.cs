using UnityEngine;
using Pestilentia.Procedural;
using Pestilentia.Survival;

namespace Pestilentia.Ecology
{
    // Two locally probed grip points and a reversible descent along one clear strand.
    internal sealed class CanopyRoute
    {
        private readonly Creature _a;
        private Vector3 _other,_perch,_land;
        private float _wait,_rest;
        private bool _descending,_returning;
        internal static bool Anchor(Vector3 ground,out Vector3 foot)
        {
            foot=ground;
            if(!Physics.Raycast(ground+Vector3.up*.6f,Vector3.up,out var roof,14,CreatureMotor.Solid,QueryTriggerInteraction.Ignore)
                || roof.normal.y>-.8f || roof.distance<3)return false;
            foot=roof.point-Vector3.up*.93f;
            return !Physics.CheckSphere(foot+Vector3.up*.32f,.48f,CreatureMotor.Solid,QueryTriggerInteraction.Ignore);
        }
        internal CanopyRoute(Creature a)
        {
            _a=a;Reset();
        }
        internal void Reset()
        {
            _other=_perch=_a.Home;
            for(int i=0;i<8;i++)
            {
                var ground=_a.Home+Quaternion.Euler(0,45*i,0)*Vector3.forward*1.6f;
                ground.y=_a.Motor.Room.Center.y;
                if(!Anchor(ground,out var pt) || Mathf.Abs(pt.y-_perch.y)>.45f || !Free(_perch,pt))continue;
                _other=pt;break;
            }
            _returning=Vector3.Distance(_a.At,_perch)>.05f;
        }
        private static bool Free(Vector3 from,Vector3 to)
        {
            var d=to-from;
            return d.sqrMagnitude<.00001f || !Physics.SphereCast(from+Vector3.up*.33f,.31f,d.normalized,out _,d.magnitude,CreatureMotor.Solid,QueryTriggerInteraction.Ignore);
        }
        private bool Go(Vector3 to,float dt,float speed)
        {
            var at=_a.At;
            var p=Vector3.MoveTowards(at,to,dt*speed*(1-.45f*_a.Wounds.Limp));
            if(!Free(at,p))return false;
            _a.transform.position=p;
            _a.Motor.Speed=Vector3.Distance(p,at)/Mathf.Max(.001f,dt);
            return (p-to).sqrMagnitude<.0001f;
        }
        internal void Tick(float dt)
        {
            var a=_a;var m=a.Mind;
            _rest=Mathf.Max(0,_rest-dt);
            a.Motor.Speed=0;
            if(_returning)
            {
                m.Current=Act.Return;
                if(Go(_perch,dt,a.D.Walk)){_returning=false;_rest=a.D.Attack.Cooldown;}
                return;
            }
            if(_descending)
            {
                if(a.Flinch>0 || !a.Colony.Combat || !a.Colony.Eco.Predation || m.Fear>.76f || !Free(a.At,_land))
                {_returning=true;_descending=false;return;}
                m.Current=Act.Attack;
                if(!Go(_land,dt,a.D.Run))return;
                _descending=false;_returning=true;
                var target=m.Visible;
                if(target && !target.Dead && Vector3.Distance(a.At,target.transform.position)<a.D.Attack.Reach &&
                    CreatureSenses.Clear(a.Eye,target.transform.position+Vector3.up*.25f))
                {
                    target.Apply(new DamageInfo(a.D.Attack.Damage,DamageType.Biological,a,a.gameObject,_land,Vector3.down,Vector3.up,"drop"));
                    a.Play(a.D.Bite,"Attack");
                }
                return;
            }
            if(a.Flinch>0 || m.Fear>.66f)
            {
                _wait=0;_returning=true;
                (_perch,_other)=(_other,_perch);a.Home=_perch;return;
            }
            if(!a.Colony.Combat || !a.Colony.Eco.Predation || _rest>0 || !m.Visible || m.Relation!=Relation.Prey)
            {_wait=0;m.Current=Act.Rest;return;}
            var diff=m.Known-a.At;diff.y=0;
            a.Motor.Face(diff,dt);
            if(diff.magnitude>2.6f || !CreatureMotor.Fit(a.D,m.Known,out var floor) || !Free(a.At,floor))
            {m.Current=Act.Observe;_wait=0;return;}
            if(_wait==0)a.Play(a.D.Alert,"Alert");
            m.Current=Act.Warn;
            if((_wait+=dt)<a.D.Attack.Prepare)return;
            _land=floor;_wait=0;_descending=true;
        }
    }
}
