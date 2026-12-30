using UnityEngine;
using Pestilentia.Ecology;
using Pestilentia.Evolution;
using Pestilentia.Survival;
using Pestilentia.Weapons;
using System.Linq;
using System.Collections.Generic;
using UnityEditor;
using UnityEditor.SceneManagement;
using Pestilentia.Campaign;
using Pestilentia.Editor;
using Pestilentia.Procedural;

namespace Pestilentia.Tests
{
    public static class ResidentChecks
    {
        static void Check(bool ok,string msg)
        {
            if(!ok)throw new System.Exception("Residents / "+msg);
        }
        static void Inspect(Voyage v)
        {
            var w=v.World;var pop=w.Residents;var eco=pop.Eco;
            var player=w.Player;var e=player.Biology;
            Debug.Log("Survey "+string.Join(" ",pop.All.Select(x=>x.name)));
            Creature Get(Species k)=>pop.All.First(x=>x.D.Kind==k);
            foreach(var d in pop.Definitions)
            {
                Check(d.Relations.Length==14 && d.Habitats.Length>0 && d.Study.Length>0,d.name);
                Check(pop.All.Any(x=>x.D==d) || pop.Spawn(d.Kind),"spawn "+d.name);
                var a=Get(d.Kind);Check(d.Habitats.Contains(w.Environment.Zone(a.Motor.Room).Cover),"cover");
                Check(a.GetComponentsInChildren<CreatureHitZone>().All(z=>z.Owner==a),"ownership");
                Portrait(a,"After"+d.Kind);
                if(d.Kind==Species.Skitter)
                {
                    var alt=pop.All.Where(x=>x.D==d).OrderByDescending(x=>Mathf.Abs(a.Pattern-x.Pattern)).First();
                    Portrait(alt,"VariantSkitter");
                }
            }
            Physics.SyncTransforms();
            int living=pop.All.Count,meshCount=pop.Meshes.Count;
            Check(e.Surveyed(pop).Length==0,"empty archive");
            var sk=Get(Species.Skitter);
            eco.Clock.Paused=false;
            var high=pop.Foods.Where(f=>f.Kind==FoodKind.Elevated).ToArray();
            Check(high.Select(f=>Mathf.RoundToInt((f.Point.y-w.Graph.Nodes[f.Room].Center.y)*10)).Distinct().Count()>1,"canopy tiers");
            var flower=high.First();
            e.Science.Advance(new Ray(flower.Point+Vector3.up*.5f,Vector3.down),3);
            Check(e.Science.Details!=null && e.Science.Details.Contains("Elevated") && !e.CanEat(flower),"observe before feeding");
            e.Science.Reset();
            var hazard=Object.FindAnyObjectByType<EnvironmentalHazard>();
            Check(hazard,"hazard available");
            var bounds=hazard.GetComponent<MeshCollider>().bounds;
            e.Science.Advance(new Ray(bounds.center+Vector3.up*(bounds.extents.y+.2f),Vector3.down),1.2f);
            Check(e.Science.Status=="Surveyed" && e.Science.Label.Contains(hazard.Category.ToString()),"hazard reading");
            e.Science.Reset();
            var peer=pop.All.First(x=>x!=sk && x.D==sk.D);
            var original=sk.At;var second=peer.At;
            var origin=Vector3.up*130;
            var sight=new Ray(origin,Vector3.forward);
            var probe=e.Science;
            void Offset(Creature animal,float x)
            {
                animal.transform.position=origin+new Vector3(x,0,7)-(animal.Eye-animal.At);
                Physics.SyncTransforms();
            }
            Offset(sk,.88f);probe.Advance(sight,.3f);
            Check(probe.Subject==sk && probe.Progress>0,"off-axis acquisition");
            Offset(peer,-.65f);probe.Advance(sight,.1f);
            Check(probe.Subject==sk,"crowd stability");
            Offset(peer,5);Offset(sk,2);probe.Advance(sight,.2f);
            Check(probe.Subject==sk && probe.Loss==0,"moving through outer cone");
            var block=GameObject.CreatePrimitive(PrimitiveType.Cube);
            block.layer=9;block.transform.position=origin+Vector3.forward*3;
            block.transform.localScale=new Vector3(6,5,1);Physics.SyncTransforms();
            var ranged=Get(Species.Spindlemaw);
            var homePoint=ranged.At;var facing=ranged.transform.rotation;
            ranged.transform.SetPositionAndRotation(origin-(ranged.Eye-ranged.At),Quaternion.identity);
            Physics.SyncTransforms();
            Check(!CreatureSenses.Sees(ranged,sk.Eye),"blocked sight");
            float hpBefore=sk.Life.Current;
            void Launch()
            {
                eco.Volley.Fire(ranged,(sk.Eye-ranged.Eye).normalized);
                for(int i=0;i<25;i++)eco.Volley.Tick(.05f);
                Check(eco.Volley.Active==0,"bounded flight");
            }
            Launch();Check(sk.Life.Current==hpBefore,"wall stops thorn");
            float locked=probe.Progress;
            probe.Advance(sight,.45f);
            Check(probe.Progress==locked && probe.Loss>0,"occluded grace");
            probe.Advance(sight,.52f);
            Check(probe.Progress<locked && probe.Progress>0,"decay");
            block.SetActive(false);Object.Destroy(block);
            Physics.SyncTransforms();
            Check(CreatureSenses.Sees(ranged,sk.Eye),"open sight");
            Launch();Check(sk.Life.Current<hpBefore,"visible thorn contact");
            sk.Life.Restore();
            ranged.transform.SetPositionAndRotation(homePoint,facing);
            Physics.SyncTransforms();
            probe.Advance(sight,.21f);
            Check(probe.Subject==sk && probe.Loss==0,"recovery");
            Offset(peer,0);probe.Advance(sight,.03f);
            Check(probe.Subject==peer && probe.Progress<.04f,"switch without transfer");
            Offset(peer,8);Offset(sk,7);probe.Advance(sight,3);
            Check(probe.Subject==null && e.Surveyed(pop).Length==0,"expired lock");
            sk.transform.position=original;peer.transform.position=second;Physics.SyncTransforms();
            e.Science.Advance(new Ray(sk.Eye+Vector3.up*.65f,Vector3.down),8);
            Check(e.Surveyed(pop).Single()==sk.D,"scan");
            for(int n=0;n<2;n++)
            foreach(var d in pop.Definitions)
            {
                using var study=new Specimen(pop,d);
                Check(study.Model.Regions.Keys.All(b=>b.gameObject.layer==30 && !b.GetComponent<Collider>() && !b.GetComponentInParent<Creature>()),"preview isolation");
                Check(pop.All.Count==living && pop.Meshes.Count==meshCount,"preview ownership");
                study.Angle=214;
                study.Select(n==1?Organ.Sensor:null);
                study.Alert=n==1;
                for(int i=0;i<60;i++)study.Tick();
                if(d.Kind==Species.MimicBloom || n==1 && d.Kind==Species.Carapace)
                {
                    var cam=study.Image;
                    Object.FindObjectsByType<Camera>(FindObjectsInactive.Exclude).Single(x=>x.targetTexture==cam).Render();
                    var prev=RenderTexture.active;RenderTexture.active=cam;
                    var img=new Texture2D(cam.width,cam.height,TextureFormat.RGB24,false);
                    img.ReadPixels(new Rect(0,0,cam.width,cam.height),0,0);
                    System.IO.File.WriteAllBytes("Portraits/Study"+d.Kind+n+".png",img.EncodeToPNG());
                    Object.Destroy(img);RenderTexture.active=prev;
                }
            }
            Check(!GameObject.Find("VF-4 / specimen"),"unload");
            e.OpenAnalysis();
            Check(e.Open && !player.GameplayInput,"modal input");
            e.InputStep(true);Check(!e.Open,"exit modal");
            foreach(var definition in pop.Definitions)
            {
                var subject=Get(definition.Kind);
                var restore=subject.At;
                probe.Reset();
                Offset(subject,0);
                probe.Advance(sight,.15f);
                Check(probe.Subject==subject,"parent "+definition.Kind);
                for(int tick=0;tick<32;tick++)
                {
                    Offset(subject,1.22f*Mathf.Sin(tick*.45f));
                    probe.Advance(sight,.1f);
                    Check(probe.Subject==subject && probe.Loss==0,"follow "+definition.Kind);
                }
                Check(probe.Progress==1 && e.Surveyed(pop).Contains(definition),"record "+definition.Kind);
                int entries=e.State.Observations.Count;
                probe.Reset();probe.Advance(sight,4);
                Check(entries==e.State.Observations.Count,"duplicate "+definition.Kind);
                subject.transform.position=restore;Physics.SyncTransforms();
            }
            probe.Reset();
            var controller=v.Body.Weapons;
            for(int slot=0;slot<3;slot++)
            {
                Check(controller.Carry(slot,(slot+1)%3),"carry");
                var current=controller.Current;
                current.Advance(300);
                int rounds=current.Loaded,reserve=current.Reserve;
                e.ToggleScanner();e.EquipmentStep(.6f);
                controller.SendMessage("LateUpdate");e.SendMessage("LateUpdate");
                var view=player.View.transform;
                Check(e.ScannerReady && view.Find("Scanner mount").gameObject.activeSelf &&
                    view.Find("WeaponMount").GetComponentsInChildren<Renderer>().Length==0,"scanner alone "+slot);
                e.ToggleScanner();e.EquipmentStep(.6f);
                controller.SendMessage("LateUpdate");e.SendMessage("LateUpdate");
                Check(!e.Scanning && !view.Find("Scanner mount").gameObject.activeSelf &&
                    view.Find("WeaponMount").GetComponentsInChildren<Renderer>().Length>0 &&
                    current==controller.Current && current.Loaded==rounds && current.Reserve==reserve,"restore "+slot);
            }
            Check(controller.Carry(0,1),"reset pair");
            Debug.Log("Thirteen moving subjects, repeat record and three scanner handoffs passed");
            var lurk=Get(Species.CeilingLurker);
            Check(Physics.Raycast(lurk.Home,Vector3.up,1.1f,CreatureMotor.Solid) && CreatureMotor.Fit(lurk.D,lurk.Home,out _),"roof");
            var start=sk.At;var landing=lurk.Home;landing.y=lurk.Motor.Room.Center.y;
            Check(CreatureMotor.Fit(sk.D,landing,out landing),"clear drop");
            sk.transform.position=landing;
            lurk.Mind.Visible=sk.Life;lurk.Mind.Known=landing;lurk.Mind.Relation=Relation.Prey;
            float beforeDrop=sk.Life.Current;
            for(int i=0;i<10;i++)lurk.Canopy.Tick(.05f);
            Check(lurk.Mind.Current==Act.Warn && sk.Life.Current==beforeDrop && lurk.At==lurk.Home,"telegraph");
            for(int i=0;i<46;i++)lurk.Canopy.Tick(.05f);
            Check(sk.Life.Current<beforeDrop,"drop strike");
            lurk.Mind.Visible=null;
            for(int i=0;i<120;i++)lurk.Canopy.Tick(.05f);
            Check(lurk.Home==lurk.At,"return to perch");
            sk.Life.Restore();sk.transform.position=start;
            var bloom=Get(Species.MimicBloom);
            bloom.Mind.Current=Act.Rest;bloom.Mind.Visible=sk.Life;bloom.Mind.Relation=Relation.Intruder;
            var hp=sk.Life.Current;bloom.Strike.Tick(bloom,1);
            Check(hp==sk.Life.Current && !bloom.Strike.Locked,"dormant");
            var hound=Get(Species.RiftHound);
            var mate=pop.All.FirstOrDefault(a=>a!=hound && a.Region==hound.Region && a.D==hound.D && !a.Life.Dead);
            if(!mate)
            {
                Check(pop.Spawn(Species.RiftHound,hound.Region),"pack");
                mate=pop.All.Last();
            }
            Portrait(hound,"HuntingGroup");
            mate.transform.position=hound.At+Vector3.right*1.2f;
            mate.Mind.Visible=sk.Life;mate.Mind.Relation=Relation.Prey;mate.Mind.LastSeen=1;mate.Mind.Known=sk.At;
            hound.Mind.Visible=null;
            HuntCircle.Assess(hound);
            Check(hound.Allies>0 && !hound.Mind.Visible && hound.Mind.Sound==sk.At,"local report");
            mate.transform.position=hound.At+Vector3.right*100;
            mate.Mind.Known=Vector3.one*999;HuntCircle.Assess(hound);
            Check(hound.Mind.Sound!=mate.Mind.Known,"remote");
            var pale=Get(Species.PaleWanderer);
            pale.NextMove=0;eco.Migration=true;
            if(!w.Graph.Links.Any(l=>!l.Closed && (l.A==pale.Region || l.B==pale.Region)))
            {
                Check(!w.Graph.Links.Any(l=>eco.TryRoute(pale,l)),"sealed migration");
                Check(pop.Spawn(Species.PaleWanderer,1),"open habitat");
                pale=pop.All.Last();pale.NextMove=0;
            }
            Check(w.Graph.Links.Any(l=>eco.TryRoute(pale,l)) && pale.Destination>0,"migration");
            var shell=Get(Species.Carapace);
            var zones=shell.GetComponentsInChildren<CreatureHitZone>();
            CreatureHitZone Part(Organ r)=>zones.First(z=>z.Region==r);
            Check(Part(Organ.Plate).Apply(new DamageInfo(0,DamageType.Kinetic)).Rejected && shell.Wounds.Wear==0,"rejected hit");
            foreach(var part in new[]{Organ.Support,Organ.Sensor,Organ.Plate})
            {
                var z=Part(part);hp=shell.Life.Current;
                var result=z.Apply(new DamageInfo(3,DamageType.Environmental));
                Check(Mathf.Abs(hp-shell.Life.Current-result.Applied)<.001f && Mathf.Abs(result.Applied-3*shell.D.Multiplier(part))<.001f,"one hit "+part);
            }
            var injury=shell.Wounds;
            Check(injury.Blind>0 && injury.Limp>0 && injury.Valid && mate.Wounds.Limp==0,"injury");
            for(int i=0;i<14 && injury.Wear<1;i++)Part(Organ.Plate).Apply(new DamageInfo(9,DamageType.Kinetic));
            Check(injury.Valid && injury.Wear==1 && !shell.Life.Dead,"break");
            injury.Recover(120);Check(injury.Limp==0 && injury.Blind==0 && injury.Wear==1,"recovery");
            var gun=v.Body.Weapons.Loadout[1];
            var eye=Part(Organ.Sensor).GetComponent<Collider>().bounds.center+shell.transform.forward*3;
            for(int i=0;i<3;i++)
            {
                hp=shell.Life.Current;
                Check(WeaponHitResolver.Trace(player.gameObject,gun,eye,eye,-shell.transform.forward,out var hit)
                    && hit.Collider.GetComponentInParent<Creature>()==shell && Mathf.Abs(hp-shell.Life.Current-hit.Result.Applied)<.001f,"pellet");
            }
            var worm=Get(Species.Bloodweaver);
            sk.Motor.Room=worm.Motor.Room;sk.Region=worm.Region;sk.transform.position=worm.At;
            int deaths=eco.Data.Deaths;
            for(int i=0;i<2;i++)sk.Life.Apply(new DamageInfo(999,DamageType.Environmental));
            Check(eco.Data.Deaths==deaths+1 && sk.Mind.Current==Act.Dead && sk.GetComponentsInChildren<Collider>().All(x=>!x.enabled),"death");
            var food=pop.Foods.Single(x=>x.Body==sk);
            var carcassPos=food.Point;
            food.Point=origin+Vector3.forward*3;
            probe.Advance(sight,3);
            Check(probe.Progress==1 && probe.Label.Contains("remains"),"remains");
            food.Point=carcassPos;probe.Reset();
            float before=food.Amount,ate=worm.Eaten;
            for(int i=0;i<6;i++){worm.Mind.Hunger=1;eco.Feed(worm,food,20);}
            Check(before>0 && food.Exhausted && Mathf.Abs(worm.Eaten-ate-before)<.001f,"finite carrion");
            foreach(var d in pop.Definitions.Where(d=>(int)d.Kind>=9))
            {
                var actor=Get(d.Kind);
                Check(EcologicalEncounterDirector.Habitat(d.Kind,actor.Motor.Room),"depth "+d.name);
                if(d.Kind==Species.BroodSentinel)Check(pop.Foods.Any(f=>f.Point==actor.Home),"nursery");
                var parts=actor.GetComponentsInChildren<CreatureHitZone>();
                foreach(var region in new[]{Organ.Sensor,Organ.Support,Organ.Plate})
                    parts.First(x=>x.Region==region).Apply(new DamageInfo(4,DamageType.Kinetic));
                Check(actor.Wounds.Blind>0 && actor.Wounds.Limp>0 && actor.Wounds.Wear>0,"injury "+d.name);
                int count=eco.Data.Deaths;
                for(int j=0;j<2;j++)actor.Life.Apply(new DamageInfo(999,DamageType.Environmental));
                Check(eco.Data.Deaths==count+1 && pop.Foods.Count(f=>f.Body==actor)==1,"death "+d.name);
            }
        }
        private static void Portrait(Pestilentia.Ecology.Creature a,string label)
        {
            var cam=new GameObject("Study").AddComponent<Camera>();cam.enabled=false;
            cam.cullingMask=1<<30;cam.clearFlags=CameraClearFlags.SolidColor;cam.backgroundColor=new Color(.08f,.115f,.105f);
            var model=Object.Instantiate(a.transform.GetChild(0).gameObject);
            model.transform.SetPositionAndRotation(new Vector3(0,250,0),Quaternion.identity);
            var originals=a.transform.GetChild(0).GetComponentsInChildren<Renderer>();
            int index=0;var tint=new MaterialPropertyBlock();
            foreach(var part in model.GetComponentsInChildren<Renderer>()){originals[index++].GetPropertyBlock(tint);part.SetPropertyBlock(tint);}
            var bounds=new Bounds(model.transform.position,Vector3.zero);
            foreach(var r in model.GetComponentsInChildren<Renderer>()){r.gameObject.layer=30;bounds.Encapsulate(r.bounds);}
            if(label=="HuntingGroup")
            {
                int j=0;
                foreach(var other in a.Colony.All.Where(x=>x.D==a.D && x!=a).Take(2))
                {
                    var clone=Object.Instantiate(other.transform.GetChild(0).gameObject,model.transform);
                    clone.transform.SetPositionAndRotation(model.transform.position+new Vector3((j++==0?-1:1)*1.49f,0,j==1?.56f:-.94f),Quaternion.Euler(0,j==1?53:-25,0));
                    foreach(var r in clone.GetComponentsInChildren<Renderer>()){r.gameObject.layer=30;bounds.Encapsulate(r.bounds);}
                }
            }
            cam.orthographic=true;cam.orthographicSize=bounds.extents.magnitude*(a.D.Kind==Species.PaleWanderer?1.13f:.91f);
            cam.transform.position=bounds.center+(label=="HuntingGroup"?new Vector3(.72f,1,3.4f):new Vector3(2,1,2.7f));cam.transform.LookAt(bounds.center);
            var rt=cam.targetTexture=new RenderTexture(480,360,24);var prior=RenderTexture.active;cam.Render();RenderTexture.active=rt;
            var image=new Texture2D(480,360,TextureFormat.RGB24,false);
            image.ReadPixels(new Rect(0,0,480,360),0,0);
            System.IO.Directory.CreateDirectory("Portraits");
            System.IO.File.WriteAllBytes("Portraits/"+label+".png",image.EncodeToPNG());
            RenderTexture.active=prior;cam.targetTexture=null;Object.Destroy(image);Object.Destroy(rt);Object.Destroy(cam.gameObject);model.SetActive(false);Object.Destroy(model);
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
                                                seed=7843;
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
                    Inspect(v);Debug.Log("Residents passed");Finish(0);
                }
                catch(System.Exception e){Debug.LogException(e);Finish(1);}
            }
            EditorApplication.update+=Tick;
            EditorApplication.EnterPlaymode();
        }
    }
}
