using UnityEngine;
using Pestilentia.Player;

namespace Pestilentia.Weapons
{
    public sealed class WeaponViewmodel
    {
        public readonly Transform Root,Muzzle;
        private readonly Transform _action,_ammo,_flare;
        private float _flashTime;
        private readonly WeaponDefinition _d;
        private Vector2 _sway;
        private float _kick,_dry,_lower,_landing,_time;
        
        public float Motion=1;

        public WeaponViewmodel(WeaponDefinition definition,Transform mount)
        {
            _d=definition;
            Root=Object.Instantiate(definition.Model,mount).transform;
            Muzzle=Root.Find("Muzzle");
            _flare=Muzzle.Find("Flare");
            _action=Root.Find("Action");
            _ammo=Root.Find("Ammo");
            Root.gameObject.SetActive(false);
        }

        public void Fire(bool visible,bool reduced)
        {
            _kick=1;
            if(!visible || !_flare || _d.Flash<=0) return;
            _flashTime=reduced?.018f:.052f;
            _flare.localScale=Vector3.one*_d.Flash*(reduced?.23f:1);
            _flare.localRotation=Quaternion.Euler(0,0,Random.Range(-18,18));
            _flare.gameObject.SetActive(true);
        }
        public void Dry() => _dry=1;
        public void Land(float impact) => _landing=Mathf.Min(.04f,impact*.003f);

        public void Pose(WeaponInstance gun,PlayerController player,Vector2 mouse,float focus,float dt,double now)
        {
            _time+=dt;
            if(_flashTime>0 && (_flashTime-=dt)<=0) _flare.gameObject.SetActive(false);
            var m=player.Motor;
            float t=gun.Progress(now);
            bool pump=_d.Mode==FireMode.Pump;
            bool reload=gun.State==WeaponState.Reloading;
            float ease=t*t*(3-2*t);
            float lift=reload?Mathf.Sin(ease*Mathf.PI):0;
            float equip=gun.State==WeaponState.Equipping?1-ease:gun.State==WeaponState.Unequipping?ease:0;
            var aim=player.Look.Aim;
            float wall=Physics.SphereCast(aim.position,.13f,aim.forward,out var hit,1,_d.HitMask,QueryTriggerInteraction.Ignore)
                ? Mathf.Clamp01((.9f-hit.distance)*2):0;
            _lower=Mathf.Lerp(_lower,Mathf.Max(wall,m.IsSprinting?.6f*(1-focus):0),1-Mathf.Exp(-18*dt));
            _sway=Vector2.Lerp(_sway,Vector2.ClampMagnitude(mouse,22),1-Mathf.Exp(-16*dt));
            float motion=player.Settings.ReducedMotion?0:Motion*_d.Sway*(1-.8f*focus);
            float breath=Mathf.Sin(_time*2)*.0018f;
            // Inherit the player's step phase, then lag the mount slightly.
            float bob=-player.View.transform.parent.localPosition.y*.32f;
            Vector3 origin=Vector3.Lerp(_d.Hold,new Vector3(0,-.083f,_d.Hold.z+.028f),focus);
            float kick=_kick*(player.Settings.ReducedMotion?.4f:1);
            float back=kick*_d.Push*Mathf.Lerp(1,.6f,focus);
            var offset=new Vector3(-_sway.x*.00055f,breath+bob-_landing-_sway.y*.0005f,0)*motion;
            Root.localPosition=origin+offset+new Vector3(.045f*lift,-equip*.31f-.14f*_lower+.04f*lift+.018f*kick,
                -back-.065f*_lower+.054f*lift);
            Root.localRotation=Quaternion.Euler(4-8*(1-focus)+27*_lower+33*equip-9*kick-2*_dry-13*lift,
                -9*(1-focus)+19*lift, -4*(1-focus)+kick*(_d.Mode==FireMode.Pump?4:1.6f)-44*lift-18*equip);
            float cycle=pump && gun.State==WeaponState.Cycling?Mathf.Sin(Mathf.Clamp01((t-.28f)/.72f)*Mathf.PI):0;
            float charge=!pump && reload?Mathf.Sin(Mathf.Clamp01((t-.74f)/.26f)*Mathf.PI):0;
            _action.localPosition=Vector3.back*(pump?.09f*cycle:.044f*_kick+.05f*charge);
            float insertion=Mathf.Sin(Mathf.SmoothStep(0,1,Mathf.Clamp01((t-.08f)/.76f))*Mathf.PI);
            _ammo.localRotation=Quaternion.Euler(0,0,reload?(pump?19*(1-ease):-11*insertion):0);
            _ammo.gameObject.SetActive(!pump || reload);
            _ammo.localPosition=!reload?Vector3.zero:pump?new Vector3(-.06f*(1-t),-.12f*(1-t),-.12f*(1-t)):
                new Vector3(-.09f,-.22f,.025f)*insertion;
            _kick*=Mathf.Exp(-_d.Recovery*1.65f*dt);
            _dry*=Mathf.Exp(-25*dt);
            _landing*=Mathf.Exp(-13*dt);
        }
    }
}
