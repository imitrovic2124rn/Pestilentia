using System;
using System.Collections.Generic;
using UnityEngine;

namespace Pestilentia.Player
{
    public enum MovementState { Idle, Walking, Sprinting, Crouching, Jumping, Falling }
    public enum MovementEvent { JumpStarted, Landed, Footstep, SprintStarted, SprintEnded, CrouchEntered, CrouchExited }

    public readonly struct MovementSample
    {
        public readonly MovementEvent Kind;
        public readonly MovementState State;
        public readonly float Speed, Impact;
        public readonly Vector3 Position;
        public readonly Collider Surface;

        public MovementSample(MovementEvent kind,PlayerMotor motor,float impact)
        {
            Kind=kind;
            State=motor.State;
            Speed=motor.Speed;
            Impact=impact;
            Position=motor.transform.position;
            Surface=motor.Surface;
        }
    }

    [RequireComponent(typeof(CharacterController))]
    public sealed class PlayerMotor : MonoBehaviour
    {
        public event Action<MovementSample> Changed;
        public MovementState State { get; private set; }
        public Vector3 HorizontalVelocity { get; private set; }
        public float Speed => HorizontalVelocity.magnitude;
        public float VerticalVelocity { get; private set; }
        public bool Grounded { get; private set; }
        public bool IsSprinting => State==MovementState.Sprinting;
        public bool IsCrouching { get; private set; }
        public float GroundAngle { get; private set; }
        public Collider Surface { get; private set; }
        private Vector3 _burst;
        private float _remaining,_seconds,_rate;
        public bool Dashing=>_remaining>0 && _seconds>0;
        internal void Dash(Vector3 direction,float speed,float seconds,float distance)
        {
            _burst=Vector3.ProjectOnPlane(direction,Vector3.up).normalized;
            _rate=Mathf.Clamp(speed,1,30);_seconds=Mathf.Clamp(seconds,0,.6f);
            _remaining=Mathf.Clamp(distance,0,6);
        }
        internal void StopDash()=>_remaining=_seconds=0;
        public float SprintScale {get;internal set;}=1;
        public float Intensity => Mathf.Clamp01(Speed/(_p.Sprint*Factors.Speed));
        public float Stance => Mathf.InverseLerp(_p.Height,_p.CrouchHeight,_body.height);
        public MovementModifier Factors { get; private set; } = new MovementModifier(speed:1);
        private readonly Dictionary<object,MovementModifier> _modifiers=new Dictionary<object,MovementModifier>();
        private CharacterController _body;
        private PlayerMovementProfile _p;
        private Vector3 _drive;
        private float _grace, _buffer, _stride;
        private bool _jumped;

        public void SetModifier(object source,MovementModifier? value)
        {
            if(value.HasValue) _modifiers[source]=value.Value;
            else _modifiers.Remove(source);
            Factors=new MovementModifier(speed:1);
            foreach(var factor in _modifiers.Values) Factors*=factor;
        }

        public void Configure(PlayerMovementProfile profile)
        {
            _p=profile;
            _body=GetComponent<CharacterController>();
            _body.radius=_p.Radius;
            _body.slopeLimit=_p.Slope;
            _body.minMoveDistance=0;
            _body.skinWidth=.025f;
        }

        private void Resize(float height)
        {
            _body.height=height;
            _body.center=Vector3.up*(height*.5f);
        }

        public void Place(Transform point)
        {
            _body.enabled=false;
            transform.SetPositionAndRotation(point.position,Quaternion.Euler(0,point.eulerAngles.y,0));
            Resize(_p.Height);
            _body.enabled=true;
            _drive=HorizontalVelocity=Vector3.zero;
            _grace=_buffer=-1;
            VerticalVelocity=_stride=0;
            _jumped=IsCrouching=false;
            Surface=null;
            GroundAngle=0;
            Grounded=Probe(.12f,out _);
            State=Grounded ? MovementState.Idle : MovementState.Falling;
        }

        private bool Probe(float reach,out float gap)
        {
            float radius=_body.radius-.02f;
            float lift=_body.radius+.12f;
            gap=0;
            if(!Physics.SphereCast(transform.position+Vector3.up*lift,radius,Vector3.down,out var hit,
                lift-radius+reach,_p.Solids,QueryTriggerInteraction.Ignore)) return false;
            float angle=Vector3.Angle(hit.normal,Vector3.up);
            if(angle>_p.Slope+.1f)
            {
                // A sphere touching a stair lip reports a diagonal normal. Verify the actual tread below the contact.
                Vector3 toward=hit.point-transform.position;
                toward.y=0;
                Vector3 start=hit.point+toward.normalized*.015f+Vector3.up*.08f;
                if(!Physics.Raycast(start,Vector3.down,out var tread,.1f,_p.Solids,QueryTriggerInteraction.Ignore)
                    || tread.point.y-transform.position.y>_p.Step || Vector3.Angle(tread.normal,Vector3.up)>_p.Slope)
                    return false;
                angle=Vector3.Angle(tread.normal,Vector3.up);
            }
            gap=Mathf.Max(0,hit.distance-lift+radius);
            GroundAngle=angle;
            Surface=hit.collider;
            return true;
        }

