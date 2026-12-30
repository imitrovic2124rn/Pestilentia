using UnityEngine;
using System.Linq;
using System.Collections.Generic;
using UnityEditor;
using UnityEditor.SceneManagement;
using Pestilentia.Campaign;
using Pestilentia.Editor;
using Pestilentia.Procedural;

namespace Pestilentia.Tests
{
    public static class ExpeditionChecks
    {
        private static void Occlusion(EquipmentRack rack,int pair)
        {
            var cam=new GameObject("Depth check").AddComponent<Camera>();
            cam.enabled=false;cam.cullingMask=(1<<9)|(1<<12)|1;cam.orthographic=true;cam.orthographicSize=.85f;
            var prior=RenderTexture.active;
            var rt=cam.targetTexture=new RenderTexture(384,288,24);
            var image=new Texture2D(384,288,TextureFormat.RGB24,false);
            var parts=rack.GetComponentsInChildren<Renderer>();
            System.IO.Directory.CreateDirectory("Portraits");
            foreach(int side in new[]{-1,1})
            {
                cam.transform.SetPositionAndRotation(rack.transform.position+Vector3.forward*side*.94f,Quaternion.Euler(0,side<0?0:180,0));
                Color32[] Render(bool on)
                {
                    foreach(var r in parts)r.enabled=on;
                    cam.Render();RenderTexture.active=rt;
                    image.ReadPixels(new Rect(0,0,384,288),0,0);
                    if(on)System.IO.File.WriteAllBytes($"Portraits/Rack{pair}_{side}.png",image.EncodeToPNG());
                    return image.GetPixels32();
                }
                var off=Render(false);var active=Render(true);
                int pixels=0;
                for(int j=0;j<off.Length;j++)
                    if(Mathf.Abs(off[j].r-active[j].r)+Mathf.Abs(off[j].g-active[j].g)+Mathf.Abs(off[j].b-active[j].b)>8)pixels++;
                Debug.Log($"RACK {pair} side {side} changed {pixels}");
                if(side<0?pixels<75:pixels>0)throw new System.Exception("Opaque depth mismatch");
            }
            RenderTexture.active=prior;cam.targetTexture=null;Object.Destroy(rt);Object.Destroy(image);Object.Destroy(cam.gameObject);
        }
        public static void Run()
        {
            if(!Application.isBatchMode)throw new System.InvalidOperationException();
            EditorSceneManager.OpenScene(Foundation.PathFor("Bootstrap"));
            EditorApplication.LockReloadAssemblies();
            double deadline=EditorApplication.timeSinceStartup+240;
            int count=0,seed=0;
            var seeds=new HashSet<int>();
            var patterns=new HashSet<string>();
            bool waiting=false;
            void Finish(int exit)
            {
                EditorApplication.update-=Tick;
                EditorApplication.UnlockReloadAssemblies();
                EditorApplication.Exit(exit);
            }
            void Tick()
            {
                try
                {
                    if(EditorApplication.timeSinceStartup>deadline)throw new System.TimeoutException();
                    if(!EditorApplication.isPlaying)return;
                    if(EditorApplication.isPaused)EditorApplication.isPaused=false;
                    EditorApplication.QueuePlayerLoopUpdate();
                    Departure.Test=true;
                    if(!waiting && Time.timeSinceLevelLoad<.15f)return;
                    if(!waiting)
                    {
                        if(!Object.FindAnyObjectByType<FlightDeck>())return;
                        if(count==20){if(patterns.Count<5)throw new System.Exception("repeated habitats");Debug.Log("20 fresh worlds passed");Finish(0);return;}
                        seed=Object.FindAnyObjectByType<FlightDeck>().Randomize();
                        if(!seeds.Add(seed))throw new System.Exception("duplicate");
                        Debug.Log($"LANDMARK testing {seed}");
                        waiting=true;
                        Departure.Launch(seed);return;
                    }
                    var v=Object.FindAnyObjectByType<Voyage>();
                    if(!v)return;
                    if(v.World.State!=GenerationState.Ready || v.World.Seed!=seed || v.Sites==null || v.Sites.Count!=12 ||
                       Object.FindObjectsByType<AudioListener>(FindObjectsInactive.Exclude).Length!=1 ||
                       Object.FindObjectsByType<GeneratedWorld>(FindObjectsInactive.Include).Length!=1)
                        throw new System.Exception("Invalid campaign layout "+seed);
                    if(!v.Choosing)return;
                    if(!v.ConfirmPair(count%3,(count+1)%3))throw new System.Exception("Loadout");
                    var rack=Object.FindAnyObjectByType<EquipmentRack>();
                    var visible=rack.GetComponentsInChildren<Renderer>();
                    if(visible.Length==0 || rack.transform.Cast<Transform>().Count(t=>t.gameObject.activeSelf)!=1)throw new System.Exception("Rack visibility");
                    foreach(var r in visible)
                    {
                        var props=new MaterialPropertyBlock();r.GetPropertyBlock(props);
                        if(r.gameObject.layer!=12 || props.GetFloat("_WorldDepth")!=1 || r.transform.IsChildOf(v.World.Player.View.transform))throw new System.Exception("Depth");
                    }
                    if(count<3) Occlusion(rack,count);
                    var g=v.World.Graph;
                    string summary=string.Join(",",v.World.Residents.All.Select(a=>a.D.Kind+"@"+a.Region));
                    patterns.Add(summary);
                    var plan=v.Plan.Route;
                    if(plan==null || plan.Code!=RoutePlan.Variant(seed))throw new System.Exception("Missing route");
                    plan.Validate();
                    var pop=v.World.Residents;
                    Debug.Log($"ROUTE {seed} #{plan.Code} event {plan.EventRoom} cache {plan.Cache} link {plan.LinkRequirement}\n"+
                        plan.Describe()+"\n"+string.Join(" ",plan.Solve(false))+"\n"+string.Join(" ",plan.Solve(true))+
                        "\nPressure "+string.Join(" ",pop.Eco.Regions.Select(r=>r.Room+"="+r.Predators)));
                    foreach(var a in pop.All)
                        if(!Ecology.EcologicalEncounterDirector.Habitat(a.D.Kind,a.Motor.Room))
                            throw new System.Exception("Invalid habitat "+a.name);
                    Debug.Log($"FRESH {seed} regions {g.Nodes.Count} links {g.Links.Count} hazards {g.Hazards} supplies {g.Resources} {summary}");
                    
                    Debug.Log($"LANDMARK passed {seed} generation {v.World.DurationMs:F1} ms, residents {v.World.Residents.All.Count}, total {UnityEngine.Profiling.Profiler.GetTotalAllocatedMemoryLong()}");
                    count++;waiting=false;v.Home();
                }
                catch(System.Exception e){Debug.LogException(e);Finish(1);}
            }
            EditorApplication.update+=Tick;
            EditorApplication.EnterPlaymode();
        }
    }
}
