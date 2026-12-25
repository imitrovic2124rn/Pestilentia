using System.Collections.Generic;
using UnityEngine;
using static UnityEngine.Mathf;
using UnityEditor;

namespace Pestilentia.Editor
{
    internal sealed class VisualLab
    {
        private readonly Dictionary<string,Material> _materials = new Dictionary<string,Material>();
        private Transform _root;
        private Mesh _bud;
        private Material Mat(string id)
        {
            if (!_materials.TryGetValue(id,out var m)) _materials[id]=m=SurfaceLibrary.Get(id);
            return m;
        }

        private GameObject Part(string id, Vector3 pos,Vector3 size,float tilt=0, bool organic=false)
        {
            var go = organic ? new GameObject(id,typeof(MeshFilter),typeof(MeshRenderer)) : GameObject.CreatePrimitive(PrimitiveType.Cube);
            if (organic) go.GetComponent<MeshFilter>().sharedMesh=_bud;
            go.name=id;
            go.transform.SetParent(_root,false);
            go.transform.localPosition=pos;
            go.transform.localScale=size;
            go.transform.localRotation=Quaternion.Euler(0,0,tilt);
            go.GetComponent<Renderer>().sharedMaterial=Mat(id);
            go.layer=LayerMask.NameToLayer("Environment");
            return go;
        }

        // Flat-shaded, asymmetric mineral and fruiting body mesh.
        private static Mesh Bud()
        {
            const string path=SurfaceLibrary.Art+"Models/FruitingBody.asset";
            var mesh=AssetDatabase.LoadAssetAtPath<Mesh>(path);
            if (mesh) return mesh;
            var vertices=new List<Vector3>();
            var uv=new List<Vector2>();
            var indices=new List<int>();
            float[] radii={.16f,.46f,.52f,.32f,.0f};
            Vector3 Ring(int k,int j)
            {
                float angle=k*PI/4+j*.19f;
                float r=radii[j]*(1+.12f*Sin(3*k+j));
                return new Vector3(Cos(angle)*r+.04f*j,j*.25f-.5f,Sin(angle)*r);
            }
            void Add(int k,int j)
            {
                indices.Add(vertices.Count);
                vertices.Add(Ring(k%8,j));
                uv.Add(new Vector2(k*.25f,j*.25f));
            }
            for(int j=0;j<4;j++)
            for(int k=0;k<8;k++)
            {
                Add(k,j); Add(k,j+1); Add(k+1,j);
                if(j<3) { Add(k+1,j); Add(k,j+1); Add(k+1,j+1); }
            }
            mesh=new Mesh {name="Fruiting body"};
            mesh.SetVertices(vertices);
            mesh.SetUVs(0,uv);
            mesh.SetTriangles(indices,0);
            mesh.RecalculateNormals();
            AssetDatabase.CreateAsset(mesh,path);
            return mesh;
        }

        private void Lamp(Vector3 pos,Color color,float power,float radius)
        {
            var l=new GameObject("Pool of light").AddComponent<Light>();
            l.transform.SetParent(_root,false);
            l.transform.localPosition=pos;
            l.type=LightType.Point;
            l.color=color;
            l.intensity=power;
            l.range=radius;
        }

        private void Mushroom(float x,float y,float z,float s,float angle)
        {
            Part("Calcite",new Vector3(x,y+s*.65f,z),new Vector3(.38f,1.8f,.43f)*s,angle,true);
            x-=Sin(angle*Deg2Rad)*s*.63f;
            Part("Lumen",new Vector3(x,y+1.31f*s,z),new Vector3(1.34f,.24f,1.25f)*s,angle,true);
            Part("Fungus",new Vector3(x,y+1.48f*s,z),new Vector3(1.56f,.61f,1.52f)*s,angle,true);
        }

        internal Transform[] Build()
        {
            _bud=Bud();
            var poses=new Transform[3];
            for(int section=0;section<3;section++)
            {
                _root=new GameObject(new[]{"01   Transfer lock","02   Breach","03   Nursery"}[section]).transform;
                _root.position=Vector3.right*section*40;
                var pose=new GameObject("Observation").transform;
                pose.SetParent(_root,false);
                pose.localPosition=new Vector3(0,1.65f,-8);
                pose.localRotation=Quaternion.Euler(section==2?-8:-3,0,0);
                poses[section]=pose;
                if(section<2) Corridor(section==1);
                else Nursery();
            }
            return poses;
        }

