using UnityEngine;

namespace Pestilentia.Procedural
{
    public enum EnvironmentTier { Performance, Balanced, Atmospheric }
    public enum Archetype { Landing, CrownspireClearing, VeinPassage, CalcifiedChamber, SporeBasin, QuietShelter, MembraneGrotto }
    public enum HabitatCover { Open, RootCover, MineralShelter, SporeMargin, Protected, Narrow, ElevatedFold }

    [System.Serializable]
    public struct RegionAtmosphere
    {
        public Archetype Type;
        public Color Tint,Light;
        [Range(.4f,2)] public float Fog;
        [Range(0,2)] public float Spores,Colonies;
        public HabitatCover Cover;
        public RegionAtmosphere(Archetype type,HabitatCover cover,float fog,float spores,float colonies,Color tint,Color light)
        { Type=type; Cover=cover; Fog=fog; Spores=spores; Colonies=colonies; Tint=tint; Light=light; }
        public static Archetype For(RegionNode n)=>n.Role switch {
            Role.Crash=>Archetype.Landing,Role.Landmark=>Archetype.CrownspireClearing,
            Role.Exit=>Archetype.MembraneGrotto,Role.Passage=>Archetype.VeinPassage,
            Role.Risk=>Archetype.SporeBasin,Role.Cache when !n.Sites.Exists(s=>s.Kind==SiteKind.Hazard)=>Archetype.QuietShelter,
            _ when n.Id==1=>Archetype.CalcifiedChamber,
            _ when n.Sites.Exists(s=>s.Kind==SiteKind.Hazard)=>Archetype.SporeBasin,
            Role.Clearing=>Archetype.CrownspireClearing,
            _=>n.Roof?Archetype.MembraneGrotto:Archetype.QuietShelter
        };
    }
}
