using UnityEngine;
using Pestilentia.Survival;
using static Pestilentia.Procedural.StoneMesh;
using static Pestilentia.Procedural.HollowForms;

namespace Pestilentia.Procedural
{
    internal static class HollowRelief
    {
        private static readonly Vector3 U=Vector3.up;
        // A pleated septum with a branched edge and a vascular spine down every other fold.
        public static void Septum(StoneMesh m,Vector3 a,Vector3 b,Vector3 normal,float drop,int count)
        {
            Vector3 previous=default,last=default;
            for(int i=0;i<=count;i++)
            {
                float t=i/(float)count;
                var top=Vector3.Lerp(a,b,t)-U*(.24f*Mathf.Sin(Mathf.PI*t));
                var end=top-U*(drop*(.38f+.47f*Mathf.Sin(Mathf.PI*t)+.14f*Mathf.Sin(i*4.3f)))+
                    normal*(i%2==0?.28f:.06f);
                if(i>0)
                {
                    m.Quad(previous,top,end,last,Film);
                    Tube(m,last,(last+end)*.5f-U*.12f,end,.057f,.038f,Vein,2,4);
                }
                if(i%2==0)
                {
                    Tube(m,top,top+normal*.38f,end,.115f,.025f,Vein,4);
                    Tube(m,end,end-U*.1f,end-U*.28f,.056f,.013f,Glow,2);
                }
                previous=top; last=end;
            }
            Tube(m,a,(a+b)*.5f-U*.48f,b,.19f,.14f,Vein,6,6);
        }

        public static void Warning(StoneMesh m,Vector3 p,HazardKind kind,ref Stream rng,GameObject owner,Vector3 origin,float radius,float height)
        {
            int surface=kind switch { HazardKind.Cloud=>Rot,HazardKind.Pool=>Acid,HazardKind.Contact=>Ember,_=>Dark };
            int rim=kind==HazardKind.Cloud?Pollen:kind==HazardKind.Heat?Signal:surface;
            const int sides=16;
            var vertices=new Vector3[sides*2];
            var indices=new System.Collections.Generic.List<int>();
            Vector3 prev=default;
            for(int i=0;i<=sides;i++)
            {
                float t=i%sides*Mathf.PI/8;
                var dir=new Vector3(Mathf.Cos(t),0,Mathf.Sin(t));
                var edge=p+dir*(radius*(1+.041f*Mathf.Sin(3*t)))+U*.048f;
                if(i<sides)
                {
                    vertices[i]=edge-origin-U*.12f;
                    vertices[i+sides]=vertices[i]+U*(height+.075f);
                    int j=(i+1)%sides;
                    indices.AddRange(new[]{i,i+sides,j,j,i+sides,j+sides});
                    if(i>=2)indices.AddRange(new[]{0,i-1,i,sides,i+sides,i-1+sides});
                }
                if(i>0)
                {
                    m.Tri(p+U*.043f,edge,prev,surface);
                    Tube(m,prev,(prev+edge)*.5f+U*.05f,edge,.076f,.065f,rim,2,4);
                }
                prev=edge;
                if(i%4!=0 || i==sides) continue;
                var bud=edge-dir*.24f;
                if(kind==HazardKind.Cloud)
                {
                    var tip=bud+U*rng.Range(.52f,1.22f)-dir*.18f;
                    Tube(m,bud,bud+dir*.29f+U*.55f,tip,.21f,.095f,Rot);
                    m.Form(tip-U*.18f,tip,.14f,.25f,Cap,6);
                    m.Form(tip,tip+U*.07f,.21f,.1f,Pollen,6);
                }
                else if(kind==HazardKind.Contact)
                {
                    Tube(m,bud,bud+U*.75f,p+dir*.18f,.13f,.035f,Vein,6);
                    Tube(m,bud,bud+U*.31f,bud+U*.58f-dir*.13f,.12f,.008f,Bone,4);
                }
                else if(kind==HazardKind.Heat)
                    m.Form(bud-U*.1f,bud+U*.46f,.27f,.125f,Wet,5);
                else if(i%8==0) Veil(m,bud,U,.32f,2);
            }
            var mesh=new Mesh{name="Exposure cell",vertices=vertices,triangles=indices.ToArray()};
            var cell=owner.AddComponent<MeshCollider>();cell.convex=true;cell.sharedMesh=mesh;cell.isTrigger=true;
            if(kind==HazardKind.Heat)
                for(int i=-3;i<=3;i++)
                    Tube(m,p+radius*new Vector3(i*.3f,.05f,-1),p+radius*new Vector3(i*.28f,.22f,0),p+radius*new Vector3(i*.3f,.05f,1),.067f,.04f,Ember);
            int count=kind==HazardKind.Cloud?30:kind==HazardKind.Pool?7:0;
            for(int i=0;i<count;i++)
            {
                var pos=p+new Vector3(rng.Range(-.68f,.68f)*radius,rng.Range(.21f,kind==HazardKind.Cloud?2.61f:.53f),rng.Range(-.68f,.68f)*radius);
                float size=rng.Range(.028f,.077f);
                m.Form(pos,pos+U*size*1.6f,size,.005f,kind==HazardKind.Cloud?Pollen:Acid,4);
            }
        }

