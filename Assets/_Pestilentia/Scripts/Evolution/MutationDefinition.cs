using UnityEngine;
namespace Pestilentia.Evolution
{
    public enum Trait { Chitin, Muscle, Echo, Repair, Spores, Tolerance, Signature, Strike, Lunge, Snare, Guard }
    public enum Group { Structural, Motor, Sensory, Metabolic, Defensive, Symbiotic }
    public enum Tissue { Shell, Muscle, Filament, Colony, Membrane, Vessel, Marrow }
    public enum Power { None, Dash, Echo, Spores, Strike, Lunge, Snare, Guard }

    [System.Serializable]
    public class Factors
    {
        public float Speed=1,Sprint=1,Jump=1,Acceleration=1,Air=1,Noise=1,Fall=1,Recovery=1;
        public float Kinetic,Impact,Biological,Toxic,Corrosive,Exposure,Health,Capacity,Affinity;
        public void Stack(Factors f)
        {
            Speed*=f.Speed;Sprint*=f.Sprint;Jump*=f.Jump;Acceleration*=f.Acceleration;
            Air*=f.Air;Noise*=f.Noise;Fall*=f.Fall;Recovery*=f.Recovery;
            Kinetic+=f.Kinetic;Impact+=f.Impact;Biological+=f.Biological;Toxic+=f.Toxic;
            Corrosive+=f.Corrosive;Exposure+=f.Exposure;Health+=f.Health;Capacity+=f.Capacity;Affinity+=f.Affinity;
        }
        public static float Limit(float x,float min,float max,float fallback=0)=>float.IsFinite(x)?Mathf.Clamp(x,min,max):fallback;
        public void Bound()
        {
            float Scale(float x)=>Limit(x,.5f,1.65f,1);
            Speed=Scale(Speed);Sprint=Scale(Sprint);Jump=Scale(Jump);Air=Scale(Air);
            Noise=Scale(Noise);Acceleration=Scale(Acceleration);Fall=Scale(Fall);Recovery=Scale(Recovery);
            float Resist(float x)=>Limit(x,-.35f,.65f);
            Kinetic=Resist(Kinetic);Impact=Resist(Impact);Biological=Resist(Biological);Toxic=Resist(Toxic);
            Corrosive=Resist(Corrosive);Exposure=Resist(Exposure);
            Health=Limit(Health,-30,100);Capacity=Limit(Capacity,-30,100);Affinity=Limit(Affinity,0,1);
        }
    }
    [CreateAssetMenu(menuName="Pestilentia/Adaptation")]
    public sealed class MutationDefinition : ScriptableObject
    {
        public Trait Id;
        public Group Category;
        public string Title,Origin,Description,Benefit,Cost;
        public Tissue[] Research={},Samples={};
        public Trait[] Requires={},Excludes={},Synergy={};
        public Group[] Categories={};
        public int Points,Threshold,Observations;
        public Factors Passive=new(),Bonus=new();
        public Power Ability;
        public float Energy,Seconds,Cooldown,Radius,Damage,Travel,SlowSeconds,Protection;
        public int Surface;
    }
}
