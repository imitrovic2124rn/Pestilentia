using System;
using System.Linq;
using Pestilentia.Editor;
using Pestilentia.Player;
using Pestilentia.Procedural;
using Pestilentia.Survival;
using Pestilentia.Weapons;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using Object=UnityEngine.Object;

namespace Pestilentia.Tests
{
    public static class WorldChecks
    {
        private const string Request="Pestilentia.TestWorld";
        private static void Check(bool ok,string message)
        {
            if(!ok) throw new InvalidOperationException("World check failed / "+message);
        }
        private static void Reject(Action check)
        {
            try { check(); }
            catch(InvalidOperationException) { return; }
            throw new Exception("Invalid plan passed");
        }
        [MenuItem("Pestilentia/Test Generation Seeds")]
        public static void Logical()
        {
            for(int i=0;i<3;i++)
            {
                var p=Object.Instantiate(WorldSetup.Profile(i));
                try
                {
                    int count=new[]{100,50,10}[i],fallbacks=0;
                    string prior=null;
                    for(int j=0;j<count;j++)
                    {
                        int seed=unchecked(j*73856093-15);
                        LevelGraph Make()=>new WorldPlanner().Generate(p,seed);
                        var g=Make();
                        if(g.Fallback) fallbacks++;
                        Check(JsonUtility.ToJson(g)==JsonUtility.ToJson(Make()),"repeat "+seed);
                        string shape=string.Join("/",g.Nodes.Select(n=>n.Cell.ToString()+n.Center.ToString("F3")));
                        Check(shape!=prior,"variation"); prior=shape;
                        float original=p.Decoration;
                        p.Decoration=0;
                        var spare=Make();
                        p.Decoration=original;
                        Check(g.Nodes.Select(n=>n.Cell).SequenceEqual(spare.Nodes.Select(n=>n.Cell)) &&
                            g.Links.Select(JsonUtility.ToJson).SequenceEqual(spare.Links.Select(JsonUtility.ToJson)),"stream isolation");
                        Check(g.Nodes.All(n=>n.Band>=0 && n.Band<=5) && g.Exit.Center.y<-6 &&
                            g.Links.Take(g.Main-1).Count(l=>l.Bridge)<=1 && g.Links.Any(l=>l.Kind==Passage.Shaft) &&
                            g.Links.Take(g.Main-1).Any(l=>l.To.y>l.From.y),"vertical itinerary "+seed);
                        Check(g.Branches>0 && g.Anchors>=g.Nodes.Count && g.Nodes[0].Sites.All(s=>s.Kind!=SiteKind.Hazard),"distribution");
                        if(j!=0) continue;
                        g.Nodes[1].Center=Vector3.zero;
                        Reject(()=>GenerationValidator.Plan(g,p));
                        g=Make(); g.Links[0].Path[1]=Vector3.zero;
                        Reject(()=>GenerationValidator.Plan(g,p));
                        g=Make(); g.Nodes[0].Sites.Add(new Site(SiteKind.Hazard,Vector3.zero,2));
                        Reject(()=>GenerationValidator.Plan(g,p));
                        g=Make(); g.Links.RemoveAt(0);
                        Reject(()=>GenerationValidator.Plan(g,p));
                    }
                    Debug.Log($"World logical {p.name} {count} seeds passed. Fallbacks {fallbacks}");
                    p.Attempts=1; p.Elevation=12; p.Separation=12;
                    bool recovered=false;
                    for(int s=0;s<30;s++)
                    {
                        var planner=new WorldPlanner();
                        if(!planner.Generate(p,s).Fallback) continue;
                        Check(planner.Attempts==2 && planner.LastFailure!=null,"bounded recovery");
                        recovered=true; break;
                    }
                    Check(recovered,"fallback exercised");
                    p.Widths=Vector2.zero;
                    Reject(()=>new WorldPlanner().Generate(p,1));
                }
                finally { Object.DestroyImmediate(p); }
            }
        }
        public static void Run()
        {
            if(!Application.isBatchMode) throw new InvalidOperationException("Batch only");
            WorldSetup.Validate();
            Logical();
            EditorSceneManager.OpenScene(WorldSetup.Path);
            SessionState.SetBool(Request,true);
            EditorApplication.LockReloadAssemblies();
            Watch();
            EditorApplication.EnterPlaymode();
        }
        [InitializeOnLoadMethod]
        private static void Watch()
        {
            if(!Application.isBatchMode || !SessionState.GetBool(Request,false)) return;
            double end=EditorApplication.timeSinceStartup+180;
            int step=0,ready=0;
            void Finish(int status)
            {
                EditorApplication.update-=Tick;
                SessionState.EraseBool(Request);
                EditorApplication.UnlockReloadAssemblies();
                EditorApplication.Exit(status);
            }
            void Tick()
            {
                try
                {
                    Check(EditorApplication.timeSinceStartup<end,"timeout");
                    if(!EditorApplication.isPlaying) return;
                    if(EditorApplication.isPaused)EditorApplication.isPaused=false;
                    EditorApplication.QueuePlayerLoopUpdate();
                    if(Time.frameCount<ready)return;
                    ready=Time.frameCount+4;
                    var world=Object.FindAnyObjectByType<WorldGenerationCoordinator>();
                    if(!world || world.State==GenerationState.Idle) return;
                    if(step>=5)
                    {
                        int roots=Object.FindObjectsByType<GeneratedWorld>(FindObjectsInactive.Include).Length;
                        Debug.Log($"SETTLED {step-5} frame {Time.frameCount} total {UnityEngine.Profiling.Profiler.GetTotalAllocatedMemoryLong()} managed {GC.GetTotalMemory(false)} roots {roots} meshes {Resources.FindObjectsOfTypeAll<Mesh>().Length}");
                        Check(roots==1,"retired world still present");
                        if(step==30)
                        {
                            Debug.Log("World lifecycle and traversal passed.");
                            Finish(0);return;
                        }
                        int i=step-5;
                        Check(world.Generate(i*571-780,i%3),world.Report+" / "+world.Validation);
                        Check(world.Player.Motor.Grounded,"clear landing "+i);
                        Debug.Log($"REGEN {i} seed {world.Seed} ms {world.DurationMs:F2} heap {UnityEngine.Profiling.Profiler.GetTotalAllocatedMemoryLong()} roots {Object.FindObjectsByType<GeneratedWorld>(FindObjectsInactive.Exclude).Length}");
                        Check(Object.FindObjectsByType<GeneratedWorld>(FindObjectsInactive.Exclude).Length==1,"stale root "+i);
                        step++;
                        return;
                    }
                    if(step==0) Check(world.State==GenerationState.Ready,world.Report+" "+world.Validation);
                    if(step==1)
                    {
                        var original=world.Profiles[0];
                        var invalid=Object.Instantiate(original);
                        invalid.Widths=Vector2.zero;
                        world.Profiles[0]=invalid;
                        Check(!world.Generate(99,0) && !world.Player.GameplayInput && !world.Player.enabled,"failure gate");
                        world.Profiles[0]=original;
                        Object.Destroy(invalid);
                        Check(world.Generate(182,0),"failure recovery");
                    }
                    if(step==2) Check(world.Generate(-885,1),"second standard");
                    if(step==3) Check(world.Generate(34917,2),"stress");
                    if(step==4) Check(world.Generate(7843,1),"repeat");
                    Check(Object.FindObjectsByType<GeneratedWorld>(FindObjectsInactive.Exclude).Length==1,"one root");
                    Check(Object.FindObjectsByType<PlayerController>(FindObjectsInactive.Include).Length==1 &&
                        GameObject.FindGameObjectsWithTag("MainCamera").Length==1,"unique player and view");
                    Check(Object.FindObjectsByType<ResourcePickup>(FindObjectsInactive.Exclude).Length==world.Graph.Resources,"pickup count");
                    Check(Object.FindObjectsByType<EnvironmentalHazard>(FindObjectsInactive.Exclude).Length==world.Graph.Hazards,"hazard count");
                    Physics.SyncTransforms();
                    foreach(var field in Object.FindObjectsByType<EnvironmentalHazard>(FindObjectsInactive.Exclude))
                    {
                        var cells=field.GetComponents<MeshCollider>();
                        Check(!field.GetComponent<BoxCollider>().enabled && cells.Length>0 && cells.Length<=7,"compound coverage");
                        foreach(var cell in cells)
                        {
                            var middle=cell.bounds.center;
                            Check(cell.isTrigger && cell.convex && (cell.ClosestPoint(middle)-middle).sqrMagnitude<.0001f,"inside hazard");
                            var outside=middle+Vector3.right*(cell.bounds.extents.x+.16f);
                            Check(Vector3.Distance(cell.ClosestPoint(outside),outside)>.12f,"outside hazard");
                        }
                        Debug.Log($"FIELD {world.Seed} {field.name} {cells.Length} cells");
                    }
                    var env=world.Environment;
                    var plan=JsonUtility.ToJson(world.Graph);
                    env.Apply(EnvironmentTier.Balanced);
                    int signature=env.Signature,medium=env.DecorativeCount;
                    env.Apply(EnvironmentTier.Performance);
                    Check(env.DecorativeCount<=medium,"performance density");
                    world.ValidateCurrent();
                    Check(world.Failure==null,"sparse clearance");
                    env.Apply(EnvironmentTier.Atmospheric);
                    Check(env.DecorativeCount>=medium && plan==JsonUtility.ToJson(world.Graph),"presentation isolation");
                    world.ValidateCurrent();
                    Check(world.Failure==null,"dense clearance");
                    env.Apply(EnvironmentTier.Balanced);
                    Check(signature==env.Signature && medium==env.DecorativeCount,"dressing repeat");
                    Traverse(world);
                    step++;
                }
                catch(Exception e) { Debug.LogException(e); Finish(1); }
            }
            EditorApplication.update+=Tick;
        }

