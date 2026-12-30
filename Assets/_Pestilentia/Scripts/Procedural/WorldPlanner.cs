using System;
using System.Diagnostics;

namespace Pestilentia.Procedural
{
    public sealed class WorldPlanner
    {
        public double TopologyMs,LayoutMs,PlacementMs;
        public int Attempts;
        public string LastFailure;
        public LevelGraph Generate(WorldGenerationProfile p,int seed,bool legacy=false)
        {
            GenerationValidator.Profile(p);
            var watch=new Stopwatch();
            for(int i=0;i<=p.Attempts;i++)
            {
                Attempts=i+1;
                watch.Restart();
                var graph=Topology.Create(p,seed,i,i==p.Attempts);
                graph.Legacy=legacy;
                TopologyMs+=watch.Elapsed.TotalMilliseconds;
                watch.Restart();
                SpatialLayout.Place(graph,p);
                LayoutMs+=watch.Elapsed.TotalMilliseconds;
                watch.Restart();
                Placement.Fill(graph,p);
                PlacementMs+=watch.Elapsed.TotalMilliseconds;
                try { GenerationValidator.Plan(graph,p); return graph; }
                catch(InvalidOperationException ex) { LastFailure=ex.Message; }
            }
            throw new InvalidOperationException($"Seed {seed}, layout exhausted after {Attempts} attempts. {LastFailure}");
        }
    }
}
