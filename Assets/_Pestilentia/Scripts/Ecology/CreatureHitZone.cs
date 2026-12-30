using UnityEngine;
using Pestilentia.Survival;

namespace Pestilentia.Ecology
{
    public enum Organ { Body, Plate, Support, Sensor }

    [System.Serializable]
    public sealed class Injuries
    {
        public float Wear,Limp,Blind;
        public bool Valid=>float.IsFinite(Wear+Limp+Blind) && Wear>=0 && Wear<=1 && Limp>=0 && Limp<=1 && Blind>=0 && Blind<=1;
        public void Recover(float dt)
        {
            Limp=Mathf.Max(0,Limp-dt*.022f);
            Blind=Mathf.Max(0,Blind-dt*.04f);
        }
    }

    // One collider per animated region. Health owns resistance, death and ecology events.
    public sealed class CreatureHitZone : MonoBehaviour,IDamageable
    {
        public Organ Region {get;private set;}
        public Creature Owner {get;private set;}
        public static CreatureHitZone Bind(Creature owner,Transform bone,Organ region,Vector3 center,Vector3 size)
        {
            var part=bone.gameObject.AddComponent<CreatureHitZone>();
            part.Owner=owner;part.Region=region;
            var box=bone.gameObject.AddComponent<BoxCollider>();box.center=center;box.size=size;
            Physics.IgnoreCollision(box,owner.Colony.World.Player.GetComponent<CharacterController>());
            return part;
        }
        public DamageResult Apply(in DamageInfo hit)
        {
            var a=Owner;var d=a.D;var injury=a.Wounds;
            float factor=d.Multiplier(Region,injury.Wear>=1);
            if(d.Kind==Species.MimicBloom && Region==Organ.Sensor && !a.Displaying)factor=d.Shell;
            var result=a.Life.Apply(new DamageInfo(hit.Amount*factor,hit.Type,hit.Source,hit.Instigator,
                hit.Point,hit.Direction,hit.Normal,hit.Id,hit.BypassSuit));
            if(result.Rejected || result.Applied<=0)return result;
            switch(Region)
            {
                case Organ.Plate:
                    injury.Wear=Mathf.Clamp01(injury.Wear+hit.Amount/Mathf.Max(1,d.BreakAt));break;
                case Organ.Sensor:
                    injury.Blind=Mathf.Clamp01(injury.Blind+result.Applied*3/d.Vitality);break;
                case Organ.Support:
                    injury.Limp=Mathf.Clamp01(injury.Limp+result.Applied*3/d.Vitality);break;
            }
            a.LastRegion=Region;
            a.Reaction=Mathf.Sign(Vector3.Dot(a.transform.right,hit.Direction));
            a.Mind.Event=Region+" / "+hit.Id;
            return result;
        }
    }
}
