using UnityEngine;
using System;

namespace Pestilentia.Ecology
{
    public enum FoodKind { Veil, Crown, Elevated, Carrion, Detritus }
    public enum Trial { Baseline, PredatorRemoval, Scarcity, Disturbance, Pressure }
    [Serializable]
    public class Diet
    {
        public Species Species;
        public int Initial;
        public float Demand,Mass,Fertility,Spread,Competition;
        public float[] Nutrition;
        public float Value(FoodKind food)=>Nutrition[(int)food];
        public Diet(Species species,int initial,float demand,float mass,float fertility,float spread,float competition,params float[] values)
        {
            Species=species;Initial=initial;Demand=demand;Mass=mass;Fertility=fertility;
            Spread=spread;Competition=competition;Nutrition=values;
        }
    }
    [CreateAssetMenu(menuName="Pestilentia/Ecosystem")]
    public sealed class EcosystemProfile : ScriptableObject
    {
        [Min(1)] public int Limit=64,CorpseLimit=18;
        public float Needs=.5f,Renew=2,Survey=5,Census=10,Dispersal=12,Breeding=15;
        public float Regrowth=.013f,Capacity=1,Metabolism=.65f,Grace=100,StarveDamage=1.2f;
        public float Maturity=100,Cooldown=135,Decay=85,Recycle=.35f,Calming=.024f;
        public float MoveChance=.65f,MoveThreshold=.45f,MoveCooldown=65,Near=35,HuntThreshold=.37f;
        public float[] PreyPriority={5,0,0,0,0};
        public Diet[] Web={
            new(Species.Skitter,8,.8f,.72f,.72f,0,.32f,1,.85f,0,1.25f,1.4f),
            new(Species.Hollowstalker,2,1.5f,2,.24f,0,.72f,0,0,0,1,0),
            new(Species.Carapace,2,2.1f,3,.32f,0,.96f,.54f,.73f,0,0,0),
            new(Species.VeilDrifter,4,.75f,.5f,.5f,.14f,.16f,0,0,1,0,0)
        };
        public Diet For(Species s)=>Array.Find(Web,x=>x.Species==s);
    }
    public sealed class EcologyClock
    {
        public const float Step=.05f;
        public int Steps {get;internal set;}
        public float Now=>Steps*Step;
        public float Speed=1;
        public bool Paused;
        private double _pending;
        public void Advance(float dt,Action tick)
        {
            if(Paused || !float.IsFinite(dt) || dt<=0) return;
            _pending=Math.Min(2,_pending+dt*Mathf.Clamp(Speed,.25f,16));
            for(int i=0;i<12 && _pending>=.05;i++){_pending-=.05;One(tick);}
        }
        public void One(Action tick){Steps++;tick();}
        public bool Due(float seconds)=>Steps%Mathf.Max(1,Mathf.RoundToInt(seconds/Step))==0;
    }
}