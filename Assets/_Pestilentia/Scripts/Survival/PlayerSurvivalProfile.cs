using UnityEngine;

namespace Pestilentia.Survival
{
    [CreateAssetMenu(menuName="Pestilentia/Survival profile")]
    public sealed class PlayerSurvivalProfile : ScriptableObject
    {
        [Min(1)] public float MaxHealth=100,StartHealth=100,MaxSuit=100;
        [Min(0)] public float StartSuit=100,RegenPerSecond,StartExposure;
        [Range(1,100)] public float MaxExposure=100;
        public Vector3 Thresholds=new(25,50,75);
        [Range(0,1)] public float ExposureResistance,Seal=.6f;
        [Min(.01f)] public float Wear=1.5f;
        public Resistance[] Protection={
            new(DamageType.Kinetic,.2f),new(DamageType.Biological,.25f),new(DamageType.Corrosive,.4f),
            new(DamageType.Toxic,.5f),new(DamageType.Thermal,.3f)};
        [Min(0)] public float SafeImpact=11,DamagePerSpeed=7,MaxFallDamage=120;
        [Range(0,1)] public float FallResistance;
        public bool RestoreAmmo=true;
        public AudioClip Damage,SuitDamage,CriticalHealth,CriticalSuit,Healing,Collection,Exposure,Door,Terminal,Death;
    }
}
