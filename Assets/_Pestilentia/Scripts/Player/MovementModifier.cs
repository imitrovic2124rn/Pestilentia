using UnityEngine;

namespace Pestilentia.Player
{
    // Independent factors compose without editing either the asset or live tuning.
    public readonly struct MovementModifier
    {
        public readonly float Speed, Jump, Gravity, Air, Acceleration, Impact;
        public MovementModifier(float speed=1,float jump=1,float gravity=1,float air=1,float acceleration=1,float impact=1)
        {
            Speed=Mathf.Max(.01f,speed);
            Jump=Mathf.Max(.01f,jump);
            Gravity=Mathf.Max(.01f,gravity);
            Air=Mathf.Max(0,air);
            Acceleration=Mathf.Max(.01f,acceleration);
            Impact=Mathf.Max(0,impact);
        }
        public static MovementModifier operator *(MovementModifier a,MovementModifier b) =>
            new MovementModifier(a.Speed*b.Speed,a.Jump*b.Jump,a.Gravity*b.Gravity,a.Air*b.Air,
                a.Acceleration*b.Acceleration,a.Impact*b.Impact);
    }
}
