using System.IO;
using UnityEngine;
using UnityEditor;
using static UnityEngine.Mathf;

namespace Pestilentia.Editor
{
    internal static class SurfaceLibrary
    {
        internal const string Art = Foundation.Root+"Art/";
        private static Color Hex(int n) => new Color32((byte)(n>>16),(byte)(n>>8),(byte)n,255);

        // One repeat covers two metres. Periodic fields keep growth continuous at tile edges.
        private static Color Pixel(string id,int x,int y)
        {
            float u = x*PI/32, v = y*PI/32;
            int a = x%32, b = y%32;
            float hash = Repeat(Sin(x*13.71f+y*78.23f)*4375.3f,1);
            float cloud = Sin(u*2+Cos(v*3))+Cos(v*4+Sin(u*3))+Sin(5*u+v*3)+hash;
            float wear = cloud + Sin(9*v+u*5)*.6f;
            float vein = Abs(Sin(4*u+Sin(3*v)+.4f*Sin(v*7+u*2)));
            float fiber = Sin(17*u+4*Sin(v*2)+3*Sin(v+u*2));
            float cell = Cos(6*u+Sin(3*v))+Sin(6*v+Cos(4*u));
            bool chip = wear>2.05f || (hash>.88f && (a<3 || b<3));
            bool border = a==0 || b==0;
            bool bolt = (a==3 || a==28) && (b==3 || b==28);
            Color c = Hex(0x525958);
            if (id=="Concrete") c = Hex(0x888374)*(wear>2.3f?.7f:1);
            else if (id=="Grate")
            {
                c = Hex(0x606561);
                if (a>2 && b>2 && a<30 && b<30)
                    c = y%6<2 ? Hex(0x919083) : x%8<2 ? Hex(0x444947) : Hex(0x171d1d);
            }
            else if (id=="Hazard") c = ((x+y)%32<16 && !chip) ? Hex(0xe6a63c) : Hex(0x252424);
            else if (id=="Emergency")
                c = x>4 && x<60 && y>6 && y<57 && y%12>3 && x%16>1 ? Hex(0xff8c22) : Hex(0x100d09);
            else if (id=="Flesh") c = Hex(vein<.16f?0x48212a:0x983f39)*(1+.19f*fiber);
            else if (id=="Fungus") c = Hex(cell>1.42f?0xe3a95e:cell>.55f?0xa35c37:0x693b31);
            else if (id=="Calcite") c = Hex(0xc4b797)*(vein<.12f?.56f:1+.13f*fiber);
            else if (id=="Membrane") c = Hex(vein<.2f?0x70414a:0x382630)*(1+.26f*fiber);
            else if (id=="Lumen") c = Hex(cell>1.32f?0xb2ffd3:vein<.25f?0x43d8aa:0x103831);
            else
            {
                if (id=="Paint") c = Hex(chip?0x493831:0x969789);
                if (id=="Rust" || id=="Corrosion" || id=="Invasion" || id=="Bloom")
                    c = Hex(wear>(id=="Rust"?-.65f:.72f)?0x904527:0x555f58);
                if (a==1 || b==1) c *= 1.32f;
                if (border || bolt || (b==24 && a>17 && a<28)) c *= .32f;
                if (hash>.62f && (x+3*y)%64==8) c *= 1.48f;
                if ((id=="Invasion" && wear>1.38f) || (id=="Bloom" && wear>-.35f))
                    c = Hex(cell>1.45f?0xc89451:vein<.18f?0x455f46:0x853934)*(1+.25f*fiber);
            }
            c *= .85f + Floor((hash+cloud*.32f)*4)*.066f;
            c.a=1;
            return c;
        }

        internal static Material Get(string id)
        {
            string path = Art+"Materials/P03_"+id+".mat";
            if (File.Exists(path)) return AssetDatabase.LoadAssetAtPath<Material>(path);
            string file = Art+"Textures/P03_"+id+".png";
            if (!File.Exists(file))
            {
                var tex = new Texture2D(64,64,TextureFormat.RGB24,false);
                for (int y=0;y<64;y++)
                for (int x=0;x<64;x++) tex.SetPixel(x,y,Pixel(id,x,y));
                File.WriteAllBytes(file,tex.EncodeToPNG());
                Object.DestroyImmediate(tex);
                AssetDatabase.ImportAsset(file,ImportAssetOptions.ForceSynchronousImport);
                var importer = (TextureImporter)AssetImporter.GetAtPath(file);
                importer.filterMode=FilterMode.Point;
                importer.mipmapEnabled=true;
                importer.anisoLevel=2;
                importer.wrapMode=TextureWrapMode.Repeat;
                importer.textureCompression=TextureImporterCompression.Uncompressed;
                importer.SaveAndReimport();
            }
            var image = AssetDatabase.LoadAssetAtPath<Texture2D>(file);
            var mat = new Material(Shader.Find("Universal Render Pipeline/Lit"));
            mat.SetTexture("_BaseMap",image);
            mat.SetFloat("_Smoothness",id=="Membrane"?.56f:.19f);
            if (id=="Emergency" || id=="Lumen")
            {
                mat.EnableKeyword("_EMISSION");
                mat.SetTexture("_EmissionMap",image);
                mat.SetColor("_EmissionColor",Color.white*1.65f);
                mat.globalIlluminationFlags=MaterialGlobalIlluminationFlags.RealtimeIndirectEmission;
            }
            AssetDatabase.CreateAsset(mat,path);
            return mat;
        }
    }
}

