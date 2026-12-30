using System;
using System.IO;
using UnityEditor;
using UnityEngine;
using Pestilentia.Procedural;
using static UnityEngine.Mathf;

namespace Pestilentia.Editor
{
    public static class HollowArtSetup
    {
        private static Color32 Hex(int c)=>new((byte)(c>>16),(byte)(c>>8),(byte)c,255);
        private static int Pattern(string family,int x,int y)
        {
            float u=x*PI/32,v=y*PI/32;
            float swell=Sin(u+Cos(v)*.65f)+Cos(v*2+Sin(2*u))*.52f;
            float stratum=y+3*Sin(u)+1.55f*Cos(u*2+v)+.72f*Sin(u*4);
            float filament=x+2*Sin(v+u*2)+Sin(v*2)*1.5f;
            int a=FloorToInt(Repeat(stratum,16)),b=FloorToInt(Repeat(filament,8));
            float diamond=Abs(Sin(u*2+Sin(v)))+Abs(Cos(v*2+.6f*Sin(u)));
            float cells=Cos(4*u+Sin(3*v))+Sin(4*v+.7f*Sin(u*4));
            float seam=Abs(Sin(u*2+v+Sin(v*2)+.25f*Sin(4*u)));
            int grit=((x*197+y*359+x*y*37)^((x+y)*89))&255;
            int tone=swell<-.7f?1:swell>.65f?3:2;
            int color=family switch
            {
                "Shale"=>a==0 || (seam<.035f && a<10)?0:a==1 && swell>0?4:a>11?1:tone,
                "Silt"=>diamond<.24f?0:cells>1.5f || a==1 && cells>.65f?3:cells<-.8f?1:2,
                "Sediment"=>a<2?0:a==3 || a==8 && swell>0?4:a<7?3:tone,
                "Seep"=>b==1 && a<9?4:b==0?0:cells<0?1:tone,
                "Bast"=>b==0?0:b==1 && a<12?4:b==6?1:tone,
                "Carapace"=>diamond<.47f?0:diamond<.63f?4:diamond>1.7f?1:cells>0?3:2,
                "Calcium"=>seam<.05f?0:seam<.12f?3:diamond<.54f?1:b==3 && a<9?4:tone,
                "Sinew"=>b==0?1:b==1 || b==2?3:seam<.12f?0:grit<9?4:2,
                "Vessel"=>a==0?0:a==1?4:b<2?1:b==3?3:tone,
                "Septum"=>seam<.07f?4:seam<.15f?3:diamond<.85f?1:cells<-.45f?0:2,
                "Caustic"=>cells>1.38f?4:cells>.8f?3:cells<-.95f?0:seam<.13f?3:2,
                "Lantern"=>diamond<.56f || seam<.1f?4:diamond<.93f?3:cells>0?2:1,
                "Carrion"=>cells<-.85f?0:cells<-.65f?4:diamond>.95f?1:tone,
                "Pollen"=>cells>.8f?4:cells>-.35f?3:2,
                "Alloy" or "Enamel" or "Heatshield"=>x%32==0 || y%32==0?0:
                    (x%32==3 || x%32==29) && y%32==4?4:x%32==1?3:cells>1.63f?1:2,
                "Carbon"=>seam<.15f?0:a==2?3:1,
                _=>a<2?1:cells>0?4:3
            };
            return Clamp(color+(grit<6?1:grit>249?-1:0),0,4);
        }
        // Periodic coordinate distortion and independent mineral grains at twice the texel density.
        private static Color32 Pigment(string id,int[] ramp,int x,int y)
        {
            float u=2*PI*x/128,v=2*PI*y/128;
            float cut=Sin(2*u+Sin(3*v))+Cos(3*v+1.4f*Sin(u));
            int a=FloorToInt(Repeat(x*.5f+2.2f*Sin(v+u)+.75f*Sin(4*v+u),64));
            int b=FloorToInt(Repeat(y*.5f+1.6f*cut,64));
            int tone=Pattern(id,a,b);
            uint hash=unchecked((uint)(x*923521+y*198491317));
            hash=unchecked((hash^(hash>>15))*2246822519u);
            int grit=(int)((hash^(hash>>13))&255);
            float seam=Abs(Sin(u*3+v*2+.72f*cut+.28f*Sin(6*v+4*u)));
            if(id=="Shale" || id=="Silt" || id=="Sediment")
            {
                if(seam<.042f && cut<.52f)tone=0;
                else if(seam<.115f && cut<.38f)tone=3;
                if(grit<16)tone--;
                if(grit>246)tone++;
            }
            else if(id=="Septum" || id=="Bast" || id=="Vessel")
            {
                if(Abs(Sin(9*u+cut+v))<.19f)tone++;
            }
            Color color=Hex(ramp[Clamp(tone,0,4)]);
            color*=.91f+grit*.00062f+cut*.064f;color.a=1;
            return color;
        }
        private static Material Make(string id,int[] shades,float gloss=.13f,float glow=-1,float motion=0,float drift=0)
        {
            string file=SurfaceLibrary.Art+"Textures/H08_"+id+".png";
            string path=SurfaceLibrary.Art+"Materials/H08_"+id+".mat";
            bool refine=id is "Shale" or "Silt" or "Sediment" or "Seep" or "Calcium" or "Bast" or "Septum" or "Vessel" or "Sinew" or "Carapace";
            int size=refine?128:64;
            var image=new Texture2D(size,size,TextureFormat.RGB24,false);
            for(int y=0;y<size;y++)for(int x=0;x<size;x++)image.SetPixel(x,y,refine?Pigment(id,shades,x,y):Hex(shades[Pattern(id,x,y)]));
            File.WriteAllBytes(file,image.EncodeToPNG());
            UnityEngine.Object.DestroyImmediate(image);
            AssetDatabase.ImportAsset(file,ImportAssetOptions.ForceSynchronousImport);
            var importer=(TextureImporter)AssetImporter.GetAtPath(file);
            importer.filterMode=FilterMode.Point;
            importer.wrapMode=TextureWrapMode.Repeat;
            importer.mipmapEnabled=true;
            importer.anisoLevel=2;
            importer.textureCompression=TextureImporterCompression.Uncompressed;
            importer.SaveAndReimport();
            var mat=AssetDatabase.LoadAssetAtPath<Material>(path);
            var shader=glow<0?Shader.Find("Universal Render Pipeline/Lit"):
                AssetDatabase.LoadAssetAtPath<Shader>(SurfaceLibrary.Art+"Shaders/HollowPulse.shader");
            if(!shader) throw new InvalidOperationException("Missing shader "+id);
            if(glow>=0)
            {
                var preview=new Material(shader);
                ShaderUtil.CompilePass(preview,0,true);
                UnityEngine.Object.DestroyImmediate(preview);
                bool failed=ShaderUtil.ShaderHasError(shader);
                foreach(var message in ShaderUtil.GetShaderMessages(shader)) Debug.Log("Hollows shader "+message.line+" "+message.message);
                if(failed) throw new InvalidOperationException("Hollows shader "+id);
            }
            if(!mat) { mat=new Material(shader); AssetDatabase.CreateAsset(mat,path); }
            mat.shader=shader;
            mat.SetTexture("_BaseMap",AssetDatabase.LoadAssetAtPath<Texture2D>(file));
            if(glow<0) mat.SetFloat("_Smoothness",gloss);
            else
            {
                mat.SetFloat("_Lumen",glow); mat.SetFloat("_Strength",motion); mat.SetFloat("_Rise",drift);
            }
            EditorUtility.SetDirty(mat);
            return mat;
        }

