using UnityEngine;

namespace Pestilentia.Procedural
{
    [CreateAssetMenu(menuName="Pestilentia/World profile")]
    public sealed class WorldGenerationProfile : ScriptableObject
    {
        public int DefaultSeed=7843;
        public Vector2Int Regions=new(10,16);
        public int MainLength=8,BranchDepth=3,Attempts=4;
        [Range(0,1)] public float BranchChance=.65f,OptionalChance=.6f,Loops=.35f;
        public Vector2 Radii=new(8,12),Widths=new(4,6);
        public float Separation=14,Elevation=2.2f;
        [Range(0,1)] public float Hazards=.65f,Resources=.65f,Decoration=.8f;
        public BiomeDefinition Biome;
    }
}
