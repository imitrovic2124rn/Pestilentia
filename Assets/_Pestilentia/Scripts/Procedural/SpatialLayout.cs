using UnityEngine;

namespace Pestilentia.Procedural
{
    internal static class SpatialLayout
    {
        private static Passage Select(LevelGraph g,WorldGenerationProfile p,Link link,RegionNode a,RegionNode b,float span)
        {
            // Authored beats fix the shaft, rising gallery, terraces and one crossing. Other terrain is scored.
            if(b.Depth==0 && b.Id<=6)return b.Id switch{
                1=>Passage.Tunnel,2=>Passage.Cleft,3=>Passage.Shaft,4=>Passage.Gallery,
                5=>Passage.Terrace,_=>Passage.Bridge};
            float slope=Mathf.Abs(b.Center.y-a.Center.y)/span;
            var draw=g.Random(818,b.Id+a.Id*73);
            Passage choice=Passage.Tunnel;
            float sum=0;
            for(int i=0;i<6;i++)
            {
                var kind=(Passage)i;
                if(kind==Passage.Bridge || kind==Passage.Shaft && (span<24 || slope>.19f || a.Roof && b.Roof) ||
                    kind==Passage.Gallery && link.Width<4.6f || kind==Passage.Terrace && slope>.25f ||
                    kind==Passage.Cleft && (a.Role==Role.Risk || b.Role==Role.Exit))continue;
                float weight=i<p.PassageWeights.Length?Mathf.Max(0,p.PassageWeights[i]):1;
                if(kind==Passage.Tunnel && b.Roof || kind==Passage.Cleft && a.Shape==Shape.Canyon ||
                    kind==Passage.Gallery && b.Role==Role.Cache)weight*=1.75f;
                foreach(var prior in g.Links)
                {
                    if(prior==link)break;
                    if(prior.Kind==kind && (prior.B==link.A || prior.A==link.A))weight*=1-Mathf.Clamp01(p.RepeatPenalty);
                }
                sum+=weight;
                if(draw.Range(0,sum)<weight)choice=kind;
            }
            return choice;
        }
        public static void Place(LevelGraph g,WorldGenerationProfile p)
        {
            float pitch=2*p.Radii.y+p.Separation+(g.Legacy?0:9);
            var rng=g.Random(2);
            foreach(var n in g.Nodes)
            {
                n.Shape=n.Role switch {
                    Role.Crash=>Shape.Basin, Role.Passage=>Shape.Canyon, Role.Clearing=>Shape.Clearing,
                    Role.Landmark or Role.Exit=>Shape.Cathedral,_=>rng.Chance(.55f)?Shape.Cave:Shape.Clearing };
                float Size()=>rng.Range(p.Radii.x,p.Radii.y);
                n.X=n.Role==Role.Crash || n.Shape==Shape.Cathedral?p.Radii.y:n.Shape==Shape.Canyon?p.Radii.x:Size();
                n.Z=n.Role==Role.Crash || n.Shape==Shape.Canyon?p.Radii.y:Size();
                float y=n.Id==0 || g.Fallback?0:rng.Range(-p.Elevation,p.Elevation);
                if(!g.Legacy)
                {
                    n.Stratified=true;
                    n.Route=n.Depth==0?n.Id:g.Nodes[n.Neighbors[0]].Route;
                    n.Band=n.Id==0?0:Mathf.Clamp(Mathf.RoundToInt(5f*n.Route/(g.Main-1)),1,5);
                    // A pocket of higher ground interrupts the descent. Branches have independent relief.
                    float tier=n.Route==4?2.55f:n.Route>4?n.Route-1:n.Route;
                    float drop=g.Fallback?3.2f:(2.6f+p.Elevation*.62f)*p.Descent;
                    y=-drop*tier+(n.Depth==0?0:g.Random(819,n.Id).Range(-2.2f,2.2f));
                }
                n.Center=new Vector3(n.Cell.x*pitch,y,n.Cell.y*pitch);
            }
            if(!g.Legacy)
            {
                // A secondary loop must not cut across a fault steeper than a human can walk.
                for(int i=g.Links.Count-1;i>=0;i--)
                {
                    var l=g.Links[i];var a=g.Nodes[l.A];var b=g.Nodes[l.B];
                    if(a.Depth==0 || b.Id==a.Neighbors[0] || Mathf.Abs(a.Center.y-b.Center.y)<7)continue;
                    a.Neighbors.Remove(b.Id);b.Neighbors.Remove(a.Id);g.Links.RemoveAt(i);
                }
            }
            foreach(var link in g.Links)
            {
                var a=g.Nodes[link.A]; var b=g.Nodes[link.B];
                var dir=Vector3.Scale(b.Center-a.Center,new Vector3(1,0,1)).normalized;
                var start=a.Center+dir*a.Extent(dir);
                var end=b.Center-dir*b.Extent(dir);
                link.Width=rng.Range(p.Widths.x,p.Widths.y);
                link.Kind=g.Legacy?(link.B%3==1 || link.Width>5.8f?Passage.Bridge:Passage.Tunnel):
                    Select(g,p,link,a,b,Vector3.Dot(end-start,dir));
                if(!g.Legacy && link.Kind==Passage.Cleft)link.Width=p.Widths.x;
                float bend=g.Fallback?0:rng.Range(-2.1f,2.1f);
                // Reserve grade for the arch after accounting for the portal height difference.
                float length=Vector3.Dot(end-start,dir);
                float budget=Mathf.Max(0,.39f*length-Mathf.Abs(end.y-start.y));
                float arch=g.Fallback || link.Kind==Passage.Shaft?0:Mathf.Min(2.25f,budget/Mathf.PI)*(link.Bridge?1:-.54f);
                var path=link.Path=new Vector3[11];
                path[0]=a.Center; path[1]=start; path[9]=end; path[10]=b.Center;
                for(int i=1;i<8;i++)
                {
                    float t=i/8f;
                    float grade=t;
                    if(!g.Legacy && link.Kind==Passage.Terrace && Mathf.Abs(end.y-start.y)<length*.26f)
                    {
                        grade=t+(i%2==0?0:.065f);
                        arch=0;
                    }
                    path[i+1]=Vector3.Lerp(start,end,t)+Vector3.up*((end.y-start.y)*(grade-t))+Vector3.up*(arch*Mathf.Sin(Mathf.PI*t))+Vector3.Cross(Vector3.up,dir)*(bend*4*t*(1-t));
                }
                if(link.Kind==Passage.Shaft)
                {
                    link.Shelf=new Vector3[7];
                    var side=Vector3.Cross(Vector3.up,dir);
                    for(int i=0;i<7;i++)
                    {
                        float lift=i switch{2=>.91f,3=>1.82f,4=>1.47f,5=>.73f,_=>0};
                        link.Shelf[i]=path[i+2]+side*(link.Width*.5f+1.6f)+Vector3.up*lift;
                    }
                }
            }
        }
    }
}
