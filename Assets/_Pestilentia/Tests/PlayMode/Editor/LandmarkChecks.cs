using UnityEngine;
using UnityEditor;
using UnityEditor.SceneManagement;
using Pestilentia.Campaign;
using Pestilentia.Editor;
using Pestilentia.Procedural;

namespace Pestilentia.Tests
{
    public static class LandmarkChecks
    {
        public static void Run()
        {
            if(!Application.isBatchMode)throw new System.InvalidOperationException();
            EditorSceneManager.OpenScene(Foundation.PathFor("Bootstrap"));
            EditorApplication.LockReloadAssemblies();
            double deadline=EditorApplication.timeSinceStartup+240;
            int count=0,seed=0;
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
                        if(count==20){Debug.Log("20 campaign layouts passed");Finish(0);return;}
                        seed=count==0?int.MinValue:count==1?int.MaxValue:count==2?0:count*3931-28055;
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
                    if(!v.Live){if(v.Choosing && !v.ConfirmPair(0,1))throw new System.Exception("Loadout");return;}
                    WorldChecks.Traverse(v.World);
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
