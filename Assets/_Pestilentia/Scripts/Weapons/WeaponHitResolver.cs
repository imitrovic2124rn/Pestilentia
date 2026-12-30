using UnityEngine;

namespace Pestilentia.Weapons
{

    public readonly struct HitInfo
    {
        public readonly Vector3 Position, Normal, Direction;
        public readonly Collider Collider;
        public readonly GameObject Source;
        public readonly WeaponDefinition Weapon;
        public readonly float Damage;
        public readonly SurfaceKind Surface;
        public readonly bool Confirmed;
        public readonly Survival.DamageResult Result;
        public HitInfo(RaycastHit hit,Vector3 direction,GameObject source,WeaponInstance gun)
        {
            Position=hit.point;
            Normal=hit.normal;
            Direction=direction;
            Source=source;
            Collider=hit.collider;
            Damage=gun.Damage;
            Weapon=gun.Definition;
            Surface=Collider.GetComponentInParent<Ecology.Creature>()?SurfaceKind.Organic:Collider.TryGetComponent<ImpactSurface>(out var tag)?tag.Kind:SurfaceKind.Default;
            var receiver=Collider.GetComponentInParent<Survival.IDamageable>();
            Result=receiver==null?new Survival.DamageResult(Damage,0):
                receiver.Apply(new Survival.DamageInfo(Damage,Survival.DamageType.Kinetic,Weapon,source,
                    Position,Direction,Normal,Weapon.Id));
            Confirmed=Result.Applied>0;
            if(Confirmed && Collider.GetComponentInParent<PracticeTarget>() is PracticeTarget target) target.Record(this);
        }
    }

    public static class WeaponHitResolver
    {
        public static Vector3 Direction(Quaternion aim,float degrees)
        {
            var offset=Random.insideUnitCircle*Mathf.Tan(degrees*Mathf.Deg2Rad);
            return aim*new Vector3(offset.x,offset.y,1).normalized;
        }

        public static bool Trace(GameObject owner,WeaponInstance gun,Vector3 eye,Vector3 muzzle,Vector3 ray,out HitInfo info)
        {
            var d=gun.Definition;
            int mask=d.HitMask & ~(1<<owner.layer);
            bool found=Physics.Raycast(eye,ray,out var hit,d.Range,mask,QueryTriggerInteraction.Ignore);
            Vector3 end=found?hit.point:eye+ray*d.Range;
            // Check both segments so a barrel beyond a thin wall cannot bypass cover.
            if(Physics.Linecast(eye,muzzle,out var block,mask,QueryTriggerInteraction.Ignore) ||
                Physics.Linecast(muzzle,end,out block,mask,QueryTriggerInteraction.Ignore))
            {
                if(!found || block.collider!=hit.collider)
                {
                    hit=block;
                    found=true;
                }
            }
            info=found?new HitInfo(hit,ray,owner,gun):default;
            return found;
        }
    }
}
