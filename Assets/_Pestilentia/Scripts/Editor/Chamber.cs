using System.IO;
using UnityEditor;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;

namespace Pestilentia.Editor
{
    internal static class Chamber
    {
        internal static void CameraAt(Vector3 position, Quaternion rotation)
        {
            var camera = new GameObject("Main Camera").AddComponent<Camera>();
            camera.tag = "MainCamera";
            camera.transform.SetPositionAndRotation(position, rotation);
            camera.clearFlags = CameraClearFlags.SolidColor;
            camera.backgroundColor = new Color(.04f, .06f, .07f);
            camera.GetUniversalAdditionalCameraData().renderPostProcessing = false;
            camera.gameObject.AddComponent<AudioListener>();
        }

        private static Material Surface(string name, Color color, bool glow = false)
        {
            string path = Foundation.Root + "Art/Materials/" + name + ".mat";
            if (File.Exists(path)) return AssetDatabase.LoadAssetAtPath<Material>(path);
            var material = new Material(Shader.Find("Universal Render Pipeline/Lit"));
            material.SetColor("_BaseColor", color);
            material.SetFloat("_Smoothness", .28f);
            material.SetFloat("_Metallic", .18f);
            if (glow)
            {
                material.EnableKeyword("_EMISSION");
                material.SetColor("_EmissionColor", color * 1.4f);
            }
            AssetDatabase.CreateAsset(material, path);
            return material;
        }

        internal static void Build()
        {
            var iron = Surface("Graphite", new Color(.23f,.26f,.28f));
            var steel = Surface("Steel", new Color(.44f,.49f,.51f));
            var deck = Surface("Deck", new Color(.32f,.36f,.38f));
            var amber = Surface("Amber", new Color(1,.47f,.08f), true);
            var green = Surface("Beacon", new Color(.28f,.65f,.49f), true);
            var root = new GameObject("Chamber").transform;
            void Box(string name, float x, float y, float z, float w, float h, float d, Material mat, float pitch = 0)
            {
                var box = GameObject.CreatePrimitive(PrimitiveType.Cube);
                box.name = name;
                box.layer = LayerMask.NameToLayer("Environment");
                box.transform.SetParent(root);
                box.transform.SetPositionAndRotation(new Vector3(x,y,z), Quaternion.Euler(pitch,0,0));
                box.transform.localScale = new Vector3(w,h,d);
                box.GetComponent<MeshRenderer>().sharedMaterial = mat;
            }

            Box("Floor",0,-.25f,0,32,.5f,52,deck);
            Box("Ceiling",0,12.25f,0,32,.5f,52,iron);
            for (int side = -1; side <= 1; side += 2)
            {
                Box("Bulkhead",0,6,side*26,32,12,.5f,iron);
                Box("Hull",side*16,6,0,.5f,12,52,iron);
                for (int z = -24; z <= 24; z += 8)
                {
                    Box("Rib",side*15.5f,6,z,.5f,12,.8f,deck);
                    Box("Signal",side*15.21f,4,z,.08f,3,.24f,amber);
                    Box("Strip",side*6,11.9f,z,7,.12f,.32f,steel);
                }
                Box("Lane edge",side*3,0,0,.08f,.008f,50,steel);
                var spawn = new GameObject(side < 0 ? "Spawn A" : "Spawn B").transform;
                spawn.SetPositionAndRotation(new Vector3(0,.05f,side*21), Quaternion.Euler(0, side < 0 ? 0 : 180,0));
                Box("Spawn marker",0,0,side*21,2,.01f,2,green);
            }

            Box("Upper gallery",-10,1.5f,15,9,3,12,steel);
            Box("Lower deck",10,1,15,9,2,12,deck);
            // Ramp top surface runs from floor level to the gallery lip.
            for (int i = 0; i < 2; i++)
            {
                float run = i == 0 ? 12 : 7;
                float angle = Mathf.Atan2(3,run);
                Box("Incline",-12+i*4,1.5f-.1f*Mathf.Cos(angle),9-run/2+.1f*Mathf.Sin(angle),
                    3,.2f,Mathf.Sqrt(run*run+9),steel,-angle*Mathf.Rad2Deg);
            }
            for (int i = 1; i <= 10; i++)
                Box("Step " + i,9,i*.1f,4.75f+i*.5f,4,i*.2f,.5f,steel);
            Box("Passage wall",7,2,-10,.4f,4,12,steel);
            Box("Passage wall",11,2,-10,.4f,4,12,steel);
            foreach (int z in new[] {-16,-4})
            {
                Box("Jamb",7.65f,1.25f,z,1.1f,2.5f,.4f,deck);
                Box("Jamb",10.35f,1.25f,z,1.1f,2.5f,.4f,deck);
                Box("Lintel",9,3.25f,z,4,1.5f,.4f,iron);
                Box("Door light",9,2.65f,z,1.6f,.1f,.44f,amber);
            }
            Box("Cover",-8,.6f,-10,4,1.2f,2,steel);
            Box("Cover",-12,1.1f,-16,3,2.2f,2,deck);
            CameraAt(new Vector3(0,4,-24),Quaternion.Euler(8,0,0));
            RenderSettings.ambientMode = AmbientMode.Flat;
            RenderSettings.ambientLight = new Color(.45f,.49f,.52f);
            var sun = new GameObject("Key").AddComponent<Light>();
            sun.type = LightType.Directional;
            sun.transform.rotation = Quaternion.Euler(53,-28,0);
            sun.intensity = 1.4f;
            sun.shadows = LightShadows.Soft;
            root.Find("Ceiling").GetComponent<Renderer>().shadowCastingMode = ShadowCastingMode.Off;
            foreach (int z in new[] {-16,0,16})
            {
                var light = new GameObject("Emergency").AddComponent<Light>();
                light.transform.position = new Vector3(6,5,z);
                light.type = LightType.Point;
                light.color = new Color(1,.55f,.24f);
                light.range = 13;
                light.intensity = 12;
            }
        }
    }
}
