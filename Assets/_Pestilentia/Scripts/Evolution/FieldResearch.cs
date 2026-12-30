using UnityEngine;
using System.Collections.Generic;
using Pestilentia.Survival;
using Pestilentia.Ecology;
using Pestilentia.Procedural;

namespace Pestilentia.Evolution
{
    public sealed class Fragment : IInteractable
    {
        public BiologicalSample Sample;
        public Transform Model;
        public int Room;
        public string Prompt(PlayerSurvival user)=>Model && Model.gameObject.activeSelf && user.Available &&
            user.Biology.State.Stock[(int)Sample.Id]<Sample.Limit?"[E]  Recover "+Sample.Title:null;
        public bool Use(PlayerSurvival user)
        {
            var eco=user.Ecology;
            if(Prompt(user)==null || eco==null || eco.Clock.Paused || !user.Biology.Store(Sample.Id,1)) return false;
            Model.gameObject.SetActive(false);
            eco.Data.Samples++;
            eco.Disturb(Room,.01f,"shed fragment",Model.position,true);
            user.Notify(Sample.Title+" recovered");
            return true;
        }
    }

    public sealed class FieldResearch
    {
        public readonly List<Fragment> Finds=new();
        private readonly PlayerEvolution _owner;
        private EvolutionProfile Profile=>_owner.Profile;
        public FieldResearch(PlayerEvolution owner)=>_owner=owner;
        private object _focus;
        private Act _recorded;
        private readonly List<Site> _formations=new();
        private readonly List<object> _keys=new();
        public float Progress {get;private set;}
        public string Label {get;private set;}
        public void Reset(){_focus=null;Progress=0;Label=null;Details=null;Loss=Confidence=0;Status="Seeking";}
        public void Seed(Population pop,Transform root)
        {
            Reset();Finds.Clear();_formations.Clear();_keys.Clear();
            foreach(var room in pop.World.Graph.Nodes)
            foreach(var site in room.Sites)
                if(site.Kind==SiteKind.Crown || site.Kind==SiteKind.Spire)
                {
                    _formations.Add(site);
                    _keys.Add(new object());
                }
            void Drop(Tissue id,Vector3 at,int room)
            {
                if(!Physics.Raycast(at+Vector3.up*.7f,Vector3.down,out var hit,4,CreatureMotor.Solid,QueryTriggerInteraction.Ignore)) return;
                var d=Profile.Samples[(int)id];
                var mesh=new StoneMesh();
                for(int i=-1;i<=1;i++)
                {
                    var v=new Vector3(.12f*i,.27f-.05f*Mathf.Abs(i),.04f*i);
                    mesh.Segment(Vector3.zero,v,.075f,.025f,d.Surface,5,.52f);
                    mesh.Segment(v*.82f,v,.035f,.017f,StoneMesh.Glow,5);
                }
                var model=mesh.Bake(root,"Cast / "+id,Profile.Palette,false,pop.Meshes).transform;
                model.position=hit.point;
                Finds.Add(new Fragment{Model=model,Room=room,Sample=d});
            }
            foreach(var a in pop.All) Drop(Profile.Species[(int)a.D.Kind],a.At,a.Region);
            var rooms=new HashSet<int>();
            foreach(var f in pop.Foods)
                if(f.Kind==FoodKind.Veil && rooms.Add(f.Room))
                    Drop(f.Room%2==0?Tissue.Vessel:Tissue.Marrow,f.Point+Vector3.right*.77f,f.Room);
            if(Campaign.Departure.Story?.Variant>0)
            {
                // Lost populations must not remove the last pre-integration research path.
                foreach(var t in new[]{Tissue.Shell,Tissue.Muscle,Tissue.Filament,Tissue.Membrane,Tissue.Marrow})
                {
                    if(Finds.Exists(x=>x.Sample.Id==t && x.Room<8))continue;
                    int id=1+(int)t%6;
                    Drop(t,pop.World.Graph.Nodes[id].Center+new Vector3(-1.2f,0,-1.2f),id);
                }
            }
        }
        public IInteractable Find(Ecosystem eco,Ray ray,float range)
        {
            if(eco==null) return null;
            if(_owner.State.Has(Trait.Signature))
                foreach(var f in eco.Pop.Foods)
                    if(f.Kind==FoodKind.Elevated && _owner.CanEat(f) && Vector3.Distance(ray.origin,f.Point)<=range &&
                       Vector3.Dot(ray.direction,(f.Point-ray.origin).normalized)>.97f && CreatureSenses.Clear(ray.origin,f.Point)) return f;
            var food=eco.Inspect(ray,range);
            IInteractable result=food;
            if(food!=null) range=Vector3.Distance(ray.origin,food.Point+Vector3.up*.17f);
            foreach(var f in Finds)
            {
                if(!f.Model || !f.Model.gameObject.activeSelf) continue;
                var p=f.Model.position+Vector3.up*.15f;
                float d=Vector3.Dot(p-ray.origin,ray.direction);
                if(d<=0 || d>range || Vector3.Distance(p,ray.origin)>range || (ray.GetPoint(d)-p).sqrMagnitude>.081f || !CreatureSenses.Clear(ray.origin,p)) continue;
                result=f;range=d;
            }
            return result;
        }
        public string Status {get;private set;}="Seeking";
        public string Details {get;private set;}
        public float Confidence {get;private set;}
        public float Loss {get;private set;}
        public Vector3 Point {get;private set;}
        public Creature Subject=>_focus as Creature;
        private float _notesAt;
        private readonly RaycastHit[] _traces=new RaycastHit[24];
        private bool Visible(Creature a,Vector3 from,Vector3 p)
        {
            var delta=p-from;
            if(!Physics.Raycast(from,delta,out var hit,delta.magnitude,CreatureMotor.Solid | (1<<10),QueryTriggerInteraction.Ignore))return true;
            return hit.collider.GetComponentInParent<Creature>()==a;
        }
        private void Lose(float dt)
        {
            if(_focus==null)return;
            if(_focus is Creature c && (!c || c.Life.Dead) || _focus is Meal m && m.Exhausted ||
                _focus is Fragment x && (!x.Model || !x.Model.gameObject.activeSelf)){Reset();return;}
            float old=Loss;
            Loss+=dt;Confidence=0;
            Status=Loss<=Profile.GraceSeconds?"Signal lost":"Decaying";
            Details=null;
            Progress=Mathf.Max(0,Progress-Mathf.Max(0,Loss-Mathf.Max(old,Profile.GraceSeconds))/Mathf.Max(.01f,Profile.DecaySeconds));
            if(Progress<=0 && Loss>Profile.GraceSeconds)Reset();
        }
        public void Advance(Ray ray,float dt)
        {
            var eco=_owner.User.Ecology;
            if(eco==null){Reset();return;}
            if(eco.Clock.Paused || dt<=0)return;
            var state=_owner.State;
            float range=Profile.Range;
            int mask=CreatureMotor.Solid | (1<<10);
            bool struck=Physics.Raycast(ray,out var hit,range,mask,QueryTriggerInteraction.Ignore);
            var direct=struck?hit.collider.GetComponentInParent<Creature>():null;
            float limit=struck?hit.distance:range;
            object target=Find(eco,ray,limit+.001f);
            // A high colony can be studied before acquiring the ability to feed on it.
            float closest=limit;
            if(target is Meal found)closest=Vector3.Distance(found.Point,ray.origin);
            else if(target is Fragment fragment)closest=Vector3.Distance(fragment.Model.position,ray.origin);
            foreach(var f in eco.Pop.Foods)
            {
                if(f.Kind!=FoodKind.Elevated || f.Exhausted)continue;
                var v=f.Point-ray.origin;
                float along=Vector3.Dot(v,ray.direction);
                if(along<=0 || v.sqrMagnitude>closest*closest || (v-ray.direction*along).sqrMagnitude>.135f ||
                    !CreatureSenses.Clear(ray.origin,f.Point))continue;
                target=f;closest=v.magnitude;
            }
            Vector3 point=target is Meal meal?meal.Point+Vector3.up*.17f:
                target is Fragment cast?cast.Model.position+Vector3.up*.15f:default;
            if(struck && hit.collider.TryGetComponent<Campaign.Waystation>(out var station) &&
               station.Id is "assay" or "nexus")
            {
                target=station;point=hit.point;
            }
            float best=target is Campaign.Waystation?float.PositiveInfinity:target==null?float.NegativeInfinity:.91f;
            float acquire=Mathf.Cos(Profile.AcquireDegrees*Mathf.Deg2Rad);
            float retain=Mathf.Cos(Mathf.Max(Profile.AcquireDegrees,Profile.RetainDegrees)*Mathf.Deg2Rad);
            foreach(var a in eco.Pop.All)
            {
                if(!a || a.Life.Dead || !a.isActiveAndEnabled)continue;
                bool current=a==Subject;
                var aim=direct==a?hit.point:a.Eye;
                var offset=aim-ray.origin;
                float distance=offset.magnitude;
                if(distance>range || distance<.001f)continue;
                float dot=Vector3.Dot(ray.direction,offset)/distance;
                if(dot<(current?retain:acquire))continue;
                float score=1-(1-dot)/Mathf.Max(.001f,1-retain)-.19f*distance/range+
                    (direct==a?.25f:0)+(current?Profile.SwitchMargin:0);
                if(!state.Examined[(int)Profile.Species[(int)a.D.Kind]])score+=.045f;
                if(score<=best || direct!=a && !Visible(a,ray.origin,aim))continue;
                best=score;target=a;point=aim;
            }
            if(target==null)
            {
                int count=Physics.RaycastNonAlloc(ray,_traces,limit,LayerMask.GetMask("Trigger"),QueryTriggerInteraction.Collide);
                for(int i=0;i<count;i++)
                {
                    var trace=_traces[i];
                    if(trace.distance>limit || !trace.collider.TryGetComponent<EnvironmentalHazard>(out var hazard))continue;
                    target=hazard;point=trace.point;limit=trace.distance;
                }
                if(target==null && struck && !direct)
                {
                    for(int i=0;i<_formations.Count;i++)
                    {
                        var site=_formations[i];var delta=hit.point-site.At;
                        if(delta.y>.18f && delta.y<12 && delta.x*delta.x+delta.z*delta.z<site.Radius*site.Radius)
                        {target=_keys[i];point=hit.point;break;}
                    }
                }
            }
            if(target==null){Lose(dt);return;}
            var c=target as Creature;
            if(_focus!=target)
            {
                Reset();_focus=target;
                Label=c?(c.D.Kind==Species.MimicBloom && c.Displaying?"Reactive tissue":"Living signal"):
                    target is EnvironmentalHazard?"Exposure source":"Organic trace";
                _owner.Signal("Scan");_notesAt=0;
            }
            Point=point;Loss=0;
            Confidence=Mathf.Clamp01((Vector3.Dot(ray.direction,(point-ray.origin).normalized)-retain)/Mathf.Max(.001f,1-retain));
            if(target is Campaign.Waystation contact)
            {
                Label=contact.Id=="assay"?"Vascular contact":"Convergence fan";
                Progress=Mathf.Min(1,Progress+dt/2);
                Status=Progress<1?"Sampling":"Recorded";
                if(Progress>=1)
                {
                    Details="Synchronous tissue    /    rhythm isolated";
                    _owner.Pilot.CampaignRun?.RecordScan(point,Label,contact.Id);
                }
                return;
            }
            if(target is EnvironmentalHazard h)
            {
                Progress=Mathf.Min(1,Progress+dt);
                Status=Progress>=1?"Surveyed":"Analyzing";
                if(Progress>=1 && Details==null){Label=h.Category+"   /   "+h.Type;Details=$"Damage {h.Damage:0.#}    Exposure {h.Exposure:0.#}    Keep clear";_owner.Pilot.CampaignRun?.RecordScan(point,Label,null);}
                return;
            }
            var t=c?Profile.Species[(int)c.D.Kind]:target is Fragment piece?piece.Sample.Id:target is Meal resource?_owner.TypeOf(resource):Tissue.Vessel;
            if(Progress>=1 && c && _recorded!=c.Mind.Current && !state.Observations.Contains(c.D.Title+" / "+c.Mind.Current))
            {Progress=0;Details=null;}
            bool acquiring=Progress<1;
            float duration=c?((int)c.D.Kind<Profile.SurveySeconds.Length?Profile.SurveySeconds[(int)c.D.Kind]:Profile.LivingSeconds):Profile.FormationSeconds;
            Progress=Mathf.Clamp01(Progress+dt/Mathf.Max(.1f,duration));
            Status=Progress>=1?"Recorded":Progress<.09f?"Acquiring":"Tracking";
            if(Progress<1)return;
            if(acquiring)
            {
                bool novel=!state.Examined[(int)t];
                state.Examined[(int)t]=true;
                Label=c?c.D.Title:Profile.Samples[(int)t].Title;
                if(c)
                {
                    _recorded=c.Mind.Current;
                    string note=Label+" / "+_recorded;
                    novel=!state.Observations.Contains(note);
                    if(novel)state.Observations.Add(note);
                }
                else if(target is Meal body)Label+=body.Remains?" / remains":" / "+body.Kind;
                else if(target is not Fragment)Label+=" / Crownspire";
                _owner.Pilot.CampaignRun?.RecordScan(point,c?Label+" / "+_recorded:Label,null,target is Meal);
                if(novel){_owner.Signal("Discovery");_owner.User.Notify(Label+"    [B] Analysis");}
            }
            if(acquiring || Time.unscaledTime>=_notesAt)
            {
                _notesAt=Time.unscaledTime+.2f;
                if(c)
                {
                    string part=state.Analyzed[(int)t] && direct==c && hit.collider.TryGetComponent<CreatureHitZone>(out var z)?" / "+z.Region:"";
                    string condition=c.Wounds.Limp>.1f?"Limping":c.Life.Current<c.Life.Maximum*.55f?"Wounded":c.Mind.Hunger>.72f?"Hungry":"Stable";
                    Details=c.D.Ecology+"  /  "+c.Mind.Current+"  /  "+condition+part+
                        (c.D.Kind==Species.RiftHound?"  •  allies "+c.Allies:"");
                }
                else if(target is Meal food)Details=food.Kind+"   /   "+(food.Amount<food.Max*.28f?"Depleted":"Available")+
                    (food.Remains?"   •   Scavenger food":"   •   Renewable growth");
                else Details=target is Fragment?"Shed tissue   /   approach to collect":"Living architecture   /   vascular tissue";
            }
        }
    }
}
