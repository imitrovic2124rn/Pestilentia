using UnityEngine;
using Pestilentia.Survival;
using Pestilentia.Rendering;

namespace Pestilentia.Procedural
{
    [CreateAssetMenu(menuName="Pestilentia/Biome")]
    public sealed class BiomeDefinition : ScriptableObject
    {
        public string Id="hollows",Title="The Spore Hollows";
        public Material Ground,Stone,Crust,Bone,Tissue,Glow,Metal,Rust,Signal,Dark,Cap;
        public RetroRenderProfile View;
        public Color Ambient=new(.35f,.38f,.31f),Sun=new(1,.84f,.63f);
        public ResourcePickup[] Supplies;
        public HazardKind[] Hazards={HazardKind.Pool,HazardKind.Cloud,HazardKind.Contact,HazardKind.Heat};
        public Material Fibre,Vein,Film,Acid,Rot,Wet,Pollen,Enamel,Ember,Ash,Mote;
        public Material[] Palette=>new[]{Ground,Stone,Crust,Bone,Tissue,Glow,Metal,Rust,Signal,Dark,Cap,
            Fibre,Vein,Film,Acid,Rot,Wet,Pollen,Enamel,Ember,Ash,Mote};
        public EnvironmentTier Quality=EnvironmentTier.Balanced;
        [Range(.25f,2f)] public float ClusterDensity=1;
        public RegionAtmosphere[] Zones;
        public AudioClip Resonance,Organic,Weave,Release,Membrane,Pool,Machinery;
    }
}
