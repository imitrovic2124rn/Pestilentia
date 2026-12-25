using System;
using System.IO;
using System.Linq;
using Pestilentia.Core;
using Pestilentia.Player;
using Pestilentia.Weapons;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

namespace Pestilentia.Editor
{
    public static class ArmorySetup
    {
        private const string PlayerPath=Foundation.Root+"Prefabs/Player/Player.prefab";
        public static string PathFor(string id)=>Foundation.Root+"ScriptableObjects/"+id+".asset";

        [MenuItem("Pestilentia/Set Up Armory")]
        public static void Setup()
        {
            var previous=EditorSceneManager.GetSceneManagerSetup();
            if(EditorApplication.isPlayingOrWillChangePlaymode || (!Application.isBatchMode &&
                previous.Any(s=>string.IsNullOrEmpty(s.path) || SceneManager.GetSceneByPath(s.path).isDirty)))
                throw new InvalidOperationException("Save open scenes before adding the armory.");
            Inputs();
            var art=new ArmoryArt();
            string[] ids={"M7","K12","S4"};
            for(int i=0;i<ids.Length;i++)
            {
                string path=PathFor(ids[i]);
                if(File.Exists(path)) continue;
                var d=ScriptableObject.CreateInstance<WeaponDefinition>();
                d.Id=ids[i];
                d.HitMask=LayerMask.GetMask("Default","Environment","Creature","Interactable");
                d.Model=art.Build(d.Id,i);
                d.DisplayName="M-7 WARDEN";
                d.Category="Service pistol";
                d.Description="Compact crew emergency sidearm with an exposed service slide.";
                if(i==1)
                {
                    d.DisplayName="K-12 BREACH";
                    d.Category="Automatic carbine";
                    d.Description="Short security carbine for pressurized transfer corridors.";
                    d.Mode=FireMode.Automatic;
                    d.Damage=18; d.Rpm=660; d.Capacity=30; d.StartingReserve=120; d.MaxReserve=240;
                    d.Reload=1.9f; d.Range=110; d.Spread=1.2f; d.Kick=1.1f; d.Horizontal=.45f;
                    d.Recovery=4.8f; d.Noise=1.35f; d.Bloom=.61f; d.Flash=1.2f; d.Push=.04f;
                    d.Hold=new Vector3(.153f,-.157f,.357f);
                    d.Equip=.32f; d.Holster=.21f;
                }
                if(i==2)
                {
                    d.DisplayName="S-4 RUPTURE";
                    d.Category="Breach shotgun";
                    d.Description="Tube-fed mechanical breacher with a reinforced pump.";
                    d.Mode=FireMode.Pump;
                    d.Damage=12; d.Pellets=8; d.Rpm=75; d.Capacity=6; d.StartingReserve=24; d.MaxReserve=48;
                    d.Reload=.6f; d.Range=45; d.Spread=5.5f; d.Kick=5.2f; d.Horizontal=.8f;
                    d.Recovery=4; d.Flash=1.65f; d.Push=.092f; d.Bloom=2; d.Noise=2;
                    d.Hold=new Vector3(.167f,-.16f,.376f);
                    d.Equip=.38f; d.Holster=.24f; d.FocusSpread=.72f; d.Zoom=5;
                }
                AssetDatabase.CreateAsset(d,path);
            }
            string fxPath=Foundation.Root+"Art/Materials/Arm_Particles.mat";
            if(!File.Exists(fxPath))
            {
                var fx=new Material(Shader.Find("Universal Render Pipeline/Particles/Unlit"));
                fx.SetFloat("_Surface",1);
                fx.SetFloat("_ZWrite",0);
                fx.SetFloat("_SrcBlend",5);
                fx.SetFloat("_DstBlend",10);
                fx.EnableKeyword("_SURFACE_TYPE_TRANSPARENT");
                fx.renderQueue=3000;
                AssetDatabase.CreateAsset(fx,fxPath);
            }
            var prefab=PrefabUtility.LoadPrefabContents(PlayerPath);
            try
            {
                if(!prefab.GetComponent<PlayerWeaponController>())
                {
                    var data=new SerializedObject(prefab.AddComponent<PlayerWeaponController>());
                    var array=data.FindProperty("_loadout");
                    array.arraySize=ids.Length;
                    for(int i=0;i<ids.Length;i++) array.GetArrayElementAtIndex(i).objectReferenceValue=
                        AssetDatabase.LoadAssetAtPath<WeaponDefinition>(PathFor(ids[i]));
                    data.FindProperty("_particles").objectReferenceValue=AssetDatabase.LoadAssetAtPath<Material>(fxPath);
                    data.ApplyModifiedPropertiesWithoutUndo();
                    PrefabUtility.SaveAsPrefabAsset(prefab,PlayerPath);
                }
            }
            finally { PrefabUtility.UnloadPrefabContents(prefab); }
            try
            {
                var scene=EditorSceneManager.OpenScene(Foundation.PathFor(SceneLoader.Chamber));
                if(!GameObject.Find("Ballistics annex"))
                {
                    Range();
                    if(!EditorSceneManager.SaveScene(scene)) throw new IOException(scene.path);
                }
            }
            finally
            {
                if(previous.Length>0 && previous.All(s=>!string.IsNullOrEmpty(s.path)))
                    EditorSceneManager.RestoreSceneManagerSetup(previous);
            }
            AssetDatabase.SaveAssets();
            ProjectChecks.Validate();
        }

