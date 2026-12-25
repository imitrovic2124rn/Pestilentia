using UnityEngine;

namespace Pestilentia.Player
{
    public sealed class PlayerLook : MonoBehaviour
    {
        public Transform Aim { get; private set; }
        private float _pitch;
        private Vector2 _pending;

        public void Initialize(Transform aim,float pitch)
        {
            Aim=aim;
            _pitch=Mathf.DeltaAngle(0,pitch);
            _pending=Vector2.zero;
            Aim.localRotation=Quaternion.Euler(_pitch,0,0);
        }

        public void Clear() => _pending=Vector2.zero;

        public void Turn(Vector2 delta,PlayerMovementProfile p,float dt)
        {
            // Mouse delta is displacement, not a rate. Smooth only the unapplied remainder.
            _pending+=delta*p.Sensitivity;
            Vector2 turn=_pending*(p.Smoothing<=0?1:1-Mathf.Exp(-dt/p.Smoothing));
            _pending-=turn;
            transform.Rotate(0,turn.x,0);
            _pitch=Mathf.Clamp(_pitch+turn.y*(p.InvertY?1:-1),-p.PitchLimit,p.PitchLimit);
            Aim.localRotation=Quaternion.Euler(_pitch,0,0);
        }
    }
}
