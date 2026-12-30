using UnityEngine;
using Pestilentia.Campaign;
using UnityEngine.SceneManagement;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.LowLevel;
using Pestilentia.Evolution;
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
    public static class CampaignChecks
    {
        private static void Check(bool ok,string why)
        {
            if(!ok) throw new System.Exception("Campaign / "+why);
        }
        private static void Capture(Camera camera,string label)
        {
            var previous=RenderTexture.active;
            var old=camera.targetTexture;
            var aspect=camera.aspect;
            var rt=RenderTexture.GetTemporary(960,540,24);
            camera.targetTexture=rt;camera.aspect=960f/540;
            var image=new Texture2D(rt.width,rt.height,TextureFormat.RGB24,false);
            try
            {
                camera.Render();
                RenderTexture.active=rt;
                image.ReadPixels(new Rect(0,0,rt.width,rt.height),0,0);
                System.IO.Directory.CreateDirectory("Logs/Campaign");
                System.IO.File.WriteAllBytes("Logs/Campaign/"+label+".png",image.EncodeToPNG());
            }
            finally {RenderTexture.active=previous;camera.targetTexture=old;camera.aspect=aspect;RenderTexture.ReleaseTemporary(rt);Object.Destroy(image);}
        }
        public static void Run()
        {
            Check(Application.isBatchMode,"batch only");
            Rules();
            EditorSceneManager.OpenScene(Foundation.PathFor("Bootstrap"));
            EditorApplication.LockReloadAssemblies();
            double end=EditorApplication.timeSinceStartup+420;
            int step=0;
            int run=0,shot=0,previous=0;
            bool complete=System.Array.IndexOf(System.Environment.GetCommandLineArgs(),"-fullJourney")>=0;
            var times=new[]{4f,18f,30f,34f,42f,57f};
            var seeds=new[]{7843,-885,34917};
            Checkpoint snapshot=null;
            float start=0,lastTime=0;
            double began=0,loading=0,blockedSince=0;
            int pausedAt=-1;
            int frame=0;
            Keyboard device=null;
            
            void KeyEvent(params Key[] keys)
            {
                device??=InputSystem.AddDevice<Keyboard>();
                InputSystem.QueueStateEvent(device,new KeyboardState(keys));
                frame=Time.frameCount;
            }
            void Finish(int code)
            {
                if(device!=null) InputSystem.RemoveDevice(device);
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
                    Departure.Test=true;
                    var deck=Object.FindAnyObjectByType<FlightDeck>();
                    if(step==0 && deck && Time.timeSinceLevelLoad>.35f)
                    {
                        if(run==4)
                        {
                            var fixture=System.IO.File.ReadAllLines("legacy18.sav");
                            snapshot=JsonUtility.FromJson<Checkpoint>(fixture[1]);
                            Check(snapshot.Generation==3 && snapshot.Format==4,"Beta 2 fixture");
                            snapshot.Validate(Expedition.Load());
                            Departure.Launch(snapshot.Story.Seed,snapshot);step=34;return;
                        }
                        if(run==3)
                        {
                            Debug.Log("Campaign journeys passed");
                            if(!System.IO.File.Exists("legacy17.sav")){Finish(0);return;}
                            var lines=System.IO.File.ReadAllLines("legacy17.sav");
                            snapshot=JsonUtility.FromJson<Checkpoint>(lines[1]);
                            Check(snapshot.Generation==2 && snapshot.Format==3,"legacy fixture");
                            var old=snapshot.Biology;
                            old.Owned.Add((Trait)10);old.Contributions.Add(12);old.Slots[0]=(Power)7;
                            old.Assimilation+=12;old.Cooldown[7]=4;
                            snapshot.Validate(Expedition.Load());
                            Check(!old.Has((Trait)10) && old.Slots[0]==Power.None && old.Cooldown.Length==7 &&
                                old.Assimilation==Mathf.Min(100,old.Contributions.Sum()),"retirement");
                            Departure.Launch(snapshot.Story.Seed,snapshot);step=30;return;
                        }
                        Debug.Log("CAM menu "+run);
                        Capture(Camera.main,"Menu");
                        began=EditorApplication.timeSinceStartup;deck.Play(seeds[run]);step=1;return;
                    }
                    if(step==1 && deck)
                    {
                        var film=Private<Sequence>(deck,"_film");
                        if(film==null)return;
                        lastTime=deck.Timecode;
                        if(run==0)
                        {
                            if(shot<times.Length && deck.Timecode>=times[shot])
                            {
                                Capture(Camera.main,"Beat"+shot);shot++;
                            }
                            if(!complete) film.Tick(.52f);
                        }
                        else if(deck.Timecode>.3f && (device==null || !device.spaceKey.isPressed))KeyEvent(Key.Space);
                        return;
                    }
                    var v=Object.FindAnyObjectByType<Voyage>();
                    if(!v || step==0)return;
                    Check(Private<string>(v,"_error")==null,"restore or landmark "+Private<string>(v,"_error"));
                    if(step==30)
                    {
                        if(!v.Live)return;
                        Check(v.World.Graph.Legacy && v.Sites.Count==7 && v.Plan.Legacy &&
                            Vector3.Distance(v.World.Player.transform.position,snapshot.Position)<.18f &&
                            v.Body.Weapons.Current.Loaded==snapshot.Clips[snapshot.Carried[snapshot.Slot]] &&
                            v.Body.Vitals.Current==snapshot.HP && v.Story.Seed==snapshot.Story.Seed,"preserve Beta 1");
                        Debug.Log("Legacy Beta 1 position, HP, ammunition and retired power passed");
                        if(!System.IO.File.Exists("legacy18.sav")){Finish(0);return;}
                        v.Home();step=0;run=4;return;
                    }
                    if(step==34)
                    {
                        if(!v.Live)return;
                        Check(!v.World.Graph.Legacy && v.Plan.Route==null && v.Story.Variant==0 &&
                            v.World.Residents.All.Count==snapshot.Animals.Length &&
                            v.World.Residents.Eco.Data.Kills.Length==13 &&
                            Vector3.Distance(v.World.Player.transform.position,snapshot.Position)<.18f &&
                            v.Body.Weapons.Current.Loaded==snapshot.Clips[snapshot.Carried[snapshot.Slot]] &&
                            v.Body.Vitals.Current==snapshot.HP && v.Story.Seed==snapshot.Story.Seed,"preserve Beta 2");
                        Debug.Log("Legacy Beta 2 position, HP, ammunition, residents and linear route passed");
                        Finish(0);return;
                    }
                    if(step==8)
                    {
                        var film=Private<Sequence>(v,"_film");
                        if(film!=null)
                        {
                            if(film.Timecode>5 && shot!=10+run && shot!=20+run){Capture(Camera.main,v.Story.Ending);shot=10+run;}
                            if(film.Timecode>16 && shot==10+run){Capture(Camera.main,v.Story.Ending+"Late");shot=20+run;}
                            if(!complete)film.Tick(.41f);
                            return;
                        }
                        Check(Private<bool>(v,"_summary"),"summary");
                        Debug.Log($"JOURNEY seed {seeds[run]} seconds to summary {EditorApplication.timeSinceStartup-began:F2}");
                        Check(shot==20+run,"ending skipped before late shot");
                        v.Home();step=0;run++;return;
                    }
                    if(step==1 && device!=null){InputSystem.RemoveDevice(device);device=null;}
                    if(step==4){loading=EditorApplication.timeSinceStartup;v.Reload();step=5;return;}
                    if(step==12 && Time.frameCount>frame+3)
                    {
                        Check(v.ReadingChart && !v.World.Player.GameplayInput && Time.timeScale==0,"chart modal");
                        Check(v.Project(Vector3.up)!=v.Project(Vector3.zero),"elevation");
                        KeyEvent();step=13;return;
                    }
                    if(step==13 && Time.frameCount>frame+3){KeyEvent(Key.M);step=15;return;}
                    if(step==15 && Time.frameCount>frame+3)
                    {
                        Check(!v.ReadingChart && v.World.Player.GameplayInput,"map release");
                        KeyEvent();step=16;return;
                    }
                    if(step==16 && Time.frameCount>frame+3){KeyEvent(Key.M);step=17;return;}
                    if(step==17 && Time.frameCount>frame+3)
                    {
                        Check(v.ReadingChart,"map reopened");
                        KeyEvent();step=18;return;
                    }
                    if(step==18 && Time.frameCount>frame+3){KeyEvent(Key.M);step=14;return;}
                    if(step==9 && Time.frameCount>frame+3)
                    {
                        Check(Time.timeScale==0 && !v.World.Player.GameplayInput,"pause");Debug.Log("CAM pause menu");
                        pausedAt=v.World.Residents.Eco.Clock.Steps;KeyEvent();step=10;return;
                    }
                    if(step==10 && Time.frameCount>frame+3)
                    {
                        Check(pausedAt==v.World.Residents.Eco.Clock.Steps,"paused clock");
                        KeyEvent(Key.Escape);step=11;return;
                    }
                    if(v.Choosing){Check(!v.ConfirmPair(1,1) && v.ConfirmPair(2,0),"two-slot rack");return;}
                    if(!v.Live || !v.Body.Available)
                    {
                        if(blockedSince==0)blockedSince=EditorApplication.timeSinceStartup;
                        if(EditorApplication.timeSinceStartup-blockedSince>30)
                            throw new System.TimeoutException($"Input unavailable at step {step}, seed {v.Story.Seed}, live {v.Live}, focus {Application.isFocused}, blocked {v.World.Player.Blocked}, scale {Time.timeScale}");
                        return;
                    }
                    blockedSince=0;
                    if(step==11){KeyEvent();step=5;}
                    var w=v.World;var p=w.Player;var e=p.Biology;var h=v.Body.Vitals;
                    var eco=w.Residents.Eco;var state=e.State;
                    void Use(string id)
                    {
                        var site=v.Sites[id];
                        var eye=p.transform.position+Vector3.up*1.68f;
                        var ray=new Ray(eye,site.GetComponent<Collider>().bounds.center-eye);
                        Check(ReferenceEquals(Interaction.Detect(ray,2.5f,513|(1<<12)),site) && site.Use(v.Body),"contact "+id+" task "+v.Task.Id);
                        v.Body.Dismiss();
                    }
                    void ReadContact(string id)
                    {
                        var eye=p.transform.position+Vector3.up*1.68f;
                        var ray=new Ray(eye,v.Sites[id].GetComponent<Collider>().bounds.center-eye);
                        e.Science.Reset();e.Science.Advance(ray,3);
                        Check(e.Science.Progress==1,"station survey "+id);
                    }
                    void Walk(Vector3 to)
                    {
                        for(int j=0;j<600;j++)
                        {
                            var delta=p.transform.InverseTransformDirection(to-p.transform.position);
                            var wish=new Vector2(delta.x,delta.z);
                            if(wish.magnitude<.12f && Mathf.Abs(delta.y)<.25f)return;
                            p.Motor.Tick(Vector2.ClampMagnitude(wish*2,1),false,false,false,1f/60);
                        }
                        throw new System.Exception("Walk "+p.transform.position+" to "+to);
                    }
                    void Travel(int first,int last)
                    {
                        foreach(var link in w.Graph.Links.Skip(first).Take(last-first))
                            {
                                foreach(var point in link.Path) Walk(point);
                                w.Regions.Locate(w.Graph,p.transform.position);
                                v.Visit(w.Graph.Nodes[link.B]);
                            }
                        w.Regions.Locate(w.Graph,p.transform.position);
                    }
                    if(step==1)
                    {
                        Check(w.Seed==seeds[run] && v.Sites.Count==12 && state.Assimilation==0 && p.GameplayInput,"awake");
                        Check(!v.Story.Visited.Any(x=>x!=0) && v.Story.Routes.Count==0,"no map leaks");
                        Check(Object.FindObjectsByType<AudioListener>(FindObjectsInactive.Exclude).Length==1 &&
                            Object.FindObjectsByType<Core.SceneEntry>(FindObjectsInactive.Exclude).Length==1 &&
                            Object.FindObjectsByType<Camera>(FindObjectsInactive.Exclude).Count(x=>x.CompareTag("MainCamera"))==1,"single services");
                        Debug.Log("CAM opening elapsed "+lastTime);
                        Check(run==0 ? lastTime>65 : lastTime<5,"full and skipped timelines");
                        var rack=Object.FindAnyObjectByType<EquipmentRack>();
                        var at=rack.transform.position;
                        var access=Interaction.Detect(new Ray(at+Vector3.back*1.4f,Vector3.forward),2.5f,513|(1<<12));
                        Check(ReferenceEquals(access,rack) && access.Use(v.Body),"physical rack access");
                        Check(v.ConfirmPair(1,2) && v.Body.Weapons.Current.Loaded==24 && v.Body.Weapons.Current.Reserve==48,"Breach stock");
                        Check(rack.Use(v.Body) && v.ConfirmPair(0,1) && v.Body.Weapons.Current.Loaded==12 && v.Body.Weapons.Current.Reserve==36,"Warden stock");
                        Check(rack.Use(v.Body) && v.ConfirmPair(2,0) && v.Body.Weapons.Current.Loaded==5 && v.Body.Weapons.Current.Reserve==10,"Rupture stock");
                        Capture(p.View,"Crash");
                        Check(!v.Sites["relay"].Use(v.Body),"early relay");
                        Walk(Vector3.back*1.76f);Use("blackbox");Use("kit");Walk(Vector3.zero);Travel(0,1);
                        step=2;return;
                    }
                    if(step==2)
                    {
                        if(v.Task.Id!="survey")return;
                        var f=w.Residents.Foods.First(x=>x.Room==1 && x.Kind==FoodKind.Veil);
                        var a=w.Residents.All.First(x=>x.D.Kind==Species.Skitter);
                        e.Science.Advance(new Ray(a.Eye+Vector3.up*.42f,Vector3.down),3);
                        e.Science.Advance(new Ray(f.Point+Vector3.up*.55f,Vector3.down),3);
                        Check(f.Use(v.Body) && state.Analyze(Tissue.Colony),"research");
                        if(run!=0)
                        {
                            foreach(var x in e.Science.Finds)
                            {
                                e.Science.Reset();e.Science.Advance(new Ray(x.Model.position+Vector3.up*.65f,Vector3.down),3);
                                x.Use(v.Body);state.Analyze(x.Sample.Id);
                            }
                            foreach(var d in e.Profile.Traits.Take(run==1?5:2))
                                Check(state.Integrate(d,e.Profile,true,true),"research "+d.Id);
                            e.Apply();
                            if(run==1)Check(e.Activate(Power.Echo) && !e.Activate(Power.Echo),"echo cost and cooldown");
                        }
                        var pickup=w.Root.GetComponentsInChildren<ResourcePickup>().First(x=>x.Kind==Resource.Medical);
                        h.Apply(new DamageInfo(31,DamageType.Environmental,bypassSuit:true));
                        Check(pickup.Use(v.Body),"medical supply");
                        a.Life.Apply(new DamageInfo(1000,DamageType.Environmental));
                        v.Body.Weapons.Current.Advance(100);
                        v.Body.Weapons.Current.Trigger(100,true,true,false,()=>{});
                        start=Time.timeSinceLevelLoad;step=3;return;
                    }
                    if(step==3)
                    {
                        if(v.Task.Id!="cell" || !v.Story.Completed.Contains("study") || Time.timeSinceLevelLoad-start<.2f)return;
                        w.Residents.All.First(x=>!x.Life.Dead).Wounds.Wear=.47f;
                        var timer=System.Diagnostics.Stopwatch.StartNew();
                        if(!v.Save())return;
                        Debug.Log($"SAVE ms {timer.Elapsed.TotalMilliseconds:F2}");
                        Check(Departure.Slot.Read(out snapshot,out var error),error);
                        snapshot.Format=2;
                        Check(!Departure.Slot.Write(snapshot,out _),"reject previous anatomy");
                        snapshot.Format=1;
                        Check(!Departure.Slot.Write(snapshot,out var incompatible) && incompatible.Contains("three weapons"),"version notice");
                        snapshot.Format=5;
                        snapshot.Carried[1]=2;
                        Check(!Departure.Slot.Write(snapshot,out _),"duplicate checkpoint");
                        snapshot.Carried[1]=0;
                        Check(snapshot.Animals.Any(x=>x.Wounds.Wear==.47f) && snapshot.Biology.Observations.Count>0,"archive and wear");
                        Check(snapshot.Animals.Any(x=>x.HP==0),"carcass capture");
                        Check(Departure.Slot.Read(out _,out _,true),"backup");
                        var version=snapshot.Generation;snapshot.Generation++;
                        Check(!Departure.Slot.Write(snapshot,out _) && Departure.Slot.Read(out _,out _),"preserve valid save");
                        snapshot.Generation=1;
                        Check(!Departure.Slot.Write(snapshot,out var legacyReason) && legacyReason.Contains("Alpha terrain") &&
                            Departure.Slot.Read(out _,out _),"alpha crossing rejection");
                        snapshot.Generation=version;
                        var archive=Departure.Slot;
                        using(var busy=System.IO.File.Open(archive.FileName+".new",System.IO.FileMode.Create,System.IO.FileAccess.Write,System.IO.FileShare.None))
                            Check(!archive.Write(snapshot,out _) && archive.Read(out _,out _),"locked staging preserves primary");
                        var stock=snapshot.Food[0];float amount=stock.Amount;
                        stock.Amount=float.NaN;
                        Check(!archive.Write(snapshot,out _),"non-finite stock rejected");
                        stock.Amount=amount;
                        Check(archive.Read(out _,out _,true),"preserve backup");
                        previous=v.GetHashCode();
                        if(run==0)
                        {
                            h.Apply(new DamageInfo(9000,DamageType.Environmental,bypassSuit:true));
                            Check(h.Dead && !v.Save(),"invalid death checkpoint");
                        }
                        step=4;return;
                    }
                    if(step==5 && run==0 && pausedAt<0){KeyEvent(Key.M);step=12;return;}
                    if(step>=15 && step<=18)return;
                    if(step==14){KeyEvent(Key.Escape);step=9;return;}
                    if(step==5 && v.GetHashCode()!=previous)
                    {
                        Debug.Log($"RESTORE to input ms {(EditorApplication.timeSinceStartup-loading)*1000:F1}");
                        Check(state.Assimilation==snapshot.Biology.Assimilation && state.Stock.SequenceEqual(snapshot.Biology.Stock) &&
                            v.Task.Id=="cell" && !v.Sites["kit"].gameObject.activeSelf && h.Current==snapshot.HP &&
                            v.Body.Weapons.Current.Loaded==snapshot.Clips[snapshot.Carried[snapshot.Slot]] && eco.Clock.Steps>=snapshot.Steps &&
                            w.Residents.All.Any(x=>x.Wounds.Wear==.47f) && e.Surveyed(w.Residents).Length>0 && w.Seed==seeds[run] &&
                            w.Residents.Foods.Count==snapshot.Food.Length && w.Residents.All.Count==snapshot.Animals.Length && w.Residents.All.Any(x=>x.Life.Dead) &&
                            w.Residents.Foods.Any(x=>x.Remains) && Checkpoint.Capture(v).Supplies.SequenceEqual(snapshot.Supplies),"restored");
                        Debug.Log("CAM restored "+w.Seed+" assimilation "+state.Assimilation);
                        Check(w.Graph.Links[2].Closed && v.Story.Variant==snapshot.Story.Variant,"early seal and restored route");
                        var sites=v.Plan.Route.Sites;
                        if(sites["cell"]==1)Use("cell");
                        Travel(1,2);
                        if(run==1)Use("vent");
                        if(sites["cell"]==2)Use("cell");
                        if(run!=1)Use("vent");
                        Check(!w.Graph.Links[2].Closed,"seal release");
                        if(run==2)
                        {
                            var ledge=w.Graph.Links[2];
                            for(int j=0;j<=3;j++)Walk(ledge.Path[j]);
                            for(int j=1;j<=3;j++)Walk(ledge.Shelf[j]);
                            v.CheckShelf();v.CheckShelf();
                            Check(v.Story.Side.Count(x=>x=="Ledge surveyed")==1,"optional shelf");
                            for(int j=4;j<=5;j++)Walk(ledge.Shelf[j]);
                            for(int j=7;j<=10;j++)Walk(ledge.Path[j]);
                            w.Regions.Locate(w.Graph,p.transform.position);v.Visit(w.Graph.Nodes[3]);
                        }
                        else Travel(2,3);
                        if(sites["coil"]==3)Use("coil");
                        if(run!=1 || v.Plan.Route.VaneLock)Use("bearing");
                        Travel(3,4);
                        if(sites["bus"]==4)Use("bus");
                        ReadContact("assay");Use("assay");Travel(4,5);Use("listen");
                        Check(!v.Tune(v.Frequency%5+1) && v.Tune(v.Frequency),"carrier");
                        if(sites["coil"]==5)Use("coil");
                        Travel(5,6);if(sites["bus"]==6)Use("bus");Use("relay");Travel(6,7);
                        step=6;return;
                    }
                    if(step==6 && v.Task.Id=="convergence")ReadContact("nexus");
                    if(step==6 && v.Task.Id=="decision")
                    {
                        Check(v.Story.Routes.Count>=7 && v.Story.Chart.Count>=2 && v.Story.Milestones.Count>0,"chart discovery");
                        v.FitChart();v.gameObject.AddComponent<ChartPlate>().Session=v;
                        frame=Time.frameCount;step=31;return;
                    }
                    if(step==31 && Time.frameCount>frame+12 && run==0)
                    {
                        var deep=Checkpoint.Capture(v);
                        Check(Departure.Slot.Write(deep,out string message),message);
                        previous=v.GetHashCode();v.Reload();step=32;return;
                    }
                    if(step==32 && v.GetHashCode()!=previous)
                    {
                        Check(v.Task.Id=="decision" && !w.Graph.Links.Any(x=>x.Closed) && v.Story.Routes.Count>=7 &&
                            v.Story.Chart.Count>0 && v.Story.Carrier==v.Frequency && !v.Sites["cell"].gameObject.activeSelf,"deep resume");
                        Debug.Log("Deep resume passed");
                        step=33;
                    }
                    if(step==33 || step==31 && Time.frameCount>frame+12)
                    {
                        if(run!=1) Walk(w.Graph.Exit.Center+Vector3.forward*2.6f);
                        var c=v.Plan.Endings[run];Use(c.Site);
                        Check(v.Conclude(c) && !v.Conclude(c),"one valid decision");
                        Debug.Log("CAM reached "+c.Id+" seed "+w.Seed);
                        step=8;
                    }
                }
                catch(System.Exception ex){Debug.LogException(ex);Finish(1);}
            }
            EditorApplication.update+=Tick;
            EditorApplication.EnterPlaymode();
        }
        private static T Private<T>(object o,string field)=>(T)o.GetType().GetField(field,System.Reflection.BindingFlags.Instance|System.Reflection.BindingFlags.NonPublic).GetValue(o);
        public static void Rules()
        {
            CampaignSetup.Validate();
            var seen=new System.Collections.Generic.HashSet<int>();
            for(int seed=-64;seed<64;seed++)
            {
                var path=new RoutePlan(seed);
                Check(path.Describe()==new RoutePlan(seed).Describe(),"repeat route");
                seen.Add(path.Code);
                foreach(bool scientist in new[]{true,false})
                {
                    var story=new Journey{Seed=seed,Variant=path.Code};
                    var plan=Expedition.Load();plan.Configure(story);
                    foreach(var id in path.Solve(scientist).TakeWhile(id=>id!="decision"))
                    {
                        Check(story.Advance(plan,id),"advance "+id);
                        if(id=="leave")
                        {
                            Check(story.Available(plan,"cell") && story.Available(plan,"survey"),"independent priorities");
                            story.Tracked="cell";
                            Check(story.Current(plan).Id=="cell","tracking");
                        }
                        if(id=="vent")Check(story.Completed.Contains("cell")!=scientist,"alternate seal");
                    }
                    var copy=JsonUtility.FromJson<Journey>(JsonUtility.ToJson(story));
                    Check(copy.Variant==story.Variant && path.Replay(copy.Completed) && copy.Available(plan,"decision"),"restore graph");
                    Check(!path.Replay(new(){"blackbox","relay"}),"invalid branch");
                    copy.Discoveries.Add("uplink");
                    Check(copy.Eligible(plan,plan.Endings[0],new Progression()),"no mutation needed");
                }
            }
            Check(seen.Count>40,"campaign configurations");
            var d=Expedition.Load();var s=new Journey();var bio=new Progression();
            Check(!s.Advance(d,"coil") && s.Advance(d,"blackbox") && !s.Advance(d,"blackbox") && s.Current(d).Id=="kit","dependencies");
            bio.Assimilation=95;
            Check(!s.Resolve(d,d.Endings[1],bio),"threshold alone");
            s.Completed=d.Steps.Take(d.Steps.Length-1).Select(x=>x.Id).ToList();
            s.Discoveries.AddRange(new[]{"uplink","nexus"});
            Check(s.Eligible(d,d.Endings[0],bio) && !s.Eligible(d,d.Endings[1],bio),"escape remains");
            var a=new Archive("invalid-"+System.Guid.NewGuid());
            Check(!a.Read(out _,out _),"missing");
            System.IO.File.WriteAllText(a.FileName,"broken");
            Check(!a.Read(out _,out _),"corrupt");System.IO.File.Delete(a.FileName);
            Debug.Log("Campaign rules passed");
        }
    }
}