        private static void Inputs()
        {
            var asset=InputActionAsset.FromJson(File.ReadAllText(Foundation.InputPath));
            asset.name="PestilentiaInputActions";
            var map=asset.FindActionMap("Player",true);
            bool changed=false;
            for(int i=1;i<=3;i++)
            {
                if(map.FindAction("Weapon"+i)!=null) continue;
                map.AddAction("Weapon"+i,InputActionType.Button,"<Keyboard>/"+i);
                changed=true;
            }
            if(map.FindAction("CycleWeapon")==null)
            {
                map.AddAction("CycleWeapon",InputActionType.Value,"<Mouse>/scroll/y");
                changed=true;
            }
            if(changed)
            {
                File.WriteAllText(Foundation.InputPath,asset.ToJson());
                AssetDatabase.ImportAsset(Foundation.InputPath,ImportAssetOptions.ForceSynchronousImport);
            }
            UnityEngine.Object.DestroyImmediate(asset);
        }

        private static void Range()
        {
            var parent=new GameObject("Ballistics annex").transform;
            parent.position=new Vector3(34,0,-20);
            GameObject Block(string name,Vector3 pos,Vector3 scale,string mat,SurfaceKind kind,bool target=false)
            {
                var go=GameObject.CreatePrimitive(PrimitiveType.Cube);
                go.name=name;
                go.layer=LayerMask.NameToLayer("Environment");
                go.transform.SetParent(parent,false);
                go.transform.localPosition=pos;
                go.transform.localScale=scale;
                go.GetComponent<Renderer>().sharedMaterial=SurfaceLibrary.Get(mat);
                ImpactSurface surface=target?go.AddComponent<PracticeTarget>():go.AddComponent<ImpactSurface>();
                surface.Kind=kind;
                return go;
            }
            for(int i=0;i<13;i++)
            {
                float z=-3+4*i;
                for(int j=-2;j<=2;j++)
                    Block("Pad",new Vector3(j*4,-.2f,z),new Vector3(4,.4f,4),j==0?"Grate":"Concrete",j==0?SurfaceKind.Metal:SurfaceKind.Concrete);
                Block("Canopy",new Vector3(0,6.4f,z),new Vector3(20,.3f,4),"Metal",SurfaceKind.Metal)
                    .GetComponent<Renderer>().shadowCastingMode=UnityEngine.Rendering.ShadowCastingMode.Off;
                Block("Truss",new Vector3(0,6,z),new Vector3(20,.5f,.45f),"Metal",SurfaceKind.Metal);
                for(int side=-1;side<=1;side+=2)
                {
                    Block("Rib",new Vector3(9.6f*side,3,z),new Vector3(.6f,6,.65f),"Paint",SurfaceKind.Metal);
                    Block("Luminaire",new Vector3(4*side,5.7f,z),new Vector3(3,.17f,.32f),"Emergency",SurfaceKind.Metal);
                }
            }
            for(int i=0;i<5;i++)
            {
                var lamp=new GameObject("Amber").AddComponent<Light>();
                lamp.transform.SetParent(parent,false);
                lamp.transform.localPosition=new Vector3(i%2==0?-3:3,4,i*9);
                lamp.type=LightType.Point;
                lamp.range=8;
                lamp.color=new Color(1,.56f,.25f);
                lamp.intensity=13;
            }
            Block("Backstop",new Vector3(0,3,46),new Vector3(20,6,1),"Metal",SurfaceKind.Metal);
            for(int i=-1;i<=1;i+=2)
                Block("Shield",new Vector3(i*10,3,21),new Vector3(.3f,6,52),"Metal",SurfaceKind.Metal);
            for(int i=0;i<9;i++)
            {
                float z=5+i*5;
                Block("Distance band",new Vector3(0,0,z),new Vector3(19,.008f,.1f),"Hazard",SurfaceKind.Metal);
                foreach(int side in new[]{-1,1})
                    Block("Beacon",new Vector3(9.76f*side,2,z),new Vector3(.14f,3,.2f),"Emergency",SurfaceKind.Metal);
            }
            void Target(string name,float x,float z,float w,string mat,SurfaceKind kind,float travel=0)
            {
                var go=Block(name,new Vector3(x,1.71f,z),new Vector3(w,w,.16f),mat,kind,true);
                go.GetComponent<PracticeTarget>().Travel=travel;
                if(travel==0)
                {
                    Block("Stand",new Vector3(x,.81f,z+.18f),new Vector3(.16f,1.62f,.18f),"Metal",SurfaceKind.Metal);
                    Block("Base",new Vector3(x,.08f,z),new Vector3(1.12f,.16f,.73f),"Hazard",SurfaceKind.Metal);
                }
                var mark=Block("Witness",Vector3.zero,Vector3.one,"Emergency",kind);
                mark.transform.SetParent(go.transform,false);
                mark.transform.localScale=new Vector3(.25f,.25f,.12f);
                mark.transform.localPosition=new Vector3(0,0,-.54f);
                UnityEngine.Object.DestroyImmediate(mark.GetComponent<BoxCollider>());
                UnityEngine.Object.DestroyImmediate(mark.GetComponent<ImpactSurface>());
            }
            Target("Close plate",0,6,2,"Metal",SurfaceKind.Metal);
            Target("Mineral",-4,10,1.65f,"Concrete",SurfaceKind.Concrete);
            Target("Tissue",4,10,1.7f,"Flesh",SurfaceKind.Organic);
            Target("Precision",-7,26,.72f,"Paint",SurfaceKind.Metal);
            Target("Traverse",4,21,1.3f,"Paint",SurfaceKind.Metal,3);
            Target("Far plate",-3,40,1,"Paint",SurfaceKind.Metal);
            Target("Occluded",8,12,1.2f,"Flesh",SurfaceKind.Organic);
            Block("Occlusion wall",new Vector3(6,1.65f,9),new Vector3(1.7f,3.3f,.4f),"Hazard",SurfaceKind.Concrete);
            var point=new GameObject("Range start").AddComponent<PlayerSpawnPoint>();
            point.transform.SetParent(parent,false);
            point.transform.localPosition=Vector3.up*.06f;
            var entry=new SerializedObject(GameObject.Find("Application Entry").GetComponent<SceneEntry>());
            var list=entry.FindProperty("_spawns");
            list.arraySize++;
            list.GetArrayElementAtIndex(list.arraySize-1).objectReferenceValue=point;
            entry.ApplyModifiedPropertiesWithoutUndo();
        }
    }
}
