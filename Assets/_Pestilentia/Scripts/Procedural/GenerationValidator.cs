using System;
using System.Collections.Generic;
using UnityEngine;
using Pestilentia.Player;

namespace Pestilentia.Procedural
{
    public static class GenerationValidator
    {
        private static void Require(bool valid,string reason)
        {
            if(!valid) throw new InvalidOperationException(reason);
        }
        public static void Profile(WorldGenerationProfile p)
        {
            Require(p && p.Biome && p.Biome.Hazards!=null && p.Biome.Hazards.Length>0,"Missing biome or hazard set");
            Require(p.Biome.View && p.Biome.Supplies!=null && p.Biome.Supplies.Length==6,"Missing biome resources");
            foreach(var material in p.Biome.Palette) Require(material,"Missing biome surface");
            var zones=p.Biome.Zones;
            Require(zones!=null && zones.Length==(int)Archetype.MembraneGrotto+1,"Missing regional settings");
            for(int i=0;i<zones.Length;i++)
                Require((int)zones[i].Type==i && zones[i].Fog>0 && zones[i].Colonies>=0 && zones[i].Spores>=0,"Invalid atmosphere "+i);
            for(int i=0;i<p.Biome.Supplies.Length;i++)
                Require(p.Biome.Supplies[i] && (int)p.Biome.Supplies[i].Kind==i,"Wrong resource slot "+i);
            Require(p.MainLength>=5 && p.Regions.x>p.MainLength && p.Regions.y>=p.Regions.x && p.Regions.y<=48 &&
                p.BranchDepth>=1 && p.BranchDepth<=6 && p.Attempts>=1 && p.Attempts<=12,"Invalid region or retry limits");
            Require(p.Radii.x>=8 && p.Radii.y>=10 && p.Radii.y>=p.Radii.x && p.Radii.y<=16 &&
                p.Widths.x>=3.6f && p.Widths.y>=p.Widths.x && p.Widths.y<=6.5f &&
                p.Separation>=12 && p.Separation<=32 && p.Elevation>=0 && p.Elevation<=12,"Invalid spatial limits");
            foreach(float v in new[]{p.Decoration,p.Hazards,p.Resources,p.OptionalChance,p.BranchChance,p.Loops})
                Require(v>=0 && v<=1,"Invalid probability");
        }
        public static void Plan(LevelGraph g,WorldGenerationProfile p)
        {
            int count=g.Nodes.Count;
            Require(count>=p.Regions.x && count<=p.Regions.y && g.Main==p.MainLength,"Region count or main length");
            var seen=new HashSet<(int,int)>();
            for(int i=0;i<count;i++)
            {
                var n=g.Nodes[i];
                Require(n.Id==i && (n.Role==Role.Crash)==(i==0) && (n.Role==Role.Exit)==(i==g.Main-1) &&
                    (uint)n.Role<=(uint)Role.Exit && n.Depth>=0 && n.Depth<=p.BranchDepth && (n.Depth==0)==(i<g.Main),"Invalid node "+i);
                Require(n.X>=p.Radii.x && n.X<=p.Radii.y && n.Z>=p.Radii.x && n.Z<=p.Radii.y &&
                    (g.Legacy?Mathf.Abs(n.Center.y)<=p.Elevation:n.Band>=0 && n.Band<=5 && Mathf.Abs(n.Center.y)<=g.Main*(3.3f+p.Elevation)+3),"Invalid bounds "+i);
                for(int j=0;j<i;j++)
                {
                    var b=g.Nodes[j]; var d=n.Center-b.Center;
                    Require(Mathf.Abs(d.x)>=n.X+b.X+p.Separation-.001f || Mathf.Abs(d.z)>=n.Z+b.Z+p.Separation-.001f,"Overlap "+i);
                }
                foreach(var anchor in n.Anchors)
                {
                    var offset=anchor.At-n.Center;
                    Require(anchor.Radius>0 && Mathf.Abs(offset.y)<.001f && Mathf.Abs(offset.x)<=n.X+.001f &&
                        Mathf.Abs(offset.z)<=n.Z+.001f,"Anchor out of bounds "+i);
                    foreach(var site in n.Sites) Require(Vector3.Distance(anchor.At,site.At)>=anchor.Radius+site.Radius,"Anchor obstructed "+i);
                }
                foreach(var s in n.Sites)
                {
                    var local=s.At-n.Center;
                    if(s.Kind==SiteKind.Supply)
                        Require(s.Variant>=0 && s.Variant<p.Biome.Supplies.Length &&
                            (i==0 || s.Variant==(int)Survival.Resource.Sample ||
                             n.Role==Role.Cache && s.Variant==(int)Survival.Resource.Repair),"Unjustified supplies "+i);
                    if(s.Kind==SiteKind.Hazard)
                        Require((n.Role==Role.Risk || n.Depth>0 || n.Role==Role.Clearing) &&
                            Array.IndexOf(p.Biome.Hazards,(Survival.HazardKind)s.Variant)>=0,"Hazard category "+i);
                    Require(Mathf.Abs(local.y)<.001f && Mathf.Abs(local.x)+s.Radius<=n.X &&
                        Mathf.Abs(local.z)+s.Radius<=n.Z && (i!=0 || s.Kind!=SiteKind.Hazard),"Invalid site "+i);
                    if(i!=0 && s.Kind!=SiteKind.Gate)
                    {
                        var v=s.At-n.Center;
                        Require(Mathf.Min(Mathf.Abs(v.x),Mathf.Abs(v.z))>=1.35f+s.Radius,"Blocked lane "+i);
                    }
                }
            }
            Require(g.Nodes[0].Sites.Exists(s=>s.Kind==SiteKind.Console) &&
                g.Nodes[0].Sites.FindAll(s=>s.Kind==SiteKind.Supply).Count==2 &&
                g.Exit.Sites.Exists(s=>s.Kind==SiteKind.Gate),"Missing destination or supplies");
            foreach(var l in g.Links)
            {
                Require(l.A>=0 && l.B>=0 && l.A<count && l.B<count && l.A!=l.B &&
                    seen.Add((Math.Min(l.A,l.B),Math.Max(l.A,l.B))),"Invalid edge");
                var a=g.Nodes[l.A]; var b=g.Nodes[l.B];
                var step=b.Cell-a.Cell;
                var dir=new Vector3(step.x,0,step.y);
                Require(step.sqrMagnitude==1 && a.Neighbors.Contains(b.Id) && b.Neighbors.Contains(a.Id) &&
                    l.Width>=p.Widths.x && l.Width<=p.Widths.y && l.Path.Length==11 &&
                    l.From==a.Center+dir*a.Extent(dir) && l.To==b.Center-dir*b.Extent(dir) &&
                    l.Path[0]==a.Center && l.Path[^1]==b.Center,"Invalid connection endpoints");
                if(!g.Legacy)
                {
                    Require((uint)l.Kind<6 && (l.Kind==Passage.Shaft?l.Shelf.Length==7:l.Shelf.Length==0),"Invalid shelf");
                    for(int j=1;j<l.Shelf.Length;j++)
                    {
                        var stepUp=l.Shelf[j]-l.Shelf[j-1];
                        Require(Mathf.Abs(stepUp.y)<.64f*Vector3.Dot(stepUp,dir),"Shelf slope");
                    }
                }
                for(int i=2;i<=9;i++)
                {
                    var delta=l.Path[i]-l.Path[i-1];
                    float run=Vector3.Dot(delta,dir);
                    Require(run>0 && Mathf.Abs(delta.y)<=run*.45f &&
                        Mathf.Abs(Vector3.Dot(l.Path[i]-l.From,Vector3.Cross(Vector3.up,dir)))<=2.2f,"Unsafe tunnel "+a.Id);
                }
            }
            // Every node must have a chain back to entry through validated links.
            for(int i=1;i<count;i++)
            {
                var n=g.Nodes[i];
                Require(i<g.Main?seen.Contains((i-1,i)):n.Neighbors.Exists(j=>j>=0 && j<i &&
                    seen.Contains((j,i)) && g.Nodes[j].Depth==n.Depth-1),"Disconnected node "+i);
            }
        }

