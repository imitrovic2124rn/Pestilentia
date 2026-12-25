using UnityEngine;

namespace Pestilentia.Survival
{
    public enum DamageType { Kinetic, Impact, Biological, Corrosive, Thermal, Toxic, Environmental }
    public interface IDamageable { DamageResult Apply(in DamageInfo hit); }

    [System.Serializable]
    public struct Resistance
    {
        public DamageType Type;
        [Range(0,1)] public float Fraction;
        public Resistance(DamageType type,float fraction) { Type=type; Fraction=fraction; }
        public static float For(Resistance[] list,DamageType type)
        {
            foreach(var r in list) if(r.Type==type && float.IsFinite(r.Fraction)) return Mathf.Clamp01(r.Fraction);
            return 0;
        }
    }

    public readonly struct DamageInfo
    {
        public readonly float Amount;
        public readonly DamageType Type;
        public readonly Object Source;
        public readonly GameObject Instigator;
        public readonly Vector3 Point,Direction,Normal;
        public readonly string Id;
        public readonly bool BypassSuit;
        public DamageInfo(float amount,DamageType type,Object source=null,GameObject instigator=null,
            Vector3 point=default,Vector3 direction=default,Vector3 normal=default,string id=null,bool bypassSuit=false)
        {
            Amount=amount; Type=type; Source=source; Instigator=instigator;
            Point=point; Direction=direction; Normal=normal; Id=id; BypassSuit=bypassSuit;
        }
    }

    public readonly struct DamageResult
    {
        public readonly float Requested,Applied,Prevented,Remaining,Absorbed;
        public readonly bool Killed,Rejected;
        public DamageResult(float requested,float remaining,float applied=0,float absorbed=0)
        {
            Requested=requested; Remaining=remaining; Applied=applied; Absorbed=absorbed;
            Prevented=Mathf.Max(0,requested-applied);
            Killed=remaining==0 && applied>0;
            Rejected=applied<=0 && absorbed<=0;
        }
    }
}
