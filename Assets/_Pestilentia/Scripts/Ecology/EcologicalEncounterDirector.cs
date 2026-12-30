using UnityEngine;
using Pestilentia.Procedural;
namespace Pestilentia.Ecology
{
    // No live spawning. A lopsided region remains the ecosystem's responsibility.
    internal sealed class EcologicalEncounterDirector
    {
        private readonly Population _pop;
        private readonly int _rotation;
        public int Budget { get; }
        public int Crowded {get;private set;}
        public EcologicalEncounterDirector(Population pop)
        {
            _pop=pop;
            var roll=pop.World.Graph.Random(1823,7);
            _rotation=roll.Pick(4);
            var range=pop.World.Profiles[pop.World.ProfileIndex].NewThreats;
            int low=Mathf.Clamp(range.x,0,4),high=Mathf.Clamp(range.y,low,4);
            Budget=Campaign.Departure.Restore?.Story.Variant==0 || pop.World.Graph.Legacy ? 0 :
                Mathf.Min(pop.Eco.Profile.Limit/8,low+roll.Pick(high-low+1));
        }
        public static bool Habitat(Species kind,RegionNode n)
        {
            if((int)kind<9)return true;
            if(n.Id<=1 || n.Stratified && (n.Band<2 || RegionAtmosphere.For(n)==Archetype.QuietShelter))return false;
            if(kind==Species.SiphonWraith)return n.X*n.Z>=84 && (!n.Stratified || n.Band>=3);
            return kind!=Species.BroodSentinel || !n.Stratified || n.Band>=3;
        }
        public Meal Nursery(RegionNode n,Vector3 at)
        {
            Meal best=null;
            float distance=4;
            foreach(var f in _pop.Foods)
            {
                if(f.Room!=n.Id || f.Kind is not (FoodKind.Veil or FoodKind.Crown) || f.Amount<=0)continue;
                float next=Vector3.Distance(at,f.Point);
                if(next<distance){distance=next;best=f;}
            }
            return best;
        }
        int Pressure(int room)
        {
            int count=0;
            foreach(var a in _pop.All)
                if(a.Region==room && !a.Life.Dead && (a.D.Predator || a.D.Territory>0))count++;
            return count;
        }
        public void Monitor()
        {
            Crowded=0;
            foreach(var n in _pop.World.Graph.Nodes)if(Pressure(n.Id)>3)Crowded++;
        }
        public void Populate()
        {
            var g=_pop.World.Graph;
            var roll=g.Random(1801,11);
            int added=0;
            for(int i=0;i<4 && added<Budget;i++)
            {
                var kind=(Species)(9+(_rotation+i)%4);
                if(_pop.Eco.Profile.For(kind).Initial<=0)continue;
                int start=roll.Pick(g.Nodes.Count);
                for(int j=0;j<g.Nodes.Count;j++)
                {
                    var n=g.Nodes[(start+j)%g.Nodes.Count];
                    if(!Habitat(kind,n) || Pressure(n.Id)>=(n.Band>=4?2:1))continue;
                    if(!_pop.Spawn(kind,n.Id))continue;
                    added++;break;
                }
            }
        }
    }
}
