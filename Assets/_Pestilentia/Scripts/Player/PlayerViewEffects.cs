using UnityEngine;

namespace Pestilentia.Player
{
    public sealed class PlayerViewEffects : MonoBehaviour
    {
        private float _phase,_compression,_lean,_bob,_clock,_previousY,_stair;
        private bool _supported;
        private PlayerMotor _motor;
        private Transform _aim,_effects;
        private Camera _camera;
        private PlayerMovementProfile _p;

        public void Initialize(PlayerMotor motor,Transform aim,Transform effects,Camera camera,PlayerMovementProfile profile)
        {
            _motor=motor;
            _aim=aim;
            _effects=effects;
            _camera=camera;
            _p=profile;
            _motor.Changed+=OnMotion;
        }

        private void OnDestroy()
        {
            if(_motor) _motor.Changed-=OnMotion;
        }

        private void OnMotion(MovementSample sample)
        {
            if(sample.Kind==MovementEvent.Landed)
                _compression=Mathf.Min(_p.LandingCap,sample.Impact*_p.ImpactScale);
        }

        public void ResetPose()
        {
            _phase=_compression=_lean=_bob=_clock=_stair=0;
            _previousY=transform.position.y;
            _supported=false;
            _camera.fieldOfView=_p.Fov;
            Tick(0);
        }

        public void Tick(float dt,float focusZoom=0)
        {
            _clock+=dt;
            // Soften discrete tread changes without smoothing pitch, jumps or the collider.
            float rise=transform.position.y-_previousY;
            _previousY=transform.position.y;
            if(_supported && _motor.Grounded && Mathf.Abs(rise)>.065f)
                _stair=Mathf.Clamp(_stair-rise,-_p.Step,_p.Step);
            _supported=_motor.Grounded;
            _stair*=Mathf.Exp(-16*dt);
            float blend=1-Mathf.Exp(-14*dt);
            float intensity=_p.ReducedMotion?0:_p.Effects;
            bool running=_motor.IsSprinting;
            float speed=_motor.Grounded?_motor.Speed:0;
            _phase+=speed*dt*Mathf.PI/_p.FootstepDistance;
            float amplitude=_motor.IsCrouching?_p.CrouchBob:running?_p.SprintBob:_p.WalkBob;
            _bob=Mathf.Lerp(_bob,amplitude*Mathf.Clamp01(speed/_p.Crouch),blend);
            _compression*=Mathf.Exp(-10*dt);
            float lateral=Vector3.Dot(_motor.HorizontalVelocity,transform.right);
            _lean=Mathf.Lerp(_lean,-Mathf.Clamp(lateral/_p.Walk,-1,1)*_p.Tilt,blend);
            float eye=Mathf.Lerp(Mathf.Min(_p.Eye,_p.Height-.1f),Mathf.Min(_p.CrouchEye,_p.CrouchHeight-.1f),_motor.Stance);
            _aim.localPosition=Vector3.up*eye;
            float y=_stair*_p.StairSoftening+Mathf.Sin(_phase*2)*_bob-_compression+Mathf.Sin(_clock*1.6f)*_p.Breathing;
            float x=Mathf.Sin(_phase)*_p.SideBob*Mathf.Clamp01(_bob/.02f);
            _effects.localPosition=new Vector3(x,y,0)*intensity;
            _effects.localRotation=Quaternion.Euler(0,0,_lean*intensity);
            float fov=running && _p.ExpandFov && !_p.ReducedMotion?_p.SprintFov:_p.Fov;
            _camera.fieldOfView=Mathf.Lerp(_camera.fieldOfView,fov-focusZoom,1-Mathf.Exp(-_p.FovResponse*dt));
        }
    }
}


