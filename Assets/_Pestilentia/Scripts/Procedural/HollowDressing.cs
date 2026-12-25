using System.Collections.Generic;
using UnityEngine;
using static Pestilentia.Procedural.HollowForms;
using static Pestilentia.Procedural.StoneMesh;

namespace Pestilentia.Procedural
{
    internal sealed class HollowDressing
    {
        private readonly List<(RegionNode node,Vector3 point,Vector3 normal)> _supports=new();
        public void DrawSupports()
        {
            Gizmos.color=Color.green;
            foreach(var s in _supports) Gizmos.DrawRay(s.point,s.normal*.67f);
        }
        public int Clusters { get; private set; }
        public int Signature { get; private set; }
        public void Support(RegionNode n,Vector3 point,Vector3 normal)
        {
            if(Vector3.Dot(normal,(n.Center-point).normalized)>.42f && point.y>n.Center.y+.6f)
                _supports.Add((n,point,normal));
        }
        public StoneMesh Create(LevelGraph graph,BiomeDefinition biome,EnvironmentTier tier,float density)
        {
            var m=new StoneMesh();
            float amount=(tier==EnvironmentTier.Performance?.23f:tier==EnvironmentTier.Balanced?.65f:1.1f)*density*biome.ClusterDensity;
            Clusters=0;
            Signature=17;
            for(int i=0;i<_supports.Count;i++)
            {
                var (n,at,normal)=_supports[i];
                var zone=biome.Zones[(int)RegionAtmosphere.For(n)];
                var rng=graph.Random(86,i);
                if(!rng.Chance(amount*zone.Colonies*.69f)) continue;
                var size=rng.Range(.48f,1.1f);
                int kind=n.Role==Role.Risk?1:rng.Pick(3);
                Veil(m,at,normal,size,kind);
                if(size>.8f)
                {
                    var side=Vector3.Cross(normal,Vector3.up).normalized;
                    Veil(m,at+side*.41f+Vector3.up*.17f,normal,.52f,kind);
                }
                Signature=unchecked(Signature*31+i*3+kind);
                Clusters++;
            }
            foreach(var n in graph.Nodes)
            {
                var rng=graph.Random(87,n.Id);
                foreach(var s in n.Sites)
                {
                    if(s.Kind==SiteKind.Supply || s.Kind==SiteKind.Gate || s.Kind==SiteKind.Capsule || s.Kind==SiteKind.Console) continue;
                    var count=Mathf.RoundToInt(amount*(s.Kind==SiteKind.Crown || s.Kind==SiteKind.Rock?12:6));
                    for(int i=0;i<count;i++)
                    {
                        var dir=Quaternion.Euler(0,rng.Range(0,360),0)*Vector3.forward;
                        var pos=s.At+dir*rng.Range(.64f,1.28f);
                        var delta=pos-n.Center;
                        if(Mathf.Min(Mathf.Abs(delta.x),Mathf.Abs(delta.z))<1.48f ||
                            Mathf.Abs(delta.x)>n.X*.58f || Mathf.Abs(delta.z)>n.Z*.58f) continue;
                        bool clear=true;
                        foreach(var a in n.Anchors) if(Vector3.Distance(pos,a.At)<a.Radius+.54f) clear=false;
                        foreach(var other in n.Sites) if(other.At!=s.At && Vector3.Distance(other.At,pos)<other.Radius+.54f) clear=false;
                        if(!clear) continue;
                        if(i%3==0 && s.Kind!=SiteKind.Hazard)
                            Veil(m,pos,Vector3.up,rng.Range(.24f,.55f),s.Kind==SiteKind.Rock?2:0);
                        else
                            m.Form(pos-Vector3.up*.05f,pos+dir*.18f+Vector3.up*rng.Range(.13f,.38f),.18f,.064f,i%2==0?Crust:Rot,5);
                        Signature=unchecked(Signature*31+n.Id*7+i);
                        Clusters++;
                    }
                }
            }
            return m;
        }
    }
}
