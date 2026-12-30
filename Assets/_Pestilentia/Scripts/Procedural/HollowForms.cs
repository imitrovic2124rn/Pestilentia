using UnityEngine;
using static UnityEngine.Mathf;
using static Pestilentia.Procedural.StoneMesh;

namespace Pestilentia.Procedural
{
    // Surface attachments use an explicit local frame. All dimensions are metres.
    internal static class HollowForms
    {
        private static readonly Vector3 U=Vector3.up;
        private static Vector3 Rad(float angle)=>new(Cos(angle),0,Sin(angle));

        internal static void Tube(StoneMesh m,Vector3 a,Vector3 mid,Vector3 b,float r,float tip,int mat,int steps=5,int sides=5)
        {
            var tangent=(b-a).normalized;
            var basis=Abs(tangent.y)>.8f?Vector3.forward:U;
            var right=Vector3.Cross(basis,tangent).normalized;
            var fore=Vector3.Cross(right,tangent);
            Vector3 Center(float t)=>Vector3.Lerp(Vector3.Lerp(a,mid,t),Vector3.Lerp(mid,b,t),t);
            Vector3 Ring(int i)=>right*Cos(i*2*PI/sides)+fore*Sin(i*2*PI/sides);
            for(int j=0;j<steps;j++)
            {
                float t=j/(float)steps,next=(j+1f)/steps;
                float w=Lerp(r,tip,t)*(j%2==0?1:.91f),v=Lerp(r,tip,next)*(j%2==0?.91f:1);
                var c=Center(t); var d=Center(next);
                for(int i=0;i<sides;i++)
                {
                    var x=Ring(i); var y=Ring(i+1);
                    m.Quad(c+x*w,d+x*v,d+y*v,c+y*w,mat);
                    if(j==0) m.Tri(c,c+x*w,c+y*w,mat);
                    if(j==steps-1) m.Tri(d,d+y*v,d+x*v,mat);
                }
            }
        }
        private static void Plate(StoneMesh m,Vector3 a,Vector3 b,Vector3 c,Vector3 d,int mat)
        {
            m.Quad(a,b,c,d,mat);
            if(mat!=Film && mat!=Glow) m.Quad(d,c,b,a,mat);
        }
        // Overlapping gill fans and hollow budding tubes. The surface normal controls the direction of spread.
        public static void Veil(StoneMesh m,Vector3 origin,Vector3 normal,float scale,int variant)
        {
            normal.Normalize();
            var x=Vector3.Cross(Abs(normal.y)>.85f?Vector3.forward:U,normal).normalized;
            var y=Vector3.Cross(normal,x);
            for(int i=0;i<4+variant;i++)
            {
                float t=i*2.4f;
                var side=x*Cos(t)+y*Sin(t);
                var across=Vector3.Cross(normal,side);
                var root=origin+side*(scale*.08f)-normal*.045f;
                float h=scale*(.64f+.27f*Sin(t*3))*(variant==1?1.24f:1);
                var neck=root+(normal*.48f+side*.3f)*h;
                var tip=root+(normal*(variant==2?.24f:.72f)+side*.82f)*h;
                float w=h*(variant==1?.14f:.3f);
                Tube(m,root,neck,tip,.08f*scale,.022f*scale,variant==2?Rot:Vein,3,4);
                Plate(m,root,neck-across*w,tip,neck+across*w,variant==2?Rot:Film);
                if(scale>.45f && variant!=2)
                {
                    var tail=tip-normal*h*.21f+side*.11f;
                    Tube(m,neck-across*w,tip+across*w*.51f,tail,.024f,.007f,Cap,3,4);
                    m.Segment(tail,tail-normal*.096f*scale,.031f*scale,.008f,Glow,4);
                }
                if((i&1)==0)
                {
                    var bud=tip+normal*scale*.14f;
                    Tube(m,tip,tip+normal*.04f,bud,scale*.035f,scale*.078f,variant==2?Pollen:Glow,2,5);
                }
            }
        }
        public static void Crown(StoneMesh shell,StoneMesh m,Vector3 p,float h,float heading,int variant)
        {
            var axis=Rad(heading); var cross=Rad(heading+PI*.5f);
            bool fallen=variant==2;
            var baseJoint=p+U*h*.34f+axis*.22f;
            var fork=p+U*h*.63f-axis*.26f;
            shell.Form(p,baseJoint,.77f,.4f,fallen?Rot:Fibre,8);
            shell.Form(baseJoint,fork,.4f,.58f,fallen?Rot:Fibre,8);
            for(int j=0;j<8;j++)
            {
                var dir=Rad(heading+j*PI*.25f);
                var root=p+dir*(1.24f+.16f*Cos(j*5))-.08f*U;
                Tube(m,root,p+dir*.54f+U*.46f,baseJoint+dir*.28f,.23f,.13f,fallen?Rot:Vein,5);
                Tube(m,baseJoint+dir*.31f,p+U*h*.46f+dir*.73f,fork+dir*.44f,.125f,.09f,
                    j%3==0?Bone:Cap,6);
                if(j%3==0) Veil(m,root+U*.18f,U,.54f,fallen?2:1);
            }
            if(fallen)
            {
                var broken=p+axis*1.3f+U*.6f;
                Tube(m,fork,fork+axis*1.2f,broken,.52f,.32f,Rot,5,7);
                for(int i=-2;i<=2;i++)
                {
                    var end=broken+cross*i*.28f+U*(.85f+.35f*Sin(i*12));
                    Tube(m,broken,broken+axis*.3f,end,.19f,.025f,Bone,4);
                    Veil(m,end-U*.23f,(U+cross*i).normalized,.52f,2);
                }
                return;
            }
            // A second whorl shelters the exposed vascular trunk.
            for(int leaf=0;leaf<7;leaf++)
            {
                float theta=heading+leaf*2.4f;
                var dir=Rad(theta);var tangent=Rad(theta+PI*.5f);
                var shoulder=fork+dir*.39f-U*(leaf%3)*.34f;
                var bow=shoulder+dir*(1.08f+.19f*Cos(theta))+tangent*.42f;
                var tail=bow+dir*.28f-U*(.67f+.48f*Sin(theta));
                Plate(m,shoulder,bow+tangent*.44f,tail,bow-tangent*.44f,Film);
                Tube(m,shoulder,bow+U*.63f,tail,.143f,.026f,Fibre,5);
                Tube(m,tail,tail-U*.32f,tail+dir*.08f-U*.79f,.043f,.011f,Vein,4);
                m.Form(tail-U*.91f,tail-U*.72f,.025f,.068f,Glow,6);
            }
            int heads=variant==1?2:1;
            for(int j=0;j<heads;j++)
            {
                var socket=p+U*h*(j==0?.76f:.65f)+axis*(heads==1?.16f:j==0?1.02f:-1.15f);
                Tube(m,fork-U*.13f,fork+axis*(j==0?.52f:-.65f)+U*.6f,socket,.56f,.48f,Fibre,5,7);
                float size=heads==1?1.26f:.81f;
                // A broken spiral of flared vanes around an open, luminous throat.
                for(int i=0;i<9;i++)
                {
                    float angle=heading+i*2*PI/9;
                    var outwards=Rad(angle); var side=Rad(angle+PI/2);
                    float reach=size*(1.47f+.42f*Sin(3*angle)+.2f*Cos(angle));
                    float height=size*(1.55f+.62f*Sin(angle+heading)+.4f*Cos(5*angle));
                    var foot=socket+outwards*(.23f*size);
                    var mid=socket+outwards*reach+U*height*.49f;
                    var tip=socket+outwards*(reach*.89f)+U*height+side*.39f*size;
                    var lip=mid+U*.29f*size;
                    var l=mid-side*.52f*size; var r=mid+side*.52f*size;
                    Plate(m,foot,l,tip,r,Cap);
                    Plate(m,foot,r,tip,lip,Film);
                    Tube(m,foot,mid+outwards*.59f,tip,.18f*size,.024f,Bone,5);
                    for(int k=0;k<3;k++)
                    {
                        var gill=Vector3.Lerp(l,r,k*.38f+.1f)-U*.11f;
                        Tube(m,foot-U*.14f,Vector3.Lerp(foot,gill,.6f)-U*.35f,gill,.074f*size,.027f,
                            k==1?Glow:Vein,4,4);
                    }
                    if(i%2==0)
                    {
                        var sail=mid-U*.8f+outwards*.54f;
                        Plate(m,foot-U*.22f,sail-side*.31f,sail+outwards*.49f+U*.44f,sail+side*.38f,Cap);
                        Tube(m,foot-U*.22f,sail-U*.39f,sail+outwards*.49f+U*.44f,.1f,.025f,Glow,4,4);
                        var bulb=mid-U*(size*(1.55f+.55f*Cos(i*4)));
                        Tube(m,mid,mid+outwards*.46f-U*.84f,bulb,.065f,.026f,Vein,5);
                        m.Form(bulb-U*.25f,bulb,.015f,.11f,Glow,5);
                    }
                }
                m.Form(socket,socket+U*.92f*size,.34f,.085f,Glow,7);
            }
        }
        public static void Fossil(StoneMesh shell,StoneMesh m,Vector3 p,float heading,float h)
        {
            shell.Form(p,p+U*h*.5f,.72f,.34f,Wet,7);
            // Offset, open whorls of mineralized chambers surrounding the missing central mass.
            for(int i=0;i<7;i++)
            {
                float angle=heading+i*2*PI/7;
                var r=Rad(angle); var t=Rad(angle+PI*.5f);
                float tall=h*(.7f+.22f*Sin(angle*2)+.08f*Cos(angle));
                var foot=p+r*.54f;
                var lip=p+U*tall*.55f+r*1.32f+t*.24f;
                var peak=p+U*tall+r*.51f+t*.91f;
                shell.Form(foot,lip,.32f,.22f,Bone,6);
                var shellEdge=Vector3.Lerp(foot,lip,.54f);
                for(int j=0;j<3;j++)
                {
                    var socket=shellEdge+U*.21f*j+r*.25f;
                    m.Form(socket-t*.16f,socket+t*.16f,.24f,.18f,Bone,6,.67f);
                    m.Form(socket+r*.12f,socket+r*.19f,.12f,.081f,Dark,5);
                }
                Tube(m,lip,lip+U*tall*.42f,peak,.23f,.045f,Bone,6,6);
                for(int k=1;k<=4;k++)
                {
                    var pad=Vector3.Lerp(foot,lip,k*.21f);
                    var fan=pad+t*(.65f+k*.065f)+r*.17f;
                    Plate(m,pad-U*.18f,fan,fan+U*.1f,pad+U*.22f,Bone);
                }
                if(i%2==0) Veil(m,lip+r*.14f,r,.61f,2);
            }
        }
        public static void Talus(StoneMesh shell,StoneMesh m,Vector3 p,float size,ref Stream rng)
        {
            for(int i=0;i<5;i++)
            {
                var axis=Rad(i*2.4f);
                var foot=p+axis*(i==0?0:.5f)-U*.09f;
                float h=size*(i==0?1:rng.Range(.24f,.79f));
                var tip=foot+U*h+axis*.24f;
                shell.Form(foot,tip,.48f,.23f,i%2==0?Stone:Wet,5,1.25f);
                for(int k=0;k<3;k++)
                {
                    var ledge=Vector3.Lerp(foot,tip,.22f+k*.27f);
                    m.Form(ledge,ledge+U*.11f,.51f-.065f*k,.46f-.065f*k,Crust,6,1.12f);
                }
                if(i==1) Veil(m,Vector3.Lerp(tip,foot,.37f)+axis*.24f,axis,.53f,2);
            }
        }
    }
}
