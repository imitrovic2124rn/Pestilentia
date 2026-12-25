using UnityEngine;

namespace Pestilentia.Player
{
    [CreateAssetMenu(menuName="Pestilentia/Movement profile")]
    public sealed class PlayerMovementProfile : ScriptableObject
    {
        [Header("Capsule and eye heights (metres)")]
        [Range(1.6f,2.3f)] public float Height=1.85f;
        [Range(.2f,.45f)] public float Radius=.35f;
        [Range(1,1.5f)] public float CrouchHeight=1.2f;
        [Range(1.3f,2.1f)] public float Eye=1.68f;
        [Range(.5f,1.3f)] public float CrouchEye=1.04f;
        [Range(1,10)] public float ResizeSpeed=4;
        public bool ToggleCrouch;
        [Header("Movement (m/s and m/s²)")]
        [Range(1,12)] public float Walk=4.8f;
        [Range(2,18)] public float Sprint=8;
        [Range(.5f,6)] public float Crouch=2.5f;
        [Range(5,100)] public float Acceleration=35, Braking=40;
        [Range(0,50),Tooltip("Maximum horizontal velocity change per airborne second.")] public float Air=12;
        [Range(.1f,4)] public float JumpHeight=1.15f;
        [Range(-60,-5)] public float Gravity=-24;
        [Range(0,.3f),Tooltip("Grace after walking off an edge, in seconds.")] public float Coyote=.1f;
        [Range(0,.3f),Tooltip("Accept early jump presses this many seconds before landing.")] public float Buffer=.12f;
        [Range(.01f,.45f)] public float Step=.3f;
        [Range(0,.45f)] public float Snap=.25f;
        [Range(5,75)] public float Slope=48;
        [Range(.4f,3)] public float FootstepDistance=1.65f;
        [Tooltip("Include solid geometry. Exclude Player and trigger volumes.")] public LayerMask Solids;
        [Header("Look and vertical FOV (degrees)")]
        [Range(.01f,.5f),Tooltip("Degrees per mouse delta unit.")] public float Sensitivity=.1f;
        public bool InvertY;
        [Range(0,.08f),Tooltip("Response time in seconds. Zero disables smoothing.")] public float Smoothing;
        [Range(45,89)] public float PitchLimit=87;
        [Range(50,110)] public float Fov=75, SprintFov=80;
        public bool ExpandFov=true;
        [Range(1,30)] public float FovResponse=10;
        [Header("Cosmetic motion (zero disables each effect)")]
        public bool ReducedMotion;
        [Range(0,1)] public float StairSoftening=.75f;
        [Range(0,2)] public float Effects=1;
        [Range(0,.06f)] public float WalkBob=.016f, SprintBob=.024f, CrouchBob=.008f;
        [Range(0,.04f)] public float SideBob=.009f;
        [Range(0,.01f)] public float Breathing;
        [Range(0,3)] public float Tilt=.75f;
        [Range(0,.16f)] public float LandingCap=.07f;
        [Range(0,.02f)] public float ImpactScale=.005f;
        [Range(1,30)] public float FlySpeed=9;
    }
}
