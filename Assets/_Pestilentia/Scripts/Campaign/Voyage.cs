using System;
using System.Linq;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;
using Pestilentia.Procedural;
using Pestilentia.Core;
using Pestilentia.Debugging;
using Pestilentia.Survival;
using Pestilentia.Evolution;

namespace Pestilentia.Campaign
{
    public sealed partial class Voyage : MonoBehaviour
    {
        public WorldGenerationCoordinator World {get;private set;}
        public PlayerSurvival Body=>World.Player.Biology.User;
        public Expedition Plan {get;private set;}
        public Journey Story {get;private set;}
        public Dictionary<string,Waystation> Sites {get;private set;}
        private Simulation _sim;
        private DevelopmentPanel _panel;
        private Progression Bio=>World.Player.Biology.State;
        internal bool Ready(string id)=>Story.Available(Plan,id);
        public Objective Task=>Story.Current(Plan);
        public bool Choosing {get;private set;}
        internal EquipmentRack Rack;
        public bool Cinematic=>Choosing || _wake>0 || _film!=null || _summary || _error!=null || _loading;
        internal bool ShowHands=>_film!=null && Story.Ending!="EXODUS";
        public bool Live=>!Cinematic && _sim.State==ApplicationState.Playing && !Body.Vitals.Dead;
        public bool AllowEscape=>!_chart && !_tuning && !Choosing && !_reloadConfirm && !_settings && !_abandon && _site==null;
        private float _wake=2.5f;
        private bool _loading,_summary,_settings,_abandon,_pending;
        private string _site,_error,_notice,_cue;
        private float _until;
        private Sequence _film;
        private FlightOptions _options;
        public event Action<string> AudioCue;
        private Archive Saves=>Departure.Slot;
        internal void Begin(WorldGenerationCoordinator w,Simulation sim,DevelopmentPanel panel)
        {
            World=w;Story=Departure.Story;Departure.Story=null;
            _sim=sim;_panel=panel;
            try
            {
                Plan=Expedition.Load(w.Graph.Legacy);
                Plan.Configure(Story);
                if(w.State!=GenerationState.Ready || w.Graph.Main!=8) throw new Exception("Campaign route unavailable.");
                w.Player.CampaignRun=this;
                Sites=Waystation.Place(this);
                ValidateRoute();
                _options=FlightOptions.Load();
                _options.Apply(w.Player.View,w.Player);
                Body.Weapons.StockRack();
                Rack=EquipmentRack.Install(this);
                if(Departure.Restore!=null) Departure.Restore.Apply(this);
                else _pending=true;
                Departure.Restore=null;
                InstallExpedition();
                w.Player.View.gameObject.AddComponent<Soundscape>().Init(_options,this);
                if(panel) panel.DrawSections+=Diagnostics;
                _sim.Pause();w.Player.Modal(true);
            }
            catch(Exception ex){_error=ex.Message;Debug.LogException(ex);_sim.Pause();Cursor.lockState=CursorLockMode.None;Cursor.visible=true;}
        }
        internal void OpenRack()
        {
            Choosing=true;_sim.Pause();World.Player.Modal(true);Rack.Display(true);
            Cursor.visible=true;Cursor.lockState=CursorLockMode.None;
        }
        public bool ConfirmPair(int first,int second)
        {
            if(!Choosing || !Body.Weapons.Carry(first,second))return false;
            CloseRack();return true;
        }
        internal void CloseRack(){Choosing=false;Rack.Display(false);Resume();}
        private void OnDestroy()
        {
            if(_panel) _panel.DrawSections-=Diagnostics;
            _film?.Dispose();
            PlayerEvolution.ExpeditionState(null);
        }
        private void Notify(string message)
        {
            _notice=message;_until=Time.unscaledTime+4;
        }
        private void Credit(string id)
        {
            int before=Task.Chapter;
            if(!Story.Advance(Plan,id)) return;
            if(id=="vent" && Plan.Route!=null && !Story.Completed.Contains("cell"))Story.Side.Add("Rhythm release");
            RefreshGates();
            AudioCue?.Invoke("Objective");
            Notify("Recorded   /   "+Plan.Steps.First(o=>o.Id==id).Task);
            if(Task.Chapter!=before){_pending=true;AudioCue?.Invoke("Chapter");}
        }
        public string Prompt(string id)
        {
            if(Ready(id) && (id is "cell" or "vent" or "bearing" or "listen" or "bus"))return "[E] "+Plan.Steps.First(o=>o.Id==id).Task;
            if(Ready(id)) return "[E] "+(id switch{"blackbox"=>"Flight recorder","kit"=>"Open VF-4 case","assay"=>"Test vascular link","coil"=>"Recover oscillator",_=>"Repair relay"});
            if(id=="nexus" || id=="uplink") return Ready("decision")?"[E] "+(id=="nexus"?"Examine Nexus":"Contact tender"):null;
            return Story.Completed.Contains(id) && id!="kit" && id!="coil"?"[E] Review record":null;
        }
        public bool Operate(string id)
        {
            if(!Live || !Body.Available || !Sites.ContainsKey(id) || Prompt(id)==null) return false;
            if(id=="nexus" || id=="uplink")
            {
                _site=id;
                if(!Story.Discoveries.Contains(id)){Story.Discoveries.Add(id);AudioCue?.Invoke("Discovery");}
                World.Player.Modal(true);_sim.Pause();return true;
            }
            var o=Plan.Steps.First(x=>x.Id==id);
            if(Ready(id))
            {
                if(id=="listen" && Story.Carrier!=Frequency){_tuning=true;_sim.Pause();World.Player.Modal(true);return true;}
                
                Credit(id);
                if(id=="kit" || id=="coil" || id=="cell") Sites[id].gameObject.SetActive(false);
            }
            Body.Read(id=="vent" && !Story.Completed.Contains("cell")?"The seal responds to the recorded tissue rhythm. The aerial still needs power.":o.Record);
            return true;
        }
        private void Update()
        {
            if(_loading || _error!=null || _summary) return;
            if(_film!=null)
            {
                if(_film.Tick(Time.unscaledDeltaTime))
                {
                    _film.Dispose();_film=null;_summary=true;
                }
                return;
            }
            if(_wake>0)
            {
                _wake=Mathf.Max(0,_wake-Time.unscaledDeltaTime);
                if(!_options.Motion)
                    World.Player.View.transform.localRotation=Quaternion.Euler(9*_wake/2.5f,-27*Mathf.SmoothStep(0,1,_wake/2.5f),0);
                if(_wake==0)
                {
                    if(Body.Weapons.Carried.Length==0)OpenRack();
                    else {Rack.Display(false);Resume();}
                    foreach(var id in new[]{"kit","coil"}) if(Story.Completed.Contains(id)) Sites[id].gameObject.SetActive(false);
                }
                return;
            }
            if(Body.Vitals.Dead)
            {
                _sim.Pause();Cursor.lockState=CursorLockMode.None;Cursor.visible=true;return;
            }
            if(_panel && _panel.Visible)
            {
                Departure.Preview=true;
                return;
            }
            if(ToolsInput())return;
            if(!Live || World.Player.Flying) return;
            Story.Seconds+=Time.deltaTime;
            if(!Body.Available) return;
            CheckShelf();
            var room=World.Regions.Current;
            if(room==null) return;
            if(room.Bounds.Contains(World.Player.transform.position+Vector3.up*.5f))
            {
                Visit(room);
                if(Ready("leave") && room.Id==1)Credit("leave");
                if(Ready("arrive") && room.Id==7)Credit("arrive");
            }
            if(Ready("survey") && (Bio.Observations.Count>0 || Bio.Examined.Any(x=>x))) Credit("survey");
            if(Ready("sample") && Bio.Found.Any(x=>x)) Credit("sample");
            if(Ready("study"))
            {
                bool feeding=Bio.Observations.Any(x=>x.EndsWith(" / Feed"));
                bool compared=Plan.Legacy || Bio.Observations.Count>0 || Bio.Examined.Count(x=>x)>=2;
                if(feeding || compared && Bio.Analyzed.Any(x=>x))Credit("study");
            }
            Milestones();
            if(_pending && Safe()) Save();
            if(Time.time>=_verifyAt)
            {
                _verifyAt=Time.time+2;
                RecoverStation();
            }
            if(Keyboard.current?.hKey.wasPressedThisFrame==true && !Story.Dismissed.Contains(TipId)) Story.Dismissed.Add(TipId);
        }
        private bool Safe()
        {
            var p=World.Player;
            return !World.Residents.Eco.Volley.Threatens(p.transform.position) && !Cinematic && !Body.Blocked && !p.Biology.Open && !p.Flying && p.Motor.Grounded && !p.Biology.Attacking && !p.Motor.Dashing && !p.Motor.IsCrouching &&
                World.State==GenerationState.Ready && World.Seed==Story.Seed && !Body.Vitals.Dead &&
                Checkpoint.Safe(p,p.transform.position) && !Body.Vitals.Effects.Active.Any() &&
                !World.Residents.All.Any(a=>!a.Life.Dead && a.Mind.Visible==Body.Vitals && (a.D.Predator || a.D.Territory>0) && Vector3.Distance(a.At,p.transform.position)<6);
        }
        public bool Save()
        {
            if(!Safe()){Notify("Stand clear of hazards and threats to save.");return false;}
            _pending=false;
            bool ok=Saves.Write(Checkpoint.Capture(this),out string msg);
            Notify(msg);return ok;
        }
        public void Reload()
        {
            if(!Saves.Read(out var data,out string error)){Notify(error);return;}
            _loading=true;Departure.Launch(data.Story.Seed,data,Departure.Preview);
        }
        public void Home()
        {
            _loading=true;Departure.Story=null;Departure.Restore=null;Departure.Preview=false;
            UnityEngine.SceneManagement.SceneManager.LoadSceneAsync("MainMenu");
        }
        public bool Conclude(Conclusion choice)
        {
            if(choice.Site!=_site || !Story.Resolve(Plan,choice,Bio)) return false;
            _site=null;AudioCue?.Invoke(choice.Id);
            _film=new Sequence(World.Player.View,Plan,_options,choice.Id,World.Graph.Exit.Center);
            return true;
        }
    }
}
