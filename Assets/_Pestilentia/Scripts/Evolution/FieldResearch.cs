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
        public void Reset(){_focus=null;Progress=0;Label=null;}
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
        public void Advance(Ray ray,float dt)
        {
            var eco=_owner.User.Ecology;
            if(eco==null || eco.Clock.Paused){Reset();return;}
            object target=Find(eco,ray,Profile.Range);
            float nearest=target is Meal meal?Vector3.Distance(ray.origin,meal.Point+Vector3.up*.17f):
                target is Fragment cast?Vector3.Distance(ray.origin,cast.Model.position+Vector3.up*.15f):Profile.Range;
            foreach(var a in eco.Pop.All)
            {
                if(a.Life.Dead) continue;
                float d=Vector3.Distance(ray.origin,a.Eye);
                if(d>nearest || Vector3.Dot(ray.direction,a.Eye-ray.origin)<=0 ||
                   Vector3.Cross(a.Eye-ray.origin,ray.direction).magnitude>Mathf.Max(.36f,a.D.Radius) ||
                   !CreatureSenses.Clear(ray.origin,a.Eye)) continue;
                target=a;nearest=d;
            }
            if(target==null && Physics.Raycast(ray,out var hit,Profile.Range,CreatureMotor.Solid,QueryTriggerInteraction.Ignore))
            {
                for(int i=0;i<_formations.Count;i++)
                {
                    var site=_formations[i];var delta=hit.point-site.At;
                    if(delta.y>.18f && delta.y<9 && delta.x*delta.x+delta.z*delta.z<site.Radius*site.Radius)
                    {
                        target=_keys[i];break;
                    }
                }
            }
            if(target==null || nearest>Profile.Range){Reset();return;}
            var c=target as Creature;
            var t=c?Profile.Species[(int)c.D.Kind]:target is Fragment piece?piece.Sample.Id:target is Meal resource?_owner.TypeOf(resource):Tissue.Vessel;
            var state=_owner.State;
            if(_focus!=target)
            {
                Reset();_focus=target;
                Label=state.Examined[(int)t]?Profile.Samples[(int)t].Source:c?"Living signal":"Organic trace";
                _owner.Signal("Scan");
            }
            if(Progress>=1)
            {
                if(!c || _recorded==c.Mind.Current) return;
                // A behavior change requires another sustained observation.
                Progress=0;
            }
            Progress=Mathf.Clamp01(Progress+dt/Mathf.Max(.1f,c?Profile.LivingSeconds:Profile.FormationSeconds));
            if(Progress<1) return;
            state.Examined[(int)t]=true;
            Label=Profile.Samples[(int)t].Source;
            if(c)
            {
                _recorded=c.Mind.Current;
                Label+=" / "+_recorded;
                if(!state.Observations.Contains(Label)) state.Observations.Add(Label);
            }
            else if(target is Meal remains && remains.Remains) Label+=" / remains";
            _owner.Signal("Discovery");
            _owner.User.Notify(Label+"    [B] Analysis");
        }
    }
}