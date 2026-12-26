using UnityEngine;
using System.Collections.Generic;
using Pestilentia.Survival;
using Pestilentia.Weapons;
using Pestilentia.Player;
using Pestilentia.Procedural;

namespace Pestilentia.Ecology
{
    public sealed class Population
    {
        public readonly WorldGenerationCoordinator World;
        public readonly Ecosystem Eco;
        public IReadOnlyList<CreatureDefinition> Definitions=>_species;
        public readonly List<Creature> All=new();
        public readonly List<Meal> Foods=new();
        internal readonly Dictionary<(int,int),(Mesh mesh,Material[] materials)> Parts=new();
        internal readonly List<Mesh> Meshes=new();
        public readonly Health Human;
        public readonly PlayerSurvivalProfile Exposure;
        public readonly bool Sandbox;
        public bool Lab=>Sandbox && World.Seed==7843 && World.ProfileIndex==1;
        public bool Perception=true,Combat=true;
        public float Milliseconds;
        public readonly CreatureInspector Inspector;
        private readonly PlayerWeaponController _gun;
        private readonly Transform _root;
        private int _serial;
        internal Creature Recreate(Campaign.Resident x)
        {
            var d=System.Array.Find(_species,y=>y.Kind==x.Kind);
            var go=new GameObject(d.Title+" #"+x.Id){layer=10};
            go.transform.SetParent(_root,false);
            go.transform.SetPositionAndRotation(x.At,Quaternion.Euler(0,x.Yaw,0));
            var a=go.AddComponent<Creature>();
            a.Init(this,d,World.Graph.Nodes[x.Room],x.Id);
            a.Region=x.Region;a.Home=x.Home;a.Age=x.Age;a.Fasting=x.Fasting;a.TerritorySince=x.Since;
            a.NextBirth=x.Breed;a.NextMove=x.Move;a.Diet=Eco.Profile.For(x.Kind);
            a.Mind.Hunger=x.Hunger;a.Mind.Fear=x.Fear;a.Mind.Fatigue=x.Fatigue;a.Mind.Anger=x.Anger;
            a.Life.RestoreSnapshot(x.HP);a.Life.Exposure.RestoreSnapshot(x.Exposure);
            if(x.HP<=0)
            {
                a.Mind.Current=Act.Dead;go.GetComponent<Collider>().enabled=false;
                a.DeathTime=x.Death;a.Bound=x.Bound;
            }
            _serial=Mathf.Max(_serial,x.Id);
            All.Add(a);return a;
        }
        private readonly CreatureDefinition[] _species;
        public Population(WorldGenerationCoordinator world)
        {
            World=world;
            if(Debug.isDebugBuild) Inspector=new CreatureInspector(this);
            Sandbox=world.gameObject.scene.name is "Ecology_Sandbox" or "Evolution_Lab";
            var user=world.Player.GetComponent<PlayerSurvival>();
            Human=user.Vitals;Exposure=user.Profile;_gun=user.Weapons;
            _root=new GameObject("Residents").transform;
            _root.SetParent(world.Root.transform,false);
            _species=Resources.LoadAll<CreatureDefinition>("Fauna");
            System.Array.Sort(_species,(x,y)=>x.Kind.CompareTo(y.Kind));
            Eco=new Ecosystem(this);
            Seed();
            user.Biology.Science.Seed(this,_root);
            Eco.Begin();
            world.Player.Motor.Changed+=Step;
            _gun.Fired+=Shot;_gun.Impacted+=Impact;
        }
        public void Dispose()
        {
            Eco.Dispose();
            if(World.Player && World.Player.Motor) World.Player.Motor.Changed-=Step;
            if(_gun){_gun.Fired-=Shot;_gun.Impacted-=Impact;}
            foreach(var mesh in Meshes) Object.Destroy(mesh);
            Parts.Clear();Meshes.Clear();All.Clear();Foods.Clear();
        }
        private void Step(MovementSample s)
        {
            if(Eco.Observer) return;
            if(s.Kind==MovementEvent.Footstep || s.Kind==MovementEvent.Landed)
                Noise(s.Position,World.Player.Biology.Noise*(s.Kind==MovementEvent.Landed?Mathf.Clamp(s.Impact*.08f,.22f,1):s.State==MovementState.Sprinting?.78f:s.State==MovementState.Crouching?.1f:.35f));
        }
        private void Shot(Vector3 p,string id,double t,float noise)
        {
            if(Eco.Observer) return;
            Noise(p,noise*1.55f);
            Eco.Disturb(World.Regions.Current?.Id??0,.43f*noise,"gunfire",p,true);
        }
        private void Impact(HitInfo hit){if(!Eco.Observer) Noise(hit.Position,.43f);}
        public void Noise(Vector3 at,float intensity,Creature source=null)
        {
            if(!Perception) return;
            foreach(var a in All)
            {
                if(source && source.D==a.D && intensity<.5f) continue;
                if(a==source || a.Paused || a.Life.Dead) continue;
                float strength=intensity-Vector3.Distance(a.Eye,at)/a.D.Hearing;
                if(strength>0) a.Alarm(at,strength*(CreatureSenses.Clear(a.Eye,at)?.98f:.54f));
            }
        }
        public bool Blocked(Creature a,Vector3 p)
        {
            var human=World.Player.transform.position;
            if(!World.Player.Flying && Vector3.Distance(p,human)<a.D.Radius+.34f &&
                Vector3.Distance(p,human)<Vector3.Distance(a.At,human)) return true;
            foreach(var other in All)
                {
                if(a==other || other.Life.Dead) continue;
                var position=other.At;
                float gap=a.D.Radius+other.D.Radius;
                float distance=(position-p).sqrMagnitude;
                if(distance<gap*gap && distance<(position-a.At).sqrMagnitude) return true;
            }
            foreach(var s in a.Motor.Room.Sites)
                if(s.Kind==SiteKind.Hazard && Vector3.Distance(s.At,p)<1.9f+a.D.Radius &&
                    Vector3.Distance(s.At,p)<Vector3.Distance(s.At,a.At)) return true;
            return false;
        }
        public void Remove(Creature a)
        {
            if(!All.Remove(a)) return;
            foreach(var x in All) if(x.Mind.Visible==a.Life) x.Mind.Visible=null;
            Eco.Removed(a);
            a.Life.enabled=false;
            a.gameObject.SetActive(false);
            Object.Destroy(a.gameObject);
        }
        private void LabCover()
        {
            var forms=new StoneMesh();
            foreach(int id in new[]{1,3,7,6})
            {
                var n=World.Graph.Nodes[id];
                for(int i=0;i<4;i++)
                {
                    var p=n.Center+new Vector3(i<2?-3.2f:3.2f,0,i%2==0?-3.2f:3.2f);
                    if(n.Sites.Exists(s=>Vector3.Distance(s.At,p)<s.Radius+1.5f) ||
                        n.Anchors.Exists(a=>Vector3.Distance(a.At,p)<a.Radius+1.65f)) continue;
                    var top=p+Vector3.up*(id==7?3.6f:id==1?1.1f:2.45f);
                    forms.Form(p-Vector3.up*.1f,top,.95f,.56f,StoneMesh.Stone,7);
                    forms.Form(top,top+Vector3.up*.57f,.59f,.16f,StoneMesh.Crust,7);
                    HollowForms.Veil(forms,top+Vector3.up*.48f,Vector3.up,.84f,1);
                }
            }
            if(World.gameObject.scene.name=="Evolution_Lab")
            {
                var center=World.Graph.Nodes[2].Center;
                // Keep both center axes open for ordinary traversal.
                foreach(int side in new[]{-1,1})
                {
                    var offset=center+new Vector3(side*2.75f,0,2.65f);
                    float h=side<0?1.21f:2.6f;
                    forms.Box(offset+Vector3.up*h*.5f,new Vector3(1.35f,h,.38f),StoneMesh.Metal);
                    forms.Box(offset+Vector3.up*h,new Vector3(1.4f,.06f,.4f),StoneMesh.Signal);
                }
            }
            forms.Bake(_root,"Mineral blinds",World.Profiles[World.ProfileIndex].Biome,true,Meshes);
            Physics.SyncTransforms();
        }
        private void Seed()
        {
            if(Lab) LabCover();
            void Fan(int id,Vector3 point,FoodKind kind,float size,int variant)
            {
                var f=Eco.Source(id,point,kind,kind==FoodKind.Crown?1.65f:1);
                var mesh=new StoneMesh();
                HollowForms.Veil(mesh,Vector3.zero,Vector3.up,size,variant);
                f.Visual=mesh.Bake(_root,"Colony "+f.Id,World.Profiles[World.ProfileIndex].Biome,false,Meshes).transform;
                f.Visual.position=point;
            }
            foreach(var n in World.Graph.Nodes)
            foreach(var anchor in n.Anchors)
            {
                if(n.Id==0 || anchor.Kind==Habitat.Crossing) continue;
                var p=anchor.At;
                Fan(n.Id,p,FoodKind.Veil,.7f,2);
                foreach(var s in n.Sites)
                {
                    if(s.Kind!=SiteKind.Growth && s.Kind!=SiteKind.Crown && s.Kind!=SiteKind.Rock) continue;
                    var q=Vector3.MoveTowards(s.At,n.Center,s.Radius+.82f);
                    if(!CreatureSenses.Clear(p+Vector3.up*.4f,q+Vector3.up*.4f)) continue;
                    Fan(n.Id,q,s.Kind==SiteKind.Crown?FoodKind.Crown:FoodKind.Veil,.6f,1);break;
                }
                var elevated=p+Vector3.up*1.85f;
                var fruit=Eco.Source(n.Id,elevated,FoodKind.Elevated,1);
                var tendril=new StoneMesh();
                tendril.Segment(p,elevated,.032f,.014f,StoneMesh.Fibre);
                tendril.Segment(elevated-Vector3.up*.18f,elevated,.11f,.04f,StoneMesh.Pollen);
                tendril.Segment(elevated,elevated+Vector3.up*.04f,.048f,.018f,StoneMesh.Glow);
                tendril.Bake(_root,"High colony",World.Profiles[World.ProfileIndex].Biome,false,Meshes);
            }
            if(Eco.Lab)
            {
                for(int i=0;i<3;i++){Spawn(Species.Skitter,1);Spawn(Species.Skitter,6);}
                Spawn(Species.VeilDrifter,1);Spawn(Species.Hollowstalker,6);
                Spawn(Species.Carapace,5);Spawn(Species.Carapace,5);
                Spawn(Species.Skitter,4);Spawn(Species.Skitter,4);
                Spawn(Species.Skitter,7);Spawn(Species.VeilDrifter,7);
                return;
            }
            if(Lab)
            {
                Spawn(Species.Skitter,1);Spawn(Species.Skitter,1);
                Spawn(Species.Hollowstalker,3);
                Spawn(Species.Carapace,5);
                Spawn(Species.VeilDrifter,7);Spawn(Species.VeilDrifter,7);
                foreach(var species in _species) Spawn(species.Kind,6);
                if(World.gameObject.scene.name=="Evolution_Lab")
                {
                    Spawn(Species.Skitter,4);
                    Fan(4,World.Graph.Nodes[4].Center+Vector3.right*.8f,FoodKind.Veil,.8f,2);
                }
                return;
            }
            foreach(var d in _species)
            {
                int count=Eco.Profile.For(d.Kind).Initial;
                for(int i=0;i<count;i++) if(!Spawn(d.Kind)) break;
            }
            Debug.Log("Residents "+string.Join(", ",All.ConvertAll(a=>a.name+"@"+a.Motor.Room.Id)));
        }
        public bool Spawn(Species kind,int room=-1,bool birth=false)
        {
            var d=System.Array.Find(_species,x=>x.Kind==kind);
            if(!d || All.FindAll(a=>!a.Life.Dead).Count>=Eco.Profile.Limit || All.Count>=Eco.Profile.Limit+Eco.Profile.CorpseLimit) return false;
            var g=World.Graph;
            var r=g.Random(102,_serial+1);
            int first=r.Pick(g.Nodes.Count);
            for(int pass=0;pass<2;pass++)
            for(int j=0;j<g.Nodes.Count;j++)
            {
                var n=g.Nodes[(first+j)%g.Nodes.Count];
                if(n.Id==0 || room>=0 && n.Id!=room || !System.Array.Exists(d.Habitats,x=>x==World.Environment.Zone(n).Cover)) continue;
                if(pass==0 && All.Exists(x=>x.Motor.Room==n && x.D==d)) continue;
                foreach(var anchor in n.Anchors)
                {
                    if(anchor.Kind==Habitat.Crossing) continue;
                    for(int k=0;k<24;k++)
                    {
                        var pos=anchor.At+Quaternion.Euler(0,r.Range(0,360),0)*Vector3.forward*r.Range(1.15f,3.65f)+Vector3.up*d.Altitude;
                        var v=pos-n.Center;
                        if(Mathf.Min(Mathf.Abs(v.x),Mathf.Abs(v.z))<1.35f+d.Radius ||
                            Mathf.Abs(v.x)>n.X*.7f || Mathf.Abs(v.z)>n.Z*.7f ||
                            n.Sites.Exists(s=>Vector3.Distance(pos,s.At)<s.Radius+d.Radius+.63f) ||
                            All.Exists(x=>Vector3.Distance(pos,x.At)<x.D.Radius+d.Radius+.52f) ||
                            !CreatureMotor.Fit(d,pos,out var at) || !CreatureSenses.Clear(at+Vector3.up*.22f,anchor.At+Vector3.up*(.22f+d.Altitude))) continue;
                        var go=new GameObject(d.Title+" #"+(++_serial)){layer=10};
                        go.transform.SetParent(_root,false);
                        go.transform.SetPositionAndRotation(at,Quaternion.LookRotation(anchor.At+Vector3.up*d.Altitude-at));
                        var a=go.AddComponent<Creature>();
                        a.Init(this,d,n,_serial); All.Add(a); Eco.Register(a,birth);
                        return true;
                    }
                }
            }
            return false;
        }
        public void Tick()
        {
            if(Time.deltaTime<=0) return;
            double start=Time.realtimeSinceStartupAsDouble;
            Eco.Update(Time.deltaTime);
            Milliseconds=Mathf.Lerp(Milliseconds,(float)((Time.realtimeSinceStartupAsDouble-start)*1000),.04f);
        }
    }
}
