using UnityEngine;

namespace Pestilentia.Procedural
{
    internal static class SpatialLayout
    {
        public static void Place(LevelGraph g,WorldGenerationProfile p)
        {
            float pitch=2*p.Radii.y+p.Separation;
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
                n.Center=new Vector3(n.Cell.x*pitch,y,n.Cell.y*pitch);
            }
            foreach(var link in g.Links)
            {
                var a=g.Nodes[link.A]; var b=g.Nodes[link.B];
                var dir=Vector3.Scale(b.Center-a.Center,new Vector3(1,0,1)).normalized;
                var start=a.Center+dir*a.Extent(dir);
                var end=b.Center-dir*b.Extent(dir);
                link.Width=rng.Range(p.Widths.x,p.Widths.y);
                float bend=g.Fallback?0:rng.Range(-2.1f,2.1f);
                var path=link.Path=new Vector3[11];
                path[0]=a.Center; path[1]=start; path[9]=end; path[10]=b.Center;
                for(int i=1;i<8;i++)
                {
                    float t=i/8f;
                    path[i+1]=Vector3.Lerp(start,end,t)+Vector3.Cross(Vector3.up,dir)*(bend*4*t*(1-t));
                }
            }
        }
    }
}
