using UnityEngine;
using static Pestilentia.Procedural.StoneMesh;

namespace Pestilentia.Procedural
{
    internal static class HollowGeometry
    {
        private static readonly Vector3 Up=Vector3.up;
        public static void Build(LevelGraph graph,StoneMesh shell,StoneMesh detail,HollowDressing dressing)
        {
            foreach(var n in graph.Nodes) Chamber(graph,n,shell,detail,dressing);
            foreach(var link in graph.Links) BuildPassage(graph,link,shell,detail);
        }
        private static void Chamber(LevelGraph g,RegionNode n,StoneMesh m,StoneMesh trim,HollowDressing dressing)
        {
            var rng=g.Random(7,n.Id);
            var center=n.Center;
            var zone=RegionAtmosphere.For(n);
            var strata=g.Random(816,n.Id);
            var skin=g.Random(81,n.Id);
            float height=n.Shape==Shape.Cathedral?11:n.Shape==Shape.Canyon?9:n.Roof?7:5;
            // Adjacent sides share corner positions, and portal vertices are the exact tunnel cross section.
            foreach(var normal in new[]{Vector3.forward,Vector3.right,Vector3.back,Vector3.left})
            {
                Vector3 side=Vector3.Cross(Up,normal);
                float depth=n.Extent(normal), span=n.Extent(side);
                float width=0;
                bool onward=false;
                foreach(var l in g.Links)
                {
                    if(l.A!=n.Id && l.B!=n.Id) continue;
                    int other=l.A==n.Id?l.B:l.A;
                    if(Vector3.Dot(g.Nodes[other].Center-center,normal)<1) continue;
                    width=l.Width;
                    onward=n.Depth==0 && other==n.Id+1 && other<g.Main;
                }
                float half=width>0?width*.5f:span*.22f;
                Vector3 prev=default,prevInner=default,prevKnee=default,prevTop=default;
                for(int i=0;i<8;i++)
                {
                    bool corner=i==0 || i==7,lip=width>0 && (i==3 || i==4);
                    float t=(i<4?i:7-i)/3f;
                    float across=Mathf.Lerp(span*.69f,half,t)*(i<4?-1:1);
                    // Keep the fan's polar order even on the narrowest side.
                    float along=depth*(corner?.69f:lip?1:Mathf.Lerp(.69f,.95f,t)+rng.Range(-.055f,.045f));
                    var radial=normal*along+side*across;
                    var floor=center+radial+Up*(lip || corner?0:rng.Range(-.08f,.33f));
                    var inner=center+radial*.82f;
                    var knee=floor+Up*(corner?2:lip?2.2f:rng.Range(1.6f,3.5f))-normal*(corner||lip?0:rng.Range(-.15f,.55f));
                    var top=center+radial*(corner?1:lip?1:rng.Range(.77f,1))+Up*(corner?height:lip?5:height*rng.Range(.84f,1.16f));
                    if(i>0)
                    {
                        m.Tri(center,prevInner,inner,zone==Archetype.SporeBasin?Wet:Soil);
                        m.Quad(prevInner,prev,floor,inner,rng.Chance(.3f)?Crust:Soil);
                        if(i!=4 || width==0)
                        {
                            int baseMat=rng.Chance(.24f)?Crust:Stone;
                            m.Quad(prev,prevKnee,knee,floor,zone==Archetype.SporeBasin?Wet:baseMat);
                            m.Quad(prevKnee,prevTop,top,knee,rng.Chance(.18f)?Crust:Stone);
                            var inward=Vector3.Cross(prevKnee-prev,knee-prev).normalized;
                            var ledge=(prevKnee+knee)*.5f;
                            dressing.Support(n,(prev+prevKnee+knee)/3,inward);
                            LivingStone.Buttress(trim,n,prev,floor,prevKnee,knee,top,zone,ref strata);
                            if(zone==Archetype.MembraneGrotto)
                            {
                                var left=Vector3.Lerp(prevKnee,prevTop,.53f);
                                var right=Vector3.Lerp(knee,top,.53f);
                                HollowRelief.Septum(trim,left,right,inward,skin.Range(2.5f,4.3f),6);
                            }
                            if(zone==Archetype.VeinPassage || zone==Archetype.MembraneGrotto || skin.Chance(.27f))
                            {
                                var trunk=ledge+inward*.37f+Up*skin.Range(-1.1f,1);
                                HollowForms.Tube(trim,prevKnee,trunk,knee,.21f,.14f,Vein,6);
                                HollowForms.Tube(trim,(prevKnee+2*trunk+knee)*.25f,ledge+inward*.5f,prev,.106f,.04f,Cap);
                            }
                        }
                        else if(onward)
                        {
                            foreach(var v in new[]{prev,floor})
                            {
                                var p=v-normal*.38f;
                                trim.Form(p,p+Up*1.85f,.24f,.09f,Bone,5);
                                trim.Form(p+Up*1.5f,p+Up*2.25f,.16f,.02f,Glow,5);
                            }
                        }
                        if(i==4 && width>0)LivingStone.Portal(trim,prev,floor,normal,onward,zone,n.Id);
                        if(n.Roof) m.Tri(center+Up*(height+.8f),top,prevTop,Stone);
                    }
                    if(!corner && !lip)
                    {
                        var foot=Vector3.Lerp(inner,floor,.6f)-Up*.28f;
                        float h=rng.Range(.55f,2.8f);
                        m.Form(foot,foot+Up*h-normal*.28f,rng.Range(.35f,.84f),.13f,Stone,5);
                        if(rng.Chance(.54f))
                            HollowForms.Tube(trim,knee,knee-normal*.34f,knee+Up*.26f-normal*.45f,.24f,.11f,Cap,3);
                    }
                    prev=floor; prevInner=inner; prevKnee=knee; prevTop=top;
                }
            }
        }
        private static void BuildPassage(LevelGraph graph,Link link,StoneMesh m,StoneMesh trim)
        {
            var rng=graph.Random(8,link.A*64+link.B);
            Vector3 side=Vector3.Cross(Up,(link.To-link.From)).normalized;
            Vector3 left=default,right=default,highLeft=default,highRight=default;
            Vector3 shoulderL=default,shoulderR=default;
            bool covered=graph.Legacy?link.Width<5.35f:link.Kind is Passage.Tunnel or Passage.Terrace or Passage.Shaft;
            bool veins=graph.Nodes[link.A].Role==Role.Passage || graph.Nodes[link.B].Role==Role.Passage;
            var growth=graph.Random(82,link.A*64+link.B);
            for(int i=1;i<=9;i++)
            {
                bool end=i==1 || i==9;
                var p=link.Path[i];
                float radius=link.Width*.5f+(end?0:rng.Range(-.18f,.34f));
                var a=p-side*radius; var b=p+side*radius;
                var c=a+Up*(end?5:rng.Range(4.1f,6.4f))+side*(end?0:rng.Range(-.35f,.62f));
                var d=b+Up*(end?5:rng.Range(4.1f,6.4f))-side*(end?0:rng.Range(-.35f,.62f));
                var sl=end?a+Up*2.2f:a+Up*rng.Range(2.45f,3.15f)-side*rng.Range(.15f,.53f);
                var sr=end?b+Up*2.2f:b+Up*rng.Range(2.45f,3.15f)+side*rng.Range(.15f,.53f);
                if(!graph.Legacy && !end)
                {
                    float wave=Mathf.Sin(Mathf.PI*(i-1)/8);
                    if(link.Kind==Passage.Shaft)
                    {
                        c+=Up*wave*10-side*wave*3;d+=Up*wave*10+side*wave*3;
                        sl-=side*wave*2;sr+=side*wave*2;
                        if(i%2==1)HollowForms.Tube(trim,c,c+side*2-Up*4,sl,.21f,.09f,Vein,7);
                    }
                    if(link.Kind==Passage.Cleft){c+=Up*6+side*.7f;d+=Up*6-side*.7f;}
                    if(link.Kind==Passage.Gallery || link.Kind==Passage.Shaft)
                    {
                        a-=side*wave*2.4f;
                        if(link.Kind==Passage.Gallery)b+=side*wave*2.4f;
                        sl-=side*wave*2.4f;sr+=side*wave*2.4f;
                    }
                }
                if(link.Bridge && !end)
                {
                    float flare=2.2f*Mathf.Sin((i-1)*Mathf.PI/8);
                    sl-=side*flare;sr+=side*flare;
                }
                if(covered && !end)
                {
                    c+=side*.64f;
                    d-=side*.64f;
                    if(Vector3.Dot(d-c,side)<.55f) { c=p-side*.55f+Up*5; d=p+side*.55f+Up*5; }
                }
                if(link.Kind==Passage.Shaft && !end)
                {
                    b=p+side*(link.Width*.5f);
                    sr=b+side*3.85f+Up*5.2f;
                    var outside=link.Shelf[i-2]+side*1.6f;
                    if(i==2 || i==8)
                    {
                        m.Quad(b,outside,outside+Up*5,b+Up*5,Stone);
                        m.Quad(b,b+Up*5,outside+Up*5,outside,Stone);
                    }
                    if(i>=3)
                    {
                        var prior=link.Shelf[i-3];
                        var inside=link.Shelf[i-2]-side*1.6f;
                        var prevInside=prior-side*1.6f;var prevOutside=prior+side*1.6f;
                        m.Quad(prevInside,inside,outside,prevOutside,Bone);
                        m.Quad(right,b,inside,prevInside,Crust);
                        m.Quad(prevInside,inside,b,right,Crust);
                        m.Quad(prevOutside,outside,sr,shoulderR,Stone);
                        HollowForms.Tube(trim,prevOutside,Vector3.Lerp(prevOutside,outside,.5f)+Up*.19f,outside,.076f,.055f,Glow);
                    }
                }
                if(i>1)
                {
                    m.Quad(left,a,b,right,link.Bridge?Crust:Soil);
                    if(link.Kind!=Passage.Shaft)LivingStone.Crossing(m,trim,link,i,left,right,a,b,side,veins);
                    if(!link.Bridge)
                    {
                        m.Quad(left,shoulderL,sl,a,Stone);
                        if(link.Kind!=Passage.Shaft || i==2 || i==9)m.Quad(right,b,sr,shoulderR,Stone);
                    }
                    else
                    {
                        var pitL=shoulderL-side*1.8f-Up*7;
                        var pitR=shoulderR+side*1.8f-Up*7;
                        var farL=sl-side*1.8f-Up*7;
                        var farR=sr+side*1.8f-Up*7;
                        trim.Quad(pitL,shoulderL,sl,farL,Stone);
                        trim.Quad(pitR,farR,sr,shoulderR,Stone);
                        trim.Quad(pitL,farL,farR,pitR,Dark);
                        if(i%2==0)HollowForms.Tube(trim,sl,sl+side*.82f-Up*3,farL,.48f,.73f,Fibre,6);
                    }
                    m.Quad(shoulderL,highLeft,c,sl,Crust);
                    m.Quad(shoulderR,sr,d,highRight,Stone);
                    if(covered) m.Quad(highLeft,highRight,d,c,Crust);
                    if(!end && (graph.Legacy || link.Kind is Passage.Tunnel or Passage.Bridge) && (i%3==0 || veins && i%2==0))
                        LivingStone.Portal(trim,a,b,Vector3.Cross(side,Up),false,veins?Archetype.VeinPassage:Archetype.CalcifiedChamber,i);
                    if((veins || covered) && (graph.Legacy || link.Kind!=Passage.Shaft && link.Kind!=Passage.Cleft))
                    {
                        var middle=(sl+shoulderL)*.5f+side*.49f-Up*growth.Range(.3f,1.18f);
                        HollowForms.Tube(trim,shoulderL,middle,sl,.22f,.22f,Vein,6,6);
                        HollowForms.Tube(trim,shoulderR,(shoulderR+sr)*.5f-side*.53f+Up*.42f,sr,.16f,.16f,Vein);
                        HollowForms.Tube(trim,(shoulderL+2*middle+sl)*.25f,sl+side*.49f-Up,a,.115f,.052f,Cap);
                        if(i%2==0 && !end)
                        {
                            HollowForms.Tube(trim,sl,p+Up*5.65f,sr,.19f,.14f,Vein,9,6);
                            HollowForms.Tube(trim,sl+Up*.12f,p+Up*5.79f,sr+Up*.12f,.061f,.033f,Glow,9);
                            HollowForms.Veil(trim,sl,side,.7f,i%3);
                            if(veins) HollowRelief.Septum(trim,c,d,Vector3.Cross(side,Up),1.05f,7);
                        }
                    }
                }
                if(!end)
                {
                    var edge=i%2==0 || link.Kind==Passage.Shaft?a:b;
                    var inward=i%2==0?side:-side;
                    var top=edge+Up*rng.Range(1.2f,3.8f)+inward*.15f;
                    m.Form(edge-Up*.26f,top,.48f,.08f,Stone,5);
                    if(i%3==0)
                    {
                        var root=top-Up*.52f;
                        trim.Form(root,root+Up*.1f,.34f,.21f,Cap);
                        trim.Form(root-Up*.08f,root,.1f,.31f,Glow);
                    }
                }
                shoulderL=sl; shoulderR=sr;
                if(!end && i%2==0)
                {
                    var pos=(i%4==0?a:b)+Up*.75f;
                    trim.Form(pos,pos+Up*.62f,.19f,.05f,Glow,5);
                }
                left=a; right=b; highLeft=c; highRight=d;
            }
        }
    }
}
