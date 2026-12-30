using UnityEngine;
using UnityEditor;
using UnityEditor.SceneManagement;
using System.Linq;
using Pestilentia.Procedural;
using Pestilentia.Ecology;
using Pestilentia.Editor;
using Pestilentia.Survival;

namespace Pestilentia.Tests
{
    public static class CreatureChecks
    {
        private const string Request="Pestilentia.CheckResidents";
        private static void Require(bool value,string msg)
        {
            if(!value) throw new System.Exception("Creature check / "+msg);
        }
        public static void Run()
        {
            Require(Application.isBatchMode,"batch only");
            var d=Resources.LoadAll<CreatureDefinition>("Fauna").First(x=>x.Kind==Species.Skitter);
            var m=new CreatureMind(d,17,2);
            m.Hunger=1;m.Food=new Meal();m.Since=3;m.Choose(1,0,0,true,true,false);
            Require(m.Current==Act.Feed && m.Rejected[(int)Act.Attack]!=null,"food eligibility");
            m.Noise(Vector3.right,.4f);m.Choose(1,0,0,true,true,false);
            Require(m.Current==Act.Feed,"minimum commitment");
            m.Fear=1;m.Choose(1,0,0,true,true,false);
            Require(m.Current==Act.Flee,"interrupt");
            m.LastSeen=1;m.Known=Vector3.up;m.Age(100,true);
            Require(m.Known==default && m.Sound==default && m.Hunger==1 && m.Fear==0 && m.Fatigue==1,"bounds and expiry");
            var meal=new Meal();
            Require(meal.Eat(.75f)==.75f && meal.Eat(.8f)==.25f && meal.Amount==0,"atomic consumption");
            m.Current=Act.Dead;m.Choose(0,0,0,true,true,false);
            Require(m.Current==Act.Dead,"death");
            Debug.Log("Creature state, commitment, score eligibility and memory passed");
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
            double end=EditorApplication.timeSinceStartup+120;
            int step=0;
            float began=0;
            Creature a=null,hunter=null,prey=null;
            string Signature(Population pop)=>string.Join(";",pop.All.Select(x=>$"{x.Id} {x.D.Kind} {x.Home:F3} {x.Mind.Bold}"));
            string initial=null;
            void Finish(int code)
            {
                EditorApplication.update-=Tick;
                SessionState.EraseBool(Request);
                EditorApplication.UnlockReloadAssemblies();
                EditorApplication.Exit(code);
            }
            void Tick()
            {
                try
                {
                    Require(EditorApplication.timeSinceStartup<end,$"timeout step {step} t={Time.timeSinceLevelLoad} start={began}");
                    if(!EditorApplication.isPlaying) return;
                    if(EditorApplication.isPaused) EditorApplication.isPaused=false;
                    var w=Object.FindAnyObjectByType<WorldGenerationCoordinator>();
                    if(!w || w.State==GenerationState.Idle) return;
                    Require(w.State==GenerationState.Ready,w.Report);
                    var pop=w.Residents;
                    Application.runInBackground=true;
                    Time.timeScale=2;
                    EditorApplication.QueuePlayerLoopUpdate();
                    if(step==0)
                    {
                        hunter=pop.All.First(x=>x.D.Kind==Species.Hollowstalker && pop.All.Exists(y=>y.D.Kind==Species.Skitter && x.Motor.Room==y.Motor.Room));
                        prey=pop.All.First(x=>x.D.Kind==Species.Skitter && x.Motor.Room==hunter.Motor.Room);
                        a=pop.All.First(x=>x.D.Kind==Species.Skitter && !pop.All.Exists(y=>y.D.Predator && y.Motor.Room==x.Motor.Room));
                        Debug.Log($"Start probes t={Time.time} dt={Time.deltaTime} scale={Time.timeScale}");a.Mind.Hunger=1;
                        initial=Signature(pop);
                        foreach(var x in pop.All)
                        {
                            Require(x.D.Habitats.Contains(w.Environment.Zone(x.Motor.Room).Cover),"habitat");
                            Require(CreatureMotor.Fit(x.D,x.Home,out _),"valid start "+x.name);
                            Require(x.Mind.Bold>=.84f && x.Mind.Bold<=1.16f,"bounded variation");
                        }
                        Require(!CreatureMotor.Fit(a.D,Vector3.up*500,out _),"unreachable ground");
                        prey.Paused=true;hunter.Paused=true;
                        Require(pop.All.All(x=>x.Motor.Room.Id!=0),"safe landing");
                        var sibling=pop.All.First(x=>x!=a && x.D==a.D);
                        Require(sibling.Mind.Hunger<1 && sibling.Mind.Bold!=a.Mind.Bold && sibling.Wounds!=a.Wounds,"independent");
                        began=Time.timeSinceLevelLoad;step++;
                    }
                    if(step==1 && Time.timeSinceLevelLoad>began+5)
                    {
                        foreach(var x in pop.All) Debug.Log($"Observed {x.name} {x.Mind.Current} {x.Motor.Status} displacement {Vector3.Distance(x.Home,x.At)} hunger {x.Mind.Hunger}");
                        Require(pop.Foods.Exists(x=>x.Amount<.95f),"autonomous consumption");
                        pop.Noise(a.At+Vector3.right,1.6f);
                        began=Time.timeSinceLevelLoad;step++;
                    }
                    if(step==2 && Time.timeSinceLevelLoad>began+.55f)
                    {
                        Require(a.Mind.Current==Act.Flee,"noise response "+a.Mind.Current);
                        Debug.Log("Skitter feeding and acoustic escape passed");
                        // Pausing a bystander does not hide it from perception. Isolate this two-actor search.
                        foreach(var x in pop.All)
                        {
                            x.Paused=x!=hunter;
                            if(x!=hunter && x!=prey)x.transform.position+=Vector3.up*90;
                        }
                        var center=hunter.Motor.Room.Center;
                        hunter.Paused=false;
                        hunter.transform.SetPositionAndRotation(center,Quaternion.identity);
                        prey.transform.position=center+Vector3.forward*3;
                        hunter.Motor.Stop();
                        hunter.Mind.Visible=null;hunter.Mind.Fear=0;
                        hunter.Mind.Hunger=1;hunter.Mind.Retry=0;
                        Physics.SyncTransforms();
                        Require(CreatureSenses.Sees(hunter,prey.Eye) && !CreatureSenses.Sees(hunter,center-Vector3.forward*5),"field of view");
                        began=Time.timeSinceLevelLoad;step++;
                    }
                    if(step==3 && Time.timeSinceLevelLoad>began+3.8f)
                    {
                        Debug.Log($"Hunt {hunter.Mind.Transition} prey {prey.Life.Current} cooldown {hunter.Strike.Cooldown}");
                        Require(prey.Life.Dead,"predator strike");
                        Require(!hunter.Mind.Visible && hunter.Mind.Current==Act.Search,"bounded search");
                        hunter.Life.Apply(new DamageInfo(95,DamageType.Kinetic));
                        began=Time.timeSinceLevelLoad;step++;
                    }
                    if(step==4 && Time.timeSinceLevelLoad>began+.5f)
                    {
                        Require(hunter.Mind.Current==Act.Retreat,"injured retreat");
                        foreach(var x in pop.All)if(x!=hunter && x!=prey)x.transform.position-=Vector3.up*90;
                        Physics.SyncTransforms();
                        Debug.Log("Predator capture, search and retreat passed");
                        var c=pop.All.First(x=>x.D.Territory>0);
                        var brain=c.Mind;
                        brain.Visible=w.Residents.Human;brain.Relation=Relation.Intruder;
                        brain.Focus=brain.Intrusion=1;brain.Choose(1,1,3,true,true,false);
                        Require(brain.Current==Act.Warn,"warning");
                        brain.Focus=brain.Intrusion=3;brain.Choose(1,1,3,true,true,false);
                        Require(brain.Current==Act.Charge,"escalation");
                        brain.Visible=null;brain.Choose(1,7,12,true,true,false);
                        Require(brain.Current==Act.Return,"territory");
                        Debug.Log("Territorial priorities passed");
                        var box=GameObject.CreatePrimitive(PrimitiveType.Cube);
                        box.layer=9;box.transform.position=hunter.Eye+hunter.transform.forward*1.45f;
                        box.transform.localScale=Vector3.one*1.2f;
                        Physics.SyncTransforms();
                        Require(!CreatureSenses.Sees(hunter,hunter.Eye+hunter.transform.forward*3),"occlusion");
                        Object.Destroy(box);box.SetActive(false);
                        var drone=pop.All.First(x=>x.D.Altitude>0);
                        Require(drone.Motor.Room.Bounds.Contains(drone.At) && Vector3.Distance(drone.Home,drone.At)>.2f,"flight");
                        Require(w.Generate(7843,1) && pop.All.Count==0 && Signature(w.Residents)==initial,"population repeat");
                        Debug.Log("Flight, occlusion and regeneration passed");
                        Finish(0);
                    }
                }
                catch(System.Exception e){Debug.LogException(e);Finish(1);}
            }
            EditorApplication.update+=Tick;
        }
    }
}
