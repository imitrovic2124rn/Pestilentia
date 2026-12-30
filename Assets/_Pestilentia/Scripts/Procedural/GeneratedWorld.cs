using System.Collections.Generic;
using UnityEngine;

namespace Pestilentia.Procedural
{
    public sealed class GeneratedWorld : MonoBehaviour
    {
        internal readonly List<Mesh> Owned=new();
        private readonly List<Material> _surfaces=new();
        internal void Surface(MeshRenderer renderer,LevelGraph graph,BiomeDefinition b)
        {
            var shader=Resources.Load<Shader>("HollowStrata");
            if(!shader || !shader.isSupported)return;
            var mats=renderer.sharedMaterials;
            var draw=graph.Random(618);
            for(int i=0;i<mats.Length;i++)
            {
                var source=mats[i];
                if(source!=b.Ground && source!=b.Crust && source!=b.Stone && source!=b.Wet && source!=b.Bone)continue;
                var paint=new Material(shader){name=source.name+" / weathered"};
                paint.SetTexture("_BaseMap",source.GetTexture("_BaseMap"));
                paint.SetFloat("_Seed",draw.Range(0,9));
                paint.SetFloat("_Wet",source==b.Wet?1:source==b.Stone?.31f:.12f);
                mats[i]=paint;_surfaces.Add(paint);
            }
            renderer.sharedMaterials=mats;
            var mesh=renderer.GetComponent<MeshFilter>().sharedMesh;
            var vertices=mesh.vertices;var shade=new Color32[vertices.Length];
            for(int i=0;i<vertices.Length;i++)
            {
                var p=vertices[i];float value=1;
                foreach(var n in graph.Nodes)
                {
                    var offset=p-n.Center;
                    if(Mathf.Abs(offset.x)>n.X+.5f || Mathf.Abs(offset.z)>n.Z+.5f)continue;
                    float rim=Mathf.Max(Mathf.Abs(offset.x)/n.X,Mathf.Abs(offset.z)/n.Z);
                    value=1-.46f*Mathf.InverseLerp(.46f,.87f,rim)*Mathf.Clamp01(1-offset.y*.4f);
                    break;
                }
                shade[i]=new Color(value,value,value,1);
            }
            mesh.colors32=shade;
        }
        private void OnDestroy()
        {
            foreach(var material in _surfaces)if(material)Destroy(material);
            foreach(var mesh in Owned) if(mesh) Destroy(mesh);
            Owned.Clear();
        }
    }
}
