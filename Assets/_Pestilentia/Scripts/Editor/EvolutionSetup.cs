using System;
using System.Linq;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using Pestilentia.Evolution;

namespace Pestilentia.Editor
{
    public static class EvolutionSetup
    {
        public const string Scene="Assets/_Pestilentia/Scenes/Evolution_Lab.unity";
        [MenuItem("Pestilentia/Open Evolution Lab")]
        public static void Open()
        {
            if(!EditorApplication.isPlaying && EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo())
                EditorSceneManager.OpenScene(Scene);
        }
        public static void Install()
        {
            const string root="Assets/_Pestilentia/Resources";
            if(!AssetDatabase.IsValidFolder(root+"/Evolution")) AssetDatabase.CreateFolder(root,"Evolution");
            T Asset<T>(string key) where T:ScriptableObject
            {
                var path=root+"/Evolution/"+key+".asset";
                var a=AssetDatabase.LoadAssetAtPath<T>(path);
                if(!a) {a=ScriptableObject.CreateInstance<T>();AssetDatabase.CreateAsset(a,path);}
                EditorUtility.SetDirty(a);
                return a;
            }
            var p=Asset<EvolutionProfile>("FieldKit");
            p.Palette=WorldSetup.Profile(1).Biome;
            p.Samples=new BiologicalSample[7];
            void Sample(Tissue id,string title,string source,string study,int surface)
            {
                var s=Asset<BiologicalSample>("Sample_"+id);
                s.Title=title;s.Id=id;s.Source=source;s.Significance=study;s.Surface=surface;
                p.Samples[(int)id]=s;
            }
            Sample(Tissue.Shell,"Chitin fragment","Carapace","Crossed layers disperse impacts.",3);
            Sample(Tissue.Muscle,"Contractile tissue","Hollowstalker","Coiled fibres store tension.",12);
            Sample(Tissue.Filament,"Sensory filament","Skitter","Hairs resonate during movement.",5);
            Sample(Tissue.Colony,"Colony biomass","Veil colony","Living substrate binds damaged tissue.",11);
            Sample(Tissue.Membrane,"Spore membrane","Veil Drifter","Folded sacs release defensive dust.",13);
            Sample(Tissue.Vessel,"Vascular tissue","Crownspire","Lined vessels filter corrosive sap.",14);
            Sample(Tissue.Marrow,"Regenerative matter","Growth nodule","Nodules preserve active nutrients.",19);
            var list=new System.Collections.Generic.List<MutationDefinition>();
            MutationDefinition Define(Trait id,Group group,string title,Tissue source,int points,string detail,string plus,string minus,Factors f)
            {
                var d=Asset<MutationDefinition>("Trait_"+id);
                d.Id=id;d.Category=group;d.Title=title;d.Points=points;
                d.Origin=p.Samples[(int)source].Source;d.Surface=p.Samples[(int)source].Surface;
                d.Research=d.Samples=new[]{source};d.Description=detail;d.Benefit=plus;d.Cost=minus;
                d.Passive=f;list.Add(d);return d;
            }
            Define(Trait.Chitin,Group.Structural,"Chitin Integration",Tissue.Shell,12,"Overlap mineral scales beneath the glove.",
                "+20% kinetic, +15% impact and +10% biological resistance.","Speed -8%, jump -10%, movement noise +20%.",
                new Factors{Speed=.92f,Jump=.90f,Noise=1.2f,Kinetic=.20f,Impact=.15f,Biological=.1f});
            void PowerUp(MutationDefinition d,Power ability,float cost,float duration,float cooldown,float radius=0)
            {
                d.Ability=ability;d.Energy=cost;d.Seconds=duration;d.Cooldown=cooldown;d.Radius=radius;
            }
            PowerUp(Define(Trait.Muscle,Group.Motor,"Predatory Musculature",Tissue.Muscle,15,"Wind tension into the lower limbs.",
                "Sprint +15%, acceleration and jump +20%, air control +10%. Dash.",
                "Sprinting is 25% louder and drains 2 energy/s. Sprint bonus needs fuel.",
                new Factors{Sprint=1.15f,Jump=1.2f,Acceleration=1.2f,Air=1.1f}),Power.Dash,18,.2f,2.5f);
            PowerUp(Define(Trait.Echo,Group.Sensory,"Echo Perception",Tissue.Filament,10,"Map motion with sensory hairs.",
                "Briefly mark unobstructed moving organisms.","Stationary targets vanish. Kinetic resistance -5%.",
                new Factors{Kinetic=-.05f}),Power.Echo,15,4,10,13);
            var repair=Define(Trait.Repair,Group.Metabolic,"Symbiotic Regeneration",Tissue.Colony,15,"Graft a living wound seal.",
                "Heal 1.5 HP/s after 6s safe. Biological resistance +10%. Absorb remains.",
                "Automatically spends 2 energy per HP. Toxic resistance -5%.",new Factors{Biological=.1f,Toxic=-.05f});
            repair.Samples=repair.Research=new[]{Tissue.Colony,Tissue.Marrow};
            repair.Origin="Veil colony + growth nodule";
            repair.Synergy=new[]{Trait.Tolerance};repair.Bonus.Recovery=1.25f;
            PowerUp(Define(Trait.Spores,Group.Defensive,"Spore Discharge",Tissue.Membrane,13,"Vent a local defensive cloud.",
                "Repels small grazers. Armored creatures resist.","Expensive discharge. Exposed sacs raise exposure gain by 8 points.",
                new Factors{Exposure=-.08f}),Power.Spores,27,3,13,5);
            Define(Trait.Tolerance,Group.Structural,"Mycelial Tolerance",Tissue.Vessel,10,"Line the airways with vascular filters.",
                "Toxic +30%, corrosive +22%, exposure resistance +35%. Absorb crown sap.",
                "Fragile lining. Impact resistance -8%.",new Factors{Toxic=.3f,Corrosive=.22f,Exposure=.35f,Impact=-.08f});
            var signature=Define(Trait.Signature,Group.Symbiotic,"Symbiotic Signature",Tissue.Colony,20,"Express a familiar colony pattern.",
                "Calms compatible grazers. Access high colonies. Quieter movement (-10%).",
                "Hungry predators prioritize familiar prey.",new Factors{Affinity=.45f,Noise=.9f});
            signature.Origin="Veil colony + Skitter + Veil Drifter";
            signature.Research=signature.Samples=new[]{Tissue.Colony,Tissue.Filament,Tissue.Membrane};
            signature.Requires=new[]{Trait.Repair};signature.Categories=new[]{Group.Structural};
            signature.Observations=2;signature.Threshold=45;
            var strike=Define(Trait.Strike,Group.Structural,"Chitin Strike",Tissue.Shell,10,
                "Brace the forearm and drive the plates into the target under your reticle.",
                "38 damage within 2 m after a short windup.","Briefly interrupts firing. Misses still consume energy.",new Factors());
            strike.Ability=Power.Strike;strike.Damage=38;strike.Energy=12;strike.Seconds=.18f;strike.Cooldown=1.5f;strike.Radius=2;
            var lunge=Define(Trait.Lunge,Group.Motor,"Predatory Lunge",Tissue.Muscle,14,
                "Spring along your movement direction. Keep the target in your sights.",
                "Travel up to 4 m and strike for 45 damage within 2 m.","Ground launch only. Exposed during recovery.",new Factors());
            lunge.Ability=Power.Lunge;lunge.Damage=45;lunge.Energy=20;lunge.Seconds=.24f;lunge.Cooldown=5;lunge.Radius=2;lunge.Travel=4;
            var snare=Define(Trait.Snare,Group.Symbiotic,"Vascular Snare",Tissue.Vessel,12,
                "Aim a contracting filament at one moving organism.",
                "Slow a target within 9 m for 3 seconds. Creates room to retreat.","Armour resists binding. The target can still attack.",new Factors());
            snare.Ability=Power.Snare;snare.Energy=16;snare.Seconds=.16f;snare.Cooldown=6;snare.Radius=9;snare.SlowSeconds=3;
            foreach(var combat in new[]{strike,lunge,snare})combat.Samples=Array.Empty<Tissue>();
            var guard=Define(Trait.Guard,Group.Defensive,"Carapace Guard",Tissue.Shell,12,
                "Fold overlapping plates across the suit. Firearms remain available.",
                "Adds 32% kinetic, impact and biological resistance for 3 seconds.","Movement speed drops 35%. No acid or toxin protection.",new Factors());
            guard.Requires=new[]{Trait.Chitin};guard.Samples=Array.Empty<Tissue>();
            guard.Ability=Power.Guard;guard.Energy=22;guard.Seconds=3;guard.Cooldown=10;guard.Protection=.32f;
            p.Traits=list.ToArray();
            if(!AssetDatabase.LoadAssetAtPath<SceneAsset>(Scene) && !AssetDatabase.CopyAsset(WorldSetup.Path,Scene))
                throw new Exception("Lab creation failed");
            var scenes=EditorBuildSettings.scenes.ToList();
            if(!scenes.Exists(x=>x.path==Scene)) scenes.Add(new EditorBuildSettingsScene(Scene,true));
            EditorBuildSettings.scenes=scenes.ToArray();
            AssetDatabase.SaveAssets();
            var state=new Progression();
            var shell=p.Samples[0];var armor=p.Traits[0];
            state.Examined[0]=true;
            if(!state.Add(shell,1) || !state.Analyze(shell.Id) || !state.Integrate(armor,p,true,true) ||
               state.Integrate(armor,p,true,true) || state.Stock[0]!=0 || state.Evaluate(p).Speed!=.92f ||
               state.Evaluate(p).Kinetic!=.2f || state.Assimilation!=12) throw new Exception("Armor integration failed");
            Debug.Log("Chitin transaction and modifiers passed");
        }
        [MenuItem("Pestilentia/Build Phase 11 Windows")]
        public static void Build()
        {
            var scenes=EditorBuildSettings.scenes.Where(x=>x.enabled).OrderByDescending(x=>x.path==WorldSetup.Path).Select(x=>x.path).ToArray();
            var report=BuildPipeline.BuildPlayer(scenes,"Builds/Phase11/Pestilentia.exe",BuildTarget.StandaloneWindows64,BuildOptions.Development);
            if(report.summary.result!=UnityEditor.Build.Reporting.BuildResult.Succeeded) throw new Exception("Build failed");
        }
    }
}
