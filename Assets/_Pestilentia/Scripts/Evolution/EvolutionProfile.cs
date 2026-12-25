using UnityEngine;
using Pestilentia.Procedural;
namespace Pestilentia.Evolution
{
    public sealed class EvolutionProfile : ScriptableObject
    {
        public MutationDefinition[] Traits;
        public BiologicalSample[] Samples;
        public BiomeDefinition Palette;
        public float Range=8,LivingSeconds=2.5f,FormationSeconds=2,Capacity=100;
        public int[] Thresholds={0,15,35,60,85};
        public string[] Stages={"Human","Adaptive","Hybrid","Symbiotic","Assimilated"};
        public Tissue[] Species={Tissue.Filament,Tissue.Muscle,Tissue.Shell,Tissue.Membrane};
        public int Slots=2;
        public float DashSpeed=19,DashDistance=3.6f,SprintDrain=2,HealRate=1.5f,HealDelay=6,HealCost=2,Yield=25;
        public bool GroundDash=true,AirDash=true,Directional=true;
        public float[] Fear={1,.36f,0,.14f},Recognition={.42f,.32f,.56f,.36f};
        public int Stage(int value)
        {
            for(int i=Thresholds.Length-1;i>0;i--) if(value>=Thresholds[i]) return i;
            return 0;
        }
    }
}