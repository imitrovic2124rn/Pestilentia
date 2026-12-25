using System;
using System.Linq;
using Pestilentia.Core;
using Pestilentia.Player;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace Pestilentia.Editor
{
    public static class MovementSetup
    {
        private const string Prefab=Foundation.Root+"Prefabs/Player/Player.prefab";
        private const string Human=Foundation.Root+"Settings/Human_Default.asset";

        [MenuItem("Pestilentia/Set Up Movement")]
        public static void Setup()
        {
            var previous=EditorSceneManager.GetSceneManagerSetup();
            if(EditorApplication.isPlayingOrWillChangePlaymode || (!Application.isBatchMode &&
                previous.Any(s=>string.IsNullOrEmpty(s.path) || SceneManager.GetSceneByPath(s.path).isDirty)))
                throw new InvalidOperationException("Save all scenes and exit Play Mode before movement setup.");
            var profile=AssetDatabase.LoadAssetAtPath<PlayerMovementProfile>(Human);
            if(!profile)
            {
                profile=ScriptableObject.CreateInstance<PlayerMovementProfile>();
                profile.Solids=LayerMask.GetMask("Default","Environment","Interactable","Creature");
                AssetDatabase.CreateAsset(profile,Human);
            }
            var prefab=AssetDatabase.LoadAssetAtPath<GameObject>(Prefab);
            if(!prefab)
            {
                var root=new GameObject("Player");
                root.layer=LayerMask.NameToLayer("Player");
                var body=root.AddComponent<CharacterController>();
                body.radius=profile.Radius;
                body.height=profile.Height;
                body.center=Vector3.up*profile.Height*.5f;
                var controller=new SerializedObject(root.AddComponent<PlayerController>());
                controller.FindProperty("_human").objectReferenceValue=profile;
                controller.ApplyModifiedPropertiesWithoutUndo();
                Transform parent=root.transform;
                foreach(string name in new[]{"CameraRoot","ViewEffectsRoot","WeaponMount"})
                {
                    var child=new GameObject(name).transform;
                    child.SetParent(parent,false);
                    parent=child;
                }
                prefab=PrefabUtility.SaveAsPrefabAsset(root,Prefab);
                UnityEngine.Object.DestroyImmediate(root);
            }
            try
            {
                foreach(string name in new[]{SceneLoader.Chamber,RetroSetup.Lab})
                {
                    var scene=EditorSceneManager.OpenScene(Foundation.PathFor(name));
                    var entry=new SerializedObject(scene.GetRootGameObjects().Select(g=>g.GetComponent<SceneEntry>()).Single(e=>e));
                    if(name==SceneLoader.Chamber && !GameObject.Find("Stair approach treads"))
                    {
                        // The original deck starts at z=9 and obscures steps 9 and 10.
                        // Extend the flight toward the approach without moving any existing boxes.
                        var treads=new GameObject("Stair approach treads").transform;
                        for(int i=0;i<9;i++)
                        {
                            float h=(i+1)*.2f;
                            var step=GameObject.CreatePrimitive(PrimitiveType.Cube);
                            step.name="Tread "+(i+1);
                            step.transform.SetParent(treads);
                            step.transform.position=new Vector3(9,h*.5f,4.75f+i*.5f);
                            step.transform.localScale=new Vector3(4,h,.5f);
                            step.layer=LayerMask.NameToLayer("Environment");
                            step.GetComponent<Renderer>().sharedMaterial=SurfaceLibrary.Get("Metal");
                        }
                        if(!EditorSceneManager.SaveScene(scene)) throw new InvalidOperationException(scene.path);
                    }
                    if(entry.FindProperty("_player").objectReferenceValue) continue;
                    var course=new GameObject("Movement course").transform;
                    PlayerSpawnPoint Point(string label,float x,float y,float z,float yaw=0)
                    {
                        var point=new GameObject(label).AddComponent<PlayerSpawnPoint>();
                        point.transform.SetParent(course);
                        point.transform.SetPositionAndRotation(new Vector3(x,y,z),Quaternion.Euler(0,yaw,0));
                        return point;
                    }
                    void Box(string label,Vector3 center,Vector3 size,string material,float pitch=0)
                    {
                        var box=GameObject.CreatePrimitive(PrimitiveType.Cube);
                        box.name=label;
                        box.layer=LayerMask.NameToLayer("Environment");
                        box.transform.SetParent(course);
                        box.transform.SetPositionAndRotation(center,Quaternion.Euler(pitch,0,0));
                        box.transform.localScale=size;
                        box.GetComponent<Renderer>().sharedMaterial=SurfaceLibrary.Get(material);
                    }
                    PlayerSpawnPoint[] points;
                    if(name==SceneLoader.Chamber)
                    {
                        points=new[]{GameObject.Find("Spawn A").AddComponent<PlayerSpawnPoint>(),
                            Point("Jump lane",-4.8f,.06f,-23),Point("Clearance",9,.06f,-18),
                            Point("Stair approach",9,.06f,2),Point("Ramp approach",-12,.06f,-5),
                            Point("Drop", -10,3.06f,16,90),Point("Slope limit",13,.06f,-3),
                            GameObject.Find("Spawn B").AddComponent<PlayerSpawnPoint>()};
                        for(int i=0;i<4;i++)
                        {
                            float height=.25f+.48f*i;
                            Box("Vault "+(i+1),new Vector3(-4.8f,height/2,-20+4*i),new Vector3(2,height,2.25f),i%2==0?"Paint":"Rust");
                        }
                        Box("1.35 m crawl duct",new Vector3(9,1.5f,-10),new Vector3(4,.3f,5),"Hazard");
                        Box("Rejection slope 60 degrees",new Vector3(13,1.64f,1),new Vector3(2,.25f,4),"Hazard",-60);
                        for(int i=0;i<4;i++)
                            Box("Slalom",new Vector3(i%2==0?4.4f:5.6f,.55f,-18+i*3),new Vector3(.7f,1.1f,.7f),"Paint");
                    }
                    else
                    {
                        points=new[]{Point("Transfer lock",0,.06f,-8),Point("Breach",40,.06f,-8),Point("Nursery",80,.65f,-8)};
                        // Keep detailed growth decorative. Provide an invisible continuous collision bed.
                        var bed=new GameObject("Nursery collision");
                        bed.transform.SetParent(course);
                        bed.transform.position=new Vector3(80,-.06f,5);
                        bed.layer=LayerMask.NameToLayer("Environment");
                        bed.AddComponent<BoxCollider>().size=new Vector3(12,1,30);
                    }
                    entry.FindProperty("_player").objectReferenceValue=prefab.GetComponent<PlayerController>();
                    var spawns=entry.FindProperty("_spawns");
                    spawns.arraySize=points.Length;
                    for(int i=0;i<points.Length;i++) spawns.GetArrayElementAtIndex(i).objectReferenceValue=points[i];
                    entry.ApplyModifiedPropertiesWithoutUndo();
                    if(!EditorSceneManager.SaveScene(scene)) throw new InvalidOperationException(scene.path);
                }
            }
            finally
            {
                if(previous.Length>0 && previous.All(s=>!string.IsNullOrEmpty(s.path)))
                    EditorSceneManager.RestoreSceneManagerSetup(previous);
            }
            AssetDatabase.SaveAssets();
            ProjectChecks.Validate();
            RetroSetup.Validate();
        }
    }
}
