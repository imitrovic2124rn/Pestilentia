using System.Collections.Generic;
using UnityEditor;
using UnityEngine;
using static UnityEngine.Mathf;

namespace Pestilentia.Editor
{
    // Dimensions are in millimetres. Each moving group is baked into one flat-shaded mesh.
    internal sealed class ArmoryArt
    {
        private const string Root=Foundation.Root+"Art/";
        private readonly List<Vector3> _v=new List<Vector3>();
        private readonly List<Vector2> _uv=new List<Vector2>();
        private readonly Dictionary<int,List<int>> _faces=new Dictionary<int,List<int>>();
        private readonly Material[] _finish=new Material[9];
        private GameObject _root;
        private string _id;

        internal ArmoryArt()
        {
            string[] names={"Carbon","Gunmetal","Steel","Olive","Safety","Grip","Light","Shell","Ceramic"};
            string[] colors={"23262A","484D51","90918A","62654A","D68C2C","303438","FFBB43","9F3928","B5B19D"};
            for(int i=0;i<names.Length;i++)
            {
                string path=Root+"Materials/Arm_"+names[i]+".mat";
                var m=AssetDatabase.LoadAssetAtPath<Material>(path);
                if(!m)
                {
                    m=new Material(Shader.Find("Pestilentia/Instrument"));
                    ColorUtility.TryParseHtmlString("#"+colors[i],out var color);
                    m.color=color;
                    m.mainTexture=SurfaceLibrary.Get(i==5?"Grate":"Metal").GetTexture("_BaseMap");
                    if(i==6) m.SetFloat("_Glow",2);
                    AssetDatabase.CreateAsset(m,path);
                }
                _finish[i]=m;
            }
        }

        private void Face(int mat,params Vector3[] points)
        {
            if(!_faces.TryGetValue(mat,out var indices)) _faces[mat]=indices=new List<int>();
            int start=_v.Count;
            Vector3 right=(points[1]-points[0]).normalized;
            Vector3 normal=Vector3.Cross(right,points[2]-points[0]).normalized;
            foreach(var point in points)
            {
                _v.Add(point*.001f);
                _uv.Add(new Vector2(Vector3.Dot(point,right),Vector3.Dot(point,Vector3.Cross(normal,right)))/155f);
            }
            for(int i=2;i<points.Length;i++) indices.AddRange(new[]{start,start+i-1,start+i});
        }

        private void Part(int color,float x,float y,float z,float w,float h,float length,float bevel=3,float pitch=0,int sides=0)
        {
            float a=w/2,b=h/2,c=Min(bevel,Min(a,b)*.8f);
            var ring=new[]{new Vector2(-a+c,-b),new Vector2(a-c,-b),new Vector2(a,-b+c),new Vector2(a,b-c),
                new Vector2(a-c,b),new Vector2(-a+c,b),new Vector2(-a,b-c),new Vector2(-a,-b+c)};
            if(sides>0)
            {
                ring=new Vector2[sides];
                for(int i=0;i<sides;i++) ring[i]=new Vector2(a*Cos(i*2*PI/sides),b*Sin(i*2*PI/sides));
            }
            var near=new Vector3[ring.Length];
            var far=new Vector3[ring.Length];
            for(int i=0;i<ring.Length;i++)
            {
                Vector3 Offset(float depth)=>new Vector3(x,y,z)+Quaternion.Euler(pitch,0,0)*new Vector3(ring[i].x,ring[i].y,depth);
                near[i]=Offset(-length/2);
                far[i]=Offset(length/2);
            }
            for(int i=0;i<ring.Length;i++)
            {
                int j=(i+1)%ring.Length;
                Face(color,near[i],near[j],far[j],far[i]);
            }
            Face(color,far);
            System.Array.Reverse(near);
            Face(color,near);
        }

        private void Bake(string group)
        {
            var mesh=new Mesh {name=_id+"_"+group};
            mesh.SetVertices(_v);
            mesh.SetUVs(0,_uv);
            var materials=new List<Material>();
            mesh.subMeshCount=_faces.Count;
            foreach(var face in _faces)
            {
                mesh.SetTriangles(face.Value,materials.Count);
                materials.Add(_finish[face.Key]);
            }
            mesh.RecalculateNormals();
            AssetDatabase.CreateAsset(mesh,Root+"Models/"+mesh.name+".asset");
            var part=new GameObject(group);
            part.transform.SetParent(_root.transform,false);
            part.AddComponent<MeshFilter>().sharedMesh=mesh;
            part.AddComponent<MeshRenderer>().sharedMaterials=materials.ToArray();
            _v.Clear(); _uv.Clear(); _faces.Clear();
        }

