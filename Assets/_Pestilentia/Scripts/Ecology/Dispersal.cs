using UnityEngine;
using Pestilentia.Procedural;

namespace Pestilentia.Ecology
{
    public sealed partial class Ecosystem
    {
        public bool CanBreed(Creature a)
        {
            var r=Regions[a.Region];
            return Reproduction && !a.Paused && !a.Life.Dead && a.Destination<0 && a.Age>=Profile.Maturity &&
                Clock.Now>=a.NextBirth && a.Eaten>=.2f && a.Life.Current>=a.D.Vitality*.7f && a.Mind.Hunger<.45f &&
                a.Mind.Fear<.3f && r.Quality>.42f && r.Load+a.Diet.Demand<=r.Capacity && Living<Profile.Limit &&
                (!a.D.Predator || r.Count[(int)Species.Skitter]>1);
        }
        public bool Offspring(Creature parent)
        {
            if(!CanBreed(parent) || !Pop.Spawn(parent.D.Kind,parent.Region,true)) return false;
            parent.NextBirth=Clock.Now+Profile.Cooldown;
            parent.Eaten=0;parent.Mind.Hunger+=.28f;
            return true;
        }
        private void Breed()
        {
            Survey();
            for(int i=Pop.All.Count-1;i>=0;i--)
            {
                var a=Pop.All[i];
                if(CanBreed(a) && a.Random.Chance(a.Diet.Fertility)) Offspring(a);
            }
        }
        private float Suitability(Creature a,HabitatState r)
        {
            float local=a.D.Predator?Mathf.Min(1,r.Count[0]*.5f):-r.Predators*a.D.Sensitivity;
            // Adjacent habitat only. A trace attracts the scavenger but does not locate a meal.
            if(a.D.Kind==Species.Bloodweaver && r.Corpses>0)local+=1.15f;
            return r.Quality-(a.D.Kind==Species.PaleWanderer?r.Shock*2:0)+local-r.Pressure*a.Diet.Competition-r.Hazard*.32f-
                (a.D.Territory>0?r.Territories*.23f:0);
        }
        public bool TryRoute(Creature a,Link l)
        {
            if(a.D.Kind is Species.MimicBloom or Species.CeilingLurker or Species.BroodSentinel)return false;
            if(!Migration || a.Paused || a.Life.Dead || a.Strike.Locked || a.Destination>=0 ||
               Clock.Now<a.NextMove || l.Closed || !Pop.World.Graph.Links.Contains(l) || (a.Region!=l.A && a.Region!=l.B)) return false;
            int id=a.Region==l.A?l.B:l.A;
            var n=Pop.World.Graph.Nodes[id];
            if(id==0 || !EcologicalEncounterDirector.Habitat(a.D.Kind,n) || !System.Array.Exists(a.D.Habitats,x=>x==Pop.World.Environment.Zone(n).Cover) ||
                !n.Anchors.Exists(x=>x.Kind!=Habitat.Crossing) || l.Width<2*a.D.Radius+.2f) return false;
            float altitude=a.D.Altitude>0?1.1f:0;
            for(int j=1;j<l.Path.Length;j++)
            {
                var u=l.Path[j-1];var v=l.Path[j];
                int count=Mathf.CeilToInt(Vector3.Distance(u,v)/.45f);
                for(int k=0;k<=count;k++)
                    if(!CreatureMotor.Fit(a.D,Vector3.Lerp(u,v,k/(float)count)+Vector3.up*altitude,out _)) return false;
            }
            a.Motor.Stop();a.Motor.Travel(l);
            if(a.Motor.Path.Count==0) return false;
            a.Destination=id;a.Started=Clock.Now;
            a.Mind.Food=null;a.Mind.Current=Act.Explore;
            Data.Log("Departure",a.Region,a,"to "+id);
            if(a.D.Territory>0) Data.Log("Abandon",a.Region,a,"migration");
            Survey();return true;
        }
        private void Disperse()
        {
            Survey();
            foreach(var a in Pop.All)
            {
                if(a.Paused || a.Life.Dead || a.Destination>=0 || Clock.Now<a.NextMove || a.Strike.Locked) continue;
                var r=Regions[a.Region];
                float stress=r.Pressure+r.Shock+r.Predators*(a.D.Predator?0:.5f)+a.Mind.Hunger*.52f;
                if(a.D.Territory>0 && r.Territories>1) stress+=.35f;
                if(a.D.Kind==Species.Bloodweaver && r.Corpses==0 && a.Mind.Hunger>.55f)stress+=.56f;
                if(a.D.Kind==Species.PaleWanderer)stress+=.41f+r.Shock;
                if(stress<Profile.MoveThreshold || !a.Random.Chance(Profile.MoveChance)) continue;
                float best=Suitability(a,r)+.08f;
                Link next=null;
                foreach(var l in Pop.World.Graph.Links)
                {
                    if(l.A!=r.Room && l.B!=r.Room) continue;
                    int id=l.A==r.Room?l.B:l.A;
                    var n=Pop.World.Graph.Nodes[id];
                    if(id==0 || !EcologicalEncounterDirector.Habitat(a.D.Kind,n) || !System.Array.Exists(a.D.Habitats,x=>x==Pop.World.Environment.Zone(n).Cover)) continue;
                    float score=Suitability(a,Regions[id]);
                    if(score>best){best=score;next=l;}
                }
                if(next!=null && TryRoute(a,next)) continue;
                if(a.D.Territory>0 && Clock.Now-a.TerritorySince>Profile.MoveCooldown)
                {
                    foreach(var f in Pop.Foods)
                    {
                        if(f.Room!=a.Region || f.Amount<.65f || a.Diet.Value(f.Kind)<=0 ||
                            Vector3.Distance(f.Point,a.Home)<a.D.Territory || !CreatureMotor.Fit(a.D,f.Point,out _)) continue;
                        Data.Log("Abandon",a.Region,a,"local competition");
                        a.Home=f.Point;a.TerritorySince=Clock.Now;
                        Data.Log("Establish",a.Region,a,"new feeding ground");break;
                    }
                }
            }
        }
        private void Establish(Creature a)
        {
            a.TerritorySince=Clock.Now;
            a.Home=a.At;
            float best=0;
            foreach(var f in Pop.Foods)
            {
                if(f.Room!=a.Region || f.Remains || a.Diet.Value(f.Kind)<=0 || f.Amount<=best) continue;
                var site=Vector3.MoveTowards(f.Point,a.Motor.Room.Center,1.25f);
                if(!CreatureMotor.Fit(a.D,site,out var place) ||
                   !CreatureSenses.Clear(place+Vector3.up*.5f,f.Point+Vector3.up*.2f)) continue;
                best=f.Amount;a.Home=place;
            }
            Data.Log("Establish",a.Region,a,"grazing",best,a.Home);
        }
        private void Track(Creature a)
        {
            if(a.Region!=a.Motor.Room.Id)
            {
                int from=a.Region,k=(int)a.D.Kind;
                Regions[from].Out[k]++;a.Region=a.Motor.Room.Id;Regions[a.Region].In[k]++;
                Data.Moves++;
                Data.Log("Arrival",a.Region,a,"from "+from);
                a.NextMove=Clock.Now+Profile.MoveCooldown;
                a.Home=a.At;a.TerritorySince=Clock.Now;
                if(a.D.Territory>0) Establish(a);
                Regions[a.Region].Nutrients=Mathf.Min(2,Regions[a.Region].Nutrients+a.Pollen);
                a.Pollen=0;
                Survey();
            }
            if(a.Destination<0) return;
            bool failed=Clock.Now-a.Started>60 || a.Motor.Path.Count==0 && a.Destination!=a.Region;
            if(!failed && a.Motor.Path.Count>0) return;
            if(failed){if(a.D.Territory>0) Establish(a);a.Motor.Stop();Data.Log("Cancelled",a.Region,a,"route blocked or interrupted");}
            a.NextMove=Clock.Now+Profile.MoveCooldown;a.Destination=-1;
            Survey();
        }
    }
}
