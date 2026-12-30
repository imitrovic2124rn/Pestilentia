using UnityEngine;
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
    public static class EvolutionChecks
    {
        private static void Check(bool ok,string why)
        {
            if(!ok) throw new System.Exception("Evolution / "+why);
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
                System.IO.Directory.CreateDirectory("Logs/Evolution");
                System.IO.File.WriteAllBytes("Logs/Evolution/"+label+".png",image.EncodeToPNG());
            }
            finally {RenderTexture.active=previous;camera.targetTexture=old;camera.aspect=aspect;RenderTexture.ReleaseTemporary(rt);Object.Destroy(image);}
        }
        public static void Run()
        {
            Check(Application.isBatchMode,"batch only");
            Rules();
            EditorSceneManager.OpenScene(EvolutionSetup.Scene);
            EditorApplication.LockReloadAssemblies();
            double end=EditorApplication.timeSinceStartup+120;
            int step=0,rounds=0,spares=0;
            object previousGun=null;
            bool draw=false,stow=false;
            float start=0;
            int frame=0;
            Keyboard device=null;
            Meal fan=null;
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
                    var w=Object.FindAnyObjectByType<WorldGenerationCoordinator>();
                    if(!w || w.State==GenerationState.Idle) return;
                    Check(w.State==GenerationState.Ready,w.Report);
                    var pop=w.Residents;
                    var player=w.Player;
                    var cam=player.View;
                    var e=player.Biology;
                    var h=e.User.Vitals;
                    var state=e.State;
                    var motor=player.Motor;
                    void Pose(string name)
                    {
                        e.SendMessage("LateUpdate");
                        Capture(cam,name);
                    }
                    if(step==0)
                    {
                        if(Time.timeSinceLevelLoad<.65f) return;
                        Check(player.GameplayInput && pop.Lab && state.Assimilation==0,"human entry");
                        Pose("Human");
                        WorldChecks.Traverse(w,true);
                        player.Respawn();
                        var a=pop.All.First(x=>x.D.Kind==Species.Skitter);
                        var startRay=a.Eye+Vector3.up*.45f;
                        var ray=new Ray(startRay,Vector3.down);
                        e.Science.Advance(ray,1);
                        Check(e.Science.Progress>0 && e.Science.Progress<1,"partial observation");
                        e.Science.Advance(new Ray(startRay,Vector3.up),2);
                        Check(e.Science.Progress==0,"interruption");
                        e.Science.Advance(ray,3);
                        Check(state.Observations.Count==1,"actual behavior");
                        var cast=e.Science.Finds.First(x=>x.Sample.Id==Tissue.Shell);
                        e.Science.Advance(new Ray(cast.Model.position+Vector3.up*.6f,Vector3.down),3);
                        Check(cast.Use(e.User) && !cast.Use(e.User) && state.Analyze(Tissue.Shell),"shed and analyze");
                        h.Exposure.Change(100,false);
                        Check(state.Assimilation==0,"exposure isolation");
                        h.Exposure.Change(-100);
                        KeyEvent(Key.B);step=10;return;
                    }
                    if(step>=10 && Time.frameCount-frame<4) return;
                    if(step==10)
                    {
                        Check(e.Open && !player.GameplayInput && !e.Activate(Power.Dash),"B modal");
                        KeyEvent();
                        typeof(PlayerEvolution).GetField("_confirm",System.Reflection.BindingFlags.NonPublic|System.Reflection.BindingFlags.Instance).SetValue(e,true);
                        step=11;return;
                    }
                    if(step==11)
                    {
                        var d=e.Profile.Traits[0];
                        Check(!e.Adopt(d,false) && e.Adopt(d,true),"confirmed chitin");
                        KeyEvent(Key.B);step=12;return;
                    }
                    if(step==12)
                    {
                        Check(!e.Open && player.GameplayInput,"dismiss");
                        KeyEvent();
                        Check(Mathf.Abs(motor.Factors.Speed-.92f)<.001f && h.Reduction(DamageType.Kinetic)==.2f,"tradeoff");
                        Pose("Chitin");
                        h.Apply(new DamageInfo(20,DamageType.Kinetic,bypassSuit:true));
                        Check(Mathf.Abs(h.Current-84)<.01f,"resistance path");
                        player.Respawn();
                        e.TestBuild(true);
                        Check(e.State.Owned.Count==10 && e.State.Assimilation==100 && e.Stage==4,"full test build");
                        Check(Mathf.Abs(motor.SprintScale* motor.Factors.Speed-1.058f)<.001f && h.Reduction(DamageType.Kinetic)<.2f,"stack");
                        start=Time.timeSinceLevelLoad;
                        step=1;
                        return;
                    }
                    if(step==1)
                    {
                        if(Time.timeSinceLevelLoad-start<.5f) return;
                        Pose("Assimilated");
                        var selected=e.User.Weapons.Current;
                        previousGun=selected;rounds=selected.Loaded;spares=selected.Reserve;
                        for(int i=0;i<5;i++){
                            e.ToggleScanner();e.EquipmentStep(.09f);
                            Check(e.Scanning && !e.ScannerReady,"partial");
                            e.ToggleScanner();e.EquipmentStep(.12f);
                            Check(!e.Scanning,"reversal");
                        }
                        KeyEvent(Key.V);step=13;return;
                    }
                    if(step==13)
                    {
                        Check(e.Scanning,"V scanner");KeyEvent();
                        if(!draw && e.Travel>=.71f){Pose("Draw");draw=true;}
                        if(!e.ScannerReady)return;
                        Check(!cam.transform.Find("WeaponMount").GetComponentsInChildren<Renderer>().Any(r=>r.enabled),"weapon concealed");
                        Pose("Scanner");
                        step=15;return;
                    }
                    if(step==15)
                    {
                        KeyEvent(Key.V);step=14;return;
                    }
                    if(step==14)
                    {
                        if(!stow && e.Travel<.79f){Pose("Stow");stow=true;}
                        if(e.Scanning)return;
                        var restored=e.User.Weapons.Current;
                        Check(previousGun==restored && rounds==restored.Loaded && spares==restored.Reserve,"gun restoration");
                        Check(e.Travel==0,"holster");KeyEvent(Key.Q,Key.G);step=16;return;
                    }
                    if(step==16)
                    {
                        Check(state.Energy==67 && e.EchoTime>0 && state.Cooldown[1]>0,"Q G");
                        KeyEvent();
                        System.Array.Clear(state.Cooldown,0,state.Cooldown.Length);
                        player.Respawn();
                        var gun=e.User.Weapons.Current;
                        gun.Advance(100);
                        int ammo=gun.Loaded;gun.Trigger(100,true,true,false,()=>{});
                        Check(gun.Loaded==ammo-1,"weapon");
                        gun.Advance(101);gun.Reload(101);
                        e.ToggleScanner();
                        Check(gun.State==WeaponState.Reloading && !e.Scanning,"reload exclusion");
                        gun.Advance(110);
                        WorldChecks.Traverse(w,true);player.Respawn();
                        state.Energy=0;
                        Check(!e.Activate(Power.Dash) && state.Energy==0,"empty");
                        state.Energy=100;
                        var position=player.transform.position;
                        var wall=GameObject.CreatePrimitive(PrimitiveType.Cube);
                        wall.transform.localScale=new Vector3(4,5,.2f);
                        wall.transform.position=position+player.transform.forward*1.5f+Vector3.up;
                        Physics.SyncTransforms();
                        Check(e.Activate(Power.Dash) && !e.Activate(Power.Dash) && state.Energy==82,"dash and cooldown");
                        motor.Tick(Vector2.zero,false,false,false,.25f);
                        float moved=Vector3.Distance(position,player.transform.position);
                        Check(!motor.Dashing && moved>.1f && moved<1.5f,"wall stop "+moved);
                        wall.SetActive(false);Object.Destroy(wall);
                        var food=pop.Eco.Source(1,position,FoodKind.Veil,.5f);
                        float ledger=pop.Eco.Data.Consumed;
                        Check(food.Use(e.User) && food.Exhausted && !food.Use(e.User) && pop.Eco.Data.Consumed>=ledger+.49f,"finite stock");
                        var absorption=pop.Eco.Source(1,position,FoodKind.Veil,.5f);
                        bool Eat()=>(bool)typeof(PlayerEvolution).GetMethod("Eat",System.Reflection.BindingFlags.NonPublic|System.Reflection.BindingFlags.Instance).Invoke(e,new object[]{absorption});
                        Check(Eat() && !Eat() && state.Energy==100 && absorption.Exhausted,"metabolism");
                        h.Apply(new DamageInfo(10,DamageType.Environmental,bypassSuit:true));
                        void Advance(float dt)=>typeof(PlayerEvolution).GetMethod("Advance",System.Reflection.BindingFlags.NonPublic|System.Reflection.BindingFlags.Instance).Invoke(e,new object[]{dt});
                        Advance(1);
                        Check(h.Current==90 && state.Energy==100,"combat delay");
                        Advance(10);
                        Check(h.Current==97.5f && state.Energy==85,"paid healing");
                        var a=pop.All.First(x=>x.D.Kind==Species.Skitter);
                        var guard=pop.All.First(x=>x.D.Kind==Species.Carapace);
                        var hunter=pop.All.First(x=>x.D.Predator);
                        Check(e.Recognize(a,Relation.Watch,out _)==Relation.Ignore &&
                            e.Recognize(hunter,Relation.Prey,out _)!=Relation.Ignore,"selective recognition");
                        a.transform.position=position+Vector3.forward*2;
                        guard.transform.position=position+Vector3.right*2;
                        guard.Mind.Fear=0;
                        a.Motor.Speed=1;
                        Check(e.Activate(Power.Echo) && e.Detect(a),"echo");
                        var blind=GameObject.CreatePrimitive(PrimitiveType.Cube);
                        blind.transform.position=Vector3.Lerp(cam.transform.position,a.Eye,.5f);
                        Physics.SyncTransforms();
                        Check(!e.Detect(a),"occluded echo");
                        e.Science.Reset();
                        e.Science.Advance(new Ray(cam.transform.position,a.Eye-cam.transform.position),4);
                        Check(e.Science.Progress==0,"occluded scan");
                        blind.SetActive(false);Object.Destroy(blind);
                        a.Motor.Speed=0;Check(!e.Detect(a),"still");
                        state.Slots[1]=Power.Spores;
                        Check(e.Activate(Power.Spores),"discharge");
                        e.SendMessage("LateUpdate");
                        Check(a.Mind.Fear>.8f && guard.Mind.Fear==0,"spore response");
                        var aim=player.Look.Aim;
                        guard.transform.position=aim.position+aim.forward*1.48f-(guard.Eye-guard.At);
                        a.transform.position=position+Vector3.left*4;
                        Physics.SyncTransforms();
                        state.Energy=100;
                        state.Slots[0]=Power.Snare;
                        Check(e.Activate(Power.Snare) && !e.Activate(Power.Snare),"snare and cooldown");
                        e.SendMessage("Advance",.18f);
                        Check(guard.Bound>0 && state.Energy<=85,"snare connects");
                        e.SendMessage("Advance",.34f);
                        state.Slots[0]=Power.Strike;
                        float beforeStrike=guard.Life.Current;
                        Check(e.Activate(Power.Strike) && guard.Life.Current==beforeStrike,"strike preparation");
                        e.SendMessage("Advance",.21f);
                        Check(guard.Life.Current<beforeStrike,"strike damage");
                        e.SendMessage("Advance",.34f);
                        state.Slots[0]=Power.Lunge;
                        var barrier=GameObject.CreatePrimitive(PrimitiveType.Cube);
                        barrier.transform.position=aim.position+aim.forward*.69f;
                        barrier.transform.localScale=new Vector3(2,4,.1f);
                        Physics.SyncTransforms();
                        beforeStrike=guard.Life.Current;
                        Check(e.Activate(Power.Lunge),"lunge launch");
                        motor.Tick(Vector2.zero,false,false,false,.26f);
                        e.SendMessage("Advance",.26f);
                        Check(!motor.Dashing && guard.Life.Current==beforeStrike,"lunge blocked");
                        barrier.SetActive(false);Object.Destroy(barrier);
                        e.SendMessage("Advance",.5f);
                        Check(e.Definition((Power)7)==null && state.Has(Trait.Chitin),"retired power and passive chitin");
                        Debug.Log("Combat adaptations passed");
                        e.User.Weapons.Current.Advance(200);
                        e.ToggleScanner();e.EquipmentStep(.17f);
                        float held=e.Travel;
                        Check(held>0,"mid-draw");
                        float pause=state.Cooldown[1];
                        Time.timeScale=0;
                        e.SendMessage("LateUpdate");
                        Check(e.Travel==held && pause==state.Cooldown[1] && !e.Activate(Power.Dash),"pause");
                        Time.timeScale=1;
                        h.Apply(new DamageInfo(300,DamageType.Environmental,bypassSuit:true));
                        e.SendMessage("LateUpdate");
                        Check(h.Dead && !e.Scanning && e.CloudTime==0 && e.EchoTime==0,"death");
                        player.Respawn();
                        Check(state.Owned.Count==10 && Mathf.Abs(h.Reduction(DamageType.Kinetic)-.15f)<.001f,"respawn once");
                        Check(w.Generate(7843,1) && e.State==state,"regeneration");
                        step=2;
                        UnityEngine.SceneManagement.SceneManager.LoadScene("Procedural_World");
                        return;
                    }
                    if(step==2 && w.gameObject.scene.name=="Procedural_World")
                    {
                        Check(state.Assimilation==100 && state.Owned.Count==10 && e.EchoTime==0,"session carry");
                        player.Respawn();
                        WorldChecks.Traverse(w,true);
                        e.TestBuild(false);
                        player.Respawn();
                        WorldChecks.Traverse(w,true);
                        Check(e.Total==0 && e.State.Assimilation==0 && motor.Factors.Speed==1 && h.Reduction(DamageType.Kinetic)==0,"reset");
                        player.Respawn();
                        var expedition=e.State;
                        var eco=pop.Eco;
                        foreach(var x in pop.All.GroupBy(x=>x.D.Kind).Select(g=>g.First()))
                        {
                            e.Science.Reset();
                            e.Science.Advance(new Ray(x.Eye+Vector3.up*.42f,Vector3.down),3);
                        }
                        foreach(var x in e.Science.Finds)
                        {
                            var ray=new Ray(x.Model.position+Vector3.up*.65f,Vector3.down);
                            e.Science.Reset();
                            e.Science.Advance(ray,3);
                            x.Use(e.User);
                        }
                        foreach(var x in pop.Foods.Where(x=>x.Kind==FoodKind.Veil).Take(3))
                        {
                            e.Science.Reset();
                            e.Science.Advance(new Ray(x.Point+Vector3.up*.65f,Vector3.down),3);
                            Check(x.Use(e.User),"renewable sampling");
                        }
                        Debug.Log("Nonlethal inventory "+string.Join(", ",expedition.Stock));
                        foreach(var sample in e.Profile.Samples) Check(expedition.Analyze(sample.Id),"analyze "+sample.Id);
                        foreach(var mutation in e.Profile.Traits) Check(expedition.Integrate(mutation,e.Profile,true,true),"nonlethal "+mutation.Id+" / "+expedition.Missing(mutation,e.Profile));
                        e.Apply();
                        Check(expedition.Assimilation==100 && eco.Data.Kills.Sum()==0,"nonlethal high");
                        expedition.Energy=10;
                        var canopy=pop.Foods.First(x=>x.Kind==FoodKind.Elevated);
                        Check(e.CanEat(canopy) && canopy.Prompt(e.User)!=null && !canopy.Use(e.User),"signature access");
                        // An isolated stock in reach tests the actual map and interaction dispatch.
                        var eye=cam.transform;
                        fan=eco.Source(0,eye.position+eye.forward*1.3f-Vector3.up*.17f,FoodKind.Veil,1);
                        KeyEvent(Key.E);step=20;return;
                    }
                    if(step==20)
                    {
                        Check(fan.Amount<.6f && state.Stock[(int)Tissue.Colony]==2,"E mapped collection");
                        KeyEvent(Key.F);step=21;return;
                    }
                    if(step==21)
                    {
                        Check(fan.Amount<.1f && Mathf.Abs(state.Energy-41.25f)<.01f,"F mapped absorption with synergy");
                        KeyEvent();
                        var canopy=pop.Foods.First(x=>x.Kind==FoodKind.Elevated);
                        var subject=pop.All.First(x=>x.D.Kind==Species.Skitter);
                        var center=w.Graph.Nodes[1].Center;
                        subject.transform.SetPositionAndRotation(center,Quaternion.identity);
                        subject.Mind.Fear=subject.Mind.Heard=subject.Mind.Injury=0;
                        var anchor=new GameObject("sight fixture").transform;
                        anchor.position=center+Vector3.forward*2.4f+Vector3.up*.055f;
                        motor.Place(anchor);
                        Physics.SyncTransforms();
                        CreatureSenses.Scan(subject,.25f);
                        Check(subject.Mind.Recognition.Contains("Watch > Ignore") && subject.Mind.Visible!=h,"compatible sight");
                        var obstruction=GameObject.CreatePrimitive(PrimitiveType.Cube);
                        obstruction.transform.position=center+Vector3.forward*1.2f+Vector3.up;
                        obstruction.transform.localScale=new Vector3(3,3,.2f);
                        Physics.SyncTransforms();
                        e.TestBuild(false);
                        var last=subject.Mind.Recognition;
                        CreatureSenses.Scan(subject,.25f);
                        Check(subject.Mind.Recognition==last && subject.Mind.Visible!=h,"no identity update through cover");
                        obstruction.SetActive(false);
                        Physics.SyncTransforms();
                        CreatureSenses.Scan(subject,.25f);
                        Check(subject.Mind.Recognition.Contains("Watch > Watch"),"human sight");
                        Object.Destroy(anchor.gameObject);Object.Destroy(obstruction);
                        Check(!e.CanEat(canopy) && canopy.Prompt(e.User)==null,"human canopy");
                        var body=pop.All.First(x=>x.D.Kind==Species.Carapace);
                        body.Life.Apply(new DamageInfo(9999,DamageType.Environmental));
                        var carcass=pop.Foods.First(x=>x.Body==body);
                        int n=Mathf.FloorToInt(carcass.Amount*2);
                        for(int j=0;j<n;j++) Check(carcass.Use(e.User),"corpse stock");
                        Check(n>0 && !carcass.Use(e.User) && e.State.Stock[0]==n,"corpse exhausted");
                        Debug.Log("Evolution play checks passed");
                        Finish(0);
                    }
                }
                catch(System.Exception ex){Debug.LogException(ex);Finish(1);}
            }
            EditorApplication.update+=Tick;
            EditorApplication.EnterPlaymode();
        }

        public static void Rules()
        {
            var p=Resources.Load<EvolutionProfile>("Evolution/FieldKit");
            var a=p.Traits[0];
            var original=JsonUtility.ToJson(a);
            var s=new Progression();
            bool Try()=>s.Integrate(a,p,true,true);
            Check(!Try() && !s.Add(p.Samples[0],-1) && !s.Add(p.Samples[0],100),"invalid");
            s.Examined[0]=s.Analyzed[0]=true;
            Check(!Try(),"no samples");
            s.Add(p.Samples[0],1);s.Analyzed[0]=false;
            Check(!Try() && s.Stock[0]==1 && s.Analyze(Tissue.Shell),"missing research");
            Check(!s.Integrate(a,p,true,false) && !s.Integrate(a,p,false,true) && Try() && !Try() && s.Stock[0]==0,"atomic");
            var copy=Object.Instantiate(p);copy.Traits=(MutationDefinition[])p.Traits.Clone();
            var d=copy.Traits[1]=Object.Instantiate(p.Traits[1]);d.Excludes=new[]{Trait.Chitin};
            s.Examined[1]=s.Analyzed[1]=true;s.Add(p.Samples[1],1);
            Check(!s.Integrate(d,copy,true,true) && s.Stock[1]==1,"incompatible");
            Object.DestroyImmediate(d);Object.DestroyImmediate(copy);
            foreach(int n in p.Thresholds){s.Set(p,n);Check(p.Thresholds[p.Stage(s.Assimilation)]==n,"threshold");}
            s.Set(p,1000);Check(s.Assimilation==100,"cap");
            s.Set(p,-3);Check(s.Assimilation==0,"floor");
            s.Owned.Add(Trait.Muscle);s.Owned.Add(Trait.Echo);
            var f=s.Evaluate(p);s.Owned.Reverse();
            Check(Mathf.Abs(f.Kinetic-.15f)<.001f && Mathf.Abs(f.Jump-1.08f)<.001f && JsonUtility.ToJson(f)==JsonUtility.ToJson(s.Evaluate(p)),"stable composition");
            f.Speed=float.NaN;f.Kinetic=12;f.Bound();
            Check(f.Speed==1 && f.Kinetic<1 && JsonUtility.ToJson(a)==original,"bounds and immutability");
            for(int mask=0;mask<1024;mask++)
            {
                var bio=new Progression();
                for(int i=0;i<10;i++)if((mask&(1<<i))!=0)bio.Owned.Add((Trait)i);
                var value=bio.Evaluate(p);
                bio.Owned.Reverse();
                Check(JsonUtility.ToJson(value)==JsonUtility.ToJson(bio.Evaluate(p)) &&
                    value.Speed>0 && value.Speed<=1.65f && value.Sprint<=1.65f && value.Kinetic<1 &&
                    value.Toxic<1 && value.Biological<1 && value.Corrosive<1 && value.Impact<1 && value.Exposure<1,"trait mask "+mask);
            }
            Debug.Log("Evolution edit checks passed including 1024 trait combinations");
        }
    }
}
