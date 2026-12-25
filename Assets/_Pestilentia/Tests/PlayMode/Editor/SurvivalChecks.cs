using System;
using System.Reflection;
using System.Linq;
using Pestilentia.Player;
using Pestilentia.Survival;
using Pestilentia.Weapons;
using UnityEngine;
using Object=UnityEngine.Object;

namespace Pestilentia.Tests
{
    internal static class SurvivalChecks
    {
        private static void Expect(bool ok,string label)
        {
            if(!ok) throw new InvalidOperationException("Survival failed: "+label);
        }
        private static void Step(object target,string method,params object[] args)=>
            target.GetType().GetMethod(method,BindingFlags.NonPublic|BindingFlags.Instance).Invoke(target,args);
        internal static void Run()
        {
            var player=MovementChecks.Single();
            player.GoToPoint("Lab Medical");
            var user=player.GetComponent<PlayerSurvival>();
            var h=user.Vitals;
            var s=h.Suit;
            var e=h.Exposure;
            var profile=JsonUtility.ToJson(user.Profile);
            var key=new object();
            var hit=new DamageInfo(50,DamageType.Kinetic);
            h.Modify(key,new Resistance(DamageType.Kinetic,.5f));
            h.Modify(key,new Resistance(DamageType.Kinetic,.5f));
            var r=h.Apply(hit);
            Expect(r.Applied==20 && r.Remaining==80 && r.Prevented==30 && r.Absorbed==5 && s.Current==92.5f,"resistance then suit");
            h.Modify(key,null);
            Expect(h.Heal(1000) && h.Current==100 && !h.Heal(-3),"healing clamp");
            foreach(float bad in new[]{-1,0,float.NaN,float.PositiveInfinity})
                Expect(h.Apply(new DamageInfo(bad,DamageType.Toxic)).Rejected && !h.Heal(bad),"invalid");
            h.Protect(5);
            Expect(h.Apply(hit).Rejected && h.Current==100 && s.Current==92.5f,"temporary protection");
            h.Protect(0);
            for(int i=0;i<40 && s.Current>0;i++) { h.Apply(new DamageInfo(99,DamageType.Toxic)); h.Restore(); }
            Expect(s.Current==0 && h.Apply(hit).Applied==50,"destroyed suit");
            player.Respawn();
            e.Resistance=.5f;
            e.Change(50);
            Expect(Mathf.Approximately(e.Current,10),"seal and resistance");
            e.Change(-500);
            e.Resistance=0;
            for(int i=0;i<=4;i++)
            {
                Expect(e.Current==25*i && (int)e.Band==Math.Min(i,3),"threshold "+i);
                e.Change(25,false);
            }
            Expect(e.Current==100,"exposure cap");
            e.Change(-200);
            Expect(e.Current==0,"exposure floor");
            int pulses=0;
            void Pulse(StatusEffects.Entry entry)=>pulses++;
            h.Effects.Pulse+=Pulse;
            for(int i=0;i<3;i++) h.Effects.Refresh(Condition.Exposed,"probe",2,1,4);
            Expect(h.Effects.Active.Count==1,"refresh");
            Step(h.Effects,"Advance",2.1f);
            Expect(pulses==2 && h.Effects.Active.Count==0,"expiry");
            h.Effects.Pulse-=Pulse;
            Hazards(player,h);
            player.Respawn();
            int deaths=0;
            void Died()=>deaths++;
            h.Died+=Died;
            h.Effects.Refresh(Condition.Exposed,"probe",5,1,1);
            e.Change(30);
            var fatal=h.Apply(new DamageInfo(500,DamageType.Environmental));
            Expect(fatal.Killed && h.Current==0 && h.Apply(hit).Rejected && !h.Restore() && deaths==1,"single death");
            Expect(!player.GameplayInput && user.Blocked && !GameObject.Find("Sample").GetComponent<ResourcePickup>().Use(user),"death gate");
            h.Died-=Died;
            player.Respawn();
            Expect(!user.Blocked && h.Current==100 && s.Current==100 && e.Current==0 && h.Effects.Active.Count==0 &&
                player.Motor.Grounded && player.GetComponent<CharacterController>().enabled,"respawn");
            Interactions(user);
            foreach(string label in new[]{"Standard","Resistant","Heavy","Immune"})
            {
                var target=Object.FindObjectsByType<PracticeTarget>(FindObjectsInactive.Exclude).Single(t=>t.name==label);
                var eye=target.transform.position-Vector3.forward*2;
                var gun=user.Weapons.Current;
                WeaponHitResolver.Trace(player.gameObject,gun,eye,eye,Vector3.forward,out var info);
                Expect(info.Confirmed==(label!="Immune") && info.Collider.gameObject==target.gameObject,"confirmation "+label);
                Expect(Mathf.Approximately(info.Result.Applied,gun.Damage*(label=="Immune"?0:label=="Resistant"?.4f:1)),"damage "+label);
                target.ClearHits();
            }
            player.GoToPoint("Lab Falls");
            int impacts=0;
            void Count(DamageInfo info,DamageResult result) { if(info.Type==DamageType.Impact) impacts++; }
            h.Received+=Count;
            for(int lane=2;lane>=0;lane--)
            {
                var deck=GameObject.Find("Drop "+lane).transform;
                var start=new GameObject("Drop start").transform;
                start.position=deck.position+Vector3.up*(deck.localScale.y*.5f+.06f)-Vector3.forward*2;
                player.Motor.Place(start);
                Object.Destroy(start.gameObject);
                h.Restore();
                impacts=0;
                for(int i=0;i<110;i++) player.Motor.Tick(Vector2.up,false,false,false,.016f);
                for(int i=0;i<120;i++) player.Motor.Tick(Vector2.zero,false,false,false,.016f);
                Expect(player.Motor.Grounded && !h.Dead && impacts==(lane==0?0:1),"landing count "+lane);
                Expect(lane==2?h.Current<60:lane==1?h.Current>60 && h.Current<100:h.Current==100,"drop "+lane+" HP "+h.Current);
            }
            h.Received-=Count;
            player.GoToRange();
            player.Respawn(true);
            Expect(JsonUtility.ToJson(user.Profile)==profile && Object.FindObjectsByType<PlayerController>(FindObjectsInactive.Include).Length==1,"profile and player");
            Debug.Log("Survival checks passed.");
        }

