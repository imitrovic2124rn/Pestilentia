using System;
using System.Linq;
using System.IO;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using Pestilentia.Editor;
using Pestilentia.Ecology;
using Pestilentia.Procedural;
using Pestilentia.Survival;
using Object=UnityEngine.Object;

namespace Pestilentia.Tests
{
    public static class EcosystemChecks
    {
        private static void Check(bool ok,string reason)
        {
            if(!ok) throw new Exception("Ecosystem / "+reason);
        }
        private static void Verify(Ecosystem e)
        {
            e.Survey();
            Check(e.Living==e.Pop.All.Count(x=>!x.Life.Dead) && e.Living<=e.Profile.Limit,"population cap");
            foreach(var r in e.Regions)
            {
                Check(r.Nutrients>=0 && r.Nutrients<=2 && r.Shock>=0 && r.Shock<=1,"regional limits");
                for(int i=0;i<e.Pop.Definitions.Count;i++) Check(r.Balanced(i) && r.Count[i]==e.Pop.All.Count(x=>!x.Life.Dead && x.Motor.Room.Id==r.Room && (int)x.D.Kind==i),"accounting room "+r.Room);
            }
            Check(e.Pop.Foods.All(f=>f.Amount>=0 && f.Amount<=f.Max),"stock");
            Check(e.Data.Events.Count<=768 && e.Data.History.Count<=360,"history");
        }
        private static void Cases(Ecosystem e)
        {
            var p=e.Pop;
            Debug.Log("CHECK lab "+string.Join(" ",p.All.Select(x=>x.name+"@"+x.Region)));
            Check(e.Observer,"observer");
            Check(p.All.Any(x=>x.Region==5 && x.D.Territory>0) && e.Data.Deaths==1,"fixture");
            Check(e.Data.Sample(p.Foods).Counts.Sum()==e.Living,"live census");
            e.Clock.Paused=true;e.Update(4);Check(e.Clock.Steps==0,"pause");
            e.Step();Check(e.Clock.Steps==1,"single step");
            e.Clock.Paused=false;e.Clock.Speed=16;e.Update(10);Check(e.Clock.Steps==13,"bounded catch up");
            e.Clock.Paused=true;
            var a=p.All.First(x=>x.Region==1 && x.D.Kind==Species.Skitter);
            var f=p.Foods.First(x=>x.Room==1 && x.Kind==FoodKind.Veil);
            Check(e.Appeal(a,f)>0 && e.Appeal(a,p.Foods.First(x=>x.Kind==FoodKind.Elevated))==0,"food web");
            var user=p.World.Player.GetComponent<PlayerSurvival>();
            p.World.Player.SwitchView();
            e.Clock.Paused=false;
            var fire=typeof(Pestilentia.Weapons.PlayerWeaponController).GetMethod("Fire",System.Reflection.BindingFlags.NonPublic|System.Reflection.BindingFlags.Instance);
            fire.Invoke(user.Weapons,null);
            Check(e.Data.Footprint>0 && e.Regions[0].Shock>0,"weapon footprint");
            int samples=user.Samples;
            float stock=f.Amount;
            Check(e.Harvest(f,user) && user.Samples==samples+1 && Mathf.Abs(stock-f.Amount-.5f)<.001f,"sample transaction");
            p.World.Player.SwitchView();e.Clock.Paused=true;
            Check(f.Eat(2)==f.Max-.5f && f.Eat(2)==0,"shared stock");e.Refresh(f);
            foreach(var x in p.All) x.Paused=true;
            for(int i=0;i<240;i++) e.Step();
            Check(!f.Exhausted && f.Amount>0 && f.Add(10)<=f.Max && f.Amount==f.Max,"regrowth");
            a.Paused=false;a.Eaten=1;a.Mind.Hunger=.1f;a.Age=0;e.Survey();
            Check(!e.Offspring(a),"juvenile");
            a.Age=500;
            int initial=e.Living;
            Check(e.Offspring(a) && e.Living==initial+1 && !e.Offspring(a),"birth and cooldown");
            var child=p.All.Last();
            Check(child.Age==0 && child.Mind!=a.Mind && CreatureMotor.Fit(child.D,child.At,out _),"child clearance");
            var deaths=e.Data.Deaths;
            child.Life.Apply(new DamageInfo(500,DamageType.Environmental,id:"fixture"));
            child.Life.Apply(new DamageInfo(500,DamageType.Environmental));
            Check(e.Data.Deaths==deaths+1,"one death");
            var corpse=p.Foods.First(x=>x.Body==child);
            float amount=corpse.Amount;
            a.Mind.Hunger=1;e.Feed(a,corpse,.2f);
            Check(corpse.Amount<amount && a.Mind.Hunger<1,"scavenging");
            a.Paused=true;
            for(int i=0;i<700;i++) e.Step();
            Check(!p.Foods.Contains(corpse) && !p.All.Contains(child),"decay");
            Check(!e.TryRoute(a,new Link()),"invalid route");
            a.Paused=false;
            var link=p.World.Graph.Links.First(x=>x.A==1 && x.B!=0);
            Check(e.TryRoute(a,link),"accepted route");
            e.Migration=false;e.Reproduction=false;
            for(int i=0;i<1250 && a.Destination>=0;i++) e.Step();
            Debug.Log($"CHECK route to {link.B} actual {a.Region} {a.At} {a.Motor.Status}");
            Check(a.Region==link.B && e.Living==initial && a.NextMove>e.Clock.Now,"migration");
            e.Migration=true;Check(!e.TryRoute(a,link),"migration cooldown");
            var flyer=p.All.First(x=>x.D.Altitude>0 && !x.Life.Dead);
            flyer.Paused=false;
            Check(!e.TryRoute(flyer,link),"incompatible habitat");
            flyer.Paused=true;
            e.Migration=false;p.Perception=false;a.Mind.Hunger=1;
            for(int i=0;i<1250;i++) e.Step();
            Check(a.Life.Current<a.D.Vitality,"starvation");
            Verify(e);
            Debug.Log("CHECK resource, clock, lifecycle, migration, starvation passed");
        }
        private static void Flight(WorldGenerationCoordinator w)
        {
            Check(w.Generate(7843,1),"flight fixture");
            var e=w.Residents.Eco;
            e.Clock.Paused=true;e.Reproduction=false;e.Pop.Perception=false;
            foreach(var x in e.Pop.All) x.Paused=true;
            Check(e.Pop.Spawn(Species.VeilDrifter,7),"flight origin");
            var flyer=e.Pop.All.Last();
            var link=w.Graph.Links.First(x=>x.A==6 && x.B==7);
            Check(e.TryRoute(flyer,link),"compatible aerial path");
            e.Migration=false;
            for(int i=0;i<1250 && flyer.Destination>=0;i++) e.Step();
            Debug.Log($"CHECK flight {flyer.Region} {flyer.At} {flyer.Motor.Status}");
            Check(flyer.Region==6 && flyer.At.y>w.Graph.Nodes[6].Center.y+.8f,"aerial transfer");
            Verify(e);
        }
        private static void TrialRun(WorldGenerationCoordinator w,Trial trial)
        {
            var old=w.Residents;
            w.Experiment=trial;
            Check(w.Generate(7843,1) && old.All.Count==0 && old.Foods.Count==0 && old.Eco.Data.Events.Count==0,"regeneration");
            var e=w.Residents.Eco;e.Clock.Paused=true;
            if(trial==Trial.Baseline)
            {
                string Signature()=>string.Join(";",w.Residents.All.Select(x=>$"{x.Id} {x.D.Kind} {x.Home:F3} {x.Mind.Bold}"))+
                    string.Join(";",w.Residents.Foods.Select(f=>$"{f.Id} {f.Room} {f.Kind} {f.Point:F2} {f.Amount}"));
                string signature=Signature();
                Check(w.Generate(7843,1) && Signature()==signature,"repeat initial states");
                e=w.Residents.Eco;e.Clock.Paused=true;
            }
            var data=e.Data;var first=data.Sample(e.Pop.Foods);
            int ticks=trial==Trial.Baseline?(System.Array.IndexOf(System.Environment.GetCommandLineArgs(),"-soak")>=0?36000:12000):3600;
            for(int i=0;i<ticks;i++)
            {
                e.Step();
                if(i%200==0) Verify(e);
                if(i==3599) Debug.Log($"CHECK matched {trial} at 180s {string.Join("/",data.Sample(e.Pop.Foods).Counts)} hunts {data.Hunts} transfers {data.Moves}");
            }
            Verify(e);
            var end=data.Sample(e.Pop.Foods);
            Check(data.History.Last().Counts.SequenceEqual(end.Counts),"graph");
            var json=JsonUtility.ToJson(data,true);
            Directory.CreateDirectory("Logs/Ecosystem");
            File.WriteAllText("Logs/Ecosystem/"+trial+".json",json);
            Check(JsonUtility.FromJson<EcologyLedger>(json).Steps==ticks,"export");
            Debug.Log($"TRIAL {trial} {e.Clock.Now}s {string.Join("/",first.Counts)} to {string.Join("/",end.Counts)} births {data.Births} deaths {data.Deaths} hunts {data.Hunts} transfers {data.Moves} food {end.Food:F2} consumed {data.Consumed:F2} scavenged {data.Scavenged:F2} regrown {data.Regrown:F2} shock {e.Regions[6].Shock:F2}");
        }
        public static void Run()
        {
            Check(Application.isBatchMode,"batch only");
            EditorSceneManager.OpenScene(EcosystemSetup.Scene);
            EditorApplication.LockReloadAssemblies();
            int stage=-1,frames=0;
            double start=0,cost=0,motion=0;
            void Finish(int code)
            {
                EditorApplication.update-=Tick;
                EditorApplication.UnlockReloadAssemblies();EditorApplication.Exit(code);
            }
            void Tick()
            {
                try
                {
                    if(!EditorApplication.isPlaying) return;
                    if(EditorApplication.isPaused) EditorApplication.isPaused=false;
                    EditorApplication.QueuePlayerLoopUpdate();
                    var w=Object.FindAnyObjectByType<WorldGenerationCoordinator>();
                    if(!w || w.State==GenerationState.Idle) return;
                    Check(w.State==GenerationState.Ready,w.Report);
                    if(stage<0){Cases(w.Residents.Eco);Flight(w);stage++;return;}
                    if(stage<5){TrialRun(w,(Trial)stage++);return;}
                    if(stage<11)
                    {
                        w.EcologyPreset=stage<8?"DEVELOPMENT_FAST":"BALANCED";
                        int seed=new[]{-885,34917,137}[(stage++-5)%3];
                        w.Experiment=Trial.Baseline;
                        Check(w.Generate(seed,1),"expanded ecosystem");
                        if(!w.Player.Flying)w.Player.SwitchView();
                        var web=w.Residents.Eco;web.Clock.Paused=true;
                        string initial=string.Join("/",web.Data.Sample(web.Pop.Foods).Counts);
                        int scavenges=0;
                        for(int i=0;i<3600;i++)
                        {
                            web.Step();
                            if(i%200==0)Verify(web);
                            if(i%20==0 && web.Pop.All.Any(x=>x.D.Kind==Species.Bloodweaver && x.Eaten>0))scavenges++;
                        }
                        Verify(web);
                        Debug.Log($"WEB {w.EcologyPreset} {seed} 180s {initial} to {string.Join("/",web.Data.Sample(web.Pop.Foods).Counts)} hunts {web.Data.Hunts} moves {web.Data.Moves} fedScavengerSamples {scavenges}");
                        return;
                    }
                    w.EcologyPreset="DEVELOPMENT_FAST";
                    int target=stage==11?25:stage==12?50:100;
                    if(frames==0)
                    {
                        w.Experiment=Trial.Baseline;
                        Check(w.Generate(34917,2),"stress world");
                        if(!w.Player.Flying) w.Player.SwitchView();
                        var pop=w.Residents;
                        pop.Eco.Clock.Paused=true;
                        for(int i=0;i<300 && pop.Eco.Living<target;i++) pop.Spawn((Species)(i%(int)Species.Human));
                        pop.Eco.Reproduction=false;pop.Combat=false;
                        Check(pop.Eco.Living==target,"stress setup");
                        if(target==100)
                        {
                            while(pop.Eco.Living<pop.Eco.Profile.Limit && pop.Spawn(Species.Skitter)){}
                            Check(pop.Eco.Living==pop.Eco.Profile.Limit && !pop.Spawn(Species.Skitter),"technical cap");
                            while(pop.Eco.Living>target) pop.Remove(pop.All.Last());
                        }
                    }
                    var e=w.Residents.Eco;
                    if(frames==20){start=Time.realtimeSinceStartupAsDouble;cost=motion=0;}
                    double before=Time.realtimeSinceStartupAsDouble;
                    e.Step();cost+=Time.realtimeSinceStartupAsDouble-before;motion+=e.MovementMs;
                    if(++frames<120) return;
                    double elapsed=Time.realtimeSinceStartupAsDouble-start;
                    Verify(e);
                    Debug.Log($"PERF {e.Living} reduced {e.Reduced} stocks {e.Pop.Foods.Count} Editor frame {elapsed*10:F3}ms tick {cost*10:F3}ms motor EMA {motion/100:F3}ms allocated {UnityEngine.Profiling.Profiler.GetTotalAllocatedMemoryLong()/1048576}MiB");
                    frames=0;if(++stage>13) Finish(0);
                }
                catch(Exception ex){Debug.LogException(ex);Finish(1);}
            }
            EditorApplication.update+=Tick;EditorApplication.EnterPlaymode();
        }
    }
}
