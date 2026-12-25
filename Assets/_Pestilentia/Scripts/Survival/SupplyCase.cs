using UnityEngine;

namespace Pestilentia.Survival
{
    public sealed class SupplyCase : MonoBehaviour,IInteractable
    {
        public GameObject Lid,Contents;
        public string Prompt(PlayerSurvival user)=>user && user.Available && Lid.activeSelf?"[E]  Open emergency case":null;
        public bool Use(PlayerSurvival user)
        {
            if(Prompt(user)==null) return false;
            Lid.SetActive(false);
            Contents.SetActive(true);
            return true;
        }
    }
}
