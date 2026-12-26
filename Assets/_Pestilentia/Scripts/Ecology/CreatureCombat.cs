using UnityEngine;
using Pestilentia.Survival;

namespace Pestilentia.Ecology
{
    public enum StrikeStage { Ready, Windup, Active, Recover }
    public sealed class CreatureCombat
    {
        public StrikeStage Stage {get;private set;}
        public float Cooldown {get;private set;}
        public bool Locked=>Stage!=StrikeStage.Ready;
        private Health _victim;
        private Vector3 _line;
        private float _time;
        private bool _spent;
        public void Cancel()
        {
            Stage=StrikeStage.Ready;_victim=null;
        }
        public void Tick(Creature a,float dt)
        {
            var m=a.Mind;var s=a.D.Attack;
            if(Time.timeScale<=0 || a.Paused) return;
            Cooldown=Mathf.Max(0,Cooldown-dt);
            if((a.D.Predator && !a.Colony.Eco.Predation) || a.Life.Dead || !a.Colony.Combat || (_victim && _victim==a.Colony.Human && a.Colony.World.Player.Flying) || m.Current is Act.Retreat or Act.Return ||
                Locked && (!_victim || !_victim.isActiveAndEnabled || _victim.Dead || a.Flinch>0))
            {if(Locked) a.Motor.Stop();Cancel();return;}
            if(!Locked)
            {
                if(m.Current is not (Act.Attack or Act.Charge) || !m.Visible || m.Visible.Dead ||
                    Cooldown>0 || s.Damage<=0 || m.Relation is not (Relation.Prey or Relation.Intruder)) return;
                var delta=m.Known-a.At;delta.y=0;
                a.Motor.Face(delta,dt);
                if(Vector3.Angle(a.transform.forward,delta)>s.Arc*.5f) return;
                _victim=m.Visible;_line=a.transform.forward;_spent=false;
                Stage=StrikeStage.Windup;_time=s.Prepare;Cooldown=s.Cooldown;
                a.Motor.Stop();a.Play(a.D.Alert,"Alert");return;
            }
            _time-=dt;
            if(_time<=0)
            {
                if(Stage==StrikeStage.Recover){if(Locked) a.Motor.Stop();Cancel();return;}
                if(Stage==StrikeStage.Windup)
                {
                    Stage=StrikeStage.Active;_time=s.Active;
                    a.Play(a.D.Bite,"Attack");a.Colony.Noise(a.At,.68f,a);
                    a.Motor.Aim(a.At+_line*(a.D.Run*s.Active),true);
                }
                else {Stage=StrikeStage.Recover;_time=s.Recovery;a.Motor.Stop();}
            }
            if(Stage!=StrikeStage.Active || _spent) return;
            var offset=_victim.transform.position-a.At;
            var target=_victim.TryGetComponent<Creature>(out var other)?other.Eye:_victim.transform.position+Vector3.up*.88f;
            if(offset.magnitude>s.Reach || !CreatureSenses.Clear(a.Eye,target) ||
                Vector3.Angle(_line,new Vector3(offset.x,0,offset.z))>s.Arc*.5f) return;
            _spent=true;
            var hit=_victim.Apply(new DamageInfo(s.Damage,s.Type,a,a.gameObject,target,_line,-_line,"strike"));
            if(!hit.Rejected) a.Colony.Eco.Disturb(a.Region,.15f,"combat",a.At);
            a.Motor.Stop();
        }
    }
}