        private static void Hazards(PlayerController player,Health h)
        {
            var acid=Object.FindObjectsByType<EnvironmentalHazard>(FindObjectsInactive.Exclude).Single(v=>v.Category==HazardKind.Pool);
            var body=player.GetComponent<CharacterController>();
            var second=new GameObject("Second collider");
            second.layer=body.gameObject.layer;
            second.transform.SetParent(player.transform,false);
            var extra=second.AddComponent<BoxCollider>();
            extra.isTrigger=true;
            void Touch(Collider c,double t)=>Step(acid,"Observe",c,t);
            Touch(body,0);
            float after=h.Current;
            Touch(extra,0);
            Touch(body,.99);
            Expect(after<100 && h.Current==after && acid.Contains(h),"one tick per entity");
            Step(acid,"OnTriggerExit",extra);
            Touch(body,1);
            Expect(h.Current<after && h.Effects.Active.Count==1,"second tick");
            Step(acid,"OnTriggerExit",body);
            Expect(!acid.Contains(h) && h.Effects.Active.Count==0,"exit");
            Touch(body,2);
            acid.enabled=false;
            after=h.Current;
            Touch(body,3);
            Expect(h.Current==after && !acid.Contains(h),"disable");
            acid.enabled=true;
            float scale=Time.timeScale;
            try { Time.timeScale=0; Touch(body,4); Expect(h.Current==after,"pause"); }
            finally { Time.timeScale=scale; }
            extra.enabled=false;
            Object.Destroy(second);
        }
        private static void Interactions(PlayerSurvival user)
        {
            var med=GameObject.Find("Medical").GetComponent<ResourcePickup>();
            var repair=GameObject.Find("Repair").GetComponent<ResourcePickup>();
            Expect(!med.Use(user) && !repair.Use(user),"full");
            user.Vitals.Apply(new DamageInfo(10,DamageType.Kinetic));
            Expect(med.Use(user) && !med.Use(user) && user.Vitals.Current==100,"medical once");
            Expect(repair.Use(user) && user.Vitals.Suit.Current==100,"repair");
            foreach(string id in new[]{"Pistol","Carbine","Shotgun"})
            {
                var item=GameObject.Find(id).GetComponent<ResourcePickup>();
                item.Amount=int.MaxValue;
                var gun=user.Weapons.Find(id=="Pistol"?"M7":id=="Carbine"?"K12":"S4");
                Expect(item.Use(user) && gun.Reserve==gun.Definition.MaxReserve && !item.Use(user),"ammo "+id);
            }
            var sample=GameObject.Find("Sample").GetComponent<ResourcePickup>();
            Expect(sample.Use(user) && user.Samples==1 && !sample.Use(user),"sample");
            Physics.SyncTransforms();
            Vector3 at=GameObject.Find("Hidden specimen").transform.position;
            IInteractable Detect(float z)=>Interaction.Detect(new Ray(at+Vector3.forward*z,z>0?Vector3.back:Vector3.forward),2.5f,
                LayerMask.GetMask("Environment","Interactable","Pickup"));
            Expect(Detect(-2)==null && Detect(3)==null && Detect(1) is ResourcePickup,"occlusion and range");
            var door=GameObject.Find("Airlock").GetComponent<SecurityDoor>();
            float y=door.Leaf.position.y;
            Expect(door.Use(user),"open");
            Step(door,"Advance",1f);
            var player=user.GetComponent<PlayerController>();
            player.Motor.Place(door.transform);
            Physics.SyncTransforms();
            Expect(!door.Use(user),"occupied doorway");
            player.Respawn();
            Physics.SyncTransforms();
            Expect(door.Leaf.position.y>y+2 && door.Use(user),"close");
            Step(door,"Advance",1f);
            Expect(door.Leaf.position.y==y && !GameObject.Find("Lock demo").GetComponent<SecurityDoor>().Use(user),"lock");
            var crate=GameObject.Find("Emergency case 0").GetComponent<SupplyCase>();
            Expect(crate.Use(user) && !crate.Use(user) && crate.Contents.activeSelf,"case");
            var log=GameObject.Find("Log 0").GetComponent<ResearchTerminal>();
            Expect(log.Use(user) && user.Blocked,"terminal");
            user.Dismiss();
            Expect(!user.Blocked,"dismiss");
        }
    }
}
