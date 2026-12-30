using System;
using System.IO;
using System.Linq;
using UnityEngine;
using Pestilentia.Ecology;
using Pestilentia.Evolution;
using Pestilentia.Survival;
using Pestilentia.Procedural;

namespace Pestilentia.Campaign
{
    [Serializable] public class Resident
    {
        public int Id,Room,Region;
        public Species Kind;
        public Injuries Wounds;
        public Vector3 At,Home;
        public float Bound,Yaw,HP,Exposure,Hunger,Fear,Fatigue,Anger,Age,Fasting,Breed,Move,Since,Death;
    }
    [Serializable] public class Stock
    {
        public int Id,Room,Body;
        public FoodKind Kind;
        public Vector3 Point;
        public float Amount,Max,Created;
        public bool Exhausted;
    }
    [Serializable] public class Checkpoint
    {
        public int Format,Generation,Profile,Slot,Steps;
        public Journey Story;
        public Progression Biology;
        public Vector3 Position;
        public float Pitch,Yaw,HP,Suit,Exposure;
        public int[] Clips,Reserve,Carried;
        public bool[] Supplies,Casts;
        public Resident[] Animals;
        public Stock[] Food;
        public EcologyLedger Ledger;
        private static ResourcePickup[] Items(Voyage v)=>v.World.Root.GetComponentsInChildren<ResourcePickup>(true);
        public static Checkpoint Capture(Voyage v)
        {
            var p=v.World.Player;var h=v.Body.Vitals;var guns=v.Body.Weapons;
            var pop=v.World.Residents;
            pop.Eco.Survey();
            return new Checkpoint{
                Format=5,Carried=(int[])guns.Carried.Clone(),Generation=v.World.Graph.Revision,Profile=1,Story=v.Story,Biology=p.Biology.State,
                Position=p.transform.position,Yaw=p.transform.eulerAngles.y,Pitch=p.Look.Aim.localEulerAngles.x,
                HP=h.Current,Suit=h.Suit.Current,Exposure=h.Exposure.Current,Slot=guns.Slot,
                Clips=guns.Loadout.Select(x=>x.Loaded).ToArray(),Reserve=guns.Loadout.Select(x=>x.Reserve).ToArray(),
                Supplies=Items(v).Select(x=>x.gameObject.activeSelf).ToArray(),
                Casts=p.Biology.Science.Finds.Select(x=>x.Model.gameObject.activeSelf).ToArray(),
                Steps=pop.Eco.Clock.Steps,Ledger=pop.Eco.Data,
                Animals=pop.All.Select(a=>new Resident{Id=a.Id,Kind=a.D.Kind,Wounds=a.Wounds,At=a.At,Home=a.Home,Room=a.Motor.Room.Id,
                    Region=a.Region,Yaw=a.transform.eulerAngles.y,HP=a.Life.Current,Exposure=a.Life.Exposure.Current,
                    Hunger=a.Mind.Hunger,Fear=a.Mind.Fear,Fatigue=a.Mind.Fatigue,Anger=a.Mind.Anger,
                    Age=a.Age,Fasting=a.Fasting,Breed=a.NextBirth,Move=a.NextMove,Since=a.TerritorySince,Bound=a.Bound,Death=a.DeathTime}).ToArray(),
                Food=pop.Foods.Select(f=>new Stock{Id=f.Id,Kind=f.Kind,Room=f.Room,Body=f.Body?f.Body.Id:0,
                    Point=f.Point,Amount=f.Amount,Max=f.Max,Created=f.Created,Exhausted=f.Exhausted}).ToArray()
            };
        }
        public void Validate(Expedition d)
        {
            if(Generation==2)d=Expedition.Load(true);
            if(Format==3 && Generation==2)
            {
                Biology?.RetireLegacyPower();
                Story.Milestones??=new();Story.Chart??=new();Story.Side??=new();Story.Routes??=new();
            }
            if(Format==1)throw new InvalidDataException("Alpha 1 used three weapons. Start a new expedition for the two-slot rack.");
            if(Format==2)throw new InvalidDataException("This expedition predates the expanded food web. Start a new world or use Alpha 2.");
            if(Generation==1)throw new InvalidDataException("Alpha terrain uses earlier crossings. Keep this file for Alpha 3 or start a new Beta expedition.");
            if((Format!=5 && Format!=4 && !(Format==3 && Generation==2)) || (Generation!=LevelGraph.Version && Generation!=2) || Profile!=1) throw new InvalidDataException("Unsupported checkpoint or world version.");
            var b=Biology;
            if(Format<5 && Story.Variant!=0 || Generation==2 && Story.Variant!=0)
                throw new InvalidDataException("Mismatched campaign variant");
            if(Format<5)Ledger.UpgradeCounts();
            d.Configure(Story);
            int n=Ledger.Regions.Length;
            if(Story.Chart==null || Story.Milestones==null || Story.Side==null || Story.Routes==null ||
               Story.Chart.Any(x=>string.IsNullOrEmpty(x) || x.Length>190) || Story.Carrier<0 || Story.Carrier>5 ||
               Story.Visited==null || Story.Discoveries==null || Story.Dismissed==null || b.Observations==null ||
               Supplies==null || Casts==null || Ledger.Events==null || Ledger.History==null || Ledger.Kills.Length!=(int)Species.Human ||
               Ledger.Version!=Generation || Ledger.Regions.Where((r,i)=>r.Room!=i ||
                   !float.IsFinite(r.Nutrients+r.Shock+r.Production+r.Food) ||
                   new[]{r.Count,r.Initial,r.Born,r.Dead,r.In,r.Out,r.Added,r.Removed}.Any(x=>x.Length!=(int)Species.Human)).Any() ||
               !float.IsFinite(Story.Seconds+b.Energy) || Story.Seconds<0 || b.Energy<0 || b.Energy>200 ||
               b.Cooldown.Any(x=>!float.IsFinite(x) || x<0) || Clips.Any(x=>x<0) || Reserve.Any(x=>x<0) ||
               Suit<0 || Exposure<0 || Story.Visited.Any(i=>(uint)i>=n) ||
               n<8 || Ledger.Seed!=Story.Seed || Steps<0 || HP<=0 || !float.IsFinite(HP+Suit+Exposure+Position.sqrMagnitude+Pitch+Yaw) ||
               Story.Completed.Count>=d.Steps.Length || (d.Route==null?!Story.Completed.SequenceEqual(d.Steps.Take(Story.Completed.Count).Select(x=>x.Id)):
                !d.Route.Replay(Story.Completed) || !string.IsNullOrEmpty(Story.Tracked) && !Story.Available(d,Story.Tracked) || Story.EventDiscovered && !Story.Visited.Contains(d.Route.EventRoom) || Story.EventResolved && !Story.EventDiscovered) ||
               !string.IsNullOrEmpty(Story.Ending) || Clips.Length!=3 || Reserve.Length!=3 || Slot<0 || Slot>=2 || Carried==null || Carried.Length!=2 || Carried.Distinct().Count()!=2 || Carried.Any(x=>(uint)x>=3) ||
               b.Stock.Length!=7 || b.Stock.Any(x=>x<0 || x>8) || b.Examined.Length!=7 || b.Found.Length!=7 || b.Analyzed.Length!=7 ||
               b.Slots.Length!=2 || b.Cooldown.Length!=7 || b.Slots.Any(x=>(uint)x>6) || b.Assimilation<0 || b.Assimilation>100 ||
               b.Owned.Count!=b.Contributions.Count || b.Owned.Distinct().Count()!=b.Owned.Count || b.Owned.Any(t=>(uint)t>9) ||
               Animals.Select(a=>a.Id).Distinct().Count()!=Animals.Length || Animals.Length>256 ||
               Animals.Any(a=>a.Id<=0 || (uint)a.Kind>=(Story.Variant==0?9u:(uint)Species.Human) || a.Wounds==null || !a.Wounds.Valid || (uint)a.Room>=n || (uint)a.Region>=n || a.Bound<0 || a.Bound>3 || !float.IsFinite(a.Bound) || a.HP<0 || !float.IsFinite(a.At.sqrMagnitude+a.Home.sqrMagnitude+a.HP+a.Yaw+a.Age+a.Exposure+a.Hunger+a.Fear+a.Anger+a.Fatigue+a.Fasting+a.Breed+a.Move+a.Since+a.Death)) ||
               Food.Select(f=>f.Id).Distinct().Count()!=Food.Length || Food.Any(f=>(uint)f.Room>=n || (uint)f.Kind>4 || !float.IsFinite(f.Point.sqrMagnitude+f.Amount+f.Max+f.Created) || f.Max<=0 || f.Amount<0 || f.Amount>f.Max ||
                  f.Body!=0 && !Animals.Any(a=>a.Id==f.Body && a.HP<=0)))
                throw new InvalidDataException("Checkpoint contents invalid.");
        }
        public void Apply(Voyage v)
        {
            var w=v.World;var pop=w.Residents;var eco=pop.Eco;var p=w.Player;
            var items=Items(v);var finds=p.Biology.Science.Finds;
            if(Format<5 && Ledger.Configuration!=eco.Data.Configuration)
            {
                var previous=UnityEngine.Object.Instantiate(eco.Profile);
                previous.Web=previous.Web.Take(9).ToArray();
                previous.PreyPriority=previous.PreyPriority.Take(10).ToArray();
                string expected=JsonUtility.ToJson(previous);
                UnityEngine.Object.Destroy(previous);
                if(Ledger.Configuration==expected)Ledger.Configuration=eco.Data.Configuration;
            }
            Ledger.Relationships=eco.Data.Relationships;
            if(Ledger.Profile!=eco.Data.Profile || Ledger.Configuration!=eco.Data.Configuration ||
                Food.Count(x=>x.Body==0)!=pop.Foods.Count(f=>!f.Body) ||
                v.Body.Weapons.Loadout.Where((gun,i)=>Clips[i]>gun.Definition.Capacity || Reserve[i]>gun.Definition.MaxReserve).Any() ||
                items.Length!=Supplies.Length || finds.Count!=Casts.Length || Ledger.Regions.Length!=w.Graph.Nodes.Count ||
                pop.Foods.Any(x=>!x.Body && !Food.Any(f=>f.Id==x.Id && f.Kind==x.Kind && f.Point==x.Point)) || !Safe(p,Position))
                throw new InvalidDataException("Seed reconstruction differs from checkpoint.");
            for(int i=0;i<items.Length;i++) items[i].gameObject.SetActive(Supplies[i]);
            for(int i=0;i<finds.Count;i++) finds[i].Model.gameObject.SetActive(Casts[i]);
            foreach(var a in pop.All){a.gameObject.SetActive(false);UnityEngine.Object.Destroy(a.gameObject);}
            pop.Foods.RemoveAll(f=>f.Body);
            pop.All.Clear();
            JsonUtility.FromJsonOverwrite(JsonUtility.ToJson(Ledger),eco.Data);
            eco.Clock.Steps=Steps;
            foreach(var a in Animals) pop.Recreate(a);
            foreach(var x in Food)
            {
                var f=x.Body==0?pop.Foods.First(t=>t.Id==x.Id):eco.Source(x.Room,x.Point,x.Kind,x.Max,pop.All.First(a=>a.Id==x.Body));
                f.Id=x.Id;eco.FoodSerial=Math.Max(eco.FoodSerial,x.Id);
                f.Amount=x.Amount;f.Created=x.Created;f.Exhausted=x.Exhausted;
                eco.Refresh(f);
            }
            eco.Survey();
            var h=v.Body.Vitals;
            h.RestoreSnapshot(HP);h.Suit.RestoreSnapshot(Suit);h.Exposure.RestoreSnapshot(Exposure);
            var guns=v.Body.Weapons;
            for(int i=0;i<3;i++) guns.Loadout[i].RestoreAmmo(Clips[i],Reserve[i]);
            guns.Carry(Carried[0],Carried[1],Slot);
            var mark=new GameObject("Checkpoint").transform;
            mark.SetPositionAndRotation(Position,Quaternion.Euler(0,Yaw,0));
            p.Motor.Place(mark);p.Look.Initialize(p.Look.Aim,Pitch);
            UnityEngine.Object.Destroy(mark.gameObject);Physics.SyncTransforms();
            w.Regions.Reset();w.Regions.Locate(w.Graph,Position);
        }
        internal static bool Safe(Player.PlayerController p,Vector3 at)
        {
            var up=Vector3.up;float r=p.Settings.Radius-.04f;
            return Physics.Raycast(at+up*.23f,Vector3.down,.52f,CreatureMotor.Solid,QueryTriggerInteraction.Ignore) &&
                !Physics.CheckCapsule(at+up*(r+.1f),at+up*(p.Settings.Height-r),r,CreatureMotor.Solid,QueryTriggerInteraction.Ignore);
        }
    }
}
