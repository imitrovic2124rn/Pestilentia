using System;
using System.Linq;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using Pestilentia.Ecology;

namespace Pestilentia.Editor
{
    public static class EcosystemSetup
    {
        public const string Scene="Assets/_Pestilentia/Scenes/Ecosystem_Lab.unity";
        [MenuItem("Pestilentia/Open Ecosystem Lab")]
        public static void Open()
        {
            if(!EditorApplication.isPlaying && EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo())
                EditorSceneManager.OpenScene(Scene);
        }
        public static void Install()
        {
            const string root="Assets/_Pestilentia/Resources";
            if(!AssetDatabase.IsValidFolder(root+"/Ecosystems")) AssetDatabase.CreateFolder(root,"Ecosystems");
            foreach(var name in new[]{"BALANCED","DEVELOPMENT_FAST","SLOW_ECOLOGY"})
            {
                string file=root+"/Ecosystems/"+name+".asset";
                if(AssetDatabase.LoadAssetAtPath<EcosystemProfile>(file)) continue;
                var p=ScriptableObject.CreateInstance<EcosystemProfile>();
                if(name=="DEVELOPMENT_FAST")
                {
                    p.Breeding=6;p.Dispersal=5;p.Census=3;p.Survey=2;p.Maturity=28;p.Cooldown=45;p.Grace=42;
                    p.Decay=32;p.Metabolism=1;p.MoveCooldown=28;p.Limit=112;p.Regrowth=.022f;
                }
                if(name=="SLOW_ECOLOGY")
                {
                    p.Maturity=240;p.Cooldown=300;p.Grace=210;p.Decay=180;p.Metabolism=.32f;
                    p.MoveCooldown=120;p.Regrowth=.006f;p.Breeding=35;p.Dispersal=30;p.Calming=.01f;
                }
                AssetDatabase.CreateAsset(p,file);
            }
            if(!AssetDatabase.LoadAssetAtPath<SceneAsset>(Scene) && !AssetDatabase.CopyAsset(WorldSetup.Path,Scene))
                throw new Exception("Lab creation failed");
            var scenes=EditorBuildSettings.scenes.ToList();
            if(!scenes.Exists(x=>x.path==Scene)) scenes.Add(new EditorBuildSettingsScene(Scene,true));
            EditorBuildSettings.scenes=scenes.ToArray();
            AssetDatabase.SaveAssets();
        }
        [MenuItem("Pestilentia/Build Phase 10 Windows")]
        public static void Build()
        {
            var scenes=EditorBuildSettings.scenes.Where(x=>x.enabled).OrderByDescending(x=>x.path==WorldSetup.Path).Select(x=>x.path).ToArray();
            var report=BuildPipeline.BuildPlayer(scenes,"Builds/Phase10/Pestilentia.exe",BuildTarget.StandaloneWindows64,BuildOptions.Development);
            if(report.summary.result!=UnityEditor.Build.Reporting.BuildResult.Succeeded) throw new Exception("Build failed");
        }
    }
}