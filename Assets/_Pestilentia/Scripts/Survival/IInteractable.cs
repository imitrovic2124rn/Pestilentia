using UnityEngine;

namespace Pestilentia.Survival
{
    public interface IInteractable
    {
        string Prompt(PlayerSurvival user);
        bool Use(PlayerSurvival user);
    }

    public static class Interaction
    {
        public static IInteractable Detect(Ray ray,float distance,int mask)
        {
            if(!Physics.Raycast(ray,out var hit,distance,mask,QueryTriggerInteraction.Ignore)) return null;
            if(hit.collider.TryGetComponent<Campaign.Waystation>(out var station)) return station;
            var item=hit.collider.GetComponentInParent<IInteractable>();
            return item is Behaviour behaviour && behaviour.isActiveAndEnabled?item:null;
        }
    }
}