        private void Corridor(bool breach)
        {
            for(int n=0;n<11;n++)
            {
                float z=-8+2*n;
                for(int j=-2;j<2;j++)
                {
                    Part(breach && n>3 && j>0?"Bloom":j==-1||j==0?"Grate":"Concrete",new Vector3(j*2+1,-.1f,z),new Vector3(2,.2f,2));
                    Part("Metal",new Vector3(j*2+1,5.1f,z),new Vector3(2,.2f,2));
                }
                foreach(int side in new[]{-1,1})
                {
                    for(int h=0;h<3;h++)
                        Part(breach && n>=2 ? (side>0?"Bloom":n%2==0?"Invasion":"Corrosion") :
                            h==1 && n%3!=0?"Paint":h==0?"Rust":"Metal",new Vector3(4*side,.9f+1.75f*h,z),new Vector3(.2f,1.75f,2));
                    if(n%2!=0) continue;
                    Part("Metal",new Vector3(side*3.55f,2,z),new Vector3(.46f,4,.54f));
                    Part("Paint",new Vector3(side*2.86f,4.18f,z),new Vector3(.58f,2.7f,.58f),side*43);
                    Part("Hazard",new Vector3(side*3.54f,.68f,z-.29f),new Vector3(.47f,.67f,.06f));
                    Part("Emergency",new Vector3(side*3.29f,2.42f,z-.22f),new Vector3(.16f,1.28f,.28f));
                }
                if(n%3==1)
                {
                    Part("Emergency",new Vector3(0,4.89f,z),new Vector3(2.5f,.22f,.62f));
                    Lamp(new Vector3(-1,3.8f,z),new Color(1,.56f,.23f),breach?6:15,7);
                }
            }
            for(int k=0;k<5;k++)
            {
                var pipe=GameObject.CreatePrimitive(PrimitiveType.Cylinder);
                pipe.name="Conduit";
                pipe.transform.SetParent(_root,false);
                pipe.transform.localPosition=new Vector3(-2.65f+k*.39f,4.47f,2);
                pipe.transform.localRotation=Quaternion.Euler(90,0,0);
                pipe.transform.localScale=new Vector3(.32f,11,.32f);
                pipe.GetComponent<Renderer>().sharedMaterial=Mat(k%2==0?"Rust":"Metal");
            }
            for(int k=0;k<12;k++)
            {
                float t=(k-5.5f)*.46f;
                Part("Metal",new Vector3(t,3.78f+.14f*t*t,-1),new Vector3(.58f,.076f,.09f),Atan(.28f*t)*Rad2Deg);
            }
            Part("Paint",new Vector3(-3.47f,1.02f,-1),new Vector3(.15f,2.3f,1.8f),22);
            Part("Metal",new Vector3(0,2.5f,12.8f),new Vector3(8,5,.3f));
            for(int side=-1;side<=1;side+=2)
            {
                Part("Paint",new Vector3(side*.96f,1.8f,12.54f),new Vector3(1.87f,3.6f,.24f));
                Part("Hazard",new Vector3(side*2,1.8f,12.51f),new Vector3(.22f,3.6f,.35f));
            }
            Lamp(new Vector3(0,2,11),Color.red,12,5);
            if(!breach) return;
            for(int i=0;i<34;i++)
            {
                int side=i%3==0?-1:1;
                float z=-4+i*.46f;
                Part(i%4==0?"Membrane":"Flesh",new Vector3(side*3.18f,1.75f+Sin(i*2),z),
                    new Vector3(1.3f,3+Cos(i),1.5f),35*Sin(i),true);
                Mushroom(side*(2+.54f*Sin(i)),0,z,.52f+.65f*Abs(Cos(i)),side*23);
            }
            Lamp(new Vector3(1.9f,1.6f,-2),new Color(.1f,1,.62f),8,6);
        }

        private void Nursery()
        {
            for(int i=0;i<14;i++)
            {
                float z=-7+i*2;
                for(int j=-3;j<=3;j++)
                    Part(j==0?"Membrane":"Flesh",new Vector3(j*2,-.64f+.26f*Sin(i+j),z),new Vector3(3.6f,1.55f,3.7f),0,true);
                foreach(int side in new[]{-1,1})
                {
                    float x=side*(5+Sin(i));
                    Part("Membrane",new Vector3(x,3,z),new Vector3(4,11,5),side*18,true);
                    Part("Calcite",new Vector3(x*.83f,3.1f,z),new Vector3(.83f,9,1.2f),side*(22+8*Sin(i)),true);
                    Mushroom(x*.57f,.16f,z,.7f+1.6f*Abs(Sin(i*7+side)),side*14);
                    for(int k=0;k<4;k++)
                        Part("Lumen",new Vector3(side*(1.5f+k*.25f),.46f,z+.3f*k),new Vector3(.14f,1+.5f*Sin(i+k),.2f),k*12-18,true);
                }
                if(i%3==1) Lamp(new Vector3(0,2,z),new Color(.17f,.93f,.76f),9,6);
            }
            Part("Membrane",new Vector3(0,3,18),new Vector3(13,16,5),0,true);
            Mushroom(-.6f,0,6,3.2f,-6);
            Lamp(new Vector3(0,5,3),new Color(1,.28f,.12f),26,10);
        }
    }
}
