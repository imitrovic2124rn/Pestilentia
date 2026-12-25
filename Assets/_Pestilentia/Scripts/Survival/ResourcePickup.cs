using UnityEngine;

namespace Pestilentia.Survival
{
    public enum Resource { Medical, Repair, Pistol, Carbine, Shotgun, Sample }
    public sealed class ResourcePickup : MonoBehaviour,IInteractable
    {
        public Resource Kind;
        [Min(1)] public int Amount=1;
        public string Label;
        private bool _taken;
        private string _prompt;
        private string Ammo=>Kind switch { Resource.Pistol=>"M7",Resource.Carbine=>"K12",Resource.Shotgun=>"S4",_=>null };
        public string Prompt(PlayerSurvival user)
        {
            if(_taken || !isActiveAndEnabled || !user || !user.Available || Amount<=0) return null;
            var health=user.Vitals;
            switch(Kind)
            {
                case Resource.Medical: if(health.Current>=health.Maximum) return null; break;
                case Resource.Repair: if(!health.Suit || health.Suit.Current>=health.Suit.Maximum) return null; break;
                case Resource.Sample: if(user.Samples>int.MaxValue-Amount) return null; break;
                default:
                    var gun=user.Weapons?user.Weapons.Find(Ammo):null;
                    if(gun==null || gun.Reserve>=gun.Definition.MaxReserve) return null;
                    break;
            }
            return _prompt??="[E]  Collect "+Label;
        }
        public bool Use(PlayerSurvival user)
        {
            if(Prompt(user)==null) return false;
            _taken=true;
            bool ok=Kind switch {
                Resource.Medical=>user.Vitals.Heal(Amount),
                Resource.Repair=>user.Vitals.Suit.Repair(Amount),
                Resource.Sample=>user.Store(Amount),
                _=>user.Weapons.Find(Ammo).Supply(Amount)
            };
            if(!ok) { _taken=false; return false; }
            gameObject.SetActive(false);
            user.Notify(Label+" collected",user.Profile.Collection);
            return true;
        }
    }
}