        internal static void Traverse(WorldGenerationCoordinator w,bool exitOnly=false)
        {
            var g=w.Graph;
            var player=w.Player;
            var vitals=player.GetComponent<PlayerSurvival>();
            Check(player.Motor.Grounded && player.GetComponent<PlayerWeaponController>().Current!=null,"spawn");
            void Walk(Vector3 to)
            {
                for(int j=0;j<500;j++)
                {
                    var delta=player.transform.InverseTransformDirection(to-player.transform.position);
                    var wish=new Vector2(delta.x,delta.z);
                    if(wish.magnitude<.18f && Mathf.Abs(delta.y)<.22f) return;
                    player.Motor.Tick(Vector2.ClampMagnitude(wish*2,1),false,false,false,1f/60);
                }
                throw new Exception($"Blocked seed {g.Seed} at {player.transform.position} going to {to}");
            }
            Walk(Vector3.zero);
            foreach(var link in g.Links.Take(g.Main-1))
            {
                foreach(var point in link.Path) Walk(point);
                w.Regions.Locate(g,player.transform.position);
                Check(w.Regions.Current.Id==link.B,"region transition");
            }
            Walk(g.Exit.Center+Vector3.forward*2.6f);
            Check(vitals.Vitals.Current==100 && vitals.Vitals.Exposure.Current==0,"safe route");
            var gate=Object.FindAnyObjectByType<RegionExit>();
            Check(Physics.Raycast(player.transform.position+Vector3.up*1.4f,Vector3.forward,out var hit,2.5f) &&
                hit.collider.GetComponent<RegionExit>()==gate,"exit in reach");
            if(exitOnly)
            {
                Check(gate.Use(vitals),"exit interaction");
                vitals.Dismiss();
                Debug.Log("Exit traversed assimilation "+player.Biology.State.Assimilation);
                return;
            }
            var mark=new GameObject("Walk origin").transform;
            foreach(var l in g.Links.Where(l=>l.Shelf.Length!=0))
            {
                mark.position=l.Path[3]+Vector3.up*.055f;
                player.Motor.Place(mark);
                for(int i=1;i<=5;i++)Walk(l.Shelf[i]);
                for(int i=4;i>0;i--)Walk(l.Shelf[i]);
                Walk(l.Path[3]);
            }
            foreach(var link in g.Links.Skip(g.Main-1))
            {
                mark.position=link.Path[0]+Vector3.up*.055f;
                player.Motor.Place(mark);
                foreach(var point in link.Path) Walk(point);
            }
            Object.Destroy(mark.gameObject);
            Debug.Log($"Walked seed {g.Seed} through {g.Main} primary regions to fissure and tested {g.Links.Count-g.Main+1} optional links.");
        }
    }
}
