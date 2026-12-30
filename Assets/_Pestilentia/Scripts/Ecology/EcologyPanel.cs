using UnityEngine;
using System;
using System.Linq;
using Pestilentia.Procedural;

namespace Pestilentia.Ecology
{
    public sealed class EcologyPanel
    {
        private readonly Ecosystem _e;
        private int _region=1,_food,_profile,_trial,_chart,_filter;
        private string _kind="",_id="",_message="";
        private bool _open,_web,_events,_local;
        private static readonly string[] Profiles={"BALANCED","DEVELOPMENT_FAST","SLOW_ECOLOGY"};
        private static readonly string[] Trials=Enum.GetNames(typeof(Trial));
        private static readonly string[] SpeciesNames={"Any","Skitter","Hollowstalker","Carapace","VeilDrifter","CeilingLurker","Bloodweaver","RiftHound","MimicBloom","PaleWanderer","Spindlemaw","Ripperback","SiphonWraith","BroodSentinel"};
        private static readonly string[] Layers={"Off","Density","Food","Predators","Suitability","Territories","Routes","Disturbance"};
        private static readonly Color[] Pens={new(.5f,1,.78f),new(1,.44f,.34f),new(1,.82f,.39f),new(.68f,.62f,1),Color.grey,Color.red,Color.cyan,Color.magenta,Color.white,new(.87f,.32f,.54f),new(.71f,.44f,.22f),new(.17f,.7f,.65f),new(.62f,.63f,.14f)};
        public int Layer {get;private set;}
        public EcologyPanel(Ecosystem eco)
        {
            _e=eco;_profile=Array.IndexOf(Profiles,eco.Profile.name);_trial=(int)eco.Pop.World.Experiment;
        }
        private void Graph(string title,int series,Func<Census,int,float> read)
        {
            var history=_e.Data.History;
            if(history.Count==0) return;
            float peak=1;
            foreach(var sample in history)
                for(int i=0;i<series;i++) peak=Mathf.Max(peak,read(sample,i));
            GUILayout.Label(title+"   /   max "+peak.ToString("F1"));
            var box=GUILayoutUtility.GetRect(120,86,GUILayout.ExpandWidth(true));
            if(Event.current.type==EventType.Repaint)
            {
                GUI.color=new Color(.06f,.12f,.13f);
                GUI.DrawTexture(box,Texture2D.whiteTexture);GUI.color=Color.white;
                float t0=history[0].Seconds,span=Mathf.Max(.001f,history[^1].Seconds-t0);
                Vector2 Point(Census s,int i)=>new(box.x+box.width*(s.Seconds-t0)/span,box.yMax-2-(box.height-4)*read(s,i)/peak);
                for(int i=0;i<series;i++)
                    for(int j=1;j<history.Count;j++) WorldDiagnostics.Line(Point(history[j-1],i),Point(history[j],i),Pens[i]);
            }
            GUILayout.Label($"{history[0].Seconds:F0} to {history[^1].Seconds:F0} ecology seconds");
        }
        public void Controls()
        {
            _open=GUILayout.Toggle(_open,"ECOSYSTEM");
            if(!_open) return;
            var p=_e.Pop;var w=p.World;var d=_e.Data;var clock=_e.Clock;
            var c=d.Sample(p.Foods);
            GUILayout.Label($"{d.Profile}   {clock.Now:F1}s   x{clock.Speed:F1}\nLiving {_e.Living}   Distant {_e.Reduced}\nBy species   {string.Join(" / ",c.Counts)}\nBirths {d.Births}   Deaths {d.Deaths}   Ready {_e.Ready}\nMoving {_e.Traveling}   Transfers {d.Moves}   Hunts {d.Hunts}\nStock {c.Food:F2}   Empty {p.Foods.Count(f=>f.Exhausted)}\nBodies {p.Foods.Count(f=>f.Remains)}   Mass {c.Carrion:F2}\nTick {_e.TickMs:F3} ms   Motor {_e.MovementMs:F3} ms\nKills {string.Join("/",d.Kills)}   Samples {d.Samples}\nExhausted by player {d.Depleted}   Impact {d.Footprint:F2}");
            clock.Paused=GUILayout.Toggle(clock.Paused,"Pause ecology");
            if(clock.Paused && GUILayout.Button("Step 0.05 s")) _e.Step();
            clock.Speed=Pestilentia.Campaign.FieldUI.Row("Eco speed",clock.Speed,.25f,16);
            if(GUILayout.Button("Normal ecological speed")) clock.Speed=1;
            if(GUILayout.Toggle(_e.Observer,"Neutral observer / F6")!=_e.Observer) w.Player.SwitchView();
            _e.Reproduction=GUILayout.Toggle(_e.Reproduction,"Reproduction");
            _e.Starvation=GUILayout.Toggle(_e.Starvation,"Starvation damage");
            _e.Migration=GUILayout.Toggle(_e.Migration,"Allow new migrations");
            _e.Predation=GUILayout.Toggle(_e.Predation,"Predation");
            GUILayout.Label("RESTART CONFIGURATION");
            _profile=GUILayout.SelectionGrid(_profile,Profiles,1);
            _trial=GUILayout.SelectionGrid(_trial,Trials,2);
            if(_trial==1)
            {
                w.Removal=Pestilentia.Campaign.FieldUI.Row("Cull fraction",w.Removal,0,1);
            }
            if(GUILayout.Button("Reset world and apply trial"))
            {
                w.EcologyPreset=Profiles[_profile];w.Experiment=(Trial)_trial;w.Queue(w.Seed,w.ProfileIndex);
            }
            if(_e.Lab)
            {
                string[] labels={"Rich colony","Hunt","Territory","Scarcity","Remains"};
                int[] ids={1,6,5,4,7};
                for(int i=0;i<ids.Length;i++)
                    if(GUILayout.Button("View "+labels[i]))
                    {
                        _region=ids[i];var pt=w.Graph.Nodes[_region].Center;
                        w.Player.Observe(pt+new Vector3(0,4,-4),pt);
                    }
            }
            _region=Mathf.RoundToInt(Pestilentia.Campaign.FieldUI.Row("Region",_region,0,d.Regions.Length-1));
            var r=d.Regions[_region];
            GUILayout.Label($"{w.Environment.Zone(w.Graph.Nodes[_region]).Type}\nResidents {string.Join("/",r.Count)}\nLoad {r.Load:F1} / {r.Capacity}   Territory {r.Territories}\nFood {r.Food:F2} / {r.Max:F2}   Recycled {r.Nutrients:F2}\nRisk {r.Hazard:F2}   Predators {r.Predators:F2}\nPressure {r.Pressure:F2}   Disturbance {r.Shock:F2}\nArrivals {r.In.Sum()}   Departures {r.Out.Sum()}");
            var stocks=p.Foods.Where(f=>f.Room==_region && !f.Remains).ToArray();
            if(stocks.Length>0)
            {
                _food=GUILayout.SelectionGrid(Mathf.Clamp(_food,0,stocks.Length-1),stocks.Select(f=>$"#{f.Id} {f.Kind} {f.Amount:F2}").ToArray(),1);
                var f=stocks[_food];
                if(GUILayout.Button("Refill selected")){f.Add(f.Max);_e.Refresh(f);_e.Survey();}
                if(GUILayout.Button("Exhaust selected")){f.Eat(f.Amount);_e.Refresh(f);_e.Survey();}
            }
            GUILayout.Label("Use Creatures below to spawn or remove.");
            GUILayout.Label("WORLD MAP   /   grey to gold");
            Layer=GUILayout.SelectionGrid(Layer,Layers,2);
            _chart=GUILayout.SelectionGrid(_chart,new[]{"Hide plots","Residents","Resources","Vital events","Local shock"},2);
            if(_chart==1) Graph("Resident counts",13,(s,i)=>s.Counts[i]);
            if(_chart==2) Graph("Stock / carrion / eaten / regrown",4,(s,i)=>i switch{0=>s.Food,1=>s.Carrion,2=>s.Consumed,_=>s.Regrown});
            if(_chart==3) Graph("Total births / deaths",2,(s,i)=>i==0?s.Births:s.Deaths);
            if(_chart==4) Graph("Shock in "+_region,1,(s,i)=>s.Disturbance[_region]);
            if(_chart>0)
            {
                string[] labels=_chart switch {1=>new[]{"S","H","C","V","L","B","R","M","P","Sp","Ri","W","G"},2=>new[]{"Stock","Carrion","Eaten","Regrown"},3=>new[]{"Births","Deaths"},_=>new[]{"Shock"}};
                GUILayout.BeginHorizontal();
                for(int i=0;i<labels.Length;i++){GUI.color=Pens[i];GUILayout.Label(labels[i]);}
                GUI.color=Color.white;GUILayout.EndHorizontal();
            }
            _web=GUILayout.Toggle(_web,"Food web");
            if(_web)
            {
                foreach(var a in p.Definitions)
                {
                    var diet=_e.Profile.For(a.Kind);
                    GUILayout.Label($"{a.Title}   competition {diet.Competition:F2}");
                    foreach(FoodKind k in Enum.GetValues(typeof(FoodKind))) if(diet.Value(k)>0) GUILayout.Label($"  Eats {k} x{diet.Value(k):F2}");
                    for(int i=0;i<a.Relations.Length;i++) if(a.Relations[i]!=Relation.Ignore) GUILayout.Label($"  {(Species)i} / {a.Relations[i]}");
                }
                GUILayout.Label($"Decay {_e.Profile.Decay}s   Recycling {_e.Profile.Recycle:P0}\nRenewal {_e.Profile.Regrowth:F3}/s before modifiers");
            }
            _events=GUILayout.Toggle(_events,"Event timeline");
            if(_events)
            {
                _local=GUILayout.Toggle(_local,"Selected region only");
                _filter=GUILayout.SelectionGrid(_filter,SpeciesNames,2);
                GUILayout.Label("Event contains / creature ID");
                _kind=GUILayout.TextField(_kind,30);_id=GUILayout.TextField(_id,8);
                int shown=0;
                for(int i=d.Events.Count-1;i>=0 && shown<18;i--)
                {
                    var ev=d.Events[i];
                    if(_local && ev.Room!=_region || _filter>0 && ev.Species!=SpeciesNames[_filter] ||
                       _id!="" && ev.Id.ToString()!=_id || ev.Kind.IndexOf(_kind,StringComparison.OrdinalIgnoreCase)<0) continue;
                    GUILayout.Label($"{ev.Time:F1}s R{ev.Room} #{ev.Id} {ev.Kind} {ev.Detail}");shown++;
                }
            }
            if(GUILayout.Button("Export full JSON record"))
            {
                try{_message=d.Export();Debug.Log(_message);}
                catch(Exception ex){_message=ex.Message;}
            }
            if(_message!="") GUILayout.TextArea(_message);
        }
        public Color Shade(int id)
        {
            var r=_e.Regions[id];
            float v=Layer switch {1=>r.Load/Mathf.Max(1,r.Capacity),2=>r.Food/Mathf.Max(1,r.Max),3=>r.Predators,
                4=>r.Quality,5=>r.Territories*.5f,6=>r.In.Sum()*.25f,_=>r.Shock};
            return Color.Lerp(new Color(.24f,.32f,.36f),new Color(1,.68f,.16f),v);
        }
    }
}
