using UnityEngine;
using UnityEngine.InputSystem;
using System.Linq;
using System.Collections.Generic;
using Pestilentia.Procedural;
using static Pestilentia.Procedural.StoneMesh;

namespace Pestilentia.Campaign
{
    public sealed partial class Voyage
    {
        private readonly List<(Link path,string key,GameObject seal)> _gates=new();
        private bool _tuning,_chart;
        internal int Frequency=>1+(int)((uint)Story.Seed%5);
        private int _dial=1;
        private float _verifyAt;
        private int _lastEntryCount=-1,_lastNotes=-1,_lastTraits=-1;
        private void RecoverStation()
        {
            string id=Task.Id switch{"trace"=>"assay","convergence"=>"nexus",_=>Task.Id};
            if(Sites.TryGetValue(id,out var site) && site)
            {
                if(!site.gameObject.activeSelf)site.gameObject.SetActive(true);
                if(!site.enabled)site.enabled=true;
                if(site.TryGetComponent<Collider>(out var collider))collider.enabled=true;
            }
            else if(Sites.ContainsKey(id) || id=="decision" && (!Sites["uplink"] || !Sites["nexus"]))
            {
                _error="A required station is missing. Reload the checkpoint to regenerate this route.";
                _sim.Pause();World.Player.Modal(true);
            }
        }
        private int _outpost=-1;
        private Link _loft;
        private int _lastRoom=-1;
        private static readonly (string Key,string Name)[] Chapters={
            ("leave","Beyond the capsule"),("vent","Pressure seal released"),
            ("bearing","Lower passage surveyed"),("listen","Emergency carrier isolated"),
            ("relay","Transmission restored"),("convergence","Nexus mapped")};
        // Check generated sources and the actual trait table against a disposable research state.
        private void ValidateRoute()
        {
            Plan.Validate();
            if(Plan.Route==null)return;
            Plan.Route.Validate();
            var pop=World.Residents;
            var scientist=World.Player.Biology;
            var profile=scientist.Profile;
            var evidence=new Evolution.Progression();
            foreach(var fragment in scientist.Science.Finds)
            {
                if(fragment.Room>=World.Graph.Main || !fragment.Model)continue;
                evidence.Add(fragment.Sample,1);
            }
            foreach(var food in pop.Foods)
                if(food.Kind==Ecology.FoodKind.Veil && food.Room<World.Graph.Main && food.Max>=.5f)
                    evidence.Add(scientist.Sample(food),1);
            var subject=pop.All.FirstOrDefault(a=>a.Region<World.Graph.Main && !a.Life.Dead);
            if(subject)evidence.Observations.Add(subject.D.Title+" / "+subject.Mind.Current);
            for(int i=0;i<evidence.Stock.Length;i++)
            {
                evidence.Examined[i]=evidence.Stock[i]>0;
                evidence.Analyze((Evolution.Tissue)i);
            }
            foreach(var trait in new[]{Evolution.Trait.Chitin,Evolution.Trait.Muscle,Evolution.Trait.Echo,
                    Evolution.Trait.Repair,Evolution.Trait.Spores})
                evidence.Integrate(profile.Traits.First(t=>t.Id==trait),profile,true,true);
            foreach(bool adapted in new[]{false,true})
            {
                var probe=new Journey{Seed=Story.Seed,Variant=Story.Variant};
                var ending=Plan.Endings[adapted?1:0];
                probe.Discoveries.Add(ending.Site);
                foreach(string key in Plan.Route.Solve(adapted).TakeWhile(id=>id!="decision"))
                {
                    if(!probe.Advance(Plan,key))throw new System.InvalidOperationException("Blocked dependency "+key);
                    if(key is "survey" or "sample" or "study" or "leave" or "arrive")continue;
                    string site=key switch{"trace"=>"assay","convergence"=>"nexus",_=>key};
                    if(!Sites.ContainsKey(site))throw new System.InvalidOperationException("Missing site "+site);
                }
                if(!probe.Eligible(Plan,ending,adapted?evidence:new Evolution.Progression()))
                    throw new System.InvalidOperationException("Insufficient sources for "+ending.Id+" on seed "+Story.Seed);
            }
        }
        private void InstallExpedition()
        {
            var g=World.Graph;
            if(!Story.Visited.Contains(0))Story.Visited.Add(0);
            if(g.Legacy)
            {
                Notify("Beta 1 route retained. The retired ability has been removed.");
                return;
            }
            _loft=g.Links.FirstOrDefault(l=>l.B==3 && l.Shelf.Length==7);
            var candidates=g.Nodes.Where(n=>n.Depth>0 && n.Anchors.Any(a=>a.Kind!=Habitat.Crossing)).ToArray();
            if(candidates.Length>0)_outpost=candidates[Plan.Route==null?0:g.Random(1811,0).Pick(candidates.Length)].Id;
            foreach(var l in g.Links)
            {
                int low=Mathf.Min(g.Nodes[l.A].Route,g.Nodes[l.B].Route);
                int high=Mathf.Max(g.Nodes[l.A].Route,g.Nodes[l.B].Route);
                string key=low<3 && high>=3?"vent":low<5 && high>=5?"assay":low<7 && high>=7?"relay":null;
                if(key==null)continue;
                var m=new StoneMesh();
                bool tissue=key!="relay";
                float width=l.Width+1.8f;
                for(int j=-8;j<=8;j++)
                {
                    var v=Vector3.right*(j*width/16f);
                    if(tissue)
                    {
                        var mid=v+Vector3.up*2.1f+Vector3.forward*(.33f*Mathf.Sin(j));
                        HollowForms.Tube(m,v-Vector3.up,mid,v+Vector3.up*5.6f,.38f,.28f,key=="vent"?Fibre:Vein,6);
                        m.Form(mid-Vector3.up*.32f,mid+Vector3.up*.26f,.12f,.07f,j%3==0?Glow:Bone,5);
                    }
                    else m.Box(v+Vector3.up*2,new(width/16,6,.22f),j%4==0?Signal:Metal,0,8);
                }
                var seal=m.Bake(World.Root.transform,"Seal / "+key,World.Profiles[1].Biome,false,World.Root.Owned).gameObject;
                var edge=g.Nodes[l.A].Route<g.Nodes[l.B].Route?1:9;
                seal.transform.SetPositionAndRotation(l.Path[edge],Quaternion.LookRotation(Vector3.ProjectOnPlane(l.To-l.From,Vector3.up)));
                var wall=seal.AddComponent<BoxCollider>();wall.center=Vector3.up*2;wall.size=new(width,6,.48f);
                _gates.Add((l,key,seal));
            }
            RefreshGates();
            Physics.SyncTransforms();
        }
        private void RefreshGates()
        {
            foreach(var gate in _gates)
            {
                gate.path.Closed=!Story.Completed.Contains(gate.key);
                gate.seal.SetActive(gate.path.Closed);
            }
            if(Sites.TryGetValue("cell",out var pack))pack.gameObject.SetActive(!Story.Completed.Contains("cell"));
        }
        internal void Visit(RegionNode room)
        {
            if(_lastRoom==room.Id)return;
            _lastRoom=room.Id;
            if(room.Id==2 && _loft!=null && !Story.Side.Contains("Reach the pale ledge in the shaft"))
                Story.Side.Add("Reach the pale ledge in the shaft");
            if(!Story.Visited.Contains(room.Id))Story.Visited.Add(room.Id);
            if(Plan.Route!=null && room.Id==Plan.Route.EventRoom && !Story.EventResolved && World.Residents.Foods.Any(f=>f.Room==room.Id && !f.Remains && f.Amount>0))
            {
                Story.EventDiscovered=true;
                string hint="R"+room.Id+(Plan.Route.Cache?"   Scan a local source for capsule sealant":"   Scan a local source for a vascular cast");
                if(!Story.Side.Contains(hint)){Story.Side.Add(hint);Notify(hint);}
            }
            var links=World.Graph.Links;
            for(int i=0;i<links.Count;i++)
            {
                var path=links[i];
                if(!path.Closed && Story.Visited.Contains(path.A) && Story.Visited.Contains(path.B) && !Story.Routes.Contains(i))
                    Story.Routes.Add(i);
            }
            if(_outpost>=0 && room.Neighbors.Contains(_outpost) && !Story.Side.Contains("Survey the side chamber"))
                Story.Side.Add("Survey the side chamber");
            if(room.Id==_outpost && !Story.Side.Contains("Side chamber reached"))
            {
                Story.Side.Add("Side chamber reached");
                Story.Side.Add("Record a local VF-4 reading");
                Mark("Remote field site located");
            }
        }
        internal void RecordScan(Vector3 point,string label,string station,bool source=false)
        {
            if(!Live || World.Graph.Legacy || !Story.Completed.Contains("kit"))return;
            var room=World.Graph.Nodes.FirstOrDefault(n=>Mathf.Abs(point.x-n.Center.x)<=n.X+.2f &&
                Mathf.Abs(point.z-n.Center.z)<=n.Z+.2f);
            if(room==null)return;
            if(Plan.Route!=null && room.Id==Plan.Route.EventRoom && Story.Visited.Contains(room.Id) &&
                !Story.EventResolved && source &&
                World.Residents.Foods.Any(f=>f.Room==room.Id && !f.Remains && f.Amount>0 && Vector3.Distance(f.Point,point)<2))
            {
                Story.EventResolved=Plan.Route.Cache?Body.Vitals.Suit.Repair(16):World.Player.Biology.Store(Evolution.Tissue.Vessel,1);
                if(Story.EventResolved)
                {
                    Story.EventDiscovered=true;
                    if(Story.Tracked=="fieldwork")Story.Tracked="";
                    Mark(Plan.Route.Cache?"Sealant recovered • suit patched":"Vascular cast collected");
                    _pending=true;
                }
                else Notify("No capacity • return later");
            }
            var note=room.Id+"|"+label;
            if(!Story.Chart.Contains(note))Story.Chart.Add(note);
            if(station=="assay" && Ready("trace"))Credit("trace");
            if(station=="nexus" && Ready("convergence"))Credit("convergence");
            if(room.Id==_outpost && Story.Side.Contains("Side chamber reached") && !Story.Side.Contains("Field survey archived"))
            {
                Story.Side.Add("Field survey archived");
                Story.Side.Add("Habitat / "+World.Environment.Zone(room).Cover+"    Growth "+DepthBands.At(room).Production.ToString("P0"));
                Mark("Remote survey • habitat profile unlocked");
            }
        }
        internal void CheckShelf()
        {
            if(_loft==null || _loft.Closed || Story.Side.Contains("Ledge surveyed") ||
               !World.Player.Motor.Grounded || Vector3.Distance(World.Player.transform.position,_loft.Shelf[3])>1.32f)return;
            Story.Side.Add("Ledge surveyed");
            Story.Side.Add("Overlook / a blue vein follows the lower passage into the basin.");
            if(World.Player.Biology.Store(Evolution.Tissue.Vessel,1))Story.Side.Add("Recovered one cast of vascular tissue");
            Mark("Shaft overlook surveyed");
        }
        private void Mark(string title)
        {
            if(Story.Milestones.Contains(title))return;
            Story.Milestones.Add(title);Notify(title);AudioCue?.Invoke("Discovery");
        }
        private void Milestones()
        {

            if(_lastEntryCount==Story.Completed.Count && _lastNotes==Bio.Observations.Count && _lastTraits==Bio.Owned.Count)return;
            _lastEntryCount=Story.Completed.Count;_lastNotes=Bio.Observations.Count;_lastTraits=Bio.Owned.Count;
            foreach(var milestone in Chapters)
                if(Story.Completed.Contains(milestone.Key))Mark(milestone.Name);
            if(Plan.Route!=null)
            {
                if(Story.Completed.Contains("vent"))Mark(Story.Side.Contains("Rhythm release")?"Manifold • resonance":"Manifold • cell power");
                if(Story.Completed.Contains("assay"))Mark("Fold opened");
                if(Story.Completed.Contains("relay"))Mark(Plan.Route.VaneLock?"Vane lock":"Carrier lock");
            }
            if(Bio.Observations.Count>0)Mark("First living record");
            if(Bio.Observations.Any(s=>s.EndsWith(" / Feed")))Mark("Feeding behavior verified");
            if(Bio.Owned.Count>0)Mark("First integration");
        }
        internal bool Tune(int channel)
        {
            if(!_tuning || !Ready("listen") || channel!=Frequency)return false;
            Story.Carrier=channel;_tuning=false;Credit("listen");Resume();return true;
        }
        private void Receiver()
        {
            var matrix=GUI.matrix;
            ConsoleUI.Begin("EMERGENCY BAND    /    MATCH THE SIGNAL",362);
            GUILayout.Label("Two signals overlap. Match the strongest return.");
            _dial=1+FieldUI.Segments(_dial-1,new[]{"01","02","03","04","05"},44);
            int bars=12-3*Mathf.Abs(_dial-Frequency);
            GUILayout.Label("Carrier   "+new string('|',bars)+"    "+(bars==12?"LOCK":"drift"));
            if(ConsoleUI.Button("Isolate carrier") && !Tune(_dial))Notify("Signal too weak");
            if(ConsoleUI.Button("Disconnect"))Back();
            GUILayout.EndArea();GUI.matrix=matrix;
        }
    }
}