        public static void Wreck(StoneMesh m,Vector3 p)
        {
            // Stencilled 17, exposed feed lines, buckled radiator slats and an asymmetric aerial.
            Vector3 side=p+new Vector3(2.11f,1.19f,-1.44f);
            m.Box(side,new(.1f,.87f,1.04f),Dark);
            foreach(float z in new[]{-.29f,.24f}) m.Box(side+new Vector3(.065f,0,z),new(.04f,.61f,.087f),Enamel);
            m.Box(side+new Vector3(.065f,.27f,-.17f),new(.04f,.09f,.38f),Enamel);
            m.Box(side+new Vector3(.065f,.20f,.17f),new(.04f,.09f,.16f),Enamel);
            for(int i=0;i<8;i++)
                m.Box(p+new Vector3(2.08f,.7f+i*.13f,.38f),new(.18f,.064f,1.12f),i%3==0?Rust:Dark,17);
            for(int i=0;i<3;i++)
                Tube(m,p+new Vector3(2,.9f+i*.15f,.55f),p+new Vector3(2.65f,-.2f,1.3f),
                    p+new Vector3(2,1.71f+i*.08f,1.75f),.047f,.047f,i==2?Rust:Dark,8);
            m.Box(p+new Vector3(.7f,4,.92f),new(.12f,1.76f,.12f),Metal,-28);
            m.Box(p+new Vector3(1.08f,4.77f,.92f),new(.16f,.16f,.16f),Signal);
            for(int j=0;j<3;j++)
                m.Box(p+new Vector3(1.28f+j*.24f,2.91f,-1.55f),new(.15f,.38f,2.34f),Dark,47);
            Veil(m,p+new Vector3(-.98f,.23f,-2.68f),U,.4f,2);
            for(int i=0;i<13;i++)
            {
                float z=2+i*.38f;
                float x=Mathf.Sin(i*41)*2.05f;
                var at=p+new Vector3(x,.025f,z);
                m.Form(at-U*.12f,at,.97f,.78f,Ash,6,1.4f);
                m.Box(at+U*.08f,new(.18f+.04f*(i%5),.12f,.58f),i%3==0?Enamel:Rust,i%4*6,i*39);
            }
            for(int i=0;i<6;i++)
            {
                var at=p+new Vector3(Mathf.Sin(i*4.2f)*1.7f,.012f,-3.44f-i*.45f);
                m.Form(at-U*.1f,at,.66f,.54f,Ash,5);
                if(i%2==0) m.Box(at+U*.05f,new(.18f,.09f,.36f),Metal,8,i*63);
            }
        }
    }
}
