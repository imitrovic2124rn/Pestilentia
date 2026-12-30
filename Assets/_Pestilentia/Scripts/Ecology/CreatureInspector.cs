using UnityEngine;
using System.Linq;
using Pestilentia.Survival;

namespace Pestilentia.Ecology
{
    public sealed class CreatureInspector
    {
        private readonly Population _pop;
        private Creature _a;
        private int _choice;
        private Evolution.Specimen _preview;
        private int _width=256;
        private float _variant=.5f;
        private string _report;
        internal void ClosePreview(){_preview?.Dispose();_preview=null;}
        internal void PreviewStep(bool visible)
        {
            if(!visible || !_open)ClosePreview();
            else _preview?.Tick();
        }
        private void InspectModel()
        {
            if(GUILayout.Button(_preview==null?"Inspect model":"Close model"))
            {
                if(_preview==null)_preview=new Evolution.Specimen(_pop,_pop.Definitions[_choice],_variant,_width);
                else ClosePreview();
            }
            if(_preview==null)return;
            if(_preview.Definition.Kind!=(Species)_choice){ClosePreview();return;}
            GUILayout.Box(_preview.Image,GUILayout.Width(224),GUILayout.Height(196));
            _preview.Angle=Pestilentia.Campaign.FieldUI.Row("Rotation",_preview.Angle,-180,180);
            _preview.Alert=GUILayout.Toggle(_preview.Alert,"Alert display");
            GUILayout.BeginHorizontal();
            bool morph=GUILayout.Button("Next morph"),pixels=GUILayout.Button("Pixels "+_width);
            if(morph || pixels)
            {
                if(morph)_variant=_variant==0?1:0;
                if(pixels)_width=_width==256?512:256;
                ClosePreview();_preview=new Evolution.Specimen(_pop,_pop.Definitions[_choice],_variant,_width);
            }
            GUILayout.EndHorizontal();
            foreach(var region in _preview.Model.Regions.Values.Distinct())
                if(GUILayout.Button("Identify "+region))_preview.Select(region);
        }
        internal Creature Demonstrate(Species kind)
        {
            if(!_pop.Sandbox || !_pop.Spawn(kind))return null;
            var a=_pop.All[^1];int room=a.Region;
            a.Mind.Hunger=.84f;
            if(kind==Species.RiftHound)
                for(int i=0;i<2;i++)if(!_pop.Spawn(kind,room))break;
            if(kind==Species.PaleWanderer)
            {
                a.NextMove=0;
                _pop.World.Graph.Links.Any(l=>_pop.Eco.TryRoute(a,l));
            }
            else if(_pop.Spawn(Species.Skitter,room))
            {
                var prey=_pop.All[^1];
                var at=a.At+a.transform.forward*1.41f;at.y=a.Motor.Room.Center.y;
                if(CreatureMotor.Fit(prey.D,at,out var ground))prey.transform.position=ground;
                if(kind==Species.Bloodweaver)prey.Life.Apply(new DamageInfo(999,DamageType.Environmental));
            }
            return a;
        }
        private bool _open,_scores=true,_path,_vision,_sound,_memory,_home,_attack,_zones;
        private readonly string[] _labels={"Skitter","Hollowstalker","Carapace","Veil Drifter","Ceiling Lurker","Bloodweaver","Rift Hound","Mimic Bloom","Pale Wanderer","Spindlemaw","Ripperback","Siphon Wraith","Brood Sentinel"};
        public CreatureInspector(Population pop){_pop=pop;}
        public void Controls()
        {
            _open=GUILayout.Toggle(_open,"CREATURES");
            if(!_open) return;
            var list=_pop.All;
            int living=list.Count(a=>!a.Life.Dead);
            int low=list.Count(a=>a.Reduced && !a.Paused && !a.Life.Dead);
            GUILayout.Label($"Living {living}   Active {list.Count(a=>!a.Paused && !a.Life.Dead)-low}   Reduced {low}\nFood {_pop.Foods.Count}    Routes {_pop.World.Graph.Links.Count}\nPopulation {_pop.Milliseconds:F3} ms / frame");
            GUILayout.Label($"Threat budget {_pop.Director.Budget}   Rooms over three {_pop.Director.Crowded}");
            for(int i=0;i<_labels.Length;i++) GUILayout.Label(_labels[i]+"   "+list.Count(a=>(int)a.D.Kind==i && !a.Life.Dead));
            _pop.Perception=GUILayout.Toggle(_pop.Perception,"Perception");
            _pop.Combat=GUILayout.Toggle(_pop.Combat,"Combat");
            if(GUILayout.Button("Reset population and world")) _pop.World.Queue(_pop.World.Seed,_pop.World.ProfileIndex);
            if(_pop.Lab)
            {
                int[] rooms={1,3,5,7,6};
                for(int i=0;i<rooms.Length;i++)
                    if(GUILayout.Button("Visit "+(i==4?"Mixed observation":_labels[i])))
                    {
                        _pop.World.Go(rooms[i]);
                        Select(list.FirstOrDefault(a=>a.Motor.Room.Id==rooms[i]));
                    }
            }
            _choice=GUILayout.SelectionGrid(_choice,_labels,2);
            var choice=_pop.Definitions[_choice];
            var sites=_pop.World.Graph.Nodes.Where(n=>n.Id!=0 && EcologicalEncounterDirector.Habitat(choice.Kind,n) &&
                choice.Habitats.Contains(_pop.World.Environment.Zone(n).Cover));
            GUILayout.Label("Candidate habitats   "+string.Join(", ",sites.Select(n=>"R"+n.Id)));
            GUILayout.Label("Active thorns   "+_pop.Eco.Volley.Active);
            InspectModel();
            if(_pop.Sandbox)
            {
                for(int i=4;i<_labels.Length;i++)
                {
                    if(!GUILayout.Button("Stage "+_labels[i]))continue;
                    var actor=Demonstrate((Species)i);
                    _report=actor?actor.name+"  /  room "+actor.Region:"No suitable free site. Reset the world.";
                    if(!actor)continue;
                    Select(actor);
                    var target=actor.Eye;
                    var from=target+new Vector3(2,i==4?-2:1,3);
                    if(Physics.Linecast(target,from,out var hit,CreatureMotor.Solid))from=Vector3.MoveTowards(hit.point,target,.15f);
                    _pop.World.Player.Observe(from,target);
                }
                if(_report!=null)GUILayout.Label(_report);
            }
            if(GUILayout.Button("Spawn in compatible habitat") && _pop.Spawn((Species)_choice)) Select(list[^1]);
            foreach(var a in list)
                if(GUILayout.Button((a==_a?"> ":"")+a.name+"   "+a.Mind.Current+"   / "+a.Motor.Room.Id)) Select(a);
            if(!_a) return;
            var m=_a.Mind;
            GUILayout.Label($"Last region {_a.LastRegion}    Wear {_a.Wounds.Wear:P0}    Limp {_a.Wounds.Limp:P0}    Sensory {_a.Wounds.Blind:P0}\nPattern {_a.Pattern:F2}   Allies {_a.Allies}   Waiting {_a.Hold}");
            if(GUILayout.Button("Recover anatomy"))_a.Wounds=new Injuries();
            foreach(var z in _a.GetComponentsInChildren<CreatureHitZone>().GroupBy(x=>x.Region))
                if(GUILayout.Button("Impact "+z.Key))z.First().Apply(new DamageInfo(12,DamageType.Impact));
            GUILayout.Label($"{_a.name}   {_a.Life.Current:F1} / {_a.Life.Maximum}\n{m.Current}   {m.Since:F1}s   min {_a.D.Commit:F1}s\nTop score {m.Winner}\n{m.Transition}\nTarget {(m.Visible?m.Visible.name:"none")}\nBold {m.Bold:F2}   Curious {m.Curious:F2}\nFatigue {m.Fatigue:F2}   {_a.Motor.Status}\n{m.Event}   {_a.Strike.Stage}   CD {_a.Strike.Cooldown:F1}\nLast {m.Known:F1}   {Mathf.Max(0,m.LastSeen):F1}s");
            if(GUILayout.Button("Observe with free camera"))
            {
                var target=_a.Eye;
                var from=target+(_a.transform.forward+_a.transform.right*.6f)*(_a.D.Height*2.3f+1)+Vector3.up*_a.D.Height;
                if(Physics.Linecast(target,from,out var hit,CreatureMotor.Solid)) from=Vector3.MoveTowards(hit.point,target,.15f);
                _pop.World.Player.Observe(from,target);
            }
            if(m.Recognition!=null) GUILayout.Label(m.Recognition+$"\nCurrent utility offset {m.Bias:+0.00;-0.00;0}");
            if(GUILayout.Button("Remove selected")){_pop.Remove(_a);_a=null;return;}
            if(_a.Life.Dead) return;
            var eco=_pop.Eco;
            var r=eco.Regions[_a.Region];
            GUILayout.Label($"Age {_a.Age:F1}s / {(_a.Age<eco.Profile.Maturity?"juvenile":"mature")}\nNext birth {Mathf.Max(0,_a.NextBirth-eco.Clock.Now):F0}s   Ready {eco.CanBreed(_a)}\nFasting {_a.Fasting:F1}s   Destination {_a.Destination}");
            if(_a.D.Territory>0) GUILayout.Label($"Territory {_a.D.Territory:F1} m / {r.Quality:F2} quality / {eco.Clock.Now-_a.TerritorySince:F0}s");
            _a.Paused=GUILayout.Toggle(_a.Paused,"Pause selected");
            if(GUILayout.Button("Restore health")) _a.Life.Restore();
            if(GUILayout.Button("Kill through damage")) _a.Life.Apply(new DamageInfo(10000,DamageType.Environmental));
            if(GUILayout.Button("Test disturbance")) _pop.Noise(_a.At+Vector3.right*2,1.3f);
            float Slider(string label,float value)
            {
                return Pestilentia.Campaign.FieldUI.Row(label,value,0,1);
            }
            m.Hunger=Slider("Hunger",m.Hunger);m.Fear=Slider("Fear",m.Fear);m.Anger=Slider("Aggression",m.Anger);
            _scores=GUILayout.Toggle(_scores,"Decision inspector");
            if(_scores)
                for(int i=0;i<m.Scores.Length;i++)
                    GUILayout.Label(((Act)i==m.Current?"> ":"")+(Act)i+"   "+(m.Rejected[i]??m.Scores[i].ToString("F2")));
            GUILayout.Label("Scene view Gizmos");
            _path=GUILayout.Toggle(_path,"Navigation");
            _vision=GUILayout.Toggle(_vision,"Sight");
            _sound=GUILayout.Toggle(_sound,"Hearing");
            _memory=GUILayout.Toggle(_memory,"Memory and threat");
            _home=GUILayout.Toggle(_home,"Shelter and territory");
            _zones=GUILayout.Toggle(_zones,"Anatomical colliders");
            _attack=GUILayout.Toggle(_attack,"Strike reach");
        }
        private void Select(Creature a)=>_a=a;
        public void Draw()
        {
            if(!_a) return;
            var a=_a;
            void Ring(Vector3 at,float radius,Color color,float arc=360)
            {
                Gizmos.color=color;var last=at;
                for(int i=0;i<=32;i++)
                {
                    var p=at+Quaternion.Euler(0,arc*(i/32f-.5f),0)*a.transform.forward*radius;
                    if(i>0 || arc<360) Gizmos.DrawLine(last,p);
                    last=p;
                }
                if(arc<360) Gizmos.DrawLine(last,at);
            }
            if(_path)
            {
                Gizmos.color=Color.cyan;var p=a.At;
                foreach(var q in a.Motor.Path){Gizmos.DrawLine(p,q);p=q;}
                Gizmos.DrawWireSphere(a.Motor.Goal,.18f);
            }
            if(_zones)
            {
                var matrix=Gizmos.matrix;
                foreach(var part in a.GetComponentsInChildren<CreatureHitZone>())
                {
                    var box=part.GetComponent<BoxCollider>();
                    Gizmos.matrix=box.transform.localToWorldMatrix;
                    Gizmos.color=part.Region==Organ.Plate?Color.blue:part.Region==Organ.Support?Color.yellow:Color.red;
                    Gizmos.DrawWireCube(box.center,box.size);
                }
                Gizmos.matrix=matrix;
            }
            if(_vision) Ring(a.Eye,a.D.Sight,Color.yellow,a.D.Fov);
            if(_sound) Ring(a.Eye,a.D.Hearing,Color.blue);
            if(_memory)
            {
                if(a.Mind.LastSeen>0) Ring(a.Mind.Known,.4f,Color.magenta);
                if(a.Mind.Fear>0) Ring(a.Mind.Threat,.55f,Color.red);
                if(a.Mind.Heard>0) Ring(a.Mind.Sound,.3f,Color.blue);
            }
            if(_home)
            {
                Ring(a.Home,.32f,Color.green);
                if(a.D.Territory>0)
                {
                    Ring(a.Home,a.D.Warning,Color.yellow);Ring(a.Home,a.D.Defense,Color.red);
                    Ring(a.Home,a.D.Leash,Color.white);
                }
            }
            if(_attack && a.D.Attack.Damage>0) Ring(a.At,a.D.Attack.Reach,Color.red,a.D.Attack.Arc);
#if UNITY_EDITOR
            UnityEditor.Handles.Label(a.Eye+Vector3.up,a.name+" / "+a.Mind.Current);
#endif
        }
    }
}
