using UnityEngine;
using Pestilentia.Survival;
using Pestilentia.Procedural;

namespace Pestilentia.Ecology
{
    public enum Species { Skitter, Hollowstalker, Carapace, VeilDrifter, CeilingLurker, Bloodweaver, RiftHound, MimicBloom, PaleWanderer, Spindlemaw, Ripperback, SiphonWraith, BroodSentinel, Human }
    public enum Relation { Ignore, Watch, Danger, Prey, Intruder }
    public enum Act { Rest, Wander, Explore, Feed, Investigate, Observe, Shelter, Flee, Patrol, Stalk, Pursue, Attack, Retreat, Search, Warn, Charge, Return, Dead }
    [System.Serializable]
    public struct Strike
    {
        public float Damage,Reach,Arc,Prepare,Active,Recovery,Cooldown;
        public DamageType Type;
    }
    [CreateAssetMenu(menuName="Pestilentia/Creature")]
    public sealed class CreatureDefinition : ScriptableObject
    {
        public Species Kind;
        public string Title,Ecology;
        public HabitatCover[] Habitats;
        public Relation[] Relations;
        public Resistance[] Armor;
        public float Vitality=25,Radius=.26f,Height=.38f,Walk=1.8f,Run=5,Turn=440,Acceleration=18,Altitude;
        public float Sight=10,Fov=155,Hearing=18,Near=1.7f,Memory=4;
        public float Aggression=.04f,Curiosity=.7f,Sensitivity=1,HungerRate=.013f,FatigueRate=.017f;
        public float Interval=.22f,Commit=.8f,Inertia=.09f,Stride=.54f,Stalking=1.2f;
        public float Territory,Warning=7,Defense=5,Leash=9;
        public bool Grazer=true,Predator;
        public Strike Attack;
        public float Shell=.65f,Limbs=.8f,Senses=1.25f,BreakAt=48,CallRange=10;
        public Color Pigment=Color.white;
        public string Study;
        public float Multiplier(Organ organ,bool broken=false)=>organ switch
        {
            Organ.Plate=>broken?1.12f:Shell,Organ.Support=>Limbs,Organ.Sensor=>Senses,_=>1
        };
        public AudioClip Step,Alert,Hurt,Bite,Death,Meal;
    }
}
