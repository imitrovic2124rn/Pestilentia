using System;
using System.IO;
using System.Linq;
using Pestilentia.Rendering;
using Pestilentia.Core;
using UnityEngine;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine.SceneManagement;
using UnityEngine.InputSystem;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;

namespace Pestilentia.Editor
{
    public static class RetroSetup
    {
        internal const string Lab="Retro_Visual_Test";
        private static string PathFor(int i) => Foundation.Root+"Settings/"+new[]{"PESTILENTIA_DEFAULT","INDUSTRIAL","BIOLIFE","CLEAN_REFERENCE"}[i]+".asset";

        [MenuItem("Pestilentia/Open Visual Showcase")]
        public static void Open()
        {
            if(!EditorApplication.isPlayingOrWillChangePlaymode && EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo())
                EditorSceneManager.OpenScene(Foundation.PathFor(Lab));
        }

        private static RetroRenderProfile Profile(int i)
        {
            string path=PathFor(i);
            if(File.Exists(path)) return AssetDatabase.LoadAssetAtPath<RetroRenderProfile>(path);
            var p=ScriptableObject.CreateInstance<RetroRenderProfile>();
            if(i==1)
            {
                p.Resolution=ResolutionPreset.Sharp;
                p.Density=.018f;
                p.Saturation=.68f;
                p.Highlights=new Color(1,.85f,.66f);
                p.Shadows=new Color(.055f,.064f,.083f);
                p.Levels=48;
                p.Dither=false;
            }
            if(i==2)
            {
                p.Resolution=ResolutionPreset.Balanced;
                p.Density=.071f;
                p.Mist=new Color(.06f,.26f,.22f);
                p.Highlights=new Color(.8f,1,.91f);
                p.Shadows=new Color(.065f,.034f,.063f);
                p.Saturation=1.16f;
                p.Levels=21;
                p.Intensity=.63f;
                p.Vignette=.28f;
            }
            if(i==3)
            {
                p.Pixelation=p.Processing=p.Quantize=p.Dither=p.Fog=false;
                p.Contrast=p.Saturation=1;
                p.Exposure=p.Vignette=0;
                p.Shadows=Color.black;
                p.Highlights=Color.white;
            }
            AssetDatabase.CreateAsset(p,path);
            return p;
        }

        [MenuItem("Pestilentia/Set Up Retro Rendering")]
        public static void Setup()
        {
            if(EditorApplication.isPlayingOrWillChangePlaymode) return;
            if(!Application.isBatchMode && EditorSceneManager.GetSceneManagerSetup().Any(s=>string.IsNullOrEmpty(s.path) || SceneManager.GetSceneByPath(s.path).isDirty))
            {
                Debug.LogWarning("Save open scenes before running retro setup.");
                return;
            }
            for(int i=0;i<4;i++) Profile(i);
            string path=Foundation.PathFor(Lab);
            void Attach(Camera camera,Transform[] stations)
            {
                var view=new SerializedObject(camera.gameObject.AddComponent<RetroView>());
                view.FindProperty("_shader").objectReferenceValue=Shader.Find("Pestilentia/Signal");
                void Assign(string key,UnityEngine.Object[] refs)
                {
                    var list=view.FindProperty(key);
                    list.arraySize=refs.Length;
                    for(int i=0;i<refs.Length;i++) list.GetArrayElementAtIndex(i).objectReferenceValue=refs[i];
                }
                Assign("_profiles",Enumerable.Range(0,4).Select(Profile).ToArray());
                Assign("_stations",stations);
                view.ApplyModifiedPropertiesWithoutUndo();
            }
            var original=EditorSceneManager.GetSceneManagerSetup();
            try
            {
                var chamber=EditorSceneManager.OpenScene(Foundation.PathFor(SceneLoader.Chamber));
                if(!Camera.main.GetComponent<RetroView>())
                {
                    Attach(Camera.main,Array.Empty<Transform>());
                    if(!EditorSceneManager.SaveScene(chamber)) throw new IOException(chamber.path);
                }
                if(!File.Exists(path))
                {
                    var scene=EditorSceneManager.NewScene(NewSceneSetup.EmptyScene,NewSceneMode.Single);
                    var poses=new VisualLab().Build();
                    Chamber.CameraAt(poses[0].position,poses[0].rotation);
                    Attach(Camera.main,poses);
                    var entry=new SerializedObject(new GameObject("Application Entry").AddComponent<SceneEntry>());
                    entry.FindProperty("_actions").objectReferenceValue=AssetDatabase.LoadAssetAtPath<InputActionAsset>(Foundation.InputPath);
                    entry.ApplyModifiedPropertiesWithoutUndo();
                    RenderSettings.ambientMode=AmbientMode.Flat;
                    RenderSettings.ambientLight=new Color(.35f,.35f,.39f);
                    var sun=new GameObject("Rim").AddComponent<Light>();
                    sun.type=LightType.Directional;
                    sun.intensity=.46f;
                    sun.transform.rotation=Quaternion.Euler(36,-38,0);
                    if(!EditorSceneManager.SaveScene(scene,path)) throw new IOException(path);
                }
            }
            finally
            {
                if(original.Length>0 && original.All(s=>!string.IsNullOrEmpty(s.path)))
                    EditorSceneManager.RestoreSceneManagerSetup(original);
            }
            if(!EditorBuildSettings.scenes.Any(s=>s.path==path))
                EditorBuildSettings.scenes=EditorBuildSettings.scenes.Append(new EditorBuildSettingsScene(path,true)).ToArray();
            AssetDatabase.SaveAssets();
            Validate();
        }

        [MenuItem("Pestilentia/Validate Rendering")]
        public static void Validate()
        {
            if(!(GraphicsSettings.currentRenderPipeline is UniversalRenderPipelineAsset pipeline) ||
                pipeline.renderScale!=1 || pipeline.scriptableRenderer == null)
                throw new InvalidOperationException("Expected a valid URP renderer with render scale 1.");
            foreach(string name in new[]{Lab,SceneLoader.Chamber})
            {
                string path=Foundation.PathFor(name);
                if(!EditorBuildSettings.scenes.Any(s=>s.path==path && s.enabled))
                    throw new InvalidOperationException("Missing build scene "+name);
                var scene=EditorSceneManager.OpenPreviewScene(path);
                try
                {
                    var view=scene.GetRootGameObjects().SelectMany(r=>r.GetComponentsInChildren<RetroView>()).Single();
                    var data=new SerializedObject(view);
                    var shader=data.FindProperty("_shader").objectReferenceValue as Shader;
                    if(!shader || !shader.isSupported || (name==Lab && !view.HasStations))
                        throw new InvalidOperationException("Check shader and viewpoints in "+name);
                    var profiles=data.FindProperty("_profiles");
                    for(int i=0;i<4;i++)
                        if(!profiles.GetArrayElementAtIndex(i).objectReferenceValue ||
                            AssetDatabase.GetAssetPath(profiles.GetArrayElementAtIndex(i).objectReferenceValue)!=PathFor(i))
                            throw new InvalidOperationException("Missing profile "+PathFor(i));
                }
                finally { EditorSceneManager.ClosePreviewScene(scene); }
            }
            Debug.Log("Retro validation passed.");
        }
    }
}
