using UnityEngine;
using Pestilentia.Survival;

namespace Pestilentia.Procedural
{
    internal static class Placement
    {
        internal static bool Fits(RegionNode n,Vector3 point,float radius,Vector3? ignore=null,float extent=.66f)
        {
            var d=point-n.Center;
            if(Mathf.Abs(d.y)>.01f || Mathf.Abs(d.x)<radius+1.35f || Mathf.Abs(d.z)<radius+1.35f ||
                Mathf.Abs(d.x)+radius>n.X*extent || Mathf.Abs(d.z)+radius>n.Z*extent) return false;
            foreach(var s in n.Sites) if((!ignore.HasValue || s.At!=ignore.Value) && Vector3.Distance(point,s.At)<radius+s.Radius+.45f) return false;
            foreach(var a in n.Anchors) if(Vector3.Distance(point,a.At)<radius+a.Radius+.45f) return false;
            return true;
        }

        internal static void Fill(LevelGraph g,WorldGenerationProfile p)
        {
            foreach(var n in g.Nodes)
            {
                var resources=g.Random(3,n.Id); var risks=g.Random(4,n.Id);
                var decor=g.Random(5,n.Id); var habitats=g.Random(6,n.Id);
                void Add(SiteKind kind,Vector3 at,float size,int variant=0)
                {
                    n.Sites.Add(new Site(kind,at,size,variant));
                    if(kind==SiteKind.Supply) g.Resources++;
                    if(kind==SiteKind.Hazard) g.Hazards++;
                }
                bool Slot(ref Stream rng,float radius,out Vector3 at)
                {
                    int first=rng.Pick(4);
                    for(int j=0;j<4;j++)
                    {
                        int k=(j+first)%4;
                        at=n.Center+new Vector3((k%2==0?1:-1)*n.X*rng.Range(.41f,.46f),0,
                            (k<2?1:-1)*n.Z*rng.Range(.41f,.46f));
                        if(Fits(n,at,radius)) return true;
                    }
                    at=default;
                    return false;
                }
                if(n.Role==Role.Crash)
                {
                    Add(SiteKind.Capsule,new(-5,0,.5f),3.55f);
                    Add(SiteKind.Console,new(-2.1f,0,-1.7f),.6f);
                    Add(SiteKind.Supply,new(2.1f,0,-2.3f),.4f,(int)Resource.Medical);
                    Add(SiteKind.Supply,new(3.2f,0,-2.2f),.4f,(int)Resource.Pistol);
                    Add(SiteKind.Crown,new(5,0,4),2);
                }
                else if(n.Role==Role.Exit) Add(SiteKind.Gate,n.Center+Vector3.forward*4,2.6f);
                else
                {
                    if((n.Role==Role.Landmark || n.Role==Role.Clearing || n.Id==1) &&
                        Slot(ref decor,1.48f,out var landmark))
                        Add(n.Role==Role.Landmark?SiteKind.Crown:n.Id==1?SiteKind.Ribs:SiteKind.Spire,landmark,1.48f);
                    if((n.Role==Role.Risk || n.Depth>0 || n.Role==Role.Clearing) &&
                        risks.Chance(n.Role==Role.Risk && p.Hazards>0?1:p.Hazards*DepthBands.At(n).Risk) && Slot(ref risks,1.45f,out var danger))
                    {
                        var allowed=p.Biome.Hazards;
                        var kind=allowed[risks.Pick(allowed.Length)];
                        Add(SiteKind.Hazard,danger,1.45f,(int)kind);
                    }
                    if((n.Role==Role.Cache || n.Role==Role.Risk || n.Role==Role.Exploration) &&
                        resources.Chance(n.Role==Role.Cache && p.Resources>0?1:p.Resources*DepthBands.At(n).Stock) && Slot(ref resources,.62f,out var cache))
                    {
                        bool debris=n.Role==Role.Cache && resources.Chance(.5f);
                        Add(SiteKind.Supply,cache,.62f,(int)(debris?Resource.Repair:Resource.Sample));
                    }
                }
                if(Slot(ref habitats,.85f,out var habitat))
                {
                    n.Anchors.Add(new Anchor{Kind=n.Role==Role.Cache?Habitat.Resource:n.Roof?
                        (habitats.Chance(.5f)?Habitat.Nest:Habitat.Shelter):habitats.Chance(.5f)?Habitat.Small:Habitat.Large,
                        At=habitat,Radius=.85f});
                    g.Anchors++;
                }
                for(int j=0;j<4;j++)
                    if(decor.Chance(p.Decoration) && Slot(ref decor,.9f,out var spot))
                        Add(decor.Chance(.5f)?SiteKind.Rock:SiteKind.Growth,spot,.9f);
            }
            foreach(var l in g.Links)
            {
                g.Nodes[l.A].Anchors.Add(new Anchor{Kind=Habitat.Crossing,At=l.From,Radius=.65f});
                g.Anchors++;
            }
        }
    }
}
