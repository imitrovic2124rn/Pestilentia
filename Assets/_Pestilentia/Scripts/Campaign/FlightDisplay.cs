using UnityEngine;
using System.Linq;
using Pestilentia.Core;
using Pestilentia.Evolution;
using Pestilentia.Ecology;

namespace Pestilentia.Campaign
{
    public sealed partial class Voyage
    {
        private bool _reloadConfirm;
        private int _selected,_ending;
        private string TipId=>World.Player.Biology.Metabolic?"powers":Task.Id;
        private string Tip=>TipId switch{
            "blackbox"=>"WASD move    Mouse look    E inspect    Esc close",
            "kit"=>"E open case    1 / 2 weapons    LMB fire    R reload",
            "leave"=>"Shift sprint    Space jump    Ctrl crouch",
            "survey"=>"V raise VF-4    Track a resident or a growth for 2–3 seconds",
            "sample"=>"E take a cast or sample a low fan   /   Scan before taking",
            "study"=>"B analyze scanned tissue    /    Integration is optional",
            "powers"=>World.Player.Biology.Controls,
            _=>null};
        public void Journal()
        {
            ConsoleUI.Heading(Plan.Chapters[Task.Chapter],16);
            GUILayout.Label(Task.Task);
            GUILayout.Label($"Suit {Body.Vitals.Suit.Condition:P0}    Seed {Story.Seed}    Regions {Story.Visited.Count}");
            foreach(var o in Plan.Steps.Where(x=>Story.Completed.Contains(x.Id)))
                GUILayout.Label((o.Id=="study"?"":"Record   /   ")+o.Record);
            if(Bio.Observations.Any(x=>x.EndsWith(" / Feed"))) GUILayout.Label("Observed   /   Feeding at a local resource.");
            if(Story.Discoveries.Contains("nexus")) GUILayout.Label("Open question   /   Does the network sense my presence?");
            GUILayout.Space(14);
        }
        private void Guidance()
        {
            if(Body.Blocked || World.Player.Biology.Open || World.Player.Flying) return;
            float x=Screen.width-350;
            ConsoleUI.Shade(new Rect(x,12,338,97),.69f);
            GUI.Label(new Rect(x+12,18,315,24),Plan.Chapters[Task.Chapter]);
            GUI.Label(new Rect(x+12,41,315,44),Task.Task);
            if(!_options.Hints) return;
            var p=World.Player;
            int here=World.Regions.Current?.Id??0;
            int next=here;
            if(here!=Task.Room)
            {
                var g=World.Graph;
                if(here>=g.Main || here>Task.Room) next=g.Links.First(l=>l.B==here).A;
                else next=here+1;
            }
            Vector3 point=World.Graph.Nodes[next].Center;
            if(here==Task.Room)
            {
                if(Sites.TryGetValue(Task.Id,out var t)) point=t.transform.position;
                else if(Task.Id=="decision") point=Sites["uplink"].transform.position;
                else if(Task.Id=="survey" || Task.Id=="sample" || Task.Id=="study")
                {
                    var f=World.Residents.Foods.Where(y=>y.Room==here && y.Kind==FoodKind.Veil && y.Amount>=.5f)
                        .OrderBy(y=>Vector3.Distance(y.Point,p.transform.position)).FirstOrDefault();
                    if(f!=null)point=f.Point;
                }
            }
            var dir=p.transform.InverseTransformPoint(point);
            float angle=Mathf.Atan2(dir.x,dir.z)*Mathf.Rad2Deg;
            string side=Mathf.Abs(angle)<14?"Ahead":Mathf.Abs(angle)>160?"Behind":angle<0?"Left":"Right";
            GUI.Label(new Rect(x+12,80,314,25),$"{side}   {dir.magnitude:F0} m    /    {World.Graph.Nodes[next].Role}");
            if(!Story.Dismissed.Contains(TipId) && Tip!=null)
                GUI.Box(new Rect(Screen.width/2-236,Screen.height-108,472,28),Tip+"     [H] hide");
        }
        internal void Back()
        {
            if(_reloadConfirm){_reloadConfirm=false;return;}
            if(_settings){_options.Revert();_settings=false;return;}
            if(_abandon){_abandon=false;return;}
            if(_site!=null)Resume();
        }
        private void Resume()
        {
            _site=null;_settings=_abandon=false;_sim.Resume();World.Player.Modal(false);
        }
        private void Panel()
        {
            if(_settings){if(_options.Draw(World.Player.View,World.Player)) _settings=false;return;}
            if(_reloadConfirm)
            {
                ConsoleUI.Begin("RESTORE CHECKPOINT?",210);
                GUILayout.Label("Unsaved progress will be lost. Restore the last saved expedition?");
                if(ConsoleUI.Button("Restore checkpoint")){_reloadConfirm=false;Reload();}
                if(ConsoleUI.Button("Cancel"))_reloadConfirm=false;
            }
            else if(_summary)
            {
                var c=Plan.Endings.First(x=>x.Id==Story.Ending);
                ConsoleUI.Begin(c.Id,505);
                GUILayout.Label(c.Final);
                GUILayout.Space(16);
                GUILayout.Label($"Seed {Story.Seed}    Elapsed {System.TimeSpan.FromSeconds(Story.Seconds):hh\\:mm\\:ss}\nRegions {Story.Visited.Count}    Observations {Bio.Observations.Count}    Analyzed {Bio.Analyzed.Count(x=>x)}\nAssimilation {Bio.Assimilation}    Local disturbance {World.Residents.Eco.Data.Footprint:F2}");
                GUILayout.Label("Adaptations   /   "+(Bio.Owned.Count==0?"None":string.Join(", ",Bio.Owned)));
                GUILayout.Label("Records   /   "+string.Join(", ",Story.Completed.Concat(Story.Discoveries)));
                if(ConsoleUI.Button("Return to main menu")) Home();
            }
            else if(_site!=null)
            {
                bool root=_site=="nexus";
                ConsoleUI.Begin(root?"THE NEXUS":"RECOVERY CHANNEL",340);
                GUILayout.Label(root?"The strands follow my breathing. Linking here means ending the recovery attempt.":"The tender can lower a rescue cage. One signal window remains.");
                foreach(var c in Plan.Endings.Where(x=>x.Site==_site))
                {
                    if(Story.Eligible(Plan,c,Bio))
                    {
                        if(ConsoleUI.Button(c.Action+"   /   End expedition")) Conclude(c);
                    }
                    else GUILayout.Label(root?"Link needs 60 assimilation, Regeneration, four adaptations and four analyses.":"Staying connected requires an observation and at least 15 assimilation.");
                }
                if(ConsoleUI.Button("Step away")) Resume();
            }
            else if(_error!=null || Body.Vitals.Dead)
            {
                ConsoleUI.Begin(_error==null?"VITAL SIGNAL LOST":"RECOVERY INTERRUPTED",265);
                if(_error!=null) GUILayout.Label(_error);
                else if(!Saves.Exists) GUILayout.Label("No checkpoint in this expedition.");
                else if(ConsoleUI.Button("Reload checkpoint")) _reloadConfirm=true;
                if(ConsoleUI.Button("Main menu")) Home();
            }
            else if(_abandon)
            {
                ConsoleUI.Begin("LEAVE EXPEDITION?",192);
                GUILayout.Label("Progress since the last checkpoint will be lost.");
                if(ConsoleUI.Button("Return to main menu")) Home();
                if(ConsoleUI.Button("Cancel")) _abandon=false;
            }
            else
            {
                ConsoleUI.Begin("EXPEDITION PAUSED",382);
                if(ConsoleUI.Button("Resume")) Resume();
                if(ConsoleUI.Button("Settings")) _settings=true;
                if(ConsoleUI.Button("Save checkpoint")) Save();
                if(Time.unscaledTime<_until)GUILayout.Label(_notice);
                if(ConsoleUI.Button("Reload checkpoint")) _reloadConfirm=true;
                if(ConsoleUI.Button("Return to main menu")) _abandon=true;
                if(Departure.Preview) GUILayout.Label("DEV   /   isolated checkpoint");
            }
            GUILayout.EndArea();
        }
        private void OnGUI()
        {
            if(_panel && _panel.Visible && _error==null) return;
            FieldUI.Apply();GUI.depth=-200;
            if(Choosing){Rack.Draw();return;}
            if(_loading){ConsoleUI.Shade(new Rect(0,0,Screen.width,Screen.height),1);return;}
            if(_film!=null){_film.Draw();return;}
            if(_wake>0 && _error==null)
            {
                ConsoleUI.Shade(new Rect(0,0,Screen.width,Screen.height),Mathf.Clamp01(_wake*.65f));
                GUI.Box(new Rect(Screen.width/2-165,Screen.height*.7f,330,30),"POD 17     /     VITAL SIGNAL RETURNING");
                return;
            }
            var m=GUI.matrix;
            if(_summary || _error!=null || Body.Vitals.Dead || _sim.State==ApplicationState.Paused) Panel();
            else if(Event.current.type==EventType.Repaint) Guidance();
            GUI.matrix=m;
            if((_sim.State!=ApplicationState.Paused || _error==null && Body.Vitals.Dead) && Time.unscaledTime<_until) GUI.Box(new Rect(Screen.width/2-230,Screen.height*.22f,460,28),_notice);
        }
        private void Diagnostics()
        {
            GUILayout.Label($"CAMPAIGN    /    DEV snapshot only\n{Plan.Chapters[Task.Chapter]}   Seed {Story.Seed}\n{Task.Task}\n{string.Join(", ",Story.Completed)}\nDiscoveries {string.Join(", ",Story.Discoveries)}\nCheckpoint {Saves.FileName}   {Saves.Exists}\nCinematic {Cinematic}");
            foreach(var c in Plan.Endings) GUILayout.Label(c.Id+" eligible "+Story.Eligible(Plan,c,Bio));
            foreach(var s in Sites) GUILayout.Label(s.Key+" "+s.Value.transform.position);
            _selected=GUILayout.SelectionGrid(_selected,Plan.Steps.Select(x=>x.Id).ToArray(),3);
            void Jump(int index)
            {
                Story.Completed=Plan.Steps.Take(index).Select(x=>x.Id).ToList();
                foreach(string id in new[]{"kit","coil"}) Sites[id].gameObject.SetActive(!Story.Completed.Contains(id));
                World.Go(Task.Room);
            }
            if(GUILayout.Button("DEV activate / reset selected")) Jump(_selected);
            if(GUILayout.Button("DEV complete through selected")) Jump(Mathf.Min(Plan.Steps.Length-1,_selected+1));
            if(GUILayout.Button("DEV start selected chapter")) Jump(System.Array.FindIndex(Plan.Steps,x=>x.Chapter==Plan.Steps[_selected].Chapter));
            if(GUILayout.Button("Save DEV checkpoint")) Save();
            if(GUILayout.Button("Load DEV checkpoint")) Reload();
            if(GUILayout.Button("Reset DEV campaign")) Departure.Launch(Story.Seed,null,true);
            if(GUILayout.Button("Replay opening at menu")){FlightDeck.Replay=true;Home();}
            _ending=GUILayout.SelectionGrid(_ending,Plan.Endings.Select(c=>c.Id).ToArray(),3);
            if(GUILayout.Button("Preview ending in DEV"))
            {
                _panel.Close();_sim.Pause();World.Player.Modal(true);
                Story.Ending=Plan.Endings[_ending].Id;
                _film=new Sequence(World.Player.View,Plan,_options,Story.Ending,World.Graph.Exit.Center);
            }
        }
    }
}
