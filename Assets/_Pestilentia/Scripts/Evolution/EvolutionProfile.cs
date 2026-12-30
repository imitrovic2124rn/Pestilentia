using UnityEngine;
using Pestilentia.Procedural;
namespace Pestilentia.Evolution
{
    public sealed class EvolutionProfile : ScriptableObject
    {
        public MutationDefinition[] Traits;
        public BiologicalSample[] Samples;
        public BiomeDefinition Palette;
        [Header("VF-4 optics")]
        [Range(3,16)] public float AcquireDegrees=10;
        [Range(12,38)] public float RetainDegrees=23;
        [Range(0,1)] public float SwitchMargin=.38f;
        [Min(0)] public float GraceSeconds=.8f;
        [Min(.1f)] public float DecaySeconds=1.25f;
        public float[] SurveySeconds={1.4f,2.3f,2.4f,1.6f,2.35f,1.45f,1.8f,2.5f,2.7f,2.15f,2.35f,1.95f,2.6f};
        [Header("VF-4 equipment")]
        [Min(.12f)] public float DrawSeconds=.52f,StowSeconds=.44f;
        public Vector3 ProbeRest=new(-.184f,-.216f,.39f),ProbeHidden=new(-.24f,-.63f,.21f);
        public Vector3 ProbeTilt=new(23,-32,44);
        public AnimationCurve ProbeCurve=AnimationCurve.EaseInOut(0,0,1,1);
        public float Range=12,LivingSeconds=2.5f,FormationSeconds=2,Capacity=100;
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