        internal GameObject Build(string id,int type)
        {
            string path=Foundation.Root+"Prefabs/Weapons/"+id+".prefab";
            var saved=AssetDatabase.LoadAssetAtPath<GameObject>(path);
            if(saved) return saved;
            _root=new GameObject(id);
            _id=id;
            bool small=type==0,pump=type==2;
            int finish=small?1:pump?2:3;
            float width=small?65:pump?106:94;
            float end=small?165:pump?440:345;
            float rear=small?-69:-112;
            if(small) Part(0,0,-9,-75,60,36,34,7);
            // Angled pistol grip, guard, trigger and collar.
            Part(5,0,-101,-20,57,146,68,9,-15);
            Part(0,0,-55,41,39,10,91);
            Part(0,0,-32,83,38,47,10,2,-8);
            Part(2,0,-34,42,12,33,10,2,-22);
            Part(0,0,-9,44,width,60,small?210:287,10);
            if(!small)
            {
                Part(finish,0,21,43,width,73,296,12);
                Part(0,0,21,rear,width+3,83,27,12);
                Part(1,0,18,rear-16,width-14,58,9,7);
                Part(0,0,58,51,48,12,258);
                for(int i=0;i<11;i++) Part(1,0,66,-41+i*17,52,6,10,1);
                Part(2,0,22,125,width+4,80,15,10);
            }
            float top=small?53:71;
            // Serrated rear notch with two amber witness dots.
            foreach(int sign in new[]{-1,1})
            {
                Part(0,sign*17,top+5,rear+33,15,18,28);
                Part(6,sign*17,top+6,rear+18,5,5,3,1);
                Part(2,sign*(width*.31f),small?-6:12,rear-22,9,9,5,1,0,8);
            }
            Part(0,0,top-10,end-40,12,43,17);
            Part(6,0,top+7,end-49,5,8,2,1);
            Part(4,0,small?-3:31,rear-22,small?27:39,7,3,1);
            for(int i=0;i<=type;i++) Part(0,-7+i*7,small?-3:31,rear-24,3,7,2,1);
            float barrel=pump?66:small?32:44;
            Part(0,0,20,end-76,barrel,barrel,150,0,0,12);
            Part(1,0,20,end-13,barrel+10,barrel+10,26,0,0,12);
            if(pump)
            {
                Part(1,0,-43,237,52,52,329,0,0,12);
                for(int i=0;i<4;i++)
                {
                    Part(7,-58,22,-44+i*36,23,69,23,0,90,10);
                    Part(4,-58,52,-44+i*36,25,12,25,0,90,10);
                }
                Part(4,0,23,163,112,74,37,9);
                for(int i=0;i<3;i++) Part(0,0,23,150+i*12,114,76,5,9);
            }
            else if(!small)
            {
                Part(3,0,5,223,86,86,156,12);
                for(int i=0;i<6;i++) Part(0,0,6,161+i*23,90,90,9,12);
                Part(0,0,97,-27,77,9,39);
                foreach(int s in new[]{-1,1}) Part(0,34*s,80,-27,9,35,39);
                Part(4,-49,16,38,5,36,54);
                for(int i=0;i<4;i++) Part(0,-52,16,18+i*13,3,28,6);
            }
            Bake("Frame");
            if(small)
            {
                Part(1,0,24,33,66,55,211,9);
                Part(2,0,43,46,49,17,154,5);
                Part(0,0,52,43,34,3,57);
                for(int i=0;i<6;i++) Part(0,0,25,-58+i*8,69,50,4,7);
                Part(4,0,27,-74,32,6,4);
                Part(0,0,17,-75,23,9,4);
            }
            else if(pump)
            {
                Part(5,0,-25,277,111,86,167,17);
                for(int i=0;i<8;i++) Part(0,0,-24,210+i*19,115,91,8,17);
            }
            else
            {
                Part(2,-54,38,34,26,15,40);
                Part(0,-72,38,34,22,23,47);
                Part(4,-73,38,9,17,15,4);
            }
            Bake("Action");
            if(pump)
            {
                Part(7,-48,-52,44,24,24,78,0,0,10);
                Part(4,-48,-52,7,26,26,10,0,0,10);
            }
            else
            {
                float z=small?-30:128;
                Part(1,0,-113,z,small?48:66,162,small?55:84,6,small?-15:8);
                Part(0,0,-190,z,small?64:75,19,small?72:96,5);
                Part(4,0,-178,z,small?56:69,6,small?64:89);
            }
            Bake("Ammo");
            var muzzle=new GameObject("Muzzle").transform;
            muzzle.SetParent(_root.transform,false);
            muzzle.localPosition=new Vector3(0,.02f,end*.001f);
            // Folded radial charge with an incandescent core. Its local origin is the bore.
            for(int i=0;i<16;i++)
            {
                Vector3 Edge(int j)
                {
                    float angle=j*PI/8;
                    float r=j%2==0?(j%4==0?105:76):24;
                    return new Vector3(Cos(angle)*r,Sin(angle)*r,25);
                }
                Face(i%2==0?6:4,Vector3.forward*6,Edge(i),Edge(i+1));
                Face(6,Vector3.forward*150,Edge(i),Edge(i+1));
            }
            Bake("Flare");
            var flare=_root.transform.Find("Flare");
            flare.SetParent(muzzle,false);
            flare.gameObject.SetActive(false);
            saved=PrefabUtility.SaveAsPrefabAsset(_root,path);
            Object.DestroyImmediate(_root);
            return saved;
        }
    }
}
