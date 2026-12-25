using Pestilentia.Survival;
using UnityEngine;

namespace Pestilentia.Procedural
{
    public sealed class RegionExit : MonoBehaviour,IInteractable
    {
        internal WorldGenerationCoordinator World;
        public string Prompt(PlayerSurvival user)=>user && user.Available?"[E]  Survey lower fissure":null;
        public bool Use(PlayerSurvival user)
        {
            if(Prompt(user)==null || !World) return false;
            user.Read(World.Complete());
            return true;
        }
    }
}
