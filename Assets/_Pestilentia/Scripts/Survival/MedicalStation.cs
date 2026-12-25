using UnityEngine;

namespace Pestilentia.Survival
{
    public sealed class MedicalStation : MonoBehaviour,IInteractable
    {
        public bool StressTest;
        public string Prompt(PlayerSurvival user)
        {
            if(!user || !user.Available) return null;
            return StressTest?"[E]  Test seal  /  30 kinetic":user.Vitals.Current<user.Vitals.Maximum?"[E]  Restore health":null;
        }
        public bool Use(PlayerSurvival user)
        {
            if(Prompt(user)==null) return false;
            return StressTest?!user.Vitals.Apply(new DamageInfo(30,DamageType.Kinetic,this,id:name)).Rejected:user.Vitals.Restore();
        }
    }
}
