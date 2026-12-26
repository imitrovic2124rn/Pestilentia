using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using Unity.Profiling;
using Pestilentia.Procedural;
using Pestilentia.Editor;
namespace Pestilentia.Tests
{
    public static class ProfileChecks
    {
        public static void Run()
        {
            if(!Application.isBatchMode) throw new System.InvalidOperationException();
            EditorSceneManager.OpenScene(WorldSetup.Path);
            EditorApplication.LockReloadAssemblies();
            var end=EditorApplication.timeSinceStartup+180;
            WorldGenerationCoordinator world=null;
            string[] names={"Main Thread","Render Thread","GC Allocated In Frame","Draw Calls Count","Texture Memory","Mesh Memory","GC Used Memory"};
            var counters=new ProfilerRecorder[names.Length];
            int frame=-1,count=-45;
            double time=0,ai=0,eco=0;
            void Finish(int code)
            {
                EditorApplication.update-=Tick;
                foreach(var r in counters) if(r.Valid)r.Dispose();
                EditorApplication.UnlockReloadAssemblies();
                EditorApplication.Exit(code);
            }
            void Tick()
            {
                try
                {
                    if(EditorApplication.timeSinceStartup>end) throw new System.TimeoutException();
                    if(!EditorApplication.isPlaying)return;
                    if(EditorApplication.isPaused)EditorApplication.isPaused=false;
                    EditorApplication.QueuePlayerLoopUpdate();
                    if(frame==Time.frameCount)return;
                    frame=Time.frameCount;
                    if(!world)
                    {
                        world=Object.FindAnyObjectByType<WorldGenerationCoordinator>();
                        if(!world)return;
                        if(!world.Generate(7843,1))throw new System.Exception(world.Report);
                        for(int i=0;i<names.Length;i++)
                            counters[i]=ProfilerRecorder.StartNew(i<2?ProfilerCategory.Internal:i==3?ProfilerCategory.Render:ProfilerCategory.Memory,names[i],240);
                        return;
                    }
                    if(++count<=0)return;
                    time+=Time.unscaledDeltaTime;
                    ai+=world.Residents.Milliseconds;
                    eco+=world.Residents.Eco.TickMs;
                    if(count<240)return;
                    Debug.Log($"BENCH {SystemInfo.processorType} {SystemInfo.graphicsDeviceName} {SystemInfo.systemMemorySize} MB {Screen.width}x{Screen.height} frameMs={1000*time/count:F3} aiMs={ai/count:F3} ecoTickMs={eco/count:F3} generationMs={world.DurationMs:F2} population={world.Residents.All.Count} active={Object.FindObjectsByType<GameObject>(FindObjectsInactive.Exclude).Length}");
                    for(int i=0;i<names.Length;i++)
                    {
                        var r=counters[i];
                        if(!r.Valid || r.Count==0) continue;
                        double sum=0;
                        for(int j=0;j<r.Count;j++)sum+=r.GetSample(j).Value;
                        Debug.Log($"BENCH {names[i]} {sum/r.Count:F2}");
                    }
                    Finish(0);
                }
                catch(System.Exception e){Debug.LogException(e);Finish(1);}
            }
            EditorApplication.update+=Tick;
            EditorApplication.EnterPlaymode();
        }
    }
}
