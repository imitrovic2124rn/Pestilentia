using System;
using Pestilentia.Editor;
using Pestilentia.Weapons;
using UnityEditor;
using UnityEngine;

namespace Pestilentia.Tests
{
    public static class WeaponChecks
    {
        private static void Expect(bool ok,string test)
        {
            if(!ok) throw new InvalidOperationException("Weapon check failed: "+test);
        }

        private static WeaponDefinition Asset(string id)=>AssetDatabase.LoadAssetAtPath<WeaponDefinition>(ArmorySetup.PathFor(id));

        [MenuItem("Pestilentia/Test Weapon Rules")]
        public static void Rules()
        {
            var pistol=Asset("M7");
            var a=new WeaponInstance(pistol);
            var b=new WeaponInstance(pistol);
            int count=0;
            void Shot()=>count++;
            a.Trigger(0,true,true,false,Shot);
            a.Draw(0);
            a.Trigger(.01,true,true,false,Shot);
            a.Advance(1);
            Expect(count==0 && !a.Reload(1),"inactive and full rejection");
            a.Trigger(1,true,true,false,Shot);
            a.Advance(1.05);
            a.Trigger(1.05,true,true,false,Shot);
            a.Advance(1.3);
            a.Trigger(1.3,false,true,false,Shot);
            Expect(a.Loaded==11 && count==1 && b.Loaded==12,"semi auto, interval and isolated state");
            Expect(a.Reload(1.3) && !a.Reload(1.31),"repeated reload");
            a.Advance(2);
            a.Trigger(2,true,true,false,Shot);
            Expect(a.Loaded==11 && a.Reserve==48,"no early transfer");
            a.Stow(2);
            a.Advance(4);
            a.Trigger(4,true,true,false,Shot);
            Expect(a.State==WeaponState.Unequipped && count==1,"stowed");
            a.Draw(4);
            a.Advance(5);
            Expect(a.Loaded==11 && a.Reload(5),"switch persistence");
            a.Advance(7);
            Expect(a.Loaded==12 && a.Reserve==47,"magazine commit");
            a.Damage=777;
            Expect(pistol.Damage==28 && b.Damage==28,"override isolation");
            a.ResetTuning();
            Expect(a.Damage==28,"reset");
            var scarce=UnityEngine.Object.Instantiate(pistol);
            scarce.StartingReserve=1;
            var limited=new WeaponInstance(scarce);
            limited.Draw(0);
            for(int i=1;i<=14;i++)
            {
                limited.Advance(i);
                limited.Trigger(i,true,true,false,Shot);
            }
            Expect(limited.Loaded==0 && limited.Reload(15),"empty clamp");
            limited.Advance(17);
            Expect(limited.Loaded==1 && limited.Reserve==0 && !limited.Reload(17),"insufficient reserve");
            UnityEngine.Object.DestroyImmediate(scarce);
            var pump=new WeaponInstance(Asset("S4"));
            pump.Draw(0);
            for(int i=1;i<=3;i++)
            {
                pump.Advance(i);
                pump.Trigger(i,true,true,false,Shot);
            }
            pump.Advance(3.4);
            Expect(pump.State==WeaponState.Cycling && !pump.Reload(3.4),"pump lock");
            pump.Advance(4);
            pump.Reload(4);
            pump.Advance(4.61);
            Expect(pump.Loaded==4 && pump.Reserve==23,"one shell");
            pump.Trigger(4.65,true,true,false,Shot);
            pump.Advance(6);
            Expect(pump.Loaded==3 && pump.Reserve==23,"shell interrupt");
            pump.Reload(6);
            pump.Advance(9);
            Expect(pump.Loaded==6 && pump.Reserve==20,"shell conservation");
            foreach(int hz in new[]{30,60,144})
            {
                var auto=new WeaponInstance(Asset("K12"));
                auto.Draw(0);
                count=0;
                for(int tick=0;tick<hz*2;tick++)
                {
                    double now=1+tick/(double)hz;
                    auto.Advance(now);
                    auto.Trigger(now,tick==0,true,false,Shot);
                }
                Expect(count==22 && auto.Loaded==8,"660 RPM at "+hz+" Hz: "+count);
            }
            Debug.Log("Weapon rules passed.");
        }

        internal static void PhysicsChecks()
        {
            var player=MovementChecks.Single();
            player.GoToRange();
            Physics.SyncTransforms();
            var target=GameObject.Find("Close plate").GetComponent<PracticeTarget>();
            Vector3 eye=player.Look.Aim.position;
            var gun=new WeaponInstance(Asset("S4"));
            for(int i=0;i<gun.Definition.Pellets;i++)
                WeaponHitResolver.Trace(player.gameObject,gun,eye,eye+Vector3.forward*.6f,Vector3.forward,out _);
            Expect(target.Hits==8 && target.Total==96,"pellet registration");
            target.ClearHits();
            var hidden=GameObject.Find("Occluded").GetComponent<PracticeTarget>();
            var ray=(hidden.transform.position-eye).normalized;
            WeaponHitResolver.Trace(player.gameObject,gun,eye,eye+ray*.6f,ray,out var block);
            Expect(hidden.Hits==0 && block.Surface==SurfaceKind.Concrete,"occlusion");
            WeaponHitResolver.Trace(player.gameObject,gun,eye,hidden.transform.position,Vector3.forward,out var guard);
            Expect(target.Hits==0 && guard.Surface==SurfaceKind.Concrete,"muzzle guard");
            player.Respawn(true);
            Debug.Log("Range physics passed.");
        }
    }
}
