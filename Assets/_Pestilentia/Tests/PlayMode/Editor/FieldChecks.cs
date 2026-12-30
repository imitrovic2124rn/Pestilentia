using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using Unity.Profiling;
using Pestilentia.Procedural;
using Pestilentia.Editor;
namespace Pestilentia.Tests
{
    public static class FieldChecks
    {
        static void Optics(Camera cam)
        {
            var view=cam.GetComponent<Rendering.RetroView>();var settings=view.Settings;
            var initial=settings.Resolution;
            var prior=RenderTexture.active;bool srgb=GL.sRGBWrite;
            var graded=RenderTexture.GetTemporary(1280,720,24);
            var copy=new Texture2D(1280,720,TextureFormat.RGB24,false);
            try
            {
                if(Campaign.FlightOptions.Normalize(2,0)!=1 || Campaign.FlightOptions.Normalize(3,0)!=1 ||
                    Campaign.FlightOptions.Normalize(2,1)!=2 || Campaign.FlightOptions.Normalize(900,1)!=1)
                    throw new System.Exception("display migration");
                foreach(var height in new[]{360,540,720})
                {
                    settings.Resolution=(Rendering.ResolutionPreset)height;
                    foreach(var size in new[]{new Vector2Int(1920,1200),new Vector2Int(3440,1440),new Vector2Int(1280,720)})
                    {
                        view.Apply(size.x,size.y);var buffer=view.Target;
                        view.Apply(size.x,size.y);
                        if(buffer!=view.Target || buffer.height!=height || buffer.width!=Mathf.RoundToInt(height*size.x/(float)size.y) ||
                           buffer.filterMode!=FilterMode.Point)throw new System.Exception("resolution");
                        Debug.Log($"OPTICS {size} -> {buffer.width} x {buffer.height}");
                    }
                    var timer=new System.Diagnostics.Stopwatch();
                    for(int i=0;i<15;i++)
                    {
                        if(i==3)timer.Start();
                        cam.Render();GL.sRGBWrite=true;Graphics.Blit(view.Target,graded,view.Grade);GL.sRGBWrite=srgb;
                        RenderTexture.active=graded;
                        copy.ReadPixels(new Rect(0,0,1280,720),0,0,false);
                    }
                    Debug.Log($"DRAW {height} render + grade + synchronous readback {timer.Elapsed.TotalMilliseconds/12:F3} ms");
                    System.IO.File.WriteAllBytes("Optics"+height+".png",copy.EncodeToPNG());
                }
            }
            finally
            {
                settings.Resolution=initial;view.Apply(Screen.width,Screen.height);
                GL.sRGBWrite=srgb;RenderTexture.active=prior;
                RenderTexture.ReleaseTemporary(graded);Object.Destroy(copy);
            }
        }
        static void Capture(WorldGenerationCoordinator w)
        {
            var cam=new GameObject("Field optics").AddComponent<Camera>();
            cam.CopyFrom(w.Player.View);cam.enabled=false;
            cam.aspect=16f/9f;cam.fieldOfView=72;
            var view=cam.transform;
            var rt=cam.targetTexture=new RenderTexture(640,360,24);
            if(!rt)throw new System.Exception("Missing field view");
            var prior=RenderTexture.active;
            var copy=new Texture2D(rt.width,rt.height,TextureFormat.RGB24,false);
            System.IO.Directory.CreateDirectory("Comparison");
            void Shot(string name,Vector3 at,Vector3 aim)
            {
                var sky=GameObject.Find("High atmosphere");
                if(sky)sky.transform.position=at;
                view.position=at;view.LookAt(aim);
                cam.Render();RenderTexture.active=rt;
                copy.ReadPixels(new Rect(0,0,rt.width,rt.height),0,0);
                System.IO.File.WriteAllBytes("Comparison/"+name+".png",copy.EncodeToPNG());
            }
            w.Player.View.transform.Find("WeaponMount").gameObject.SetActive(false);
            foreach(var n in w.Graph.Nodes)
            {
                var a=n.Center+Vector3.up*1.65f;
                Shot("Room"+n.Id,a-Vector3.forward*(n.Z*.55f),a+Vector3.up*.85f);
                foreach(var site in n.Sites)if(site.Kind==SiteKind.Crown || site.Kind==SiteKind.Ribs)
                    Shot(site.Kind.ToString()+n.Id,a,site.At+Vector3.up*2.9f);
            }
            foreach(var link in w.Graph.Links)
            {
                var start=link.From;var end=link.To;
                if(link.Shelf.Length>0)
                    Shot("Shaft"+link.B,link.Path[2]+Vector3.up*1.7f,link.Shelf[3]+Vector3.up*1.8f);
                Shot("Link"+link.B,start+Vector3.up*1.6f,end+Vector3.up*1.7f);
            }
            foreach(var n in w.Graph.Nodes)
            {
                var a=n.Center+Vector3.up*1.65f;
                w.Environment.GalleryLight(n,a);
                Debug.Log("CLIMATE "+n.Id+" "+w.Environment.HabitatName(n));
                Shot("Climate"+n.Id,a-Vector3.forward*(n.Z*.55f),a+Vector3.up*.85f);
            }
            RenderTexture.active=prior;Object.Destroy(copy);cam.targetTexture=null;Object.Destroy(rt);Object.Destroy(cam.gameObject);
        }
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
                    var env=world.Environment;
                    int lights=0,shadowed=0;
                    foreach(var lamp in Object.FindObjectsByType<Light>())
                        if(lamp.isActiveAndEnabled){lights++;if(lamp.shadows!=LightShadows.None)shadowed++;}
                    Debug.Log($"FIELD {env.Tier} triangles {env.Triangles} lights {lights} shadowed {shadowed} dust {env.ParticleCount} active RTs {Resources.FindObjectsOfTypeAll<RenderTexture>().Length}");
                    Optics(world.Player.View);Capture(world);Finish(0);
                }
                catch(System.Exception e){Debug.LogException(e);Finish(1);}
            }
            EditorApplication.update+=Tick;
            EditorApplication.EnterPlaymode();
        }
    }
}
