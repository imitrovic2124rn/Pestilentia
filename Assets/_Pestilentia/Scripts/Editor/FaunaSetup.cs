using UnityEditor;
using UnityEngine;
using Pestilentia.Ecology;
using Pestilentia.Procedural;
using Pestilentia.Survival;
using System;

namespace Pestilentia.Editor
{
    public static class FaunaSetup
    {
        public const string Sandbox="Assets/_Pestilentia/Scenes/Ecology_Sandbox.unity";
        [MenuItem("Pestilentia/Open Ecology Sandbox")]
        public static void Open()
        {
            if(!EditorApplication.isPlaying && UnityEditor.SceneManagement.EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo())
                UnityEditor.SceneManagement.EditorSceneManager.OpenScene(Sandbox);
        }
        [MenuItem("Pestilentia/Build Phase 09 Windows")]
        public static void Build()
        {
            var scenes=new System.Collections.Generic.List<string>{WorldSetup.Path};
            foreach(var scene in EditorBuildSettings.scenes)
                if(scene.enabled && scene.path!=WorldSetup.Path) scenes.Add(scene.path);
            if(!scenes.Contains(Sandbox)) throw new InvalidOperationException("Sandbox scene missing");
            var report=BuildPipeline.BuildPlayer(scenes.ToArray(),"Builds/Phase09/Pestilentia.exe",
                BuildTarget.StandaloneWindows64,BuildOptions.Development);
            if(report.summary.result!=UnityEditor.Build.Reporting.BuildResult.Succeeded)
                throw new InvalidOperationException("Player build failed");
        }
        public static void Install()
        {
            Run();
            if(!AssetDatabase.LoadAssetAtPath<SceneAsset>(Sandbox) && !AssetDatabase.CopyAsset(WorldSetup.Path,Sandbox))
                throw new InvalidOperationException("Sandbox creation failed");
            var scenes=new System.Collections.Generic.List<EditorBuildSettingsScene>(EditorBuildSettings.scenes);
            if(!scenes.Exists(x=>x.path==Sandbox)) scenes.Add(new EditorBuildSettingsScene(Sandbox,true));
            EditorBuildSettings.scenes=scenes.ToArray();
        }
        public static void Run()
        {
            string path=Foundation.Root+"Resources";
            if(!AssetDatabase.IsValidFolder(path)) AssetDatabase.CreateFolder(Foundation.Root.TrimEnd('/'),"Resources");
            if(!AssetDatabase.IsValidFolder(path+"/Fauna")) AssetDatabase.CreateFolder(path,"Fauna");
            CreatureDefinition Make(Species kind,string title,string role,Relation[] relations,params HabitatCover[] habitats)
            {
                string file=path+"/Fauna/"+kind+".asset";
                var d=AssetDatabase.LoadAssetAtPath<CreatureDefinition>(file);
                if(!d){d=ScriptableObject.CreateInstance<CreatureDefinition>();AssetDatabase.CreateAsset(d,file);}
                d.Kind=kind;d.Title=title;d.Ecology=role;d.Relations=relations;
                d.Habitats=habitats.Length>0?habitats:(HabitatCover[])Enum.GetValues(typeof(HabitatCover));
                d.Armor=new[]{new Resistance(DamageType.Toxic,.3f)};
                EditorUtility.SetDirty(d);
                return d;
            }
            Make(Species.Skitter,"Skitter","Detritus gleaner",new[]{Relation.Ignore,Relation.Danger,Relation.Watch,Relation.Ignore,Relation.Watch});
            var h=Make(Species.Hollowstalker,"Hollowstalker","Ambush hunter",
                new[]{Relation.Prey,Relation.Ignore,Relation.Danger,Relation.Ignore,Relation.Prey},
                HabitatCover.Narrow,HabitatCover.Protected,HabitatCover.RootCover,HabitatCover.SporeMargin,HabitatCover.ElevatedFold);
            h.Vitality=120;h.Height=1.04f;h.Radius=.53f;h.Walk=2.4f;h.Run=6.5f;h.Stride=1.55f;
            h.Turn=240;h.Sight=22;h.Fov=128;h.Hearing=27;h.Memory=6;h.Interval=.16f;
            h.Aggression=.59f;h.Curiosity=.84f;h.Sensitivity=.48f;h.Predator=true;h.Grazer=false;
            h.Attack=new Strike{Damage=28,Reach=1.64f,Arc=104,Prepare=.46f,Active=.27f,Recovery=.57f,Cooldown=2.2f,Type=DamageType.Impact};
            var c=Make(Species.Carapace,"Carapace","Territorial plate grazer",
                new[]{Relation.Ignore,Relation.Intruder,Relation.Ignore,Relation.Ignore,Relation.Intruder},
                HabitatCover.RootCover,HabitatCover.MineralShelter,HabitatCover.Protected,HabitatCover.SporeMargin);
            c.Vitality=260;c.Height=1.63f;c.Radius=1.06f;c.Walk=1.3f;c.Run=7;c.Stride=2.3f;
            c.Turn=132;c.Acceleration=21;c.Sight=13;c.Fov=192;c.Hearing=15;c.Near=3.7f;
            c.Sensitivity=.43f;c.Curiosity=.13f;c.Territory=3.6f;c.Aggression=.12f;
            c.Armor=new[]{new Resistance(DamageType.Kinetic,.48f),new Resistance(DamageType.Impact,.42f)};
            c.Attack=new Strike{Damage=36,Reach=1.94f,Arc=88,Prepare=.75f,Active=.86f,Recovery=1.15f,Cooldown=4.6f,Type=DamageType.Impact};
            var v=Make(Species.VeilDrifter,"Veil Drifter","Aerial colony feeder",
                new[]{Relation.Ignore,Relation.Danger,Relation.Ignore,Relation.Ignore,Relation.Watch},
                HabitatCover.ElevatedFold,HabitatCover.RootCover,HabitatCover.SporeMargin,HabitatCover.MineralShelter);
            v.Vitality=40;v.Altitude=2.15f;v.Radius=.46f;v.Height=.86f;v.Walk=1.5f;v.Run=3.8f;
            v.Sight=14;v.Sensitivity=.96f;v.Curiosity=.56f;v.Turn=106;v.Acceleration=4;v.Hearing=22;
            v.Armor=new[]{new Resistance(DamageType.Toxic,.85f)};
            AssetDatabase.SaveAssets();
        }
    }
}
