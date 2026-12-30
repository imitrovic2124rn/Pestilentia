using UnityEditor;
using UnityEngine;
using Pestilentia.Ecology;
using Pestilentia.Procedural;
using Pestilentia.Survival;
using System;
using System.Linq;
using Pestilentia.Evolution;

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
            void Finish(CreatureDefinition d,string links,Color color,float shell,float limb,float sensors,string study)
            {
                string[] threats={"2221","1211","4404","0121","1110","2221","1211","4444","1211"};
                d.Relations=links.Insert(9,threats[(int)d.Kind]).Select(x=>(Relation)(x-'0')).ToArray();
                d.Pigment=color;d.Shell=shell;d.Limbs=limb;d.Senses=sensors;d.Study=study;
                d.BreakAt=Mathf.Max(18,d.Vitality*.36f);
                EditorUtility.SetDirty(d);
            }
            Finish(Resources.Load<CreatureDefinition>("Fauna/Skitter"),"0210202401",new(.69f,.47f,.23f),.72f,.75f,1.22f,"The fork samples vibrations. Six alternating legs fold under the scutes.");
            Finish(h,"3020131003",new(.34f,.19f,.27f),.62f,.85f,1.42f,"Dorsal ribs guard the flank. Paired fans track movement before pursuit.");
            Finish(c,"0400004404",new(.76f,.65f,.43f),.42f,1.16f,1.32f,"The mantle lifts before a charge. Wear weakens the joined plates.");
            Finish(v,"0200200001",new(.68f,.22f,.32f),.52f,.92f,1.55f,"Bell tissue flexes around a suspended sensory sac.");
            CreatureDefinition Add(Species kind,string title,string role,float hp,float height,float radius,float walk,float run,float damage,float reach,params HabitatCover[] habitats)
            {
                var d=Make(kind,title,role,Array.Empty<Relation>(),habitats);
                d.HungerRate=kind switch
                {
                    Species.CeilingLurker=>.0045f,Species.MimicBloom=>.0035f,
                    Species.RiftHound=>.0085f,Species.Bloodweaver=>.006f,_=>.009f
                };
                d.Vitality=hp;d.Height=height;d.Radius=radius;d.Walk=walk;d.Run=run;
                d.Grazer=kind==Species.PaleWanderer;d.Predator=kind is Species.RiftHound or Species.CeilingLurker;
                d.Sensitivity=d.Predator?.54f:.95f;d.Fov=kind==Species.MimicBloom?360:170;
                d.Sight=kind==Species.MimicBloom?3:15;d.Hearing=14;d.Stride=height*1.45f;
                d.Attack=new Strike{Damage=damage,Reach=reach,Arc=kind==Species.MimicBloom?360:122,
                    Prepare=kind==Species.CeilingLurker?.87f:.58f,Active=.2f,Recovery=.79f,Cooldown=3.4f,Type=DamageType.Biological};
                return d;
            }
            var lurk=Add(Species.CeilingLurker,"Ceiling Lurker","Vault ambush predator",85,.72f,.42f,3,9,18,1.65f);
            Finish(lurk,"3003030003",new(.24f,.28f,.35f),.61f,.89f,1.4f,"Anchors to vaulted stone. The gripping hooks flex before a descent.");
            var worm=Add(Species.Bloodweaver,"Bloodweaver","Carrion scavenger",35,.46f,.245f,1.45f,3.9f,0,0,
                HabitatCover.RootCover,HabitatCover.ElevatedFold,HabitatCover.Protected,HabitatCover.SporeMargin,HabitatCover.MineralShelter);
            Finish(worm,"1221202201",new(.61f,.125f,.18f),.84f,.73f,1.21f,"The mouth ring strips finite biomass from remains. Startled adults flee.");
            var pack=Add(Species.RiftHound,"Rift Hound","Cooperative pursuit hunter",65,.94f,.43f,2.4f,5.6f,13,1.48f,
                HabitatCover.Open,HabitatCover.RootCover,HabitatCover.MineralShelter,HabitatCover.SporeMargin,HabitatCover.Narrow);
            Finish(pack,"3220130203",new(.22f,.45f,.43f),.71f,.91f,1.35f,"Three sensory prongs follow motion. Hunters alternate attack windows.");
            var bloom=Add(Species.MimicBloom,"Mimic Bloom","Rooted colony defender",70,1,.5f,0,0,11,2.12f,
                HabitatCover.SporeMargin,HabitatCover.RootCover,HabitatCover.Protected,HabitatCover.Narrow,HabitatCover.ElevatedFold);
            Finish(bloom,"4440044004",new(.48f,.44f,.25f),.42f,1,1.6f,"Overlapping valves guard a retractable core. The core opens in defence.");
            var pale=Add(Species.PaleWanderer,"Pale Wanderer","Migratory browser",150,2.37f,.51f,1.56f,3.7f,0,0);
            pale.Turn=115;pale.Acceleration=6;pale.Sensitivity=1.24f;
            Finish(pale,"0200102101",new(.83f,.84f,.68f),.79f,.86f,1.12f,"Slender supports carry a mineral crown between quiet feeding grounds.");
            foreach(var profile in Resources.LoadAll<EcosystemProfile>("Ecosystems"))
            {
                profile.PreyPriority=new float[]{5,0,0,0,0,2,0,0,0,0,0,0,0,0};
                profile.Web=profile.Web.Take(4).Concat(new Diet[]{
                    new(Species.CeilingLurker,1,1.2f,1,.0f,0,.6f,0,0,0,1,0),
                    new(Species.Bloodweaver,1,.42f,.37f,.19f,0,.2f,0,0,0,1.32f,.75f),
                    new(Species.RiftHound,2,1.05f,.85f,.06f,0,.53f,0,0,0,1,0),
                    new(Species.MimicBloom,1,.36f,.79f,0,0,.11f,.84f,0,0,0,.6f),
                    new(Species.PaleWanderer,1,1.48f,2.4f,.09f,0,.74f,.77f,1,0,0,0)
                }).Concat(profile.Web.Where(x=>(int)x.Species>=9)).ToArray();EditorUtility.SetDirty(profile);
            }
            var kit=Resources.Load<EvolutionProfile>("Evolution/FieldKit");
            kit.Species=new[]{Tissue.Filament,Tissue.Muscle,Tissue.Shell,Tissue.Membrane,Tissue.Shell,Tissue.Marrow,Tissue.Muscle,Tissue.Membrane,Tissue.Vessel,Tissue.Vessel,Tissue.Muscle,Tissue.Membrane,Tissue.Shell};
            kit.Recognition=new[]{.42f,.32f,.56f,.36f,.52f,.31f,.57f,.65f,.33f,.46f,.54f,.49f,.62f};
            kit.Fear=new[]{1,.36f,0,.14f,.74f,1,.57f,.02f,.85f,.54f,.31f,.59f,.08f};
            EditorUtility.SetDirty(kit);
            AssetDatabase.SaveAssets();
        }
    }
}
