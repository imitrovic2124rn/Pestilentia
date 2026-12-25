using System;
using UnityEngine;

namespace Pestilentia.Procedural
{
    public sealed class RegionTracker
    {
        public RegionNode Current { get; private set; }
        public RegionNode Previous { get; private set; }
        public string Biome { get; private set; }
        public event Action<RegionNode> Entered,Exited;
        public void Reset()
        {
            if(Current!=null) Exited?.Invoke(Current);
            Current=Previous=null;
            Biome=null;
        }
        public void Locate(LevelGraph graph,Vector3 position)
        {
            // Retain the source in a tunnel until passing the midpoint by 0.8 m.
            float Distance(RegionNode n)
            {
                var d=n.Center-position;
                return Mathf.Sqrt(d.x*d.x+d.z*d.z);
            }
            RegionNode next=Current;
            float best=Current==null?float.PositiveInfinity:Distance(Current)-1.6f;
            foreach(var n in graph.Nodes)
            {
                float dist=Distance(n);
                if(dist<best) { best=dist; next=n; }
            }
            if(Current==next) return;
            Previous=Current;
            if(Previous!=null) Exited?.Invoke(Previous);
            Current=next;
            Biome=graph.Biome;
            Entered?.Invoke(next);
        }
    }
}