        private void StanceStep(bool crouch,float dt)
        {
            if(!crouch && _body.height<_p.Height)
            {
                Vector3 top=transform.position+Vector3.up*(_body.height-_body.radius);
                crouch=Physics.CheckCapsule(top,transform.position+Vector3.up*(_p.Height-_body.radius),
                    _body.radius,_p.Solids,QueryTriggerInteraction.Ignore);
            }
            float height=Mathf.MoveTowards(_body.height,crouch?_p.CrouchHeight:_p.Height,_p.ResizeSpeed*dt);
            if(height!=_body.height) Resize(height);
            IsCrouching=crouch || height<_p.Height;
        }

        public void Tick(Vector2 input,bool sprint,bool crouch,bool jump,float dt)
        {
            if(dt<=0) return;
            // Bound collision travel at low frame rates and accelerated time scales.
            int count=Mathf.CeilToInt(dt*90);
            for(int i=0;i<count;i++) Step(input,sprint,crouch,jump && i==0,dt/count);
        }

        private void Step(Vector2 input,bool sprint,bool crouch,bool jump,float dt)
        {
            bool wasLow=IsCrouching, wasFast=IsSprinting, wasGrounded=Grounded;
            StanceStep(crouch,dt);
            if(jump) _buffer=_p.Buffer;
            bool supported=VerticalVelocity<=0 && !_jumped && Probe(.055f,out _);
            if(supported) _grace=_p.Coyote;
            bool takeoff=_buffer>=0 && _grace>=0 && !_jumped;
            float gravity=_p.Gravity*Factors.Gravity;
            if(takeoff)
            {
                _buffer=_grace=-1;
                _jumped=true;
                VerticalVelocity=Mathf.Sqrt(-2*gravity*_p.JumpHeight*Factors.Jump);
            }
            _buffer-=dt;
            _grace-=dt;
            bool fast=sprint && !IsCrouching;
            float limit=(IsCrouching?_p.Crouch:fast?_p.Sprint*SprintScale:_p.Walk)*Factors.Speed;
            var axis=Vector2.ClampMagnitude(input,1);
            Vector3 target=transform.rotation*new Vector3(axis.x,0,axis.y)*limit;
            float acceleration=supported ? (axis==Vector2.zero?_p.Braking:_p.Acceleration*Factors.Acceleration) : _p.Air*Factors.Air;
            if(supported || axis!=Vector2.zero) _drive=Vector3.MoveTowards(_drive,target,acceleration*dt);
            var before=transform.position;
            float fall=VerticalVelocity+gravity*dt;
            float rise=(VerticalVelocity+fall)*.5f*dt;
            float offset=supported && !takeoff ? _p.Step:0;
            if(_body.stepOffset!=offset) _body.stepOffset=offset;
            var step=_drive*dt;
            bool bursting=Dashing;
            if(bursting)
            {
                float travel=Mathf.Min(_remaining,_rate*Mathf.Min(dt,_seconds));
                step=_burst*travel;
                _remaining-=travel;_seconds-=dt;
            }
            var flags=_body.Move(step+Vector3.up*rise);
            if(bursting && (flags & CollisionFlags.Sides)!=0) StopDash();
            if((flags & CollisionFlags.Above)!=0 && fall>0) fall=0;
            float reach=wasGrounded && !_jumped ? _p.Snap:.045f;
            float gap=0;
            Grounded=fall<=0 && Probe(reach,out gap);
            if(Grounded)
            {
                if(gap>.005f) _body.Move(Vector3.down*(gap+.01f));
                _jumped=false;
                _grace=_p.Coyote;
            }
            VerticalVelocity=Grounded ? 0:fall;
            var delta=transform.position-before;
            delta.y=0;
            HorizontalVelocity=delta/dt;
            if(!bursting && (flags & CollisionFlags.Sides)!=0 && !Grounded && Speed<_drive.magnitude)
                _drive=HorizontalVelocity;
            State=!Grounded ? (fall>0?MovementState.Jumping:MovementState.Falling)
                : IsCrouching?MovementState.Crouching:Speed<.05f?MovementState.Idle
                : fast && axis!=Vector2.zero?MovementState.Sprinting:MovementState.Walking;
            if(takeoff) Emit(MovementEvent.JumpStarted);
            if(!Grounded) { Surface=null; GroundAngle=0; }
            if(!wasGrounded && Grounded) Emit(MovementEvent.Landed,Mathf.Max(0,-fall)*Factors.Impact);
            if(wasLow!=IsCrouching) Emit(IsCrouching?MovementEvent.CrouchEntered:MovementEvent.CrouchExited);
            if(wasFast!=IsSprinting) Emit(IsSprinting?MovementEvent.SprintStarted:MovementEvent.SprintEnded);
            if(Grounded && wasGrounded && Speed>.05f)
            {
                _stride+=delta.magnitude;
                if(_stride>=_p.FootstepDistance)
                {
                    _stride-=_p.FootstepDistance;
                    Emit(MovementEvent.Footstep);
                }
            }
        }

        private void Emit(MovementEvent kind,float impact=0) => Changed?.Invoke(new MovementSample(kind,this,impact));
    }
}