        public static void Physical(LevelGraph g,PlayerMovementProfile human,Action<Vector3> mark)
        {
            Physics.SyncTransforms();
            Require(human && human.Radius>0 && human.Height>=2*human.Radius && human.Step>0 &&
                human.Slope>0 && human.JumpHeight>=0,"Invalid traversal dimensions");
            int staticSolids=human.Solids & ~LayerMask.GetMask("Creature");
            int mask=staticSolids|LayerMask.GetMask("Pickup","Trigger");
            void Check(Vector3 point,float radius,float height)
            {
                mark(point);
                Require(Physics.Raycast(point+Vector3.up*.45f,Vector3.down,out var hit,.85f,staticSolids,QueryTriggerInteraction.Ignore)
                    && Mathf.Abs(hit.point.y-point.y)<=human.Step && Vector3.Angle(hit.normal,Vector3.up)<human.Slope,"Missing or steep floor at "+point);
                float lift=.05f+radius*(1/Mathf.Max(.65f,hit.normal.y)-1);
                Require(!Physics.CheckCapsule(hit.point+Vector3.up*(radius+lift),hit.point+Vector3.up*(height-radius+lift),
                    radius,mask,QueryTriggerInteraction.Collide),"Obstruction at "+point);
            }
            void Walk(Vector3 a,Vector3 b)
            {
                int steps=Mathf.CeilToInt(Vector3.Distance(a,b)/Mathf.Min(.32f,human.Radius));
                for(int i=0;i<=steps;i++) Check(Vector3.Lerp(a,b,i/(float)steps),human.Radius+.08f,human.Height+.12f);
            }
            Walk(g.Spawn,Vector3.zero);
            foreach(var l in g.Links)
                for(int i=1;i<l.Path.Length;i++) Walk(l.Path[i-1],l.Path[i]);
            Walk(g.Exit.Center,g.Exit.Center+Vector3.forward*2.6f);
            foreach(var n in g.Nodes)
            {
                foreach(var a in n.Anchors) Check(a.At,a.Radius,2.6f);
                foreach(var s in n.Sites)
                {
                    if(s.Kind!=SiteKind.Supply && s.Kind!=SiteKind.Console) continue;
                    var approach=Vector3.MoveTowards(s.At,n.Center,1.15f);
                    Walk(n.Center,approach);
                }
            }
        }
    }
}
