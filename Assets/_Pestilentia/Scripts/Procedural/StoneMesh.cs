using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;

namespace Pestilentia.Procedural
{
    // Faceted surfaces with world-scale UVs, grouped by material.
    internal sealed class StoneMesh
    {
        internal const int Soil=0,Stone=1,Crust=2,Bone=3,Tissue=4,Glow=5,Metal=6,Rust=7,Signal=8,Dark=9,Cap=10;
        private readonly List<Vector3> _v=new();
        private readonly List<Vector2> _uv=new();
        internal const int Fibre=11,Vein=12,Film=13,Acid=14,Rot=15,Wet=16,Pollen=17,Enamel=18,Ember=19,Ash=20,Mote=21;
        private readonly List<int>[] _indices=new List<int>[22];
        public int Triangles=>_v.Count/3;
        private readonly float _minimumArea;
        public StoneMesh(float minimumArea=.0000001f)
        {
            _minimumArea=minimumArea;
            for(int i=0;i<_indices.Length;i++) _indices[i]=new List<int>();
        }
        internal void Tri(Vector3 a,Vector3 b,Vector3 c,int m)
        {
            var face=Vector3.Cross(b-a,c-a);
            if(face.sqrMagnitude<_minimumArea) return;
            var axis=face.normalized;
            void Vertex(Vector3 p)
            {
                _indices[m].Add(_v.Count);
                _v.Add(p);
                _uv.Add((Mathf.Abs(axis.y)>.65f?new Vector2(p.x,p.z):
                    Mathf.Abs(axis.x)>.65f?new Vector2(p.z,p.y):new Vector2(p.x,p.y))*.42f);
            }
            Vertex(a); Vertex(b); Vertex(c);
        }
        internal void Quad(Vector3 a,Vector3 b,Vector3 c,Vector3 d,int m)
        {
            Tri(a,b,c,m); Tri(a,c,d,m);
        }
        internal void Box(Vector3 center,Vector3 size,int m,float roll=0,float yaw=0)
        {
            Quaternion q=Quaternion.Euler(0,yaw,roll);
            Vector3 x=q*Vector3.right*size.x*.5f,y=q*Vector3.up*size.y*.5f,z=q*Vector3.forward*size.z*.5f;
            void Side(Vector3 offset,Vector3 u,Vector3 v)
            {
                Vector3 o=center+offset;
                Quad(o-u-v,o+u-v,o+u+v,o-u+v,m);
            }
            Side(x,y,z); Side(-x,z,y); Side(y,z,x); Side(-y,x,z); Side(z,x,y); Side(-z,y,x);
        }
        internal void Segment(Vector3 bottom,Vector3 top,float r,float tip,int m,int sides=7,float aspect=1)
        {
            var axis=(top-bottom).normalized;
            var x=Vector3.Cross(Mathf.Abs(axis.y)>.95f?Vector3.forward:Vector3.up,axis).normalized;
            var y=Vector3.Cross(axis,x);
            Vector3 Rim(int i)
            {
                float t=i*2*Mathf.PI/sides;
                return x*Mathf.Cos(t)+y*(Mathf.Sin(t)*aspect);
            }
            for(int i=0;i<sides;i++)
            {
                var a=Rim(i); var b=Rim(i+1);
                Quad(bottom+a*r,bottom+b*r,top+b*tip,top+a*tip,m);
                Tri(top,top+a*tip,top+b*tip,m);
                Tri(bottom,bottom+b*r,bottom+a*r,m);
            }
        }
        internal void Form(Vector3 bottom,Vector3 top,float r,float tip,int m,int sides=7,float aspect=1)
        {
            Vector3 Ring(int i)
            {
                float angle=i*Mathf.PI*2/sides;
                return new Vector3(Mathf.Cos(angle)*aspect,0,Mathf.Sin(angle));
            }
            for(int i=0;i<sides;i++)
            {
                var a=Ring(i); var b=Ring(i+1);
                Quad(bottom+a*r,top+a*tip,top+b*tip,bottom+b*r,m);
                Tri(top,top+b*tip,top+a*tip,m);
                Tri(bottom,bottom+a*r,bottom+b*r,m);
            }
        }
        public MeshRenderer Bake(Transform root,string label,BiomeDefinition biome,bool collision,List<Mesh> owned)
        {
            if(_v.Count==0) return null;
            var mesh=new Mesh{name=label,indexFormat=_v.Count>65535?IndexFormat.UInt32:IndexFormat.UInt16};
            owned.Add(mesh);
            mesh.SetVertices(_v); mesh.SetUVs(0,_uv);
            var mats=new List<Material>();
            var palette=biome.Palette;
            for(int i=0;i<_indices.Length;i++)
            {
                if(_indices[i].Count==0) continue;
                mesh.subMeshCount=mats.Count+1;
                mesh.SetTriangles(_indices[i],mats.Count);
                mats.Add(palette[i]);
            }
            mesh.RecalculateNormals();
            mesh.RecalculateBounds();
            var go=new GameObject(label);
            go.transform.SetParent(root,false);
            go.layer=LayerMask.NameToLayer("Environment");
            go.AddComponent<MeshFilter>().sharedMesh=mesh;
            var renderer=go.AddComponent<MeshRenderer>();
            renderer.sharedMaterials=mats.ToArray();
            if(collision) go.AddComponent<MeshCollider>().sharedMesh=mesh;
            else renderer.shadowCastingMode=ShadowCastingMode.Off;
            return renderer;
        }
    }
}
