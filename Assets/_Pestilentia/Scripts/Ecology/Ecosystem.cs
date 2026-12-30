using System;
using System.Linq;
using UnityEngine;
using Pestilentia.Survival;
using Pestilentia.Procedural;

namespace Pestilentia.Ecology
{
    public sealed partial class Ecosystem
    {
        public readonly Population Pop;
        internal readonly SpindleVolley Volley=new();
        public readonly EcologyClock Clock=new();
        public readonly EcologyLedger Data=new();
        public readonly EcosystemProfile Profile;
        public HabitatState[] Regions=>Data.Regions;
        public bool Reproduction=true,Migration=true,Predation=true,Starvation=true;
        public bool Observer=>Pop.World.Player.Flying;
        public bool Lab=>Pop.World.gameObject.scene.name=="Ecosystem_Lab" && Pop.World.Seed==7843 && Pop.World.ProfileIndex==1;
        public Func<Creature,Relation,Relation> PlayerRelation;
        public int Living,Traveling,Ready,Reduced;
        public float TickMs,MovementMs;
        public readonly EcologyPanel Panel;
        private bool _running;
        public Ecosystem(Population pop)
        {
            Pop=pop;
            var w=pop.World;
            Profile=Resources.Load<EcosystemProfile>("Ecosystems/"+w.EcologyPreset);
            if(!Profile) throw new InvalidOperationException("Missing ecology profile "+w.EcologyPreset);
            Data.Profile=Profile.name;Data.Seed=w.Seed;Data.Layout=w.Profiles[w.ProfileIndex].name;
            Data.Configuration=JsonUtility.ToJson(Profile);
            Data.Relationships=pop.Definitions.Select(x=>x.Title+" / "+string.Join(",",x.Relations)).ToArray();
            Data.Version=w.Graph.Revision;
            Data.Regions=w.Graph.Nodes.Select(n=>new HabitatState{Room=n.Id,Production=DepthBands.At(n).Production,
                Hazard=Mathf.Clamp01(n.Sites.Count(s=>s.Kind==SiteKind.Hazard)*.38f)}).ToArray();
            if(Debug.isDebugBuild) Panel=new EcologyPanel(this);
        }
        public void Begin()
        {
            var w=Pop.World;
            w.Player.GetComponent<PlayerSurvival>().Ecology=this;
            Survey();
            foreach(var r in Regions) Array.Copy(r.Count,r.Initial,r.Count.Length);
            _running=true;
            Data.Experiment=w.Experiment.ToString();Data.Removal=w.Removal;
            if(Lab)
            {
                if(!Observer) w.Player.SwitchView();
                Regions[4].Production=.1f;
                foreach(var f in Pop.Foods) if(f.Room==4){f.Amount=.07f;Refresh(f);}
                var body=Pop.All.LastOrDefault(a=>a.Motor.Room.Id==7);
                if(body) body.Life.Apply(new DamageInfo(1000,DamageType.Environmental,id:"fixture"));
            }
            if(!Lab && !Pop.Lab)SeedCarrion();
            Apply(w.Experiment,w.Removal);
            Survey();Data.Record(Pop.Foods);
        }
        // Start one sheltered decomposition pocket where scavengers have a safe approach.
        // The body is an ordinary finite stock and can also be harvested by the player.
        private void SeedCarrion()
        {
            var scavenger=Pop.All.FirstOrDefault(x=>x.D.Kind==Species.Bloodweaver &&
                !Pop.All.Any(other=>other.Region==x.Region && other.D.Predator));
            if(!scavenger)return;
            var at=scavenger.At+scavenger.transform.forward*.88f;
            var prey=Pop.Definitions[(int)Species.Skitter];
            if(!CreatureMotor.Fit(prey,at,out var ground) ||
                !CreatureSenses.Clear(scavenger.Eye,ground+Vector3.up*.16f) ||
                Pop.All.Any(x=>x!=scavenger && Vector3.Distance(x.At,ground)<x.D.Radius+prey.Radius) ||
                !Pop.Spawn(Species.Skitter,scavenger.Region))return;
            var animal=Pop.All[^1];
            animal.transform.position=animal.Home=ground;
            animal.Life.Apply(new DamageInfo(1000,DamageType.Environmental,id:"decomposition"));
        }
        public void Dispose()
        {
            _running=false;
            if(Pop.World.Player) Pop.World.Player.GetComponent<PlayerSurvival>().Ecology=null;
            foreach(var f in Pop.Foods) f.Owner=null;
            Data.Events.Clear();Data.History.Clear();Data.Regions=Array.Empty<HabitatState>();
        }
        public void Apply(Trial trial,float removal)
        {
            int room=Math.Min(6,Regions.Length-1);
            if(trial==Trial.PredatorRemoval)
            {
                var predators=Pop.All.Where(a=>a.D.Predator && !a.Life.Dead).ToArray();
                foreach(var x in predators.Take(Mathf.CeilToInt(predators.Length*Mathf.Clamp01(removal)))) Pop.Remove(x);
            }
            if(trial==Trial.Scarcity)
            {
                Regions[room].Production=.04f;
                foreach(var f in Pop.Foods) if(f.Room==room && !f.Remains){f.Amount=0;Refresh(f);}
            }
            if(trial==Trial.Disturbance)
            {
                var at=Pop.World.Graph.Nodes[room].Center;
                Disturb(room,1,"experiment",at);Pop.Noise(at,1.8f);
            }
            if(trial==Trial.Pressure) for(int i=0;i<8;i++) Pop.Spawn(Species.Skitter,room);
            if(trial!=Trial.Baseline) Data.Log("Experiment",room,null,trial.ToString());
        }
        public void Register(Creature a,bool birth)
        {
            a.Diet=Profile.For(a.D.Kind);
            a.Age=birth?0:Profile.Maturity;
            a.Region=a.Motor.Room.Id;
            a.TerritorySince=Clock.Now;
            if(a.D.Territory>0) Data.Log("Establish",a.Region,a);
            if(!_running) return;
            var r=Regions[a.Region];int k=(int)a.D.Kind;
            if(birth){Data.Births++;r.Born[k]++;Data.Log("Birth",r.Room,a);}
            else {r.Added[k]++;Data.Log("Added",r.Room,a);}
            Survey();
        }
        public void Removed(Creature a)
        {
            if(!a.Life.Dead)
            {
                Regions[a.Region].Removed[(int)a.D.Kind]++;
                Data.Log("Removed",a.Region,a);
            }
            else Pop.Foods.RemoveAll(f=>f.Body==a);
            Survey();
        }
        public void Survey()
        {
            Pop.Director?.Monitor();
            Living=Ready=Traveling=Reduced=0;
            foreach(var r in Regions)
            {
                Array.Clear(r.Count,0,r.Count.Length);
                r.Population=r.Corpses=r.Territories=0;r.Food=r.Max=r.Load=0;
            }
            foreach(var f in Pop.Foods)
            {
                var r=Regions[f.Room];
                if(f.Remains){r.Corpses++;continue;}
                r.Food+=f.Amount;r.Max+=f.Max;
            }
            foreach(var a in Pop.All)
            {
                if(a.Life.Dead) continue;
                var r=Regions[a.Region];
                Living++;r.Population++;r.Load+=a.Diet.Demand;r.Count[(int)a.D.Kind]++;
                if(a.Reduced) Reduced++;
                if(a.Destination>=0) Traveling++;
                else if(a.D.Territory>0) r.Territories++;
            }
            foreach(var r in Regions)
            {
                var n=Pop.World.Graph.Nodes[r.Room];
                float supply=r.Food/Mathf.Max(.1f,r.Max);
                float space=n.X*n.Z/54f+(n.Roof?.65f:0);
                r.Quality=Mathf.Clamp01((.22f+.78f*supply)*(1-r.Hazard*.5f)*(1-r.Shock*.72f));
                r.Capacity=r.Max<=0?0:Mathf.Max(1,Mathf.RoundToInt((space+r.Food*1.5f)*Profile.Capacity*(.4f+r.Quality*.6f)));
                r.Predators=(r.Count[1]+r.Count[4]+r.Count[6]+r.Count[9]+r.Count[10]+r.Count[11])/(1f+r.Count[(int)Species.Skitter]);
                r.Pressure=Mathf.Clamp01(r.Load/Mathf.Max(1,r.Capacity)*.6f+(1-supply)*.65f);
            }
            foreach(var a in Pop.All) if(!a.Life.Dead)
            {
                var r=Regions[a.Region];
                a.Mind.Pressure=r.Pressure;
                if(CanBreed(a)) Ready++;
            }
        }
        private void Needs(Creature a,float dt)
        {
            var m=a.Mind;
            a.Age+=dt;
            float cost=m.Current==Act.Rest?.6f:a.Motor.Speed>a.D.Walk?1.48f:1;
            m.Hunger=Mathf.Clamp01(m.Hunger+dt*a.D.HungerRate*Profile.Metabolism*cost);
            m.Fatigue=Mathf.Clamp01(m.Fatigue+dt*(m.Current==Act.Rest?-.14f:a.Motor.Speed>.1f?a.D.FatigueRate:0));
            // A rooted colony draws from nearby exposed detritus only.
            if(a.D.Kind==Species.MimicBloom && m.Hunger>.34f && m.Food!=null &&
                Vector3.Distance(a.At,m.Food.Point)<=a.D.Sight)Feed(a,m.Food,dt);
            a.Fasting=m.Hunger>=.995f?a.Fasting+dt:0;
            if(Starvation && a.Fasting>Profile.Grace)
                a.Life.Apply(new DamageInfo(Profile.StarveDamage*dt,DamageType.Environmental,id:"Starvation"));
        }
        public void Step()
        {
            if(Time.timeScale>0 && _running) Clock.One(Tick);
        }
        public void Update(float dt)
        {
            if(Time.timeScale>0 && _running) Clock.Advance(dt,Tick);
        }
        private void Tick()
        {
            double start=Time.realtimeSinceStartupAsDouble;
            Volley.Tick(EcologyClock.Step);
            Data.Seconds=Clock.Now;Data.Steps=Clock.Steps;
            bool needs=Clock.Due(Profile.Needs);
            var eye=Pop.World.Player.View.transform.position;
            double before=MovementMs;
            MovementMs=0;
            foreach(var a in Pop.All)
            {
                a.Reduced=(eye-a.At).sqrMagnitude>Profile.Near*Profile.Near;
                if(needs && !a.Paused && !a.Life.Dead) Needs(a,Profile.Needs);
                a.Tick(EcologyClock.Step);
                if(!a.Life.Dead) Track(a);
            }
            MovementMs=Mathf.Lerp((float)before,MovementMs,.06f);
            if(Clock.Due(Profile.Renew)) Renew(Profile.Renew);
            if(Clock.Due(Profile.Survey))
            {
                foreach(var r in Regions) r.Shock=Mathf.Max(0,r.Shock-Profile.Calming*Profile.Survey);
                Survey();
            }
            if(!Pop.Lab && Migration && Clock.Due(Profile.Dispersal)) Disperse();
            if(!Pop.Lab && Reproduction && Clock.Due(Profile.Breeding)) Breed();
            if(Clock.Due(Profile.Census)){Survey();Data.Record(Pop.Foods);}
            TickMs=Mathf.Lerp(TickMs,(float)(Time.realtimeSinceStartupAsDouble-start)*1000,.06f);
        }
    }
}
