using UnityEngine;
using System.Collections.Generic;

namespace Pestilentia.Procedural
{
    public enum Role { Crash, Passage, Exploration, Clearing, Cache, Risk, Landmark, Exit }
    public enum Shape { Basin, Cave, Canyon, Clearing, Cathedral }
    public enum SiteKind { Supply, Hazard, Rock, Growth, Crown, Ribs, Spire, Capsule, Console, Gate }
    public enum Habitat { Small, Large, Shelter, Nest, Resource, Crossing }
    [System.Serializable]
    public struct Site
    {
        public SiteKind Kind;
        public Vector3 At;
        public float Radius;
        public int Variant;
        public Site(SiteKind kind,Vector3 at,float radius,int variant=0)
        { Kind=kind; At=at; Radius=radius; Variant=variant; }
    }
    [System.Serializable]
    public struct Anchor
    {
        public Habitat Kind;
        public Vector3 At;
        public float Radius;
    }
    [System.Serializable]
    public sealed class RegionNode
    {
        public int Id,Depth,Band,Route;
        public bool Stratified;
        public Role Role;
        public Shape Shape;
        public Vector2Int Cell;
        public Vector3 Center;
        public float X,Z;
        public List<Site> Sites=new();
        public List<Anchor> Anchors=new();
        public List<int> Neighbors=new();
        public Bounds Bounds=>new(Center+Vector3.up*4,new Vector3(2*X,8,2*Z));
        public float Extent(Vector3 axis)=>Mathf.Abs(axis.x)>.5f?X:Z;
        public bool Roof=>Shape==Shape.Cave || Shape==Shape.Cathedral;
    }
    public enum Passage { Tunnel, Shaft, Terrace, Cleft, Bridge, Gallery }
    [System.Serializable]
    public sealed class Link
    {
        public int A,B;
        public float Width;
        public Vector3[] Path;
        public Vector3[] Shelf=System.Array.Empty<Vector3>();
        public Passage Kind;
        [System.NonSerialized] public bool Closed;
        public bool Bridge=>Kind==Passage.Bridge;
        public Vector3 From=>Path[1];
        public Vector3 To=>Path[^2];
    }
    [System.Serializable]
    public sealed class LevelGraph
    {
        public const int Version=3;
        public bool Legacy;
        public int Revision=>Legacy?2:Version;
        public int Seed,Main,Attempt,Branches,Resources,Hazards,Anchors;
        public string Biome;
        public bool Fallback;
        public List<RegionNode> Nodes=new();
        public List<Link> Links=new();
        public Vector3 Spawn=>new(0,.055f,-5);
        public RegionNode Exit=>Nodes[Main-1];
        internal void Connect(int a,int b)
        {
            Nodes[a].Neighbors.Add(b);
            Nodes[b].Neighbors.Add(a);
            Links.Add(new Link{A=a,B=b});
        }
        internal Stream Random(int channel,int index=0)=>new(Seed,Attempt,channel,index);
    }

    // Separate integer sequences for every stage and region.
    internal struct Stream
    {
        private uint _state;
        public Stream(int seed,int attempt,int channel,int index)
        {
            _state=unchecked((uint)seed+0x9e3779b9u*(uint)(channel+1)+0x85ebca6bu*(uint)attempt+0xc2b2ae35u*(uint)index);
        }
        private uint Next()
        {
            unchecked
            {
                uint v=(_state+=0x9e3779b9u);
                v=(v^(v>>16))*0x85ebca6bu;
                v=(v^(v>>13))*0xc2b2ae35u;
                return v^(v>>16);
            }
        }
        public int Pick(int count)=>(int)(Next()%(uint)count);
        public float Range(float a,float b)=>a+(b-a)*((Next()>>8)/16777216f);
        public bool Chance(float value)=>Range(0,1)<value;
    }
}
