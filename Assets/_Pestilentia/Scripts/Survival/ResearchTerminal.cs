using UnityEngine;

namespace Pestilentia.Survival
{
    public sealed class ResearchTerminal : MonoBehaviour,IInteractable
    {
        [TextArea] public string Entry;
        public string Prompt(PlayerSurvival user)=>user && user.Available?"[E]  Read field log":null;
        public bool Use(PlayerSurvival user)
        {
            if(Prompt(user)==null || string.IsNullOrWhiteSpace(Entry)) return false;
            user.Read(Entry);
            return true;
        }
    }
}
