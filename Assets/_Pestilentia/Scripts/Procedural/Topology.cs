using UnityEngine;
using System.Collections.Generic;

namespace Pestilentia.Procedural
{
    internal static class Topology
    {
        internal static LevelGraph Create(WorldGenerationProfile p,int seed,int attempt,bool fallback)
        {
            var g=new LevelGraph{Seed=seed,Main=p.MainLength,Attempt=attempt,Fallback=fallback,Biome=p.Biome.Id};
            var rng=g.Random(1);
            var cells=new Dictionary<Vector2Int,int>();
            void Add(Vector2Int cell,Role role,int parent,int depth)
            {
                int id=g.Nodes.Count;
                cells.Add(cell,id);
                g.Nodes.Add(new RegionNode {Id=id,Cell=cell,Role=role,Depth=depth});
                if(parent>=0) g.Connect(parent,id);
                if(depth==1) g.Branches++;
            }
            Vector2Int pos=default;
            bool turned=false;
            for(int i=0;i<g.Main;i++)
            {
                if(i>0)
                {
                    turned=!fallback && i>1 && i<g.Main-1 && !turned && rng.Chance(.48f);
                    pos+=turned?(rng.Chance(.5f)?Vector2Int.left:Vector2Int.right):Vector2Int.up;
                }
                Role role=i==0?Role.Crash:i==g.Main-1?Role.Exit:i==g.Main-2?Role.Landmark:
                    i==g.Main-3?Role.Risk:i==1?Role.Exploration:i%2==0?Role.Passage:Role.Clearing;
                Add(pos,role,i-1,0);
            }
            var dirs=new[]{Vector2Int.right,Vector2Int.left,Vector2Int.up,Vector2Int.down};
            int limit=fallback?p.Regions.x:p.Regions.x+rng.Pick(p.Regions.y-p.Regions.x+1);
            var options=new List<(int parent,Vector2Int cell)>();
            while(g.Nodes.Count<limit)
            {
                if(g.Nodes.Count>=p.Regions.x && !rng.Chance(p.OptionalChance)) break;
                options.Clear();
                foreach(var n in g.Nodes)
                {
                    if(n.Id==0 || n.Id==g.Main-1 || n.Depth>=p.BranchDepth) continue;
                    foreach(var d in dirs)
                    {
                        var cell=n.Cell+d;
                        if(cell.y>=0 && cell!=pos+Vector2Int.up && !cells.ContainsKey(cell)) options.Add((n.Id,cell));
                    }
                }
                if(options.Count==0) break;
                var pick=options[rng.Pick(options.Count)];
                bool newBranch=rng.Chance(p.BranchChance);
                for(int i=0;i<8 && (g.Nodes[pick.parent].Depth==0)!=newBranch;i++) pick=options[rng.Pick(options.Count)];
                Add(pick.cell,rng.Chance(.6f)?Role.Cache:Role.Exploration,pick.parent,g.Nodes[pick.parent].Depth+1);
            }
            if(!fallback) foreach(var n in g.Nodes)
                if(n.Depth>0) foreach(var d in dirs)
                    if(cells.TryGetValue(n.Cell+d,out int j) && j>0 && j<n.Id && j!=g.Main-1 &&
                        !n.Neighbors.Contains(j) && rng.Chance(p.Loops)) g.Connect(n.Id,j);
            return g;
        }
    }
}