        [MenuItem("Pestilentia/Rebuild Spore Hollows art")]
        public static void Setup()
        {
            if(EditorApplication.isPlayingOrWillChangePlaymode) throw new InvalidOperationException("Exit Play Mode first.");
            var b=WorldSetup.Profile(1).Biome;
            b.Ground=Make("Silt",new[]{0x312c27,0x443e34,0x544c3b,0x655e47,0x807054});
            b.Stone=Make("Shale",new[]{0x191f22,0x293134,0x3c4644,0x515953,0x747963});
            b.Crust=Make("Sediment",new[]{0x242127,0x3d3430,0x564839,0x6c543e,0x956e4b});
            b.Wet=Make("Seep",new[]{0x152023,0x223031,0x314445,0x465b59,0x729287},.68f);
            b.Bone=Make("Calcium",new[]{0x514238,0x80705a,0xada080,0xc7ba98,0xe9dbb2},.22f);
            b.Fibre=Make("Bast",new[]{0x28272a,0x493e38,0x70604a,0x94805d,0xb4a17d});
            b.Cap=Make("Carapace",new[]{0x281e2e,0x42283b,0x683445,0x90454b,0xb47954},.36f);
            b.Tissue=Make("Sinew",new[]{0x311d2e,0x522532,0x793738,0xa65046,0xd49467},.45f);
            b.Vein=Make("Vessel",new[]{0x351b29,0x562536,0x803b39,0xa45948,0xc78962},.55f);
            b.Film=Make("Septum",new[]{0x391a37,0x5c2b51,0x863951,0xb76465,0xe29875},0,.28f,.048f);
            b.Glow=Make("Lantern",new[]{0x123235,0x205c58,0x4baf94,0x89e8bd,0xceffcf},0,1.65f,.008f);
            b.Acid=Make("Caustic",new[]{0x51590f,0x7b8626,0xb8bb39,0xe7db57,0xfaffae},0,.73f,.026f);
            b.Rot=Make("Carrion",new[]{0x1d201b,0x363826,0x596034,0x7e7939,0xbb9454});
            b.Pollen=Make("Pollen",new[]{0x694018,0x976222,0xd59232,0xf5bd58,0xffef99},0,1,.025f,.125f);
            b.Ember=Make("Inflamed",new[]{0x40202a,0x78262b,0xb4312c,0xde3c25,0xf57a47},0,1,.028f);
            b.Metal=Make("Alloy",new[]{0x171b1d,0x343839,0x4a5255,0x798486,0x999176},.41f);
            b.Enamel=Make("Enamel",new[]{0x383632,0x756959,0xbebba7,0xe6dec9,0xf2e7b6},.34f);
            b.Rust=Make("Heatshield",new[]{0x201c22,0x462c29,0x674334,0x945739,0xc18a60},.27f);
            b.Dark=Make("Carbon",new[]{0x111416,0x262529,0x302f2e,0x463c38,0x63524a},.22f);
            b.Ash=Make("Cinder",new[]{0x201f1c,0x2b2522,0x352c29,0x372e2b,0x47362e});
            b.Mote=Make("Dust",new[]{0x776b46,0x9f906a,0xc6b682,0xf6e6b1,0xd6ffc3},0,.62f);
            b.Zones=new[]{
                new RegionAtmosphere(Archetype.Landing,HabitatCover.Open,.92f,.45f,.65f,Hex(0xffe1cd),Hex(0xfabb70)),
                new RegionAtmosphere(Archetype.CrownspireClearing,HabitatCover.RootCover,1.06f,1,.96f,Hex(0xb7f3e7),Hex(0x6affe7)),
                new RegionAtmosphere(Archetype.VeinPassage,HabitatCover.Narrow,1.2f,.6f,1.18f,Hex(0xf2b2b6),Hex(0xe97651)),
                new RegionAtmosphere(Archetype.CalcifiedChamber,HabitatCover.MineralShelter,.84f,.4f,.85f,Hex(0xdce4ff),Hex(0xb6cff9)),
                new RegionAtmosphere(Archetype.SporeBasin,HabitatCover.SporeMargin,1.58f,1.85f,1.35f,Hex(0xffde84),Hex(0xffc156)),
                new RegionAtmosphere(Archetype.QuietShelter,HabitatCover.Protected,.76f,.15f,.34f,Hex(0xd2f5dc),Hex(0xb7e9ac)),
                new RegionAtmosphere(Archetype.MembraneGrotto,HabitatCover.ElevatedFold,1.32f,.8f,1.42f,Hex(0xd395db),Hex(0xfa719e))
            };
            b.Ambient=new Color(.34f,.36f,.41f);
            b.Sun=new Color(1,.8f,.63f);
            b.View.Mist=new Color(.26f,.32f,.34f);
            b.View.Density=.048f;
            EditorUtility.SetDirty(b.View); EditorUtility.SetDirty(b);
            AssetDatabase.SaveAssets();
            WorldSetup.Validate();
            Debug.Log("Hollows surfaces passed.");
        }
    }
}
