using UnityEngine;
using Pestilentia.Procedural;
using System.Collections.Generic;

namespace Pestilentia.Ecology
{
    public sealed class CreatureMotor
    {
        internal const int Solid=(1<<9)|(1<<12)|1;
        public readonly List<Vector3> Path=new();
        public Vector3 Goal;
        public string Status="settled";
        public float Speed;
        public RegionNode Room;
        private readonly Creature _a;
        private float _blocked,_next,_turn;
        private int _destination=-1;
        public CreatureMotor(Creature a,RegionNode room){_a=a;Room=room;Goal=a.At;}
        public static bool Fit(CreatureDefinition d,Vector3 at,out Vector3 point)
        {
            point=at;
            bool attached=d.Kind==Species.CeilingLurker &&
                Physics.Raycast(at+Vector3.up*.3f,Vector3.up,out var roof,.7f,Solid,QueryTriggerInteraction.Ignore)
                && roof.normal.y<-.8f && roof.distance>.54f;
            if(d.Altitude==0 && !attached)
            {
                if(!Physics.Raycast(at+Vector3.up*.42f,Vector3.down,out var hit,.95f,Solid,QueryTriggerInteraction.Ignore)
                    || hit.normal.y<.8f) return false;
                point=hit.point;
            }
            float r=Mathf.Min(d.Radius,d.Height*.48f);
            if(Physics.CheckCapsule(point+Vector3.up*(r+.055f),point+Vector3.up*(d.Height-r+.055f),
                r,Solid,QueryTriggerInteraction.Ignore)) return false;
            return !Physics.CheckSphere(point+Vector3.up*(d.Radius+.08f),d.Radius,Solid,QueryTriggerInteraction.Ignore);
        }
        public void Stop()
        {
            _a.ProgressTime=_a.Colony.Eco.Clock.Now+2;_a.ProgressPoint=_a.At;
            Status="settled";Path.Clear(); Goal=_a.At; Speed=0;_destination=-1;
        }
        public void Travel(Link l)
        {
            if(l.Closed || l.Width<2*_a.D.Radius+.2f || Path.Count>0) return;
            bool forward=l.A==Room.Id;
            _destination=forward?l.B:l.A;
            if(_destination==0){_destination=-1;return;}
            for(int j=0;j<l.Path.Length;j++) Path.Add(l.Path[forward?j:l.Path.Length-1-j]+Vector3.up*(_a.D.Altitude>0?1.1f:0));
            Goal=Path[^1];
        }
        public void Aim(Vector3 p,bool force=false)
        {
            if(!force && _a.Colony.Eco.Clock.Now<_next) return;
            _next=_a.Colony.Eco.Clock.Now+.38f;
            if(_a.D.Altitude>0)
            {
                var v=p-Room.Center;
                p=Room.Center+new Vector3(Mathf.Clamp(v.x,-Room.X*.74f,Room.X*.74f),
                    Mathf.Clamp(v.y,1.1f,3.35f),Mathf.Clamp(v.z,-Room.Z*.74f,Room.Z*.74f));
            }
            if(!force && Path.Count==1 && _destination<0 && (Goal-p).sqrMagnitude<.0025f)return;
            Goal=p;
            Path.Clear();Path.Add(p);_destination=-1;
        }
        public void Face(Vector3 v,float dt)
        {
            v.y=0;
            if(v.sqrMagnitude>.001f) _a.transform.rotation=Quaternion.RotateTowards(_a.transform.rotation,
                Quaternion.LookRotation(v),dt*_a.D.Turn);
        }
        public void Move(float dt,float speed)
        {
            // Keep sweep samples shorter than the smallest body radius even on long frames.
            int count=Mathf.Clamp(Mathf.CeilToInt(speed*dt/.13f),1,20);
            for(int i=0;i<count;i++) Advance(dt/count,speed);
        }
        private void Advance(float dt,float speed)
        {
            var d=_a.D;
            bool flying=d.Altitude>0;
            if(Path.Count==0){Speed=0;return;}
            Vector3 delta=Path[0]-_a.At;
            if(!flying) delta.y=0;
            if(delta.magnitude<.22f)
            {
                Path.RemoveAt(0);
                if(Path.Count==0)
                {
                    if(_destination>=0) Room=_a.Colony.World.Graph.Nodes[_destination];
                    Stop(); Status="arrived";
                }
                return;
            }
            Speed=Mathf.MoveTowards(Speed,Mathf.Min(speed,delta.magnitude*6),dt*d.Acceleration);
            var dir=delta.normalized;
            float step=Mathf.Min(Speed*dt,.14f);
            if(!flying)
            {
                Face(delta,dt);
                step*=Mathf.Clamp01(Vector3.Dot(_a.transform.forward,delta.normalized)+.15f);
                if(step<.00001f) return;
            }
            Vector3 next=default;
            bool valid=false;
            for(int i=0;i<5;i++)
            {
                var move=Quaternion.Euler(0,i switch {0=>0,1=>_turn,2=>-_turn,3=>85, _=>-85},0)*dir;
                if(i==0) _turn=_a.Id%2==0?49:-49;
                if(flying && i>=3) move=(new Vector3(dir.x,i==3?-.8f:.8f,dir.z)).normalized;
                var p=_a.At+move*step;
                if(flying && _destination<0 && (p.y<Room.Center.y+.9f || p.y>Room.Center.y+3.6f || !Room.Bounds.Contains(p))) continue;
                if(!Fit(d,p,out next)) continue;
                if(_a.Strike.Stage==StrikeStage.Active && i>0) break;
                if(_a.Colony.World.Graph.Nodes[0].Bounds.Contains(next+Vector3.up*.15f)) continue;
                if(_a.Colony.Blocked(_a,next)) continue;
                valid=true;break;
            }
            var rest=Path[0]-next;
            if(!flying) rest.y=0;
            float remaining=rest.magnitude;
            if(valid)
            {
                if(flying) Face(next-_a.At,dt);
                _a.transform.position=next;
                Status="moving";
                if(!Room.Bounds.Contains(next+Vector3.up*.1f))
                    foreach(var n in _a.Colony.World.Graph.Nodes)
                        if(n.Bounds.Contains(next+Vector3.up*.1f)){Room=n;break;}
            }
            if(!valid || remaining>=delta.magnitude-step*.06f) _blocked+=dt;
            else _blocked=0;
            if(_blocked>1.1f || _a.Colony.Eco.Clock.Now>_a.ProgressTime && (_a.ProgressPoint-_a.At).sqrMagnitude<.08f)
            {
                Stop(); _blocked=0; Status="blocked / retry";
                _a.Mind.Retry=1.6f;
                _a.Mind.Event=Status;
            }
            if(_a.Colony.Eco.Clock.Now>_a.ProgressTime)
            {
                _a.ProgressPoint=_a.At;_a.ProgressTime=_a.Colony.Eco.Clock.Now+2;
            }
        }
    }
}
