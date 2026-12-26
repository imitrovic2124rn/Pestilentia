using System;
using System.Linq;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using Pestilentia.Rendering;
using Pestilentia.Campaign;

namespace Pestilentia.Editor
{
    public static class CampaignSetup
    {
        public static void Install()
        {
            var world=EditorSceneManager.OpenScene(WorldSetup.Path);
            var source=world.GetRootGameObjects().SelectMany(x=>x.GetComponentsInChildren<RetroView>()).Single();
            var menu=EditorSceneManager.OpenScene(Foundation.PathFor("MainMenu"),OpenSceneMode.Additive);
            var camera=menu.GetRootGameObjects().SelectMany(x=>x.GetComponentsInChildren<Camera>()).Single();
            var view=camera.GetComponent<RetroView>()??camera.gameObject.AddComponent<RetroView>();
            EditorUtility.CopySerialized(source,view);
            if(!camera.GetComponent<FlightDeck>())camera.gameObject.AddComponent<FlightDeck>();
            EditorSceneManager.MarkSceneDirty(menu);
            EditorSceneManager.SaveScene(menu);
            Validate();
        }
        [MenuItem("Pestilentia/Validate Campaign")]
        public static void Validate()
        {
            Expedition.Load();
            foreach(var name in new[]{"Bootstrap","MainMenu","Procedural_World"})
                if(!EditorBuildSettings.scenes.Any(x=>x.enabled && x.path==Foundation.PathFor(name)))
                    throw new Exception("Missing scene "+name);
            if(WorldSetup.Profile(1).MainLength!=8) throw new Exception("Expected eight main regions");
            Debug.Log("Campaign definitions passed");
        }
        [MenuItem("Pestilentia/Build Phase 12 Windows")]
        public static void Build()
        {
            Validate();
            var scenes=EditorBuildSettings.scenes.Where(x=>x.enabled).Select(x=>x.path).ToArray();
            var report=BuildPipeline.BuildPlayer(scenes,"Builds/Phase12/Pestilentia.exe",BuildTarget.StandaloneWindows64,BuildOptions.Development);
            if(report.summary.result!=UnityEditor.Build.Reporting.BuildResult.Succeeded)throw new Exception("Build failed");
        }
    }
}