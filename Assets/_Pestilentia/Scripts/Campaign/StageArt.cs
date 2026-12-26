using System.Collections.Generic;
using UnityEngine;
using Pestilentia.Procedural;
using static Pestilentia.Procedural.StoneMesh;

namespace Pestilentia.Campaign
{
    internal sealed class StageArt
    {
        public readonly Transform Root=new GameObject("Expedition set").transform;
        private readonly List<Mesh> _meshes=new();
        private readonly BiomeDefinition _palette=Resources.Load<Evolution.EvolutionProfile>("Evolution/FieldKit").Palette;
        public Transform Planet,Hatch,Tender,Dust,Lock,Restraint,Surface;
        public Light Light;
        public TextMesh Display;
        private StoneMesh _mesh=new(.000000001f);
        private Transform Bake(string name)
        {
            var t=_mesh.Bake(Root,name,_palette,false,_meshes).transform;
            _mesh=new StoneMesh(.000000001f);
            return t;
        }
        private void Box(float x,float y,float z,float w,float h,float d,int m,float roll=0)=>_mesh.Box(new(x,y,z),new(w,h,d),m,roll);
        private void Beam(Vector3 a,Vector3 b,float r,int mat)=>_mesh.Segment(a,b,r,r,mat,8);
        public void Canopy()
        {
            var rng=new Procedural.Stream(541,0,0,0);
            Box(0,-.5f,18,100,1,76,Soil);
            for(int i=0;i<72;i++)
            {
                var p=new Vector3(rng.Range(-28,28),0,rng.Range(1,47));
                HollowForms.Talus(_mesh,_mesh,p,rng.Range(1,6),ref rng);
                if(i%3==0) HollowForms.Crown(_mesh,_mesh,p,rng.Range(5,15),i,0);
            }
            HollowForms.Crown(_mesh,_mesh,new(-3.6f,0,6),9,2,0);
            HollowForms.Crown(_mesh,_mesh,new(5.9f,0,8),11,3,0);
            Surface=Bake("Upper canopy");
        }
        private void Ring(Vector3 center,float r,int mat,float width)
        {
            Vector3 Point(int i)=>center+Quaternion.Euler(0,0,i*30)*Vector3.up*r;
            for(int i=0;i<12;i++) Beam(Point(i),Point(i+1),width,mat);
        }
        public void Dispose()
        {
            if(Root){Root.gameObject.SetActive(false);Object.Destroy(Root.gameObject);}
            foreach(var mesh in _meshes)Object.Destroy(mesh);
        }
        public void Lamp()
        {
            Light=new GameObject("Solar key").AddComponent<Light>();
            Light.transform.SetParent(Root,false);Light.type=LightType.Directional;
            Light.transform.rotation=Quaternion.Euler(42,-34,0);Light.intensity=1.35f;
        }
        public void Garden()
        {
            Lamp();
            Box(0,-.25f,10,75,.5f,64,Soil);
            var rng=new Procedural.Stream(91,0,0,0);
            for(int i=0;i<43;i++)
            {
                var p=new Vector3(rng.Range(-25,25),0,rng.Range(7,32));
                HollowForms.Talus(_mesh,_mesh,p,rng.Range(1,6),ref rng);
                if(i%4==0) HollowForms.Crown(_mesh,_mesh,p,rng.Range(6,14),i,1);
            }
            HollowForms.Crown(_mesh,_mesh,new(4,0,5),10,1,0);
            for(int i=0;i<65;i++) HollowForms.Veil(_mesh,new(rng.Range(-12,12),0,rng.Range(-2,10)),Vector3.up,rng.Range(.35f,1.9f),i%3);
            for(int j=0;j<7;j++)
            {
                var root=new Vector3(6+j*.45f,0,2+j*.4f);
                _mesh.Form(root,root+new Vector3(-2+j*.27f,3+j*.6f,.4f),.45f,.072f,j%2==0?Bone:Vein,6);
                HollowForms.Veil(_mesh,root,Vector3.up,1.2f,j%3);
            }
            Bake("Hollows horizon");
            for(int i=0;i<170;i++) Box(rng.Range(-12,12),rng.Range(.4f,9),rng.Range(-2,12),.02f,.024f,.02f,i%4==0?Glow:Pollen);
            Dust=Bake("Suspended cells");
        }
        public void Vessel()
        {
            Lamp();
            var rng=new Procedural.Stream(190,0,0,0);
            for(int i=0;i<1300;i++)
            {
                float r=rng.Range(.022f,.095f);
                Box(rng.Range(-72,72),rng.Range(-40,40),rng.Range(50,65),r,r,r,i%7==0?Signal:Mote);
            }
            Bake("Deep field");
            for(int j=0;j<7;j++)
            {
                float z=j*2;
                Box(0,-.09f,z,5,.18f,1.98f,Metal);
                Box(0,3.56f,z,5,.16f,1.98f,Dark);
                Box(0,3.35f,z,4.8f,.23f,.21f,Metal);
                Box(0,3.19f,z,1.8f,.04f,.14f,Signal);
                foreach(int k in new[]{-1,1})
                {
                    Box(k*2.34f,1.65f,z,.22f,3.36f,.28f,Metal);
                    Box(k*2.46f,.5f,z,.2f,1,2,Dark);
                    Box(k*2.05f,3,z,.22f,1.08f,.34f,Rust,45*k);
                    Box(k*1.32f,.016f,z,.067f,.025f,1.88f,Signal);
                    Box(k*.91f,.014f,z,.034f,.018f,1.97f,Dark);
                    for(int i=0;i<5;i++)Box(k*1.86f,.014f,z-.8f+.34f*i,.54f,.032f,.12f,Dark);
                }
            }
            for(int j=0;j<3;j++)
            {
                float z=2+j*3.5f;
                Box(-1.74f,.57f,z,1.35f,1.14f,2,Dark);
                Box(-1.74f,1.15f,z,1.4f,.09f,2,Metal);
                for(int i=0;i<3;i++)
                {
                    var p=new Vector3(-1.6f,1.21f,z+.54f*i-.54f);
                    _mesh.Segment(p,p+Vector3.up*.52f,.16f,.14f,Film);
                    Beam(p+Vector3.up*.5f,p+Vector3.up*.59f,.18f,Metal);
                    Beam(p,p+Vector3.up*.06f,.18f,Signal);
                    Beam(p+Vector3.up*.16f,p+Vector3.up*.24f,.17f,Glow);
                }
                Box(1.9f,1.1f,z,1,2.2f,1,Metal);
                Box(1.86f,1.62f,z-.52f,.83f,.64f,.06f,Dark);
                for(int i=0;i<11;i++)Box(1.53f+.065f*i,1.58f,z-.56f,.037f,rng.Range(.04f,.43f),.018f,i%3==0?Signal:Glow);
            }
            Ring(new(0,1.57f,12),1.45f,Metal,.26f);
            Ring(new(0,1.57f,11.71f),1.3f,Signal,.047f);
            Bake("Survey laboratory");
            for(int i=0;i<36;i++)Box(rng.Range(-.65f,.65f),rng.Range(-.55f,.55f),rng.Range(-.25f,.25f),.018f,.12f,.02f,Signal,i*34);
            Dust=Bake("Breaker debris");
            Box(0,1.5f,12.4f,3.1f,3.1f,.22f,Metal);
            Ring(new(0,1.5f,12.24f),1.1f,Rust,.16f);
            Box(0,1.5f,12.15f,.13f,2.2f,.1f,Signal);
            Hatch=Bake("Pressure door");
            for(int j=0;j<3;j++)Ring(new(0,1.62f,13.7f+j*.69f),1.51f,Metal,.24f);
            Ring(new(0,1.62f,15),1.25f,Rust,.12f);
            Ring(new(0,1.62f,15.15f),1.12f,Signal,.026f);
            Box(0,.52f,14.54f,2.9f,1.2f,.93f,Dark);
            Box(0,1.07f,14.32f,1.72f,.48f,.18f,Metal);
            Box(0,1.07f,14.21f,1.6f,.39f,.05f,Dark);
            foreach(int k in new[]{-1,1})
            {
                Box(k*1.05f,1.12f,14.35f,.28f,.65f,.38f,Rust);
                for(int i=0;i<5;i++)Box(k*1.05f,.9f+i*.1f,14.14f,.15f,.05f,.06f,i%2==0?Glow:Signal);
            }
            Bake("Pod 17 cockpit");
            foreach(int k in new[]{-1,1})Box(k*.61f,1,13.46f,.13f,1,.18f,Rust,32*k);
            Restraint=Bake("Restraints");
            Display=new GameObject("Route validation").AddComponent<TextMesh>();
            Display.transform.SetParent(Root,false);Display.transform.localPosition=new(0,1.06f,14.17f);
            Display.fontSize=54;Display.characterSize=.024f;Display.anchor=TextAnchor.MiddleCenter;
            Display.alignment=TextAlignment.Center;Display.color=new Color(1,.71f,.23f);
            const int count=48;
            Vector3 Sphere(int i,int j)=>Quaternion.Euler(0,i*360f/count,0)*Quaternion.Euler(j*180f/24-90,0,0)*Vector3.forward;
            for(int j=0;j<24;j++)
            for(int i=0;i<count;i++)
            {
                float n=Mathf.PerlinNoise(i*.14f,j*.19f);
                _mesh.Quad(Sphere(i,j),Sphere(i,j+1),Sphere(i+1,j+1),Sphere(i+1,j),n<.34f?Wet:n<.53f?Stone:n<.61f?Crust:n<.72f?Fibre:Vein);
            }
            Ring(Vector3.zero,1.012f,Film,.019f);
            Planet=Bake("Unknown body");
            Beam(new(-18,1,9),new(-18,1,32),2.4f,Dark);
            for(int i=0;i<6;i++)
            {
                Ring(new(-18,1,11+i*3),2.43f,i==3?Signal:Metal,.14f);
                Box(-15.66f,1,11+i*3,.5f,.25f,1.8f,Signal);
            }
            Box(-18,1,23,1.2f,16,1.4f,Metal);
            for(int i=0;i<8;i++) Box(-18,8-i*2,25,.4f,1.8f,5,Dark);
            Bake("Research vessel");
            _mesh.Segment(Vector3.back,Vector3.forward*.6f,.78f,.63f,Metal,10);
            _mesh.Segment(Vector3.forward*.6f,Vector3.forward*1.32f,.63f,.28f,Dark,10);
            Ring(Vector3.zero,.79f,Rust,.08f);
            Ring(Vector3.back,.68f,Signal,.09f);
            Tender=Bake("Separation");
        }
        public void Recovery()
        {
            Box(0,0,0,3.5f,.5f,2.1f,Metal);
            Box(0,-.35f,0,1.3f,.25f,1.6f,Rust);
            foreach(int k in new[]{-1,1})
            {
                Box(k*1.6f,0,0,.64f,.68f,3.4f,Dark);
                Box(k*1.6f,-.36f,0,.5f,.08f,2.1f,Signal);
                Beam(new(k*.55f,0,0),new(k*.55f,-3.1f,0),.025f,Metal);
            }
            Box(0,-3.12f,0,1.6f,.1f,1.3f,Metal);
            Tender=Bake("Recovery cradle");
            for(int i=0;i<25;i++)
            {
                float a=i*2.4f;
                var p=new Vector3(Mathf.Sin(a),0,Mathf.Cos(a));
                Beam(p*.36f,p+Vector3.up*(1+i%7*.25f),.025f,i%4==0?Glow:Vein);
            }
            Lock=Bake("Filament response");
        }
    }
}
