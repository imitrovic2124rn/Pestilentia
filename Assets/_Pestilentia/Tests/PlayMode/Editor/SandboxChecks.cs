using UnityEngine;
using UnityEditor;
using UnityEditor.SceneManagement;
using System.Linq;
using Pestilentia.Procedural;
using Pestilentia.Ecology;
using Pestilentia.Editor;
using Pestilentia.Weapons;
using Pestilentia.Survival;

namespace Pestilentia.Tests
{
    public static class SandboxChecks
    {
        private static void Check(bool ok,string why)
        {
            if(!ok) throw new System.Exception("Sandbox / "+why);
        }
        private static void Capture(Camera camera,string label)
        {
            var previous=RenderTexture.active;
            var old=camera.targetTexture;
            var aspect=camera.aspect;
            var rt=RenderTexture.GetTemporary(640,360,24);
            camera.targetTexture=rt;camera.aspect=640f/360;
            var image=new Texture2D(rt.width,rt.height,TextureFormat.RGB24,false);
            try
            {
                camera.Render();
                RenderTexture.active=rt;
                image.ReadPixels(new Rect(0,0,rt.width,rt.height),0,0);
                System.IO.Directory.CreateDirectory("Logs/Residents");
                System.IO.File.WriteAllBytes("Logs/Residents/"+label+".png",image.EncodeToPNG());
            }
            finally {RenderTexture.active=previous;camera.targetTexture=old;camera.aspect=aspect;RenderTexture.ReleaseTemporary(rt);Object.Destroy(image);}
        }
        public static void Run()
        {
            Check(Application.isBatchMode,"batch only");
            EditorSceneManager.OpenScene(FaunaSetup.Sandbox);
            EditorApplication.LockReloadAssemblies();
            double end=EditorApplication.timeSinceStartup+120;
            int step=0;
            float start=0;
            Creature guard=null,hunter=null;
            Vector3 remembered=default;
            Transform marker=null;
            GameObject blind=null;
            bool observed=false,warned=false,wound=false;
            void Finish(int code)
            {
                EditorApplication.update-=Tick;
                EditorApplication.UnlockReloadAssemblies();
                EditorApplication.Exit(code);
            }
            void Tick()
            {
                try
                {
                    Check(EditorApplication.timeSinceStartup<end,"timeout");
                    if(!EditorApplication.isPlaying) return;
                    if(EditorApplication.isPaused) EditorApplication.isPaused=false;
                    EditorApplication.QueuePlayerLoopUpdate();
                    var w=Object.FindAnyObjectByType<WorldGenerationCoordinator>();
                    if(!w || w.State==GenerationState.Idle) return;
                    Check(w.State==GenerationState.Ready,w.Report);
                    var pop=w.Residents;
                    var player=w.Player;
                    var cam=player.View;
                    Time.timeScale=2;
                    if(step==0)
                    {
                        Check(pop.Lab && pop.All.Count==10,"five demonstration rooms");
                        player.SwitchView();
                        start=Time.timeSinceLevelLoad;
                        step++;
                    }
                    if(step==1 && Time.timeSinceLevelLoad>start+1.25f)
                    {
                        foreach(var x in pop.All.GroupBy(a=>a.D.Kind).Select(g=>g.First()))
                        {
                            var at=x.Eye;
                            for(int j=0;j<3;j++)
                            {
                                var eye=at+Quaternion.Euler(0,j==0?37:j==1?-56:100,0)*x.transform.forward*(x.D.Height*1.68f+.36f)+Vector3.up*x.D.Height*(x.D.Altitude>0?.06f:.54f);
                                if(Physics.Linecast(at,eye,out var wall,513)) eye=Vector3.MoveTowards(wall.point,at,.13f);
                                cam.transform.SetPositionAndRotation(eye,Quaternion.LookRotation(at-eye));
                                Capture(cam,x.D.Kind.ToString()+j);
                            }
                        }
                        player.SwitchView();
                        foreach(var x in pop.All) x.Paused=true;
                        guard=pop.All.First(x=>x.D.Territory>0);guard.Paused=false;
                        guard.transform.SetPositionAndRotation(guard.Home,Quaternion.identity);
                        guard.Motor.Stop();
                        var mark=new GameObject("intrusion").transform;
                        var dir=guard.Motor.Room.Center-guard.Home;
                        dir.y=0;dir.Normalize();
                        guard.transform.rotation=Quaternion.LookRotation(dir);
                        mark.position=guard.Home+dir*2.8f+Vector3.up*.055f;
                        mark.rotation=Quaternion.LookRotation(-dir);
                        player.Motor.Place(mark);Physics.SyncTransforms();
                        start=Time.timeSinceLevelLoad;
                        step++;
                    }
                    if(step==2)
                    {
                        
                        observed|=guard.Mind.Current==Act.Observe;
                        if(!warned && guard.Mind.Current==Act.Warn)
                        {
                            Capture(cam,"Warning");warned=true;
                        }
                        wound|=guard.Strike.Stage==StrikeStage.Windup;
                        if(Time.timeSinceLevelLoad<start+5.8f) return;
                        Debug.Log($"Guard observed {observed} warned {warned} prepared {wound} player {pop.Human.Current} AI {pop.Milliseconds:F3} ms");
                        Check(observed && warned && wound && Mathf.Abs(pop.Human.Current-64)<.1f,"guard sequence and single hit");
                        guard.Paused=true;
                        foreach(var x in pop.All.GroupBy(a=>a.D.Kind).Select(g=>g.First()))
                        {
                            Physics.SyncTransforms();
                            var gun=player.GetComponent<PlayerWeaponController>().Current;
                            var direction=Enumerable.Range(0,12).Select(i=>Quaternion.Euler(0,30*i,0)*x.transform.forward)
                                .First(dir=>Physics.Raycast(x.Eye+dir*1.48f,-dir,out var direct,2,gun.Definition.HitMask,QueryTriggerInteraction.Ignore)
                                    && direct.collider.GetComponentInParent<Creature>()==x);
                            var origin=x.Eye+direction*1.48f;
                            Check(WeaponHitResolver.Trace(player.gameObject,gun,origin,origin,-direction,out var hit)
                                && hit.Confirmed && hit.Collider.GetComponentInParent<Creature>()==x && x.Life.Current<x.D.Vitality,"weapon "+x.name+" hit "+hit.Collider+" hp "+x.Life.Current+" origin "+origin+" at "+x.At);
                        }
                        Debug.Log("Sandbox and four weapon traces passed");
                        Check(w.Generate(7843,1),"sandbox reset");
                        hunter=w.Residents.All.First(x=>x.D.Predator);
                        foreach(var x in w.Residents.All) x.Paused=x!=hunter;
                        hunter.transform.SetPositionAndRotation(hunter.Motor.Room.Center,Quaternion.identity);
                        hunter.Motor.Stop();
                        marker=new GameObject("target").transform;
                        marker.position=hunter.At+Vector3.forward*6+Vector3.up*.055f;
                        player.Motor.Place(marker);
                        Physics.SyncTransforms();
                        start=Time.timeSinceLevelLoad;step++;
                    }
                    if(step==3 && Time.timeSinceLevelLoad>start+.54f)
                    {
                        Check(hunter.Mind.Visible==pop.Human,"astronaut acquired");
                        remembered=hunter.Mind.Known;
                        blind=GameObject.CreatePrimitive(PrimitiveType.Cube);
                        blind.layer=9;
                        blind.transform.position=hunter.Motor.Room.Center+Vector3.forward*3+Vector3.up*1.6f;
                        blind.transform.localScale=new Vector3(7,3.2f,.4f);
                        marker.position+=Vector3.right*1.45f;
                        player.Motor.Place(marker);
                        Physics.SyncTransforms();
                        start=Time.timeSinceLevelLoad;step++;
                    }
                    if(step==4 && Time.timeSinceLevelLoad>start+.7f)
                    {
                        Check(!hunter.Mind.Visible && hunter.Mind.Current==Act.Search &&
                            hunter.Mind.Known==remembered && Vector3.Distance(remembered,player.transform.position)>1,
                            "occluded search snapshot");
                        Debug.Log($"Search retained {remembered} while astronaut moved to {player.transform.position}");
                        hunter.Life.Apply(new DamageInfo(500,DamageType.Kinetic));
                        hunter.Strike.Tick(hunter,.5f);
                        Check(hunter.Life.Dead && !hunter.Strike.Locked && !hunter.GetComponent<Collider>().enabled,"death");
                        blind.SetActive(false);Object.Destroy(blind);
                        Check(w.Generate(7843,1),"station reset");
                        for(int i=4;i<9;i++)
                        {
                            var actor=w.Residents.Inspector.Demonstrate((Species)i);
                            Check(actor,"staging "+(Species)i);
                            Debug.Log($"STATION {actor.name} room {actor.Region} moving to {actor.Destination}");
                        }
                        Finish(0);
                    }
                }
                catch(System.Exception e){Debug.LogException(e);Finish(1);}
            }
            EditorApplication.update+=Tick;
            EditorApplication.EnterPlaymode();
        }
    }
}
