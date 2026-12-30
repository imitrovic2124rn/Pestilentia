namespace Pestilentia.Procedural
{
    internal readonly struct DepthBands
    {
        public readonly string Title;
        public readonly float Fog,Spores,Stock,Risk,Production;
        private DepthBands(string name,float fog,float spores,float stock,float risk,float production)
        {Title=name;Fog=fog;Spores=spores;Stock=stock;Risk=risk;Production=production;}
        private static readonly DepthBands[] Bands={
            new("Landing zone",1,1,1,1,1),
            new("Outer Hollows",.86f,.66f,1.28f,.52f,1.08f),
            new("Colony network",.97f,1.14f,1.06f,.86f,1.29f),
            new("Lower basins",1.07f,1.32f,.91f,1.08f,1.13f),
            new("Vascular depths",1.18f,1.48f,.78f,1.32f,.86f),
            new("Deep convergence",1.12f,1.17f,.84f,1.15f,.91f)
        };
        public static DepthBands At(RegionNode n)=>Bands[n.Band];
    }
}
