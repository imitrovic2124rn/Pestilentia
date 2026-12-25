using System;
using System.IO;
using System.Linq;
using Pestilentia.Core;
using Pestilentia.Player;
using Pestilentia.Procedural;
using Pestilentia.Rendering;
using Pestilentia.Survival;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.InputSystem;

namespace Pestilentia.Editor
{
    public static class WorldSetup
    {
        public static string Path=>Foundation.PathFor(SceneLoader.World);
        private const string Settings=Foundation.Root+"Settings/";
        public static readonly string[] Names={"DEVELOPMENT_SMALL","EXPLORATION_STANDARD","STRESS_TEST"};
        public static WorldGenerationProfile Profile(int i)=>AssetDatabase.LoadAssetAtPath<WorldGenerationProfile>(Settings+Names[i]+".asset");

        [MenuItem("Pestilentia/Open Procedural World")]
        public static void Open()
        {
            if(!EditorApplication.isPlaying && EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo())
                EditorSceneManager.OpenScene(Path);
        }
        [MenuItem("Pestilentia/Validate Generation Profiles")]
        public static void Validate()
        {
            for(int i=0;i<3;i++)
            {
                var p=Profile(i);
                GenerationValidator.Profile(p);
                if(p.Biome.Palette.Any(m=>!m) || p.Biome.Supplies.Length!=6 || p.Biome.Supplies.Any(s=>!s))
                    throw new InvalidOperationException("Invalid biome references");
                new WorldPlanner().Generate(p,p.DefaultSeed);
            }
            Debug.Log("Generation profiles passed.");
        }
        [MenuItem("Pestilentia/Validate Current Layout")]
        public static void Check()
        {
            var world=UnityEngine.Object.FindAnyObjectByType<WorldGenerationCoordinator>();
            if(!Application.isPlaying || !world || world.State!=GenerationState.Ready)
                throw new InvalidOperationException("Run Procedural_World in Play Mode first.");
            world.ValidateCurrent();
            Debug.Log(world.Validation);
        }
        private static Material Tint(string file,string source,Color color)
        {
            string path=SurfaceLibrary.Art+"Materials/Hollow_"+file+".mat";
            var existing=AssetDatabase.LoadAssetAtPath<Material>(path);
            if(existing) return existing;
            var mat=new Material(SurfaceLibrary.Get(source));
            mat.SetColor("_BaseColor",color);
            AssetDatabase.CreateAsset(mat,path);
            return mat;
        }
        private static void Definitions()
        {
            string path=Settings+"Spore_Hollows.asset";
            var b=AssetDatabase.LoadAssetAtPath<BiomeDefinition>(path);
            if(!b)
            {
                b=ScriptableObject.CreateInstance<BiomeDefinition>();
                b.Ground=Tint("Loam","Calcite",new Color(.45f,.42f,.31f));
                b.Stone=Tint("Shale","Calcite",new Color(.36f,.405f,.32f));
                b.Crust=Tint("Crust","Fungus",new Color(.53f,.54f,.4f));
                b.Bone=SurfaceLibrary.Get("Calcite"); b.Tissue=SurfaceLibrary.Get("Flesh");
                b.Glow=SurfaceLibrary.Get("Lumen"); b.Metal=SurfaceLibrary.Get("Metal");
                b.Rust=SurfaceLibrary.Get("Rust"); b.Dark=SurfaceLibrary.Get("Membrane");
                b.Signal=SurfaceLibrary.Get("Emergency"); b.Cap=SurfaceLibrary.Get("Fungus");
                b.Supplies=Enum.GetNames(typeof(Resource)).Select(n=>AssetDatabase.LoadAssetAtPath<GameObject>(
                    Foundation.Root+"Prefabs/Interactables/"+n+".prefab").GetComponent<ResourcePickup>()).ToArray();
                b.View=UnityEngine.Object.Instantiate(AssetDatabase.LoadAssetAtPath<RetroRenderProfile>(Settings+"PESTILENTIA_DEFAULT.asset"));
                b.View.Mist=new Color(.21f,.255f,.19f);
                b.View.Density=.041f;
                AssetDatabase.CreateAsset(b.View,Settings+"Hollow_Mist.asset");
                AssetDatabase.CreateAsset(b,path);
            }
            for(int i=0;i<3;i++)
            {
                if(Profile(i)) continue;
                var p=ScriptableObject.CreateInstance<WorldGenerationProfile>();
                p.Biome=b;
                p.DefaultSeed=new[]{182,7843,34917}[i];
                p.OptionalChance=.8f;
                if(i==0) { p.MainLength=5; p.Regions=new(6,8); p.BranchDepth=2; }
                if(i==2) { p.MainLength=17; p.Regions=new(25,40); p.OptionalChance=.94f; p.BranchDepth=4; }
                AssetDatabase.CreateAsset(p,Settings+Names[i]+".asset");
            }
            AssetDatabase.SaveAssets();
        }
        public static void Setup()
        {
            if(!Application.isBatchMode) throw new InvalidOperationException("Batch setup only");
            Definitions();
            Validate();
            if(!File.Exists(Path))
            {
                var scene=EditorSceneManager.NewScene(NewSceneSetup.EmptyScene,NewSceneMode.Single);
                var go=new GameObject("Application Entry");
                var entry=new SerializedObject(go.AddComponent<SceneEntry>());
                entry.FindProperty("_player").objectReferenceValue=AssetDatabase.LoadAssetAtPath<GameObject>(
                    Foundation.Root+"Prefabs/Player/Player.prefab").GetComponent<PlayerController>();
                entry.FindProperty("_actions").objectReferenceValue=AssetDatabase.LoadAssetAtPath<InputActionAsset>(Foundation.InputPath);
                entry.ApplyModifiedPropertiesWithoutUndo();
                var world=go.AddComponent<WorldGenerationCoordinator>();
                world.Human=AssetDatabase.LoadAssetAtPath<PlayerMovementProfile>(Settings+"Human_Default.asset");
                world.Profiles=Enumerable.Range(0,3).Select(Profile).ToArray();
                var b=world.Profiles[1].Biome;
                world.Seed=world.Profiles[1].DefaultSeed;
                Chamber.CameraAt(new Vector3(0,1.7f,-5),Quaternion.identity);
                Camera.main.backgroundColor=b.View.Mist;
                var view=new SerializedObject(Camera.main.gameObject.AddComponent<RetroView>());
                view.FindProperty("_shader").objectReferenceValue=Shader.Find("Pestilentia/Signal");
                var list=view.FindProperty("_profiles");
                list.arraySize=4;
                list.GetArrayElementAtIndex(0).objectReferenceValue=b.View;
                int slot=1;
                foreach(string id in new[]{"INDUSTRIAL","BIOLIFE","CLEAN_REFERENCE"})
                    list.GetArrayElementAtIndex(slot++).objectReferenceValue=AssetDatabase.LoadAssetAtPath<RetroRenderProfile>(Settings+id+".asset");
                view.ApplyModifiedPropertiesWithoutUndo();
                RenderSettings.ambientMode=AmbientMode.Flat;
                RenderSettings.ambientLight=b.Ambient;
                RenderSettings.fog=true;
                RenderSettings.fogMode=FogMode.ExponentialSquared;
                RenderSettings.fogDensity=b.View.Density;
                RenderSettings.fogColor=b.View.Mist;
                var light=new GameObject("Filtered daylight").AddComponent<Light>();
                light.type=LightType.Directional; light.intensity=1.35f; light.color=b.Sun;
                light.shadows=LightShadows.Soft;
                light.transform.rotation=Quaternion.Euler(46,-42,0);
                if(!EditorSceneManager.SaveScene(scene,Path)) throw new IOException(Path);
            }
            EditorBuildSettings.scenes=EditorBuildSettings.scenes.Where(s=>s.path!=Path)
                .Append(new EditorBuildSettingsScene(Path,true)).ToArray();
            Debug.Log("World setup passed.");
        }
    }
}
