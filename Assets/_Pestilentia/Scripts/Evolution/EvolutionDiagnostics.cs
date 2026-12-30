using UnityEngine;
using System.Linq;
using Pestilentia.Survival;

namespace Pestilentia.Evolution
{
    public sealed partial class PlayerEvolution
    {
        private bool _expanded,_inspect;
        private int _test;
        private void Grant(MutationDefinition d)
        {
            foreach(var t in d.Research){State.Examined[(int)t]=State.Analyzed[(int)t]=true;}
            foreach(var t in d.Samples) Store(t,1);
            while(State.Observations.Count<d.Observations) State.Observations.Add("DEV record "+State.Observations.Count);
        }
        public void TestBuild(bool high)
        {
            if(!Debug.isDebugBuild) return;
            _session=new Progression{Energy=Profile.Capacity};
            Infinite=false;
            if(high) foreach(var d in Profile.Traits){Grant(d);State.Integrate(d,Profile,true,true);}
            Rebind();
        }
        private bool _scanTools,_showCone;
        private void ScannerTools()
        {
            if(GUILayout.Button("VF-4   /   SCANNER"))_scanTools=!_scanTools;
            if(!_scanTools)return;
            GUILayout.Label($"{InstrumentState}   Travel {Travel:P0}   Scan {Science.Progress:P0}\n{Science.Label}  {Science.Subject?.name}\n{Science.Details}");
            if(Science.Progress>0)
                GUILayout.Label($"Distance {Vector3.Distance(Pilot.View.transform.position,Science.Point):F1} m   Visible {Science.Loss==0}   Confidence {Science.Confidence:P0}\nGrace {Mathf.Max(0,Profile.GraceSeconds-Science.Loss):F2}s");
            float Tune(string key,float value,float min,float max)
            {
                return Pestilentia.Campaign.FieldUI.Row(key,value,min,max);
            }
            Profile.Range=Tune("Range",Profile.Range,3,20);
            Profile.AcquireDegrees=Tune("Acquire",Profile.AcquireDegrees,3,16);
            Profile.RetainDegrees=Tune("Retain",Profile.RetainDegrees,Profile.AcquireDegrees,40);
            Profile.GraceSeconds=Tune("Grace",Profile.GraceSeconds,0,2);
            Profile.DecaySeconds=Tune("Decay",Profile.DecaySeconds,.15f,4);
            Profile.SwitchMargin=Tune("Switch margin",Profile.SwitchMargin,0,1);
            Profile.DrawSeconds=Tune("Draw",Profile.DrawSeconds,.15f,1.6f);
            Profile.StowSeconds=Tune("Holster",Profile.StowSeconds,.15f,1.6f);
            for(int i=0;i<Profile.SurveySeconds.Length;i++)
                Profile.SurveySeconds[i]=Tune(((Ecology.Species)i).ToString(),Profile.SurveySeconds[i],.5f,5);
            if(GUILayout.Button(_requested?"Preview holster":"Preview draw"))ToggleScanner();
            if(GUILayout.Button("Reset equipment"))CancelScanner();
            _showCone=GUILayout.Toggle(_showCone,"Scene view tracking cones");
        }
        private void OnDrawGizmos()
        {
            if(!_showCone || !Pilot)return;
            var eye=Pilot.View.transform;
            foreach(float degrees in new[]{Profile.AcquireDegrees,Profile.RetainDegrees})
            {
                Gizmos.color=degrees==Profile.AcquireDegrees?Color.green:Color.yellow;
                for(int j=0;j<12;j++)
                    Gizmos.DrawRay(eye.position,eye.rotation*Quaternion.Euler(0,0,j*30)*Quaternion.Euler(degrees,0,0)*Vector3.forward*Profile.Range);
            }
            if(Science.Progress>0)Gizmos.DrawLine(eye.position,Science.Point);
        }
        private void Developer()
        {
            if(Debug.isDebugBuild)ScannerTools();
            if(!Debug.isDebugBuild) return;
            if(GUILayout.Button("EVOLUTION   /   DEV overrides")) _expanded=!_expanded;
            if(!_expanded) return;
            GUILayout.Label("V scan    E collect    B analyze\nQ / G abilities    F absorb");
            GUILayout.Label($"{State.Assimilation} / {Profile.Stages[Stage]}    Human {Human:F2} alien {Alien:F2}\nEnergy {State.Energy:F2}/{Max}   {Slot(0)}  {Slot(1)}");
            GUILayout.Label(string.Join(", ",State.Observations));
            foreach(var s in Profile.Samples) GUILayout.Label($"{s.Title} {State.Stock[(int)s.Id]}  {(State.Analyzed[(int)s.Id]?"analyzed":State.Examined[(int)s.Id]?"scanned":"-")}");
            _test=GUILayout.SelectionGrid(_test,Profile.Traits.Select(x=>x.Id.ToString()).ToArray(),3);
            var d=Profile.Traits[_test];
            foreach(var t in Profile.Traits) GUILayout.Label($"{t.Id} / {State.Missing(t,Profile)??"available"}  {(t.Ability==Power.None?"":t.Ability+" CD "+State.Cooldown[(int)t.Ability].ToString("F1"))}");
            if(GUILayout.Button("Add specimens")) foreach(var s in Profile.Samples) Store(s.Id,1);
            if(GUILayout.Button("Complete research")) foreach(var t in d.Research) State.Examined[(int)t]=State.Analyzed[(int)t]=true;
            if(GUILayout.Button("Unlock / grant requirements"))
            {
                if(d.Id==Trait.Signature)
                    foreach(var t in Profile.Traits.Take(4)) if(!State.Has(t.Id)){Grant(t);Adopt(t,true,true);}
                Grant(d);
            }
            if(GUILayout.Button("Acquire selected")) Adopt(d,true,true);
            if(GUILayout.Button("Human / reset progression")) TestBuild(false);
            if(GUILayout.Button("Assimilated / full test build")) TestBuild(true);
            int value=Mathf.RoundToInt(Pestilentia.Campaign.FieldUI.Row("Integration",State.Assimilation,0,100));
            if(value!=State.Assimilation){State.Set(Profile,value);Apply();}
            if(GUILayout.Button("Restore energy")) State.Energy=Max;
            Infinite=GUILayout.Toggle(Infinite,"Infinite energy");
            if(GUILayout.Button("Clear cooldowns")) System.Array.Clear(State.Cooldown,0,4);
            if(d.Ability!=Power.None && Ready(d.Ability) && GUILayout.Button("Close panel and activate "+d.Ability))
            {
                _panel.Close();Pilot.Modal(false);Activate(d.Ability);
            }
            bool show=GUILayout.Toggle(Visuals,"Transformation visible");
            if(show!=Visuals){Visuals=show;_rig.Build();}
            _inspect=GUILayout.Toggle(_inspect,"Inspect modifier stack");
            if(_inspect)
            {
                var m=Pilot.Motor;var p=Pilot.Settings;var h=User.Vitals;
                GUILayout.Label($"Human sprint {p.Sprint} walk {p.Walk} jump {p.JumpHeight} HP {User.Profile.MaxHealth}");
                foreach(var t in Profile.Traits.Where(x=>State.Has(x.Id)))
                {
                    string Describe(Factors f)
                    {
                        string text="";
                        void Add(string label,float value,float baseline=1)
                        {
                            if(value!=baseline) text+=$"  {label} {(baseline==1?"x":"")}{value:0.##}";
                        }
                        Add("speed",f.Speed);Add("sprint",f.Sprint);Add("jump",f.Jump);Add("air",f.Air);
                        Add("accel",f.Acceleration);Add("noise",f.Noise);Add("landing",f.Fall);Add("yield",f.Recovery);
                        Add("kinetic",f.Kinetic,0);Add("impact",f.Impact,0);Add("biological",f.Biological,0);
                        Add("corrosive",f.Corrosive,0);Add("toxic",f.Toxic,0);Add("exposure",f.Exposure,0);
                        Add("HP",f.Health,0);Add("capacity",f.Capacity,0);Add("affinity",f.Affinity,0);
                        return text;
                    }
                    GUILayout.Label(t.Title+" +"+State.Contributions[State.Owned.IndexOf(t.Id)]+" assimilation\n"+Describe(t.Passive));
                    if(t.Synergy.Length>0 && t.Synergy.All(State.Has)) GUILayout.Label("Synergy "+Describe(t.Bonus));
                }
                foreach(var effect in h.Effects.Active) GUILayout.Label($"{effect.Kind} {effect.Remaining:F1}s intensity {effect.Intensity:F1}");
                GUILayout.Label($"Other active speed x{m.Factors.Speed/Stats.Speed:F2}\nFinal sprint {p.Sprint*m.Factors.Speed*m.SprintScale:F2} walk {p.Walk*m.Factors.Speed:F2} jump {p.JumpHeight*m.Factors.Jump:F2}\nAccel {p.Acceleration*m.Factors.Acceleration:F2} air {p.Air*m.Factors.Air:F2} noise x{Noise:F2}\nHP {h.Maximum} exposure {h.Exposure.Effective:P0} affinity {Stats.Affinity:F2}\nSprint drain {(State.Has(Trait.Muscle)?Profile.SprintDrain:0)}/s   repair {(State.Has(Trait.Repair)?Profile.HealCost:0)}/HP");
                foreach(DamageType type in System.Enum.GetValues(typeof(DamageType))) GUILayout.Label(type+"   "+h.Reduction(type).ToString("P1"));
            }
            var world=User.Ecology?.Pop.World;
            if(!world || world.gameObject.scene.name!="Evolution_Lab") return;
            string[] stations={"A   Field observation","B   Integration","C   Dash corridor","D   Hazard basin","E   Recognition","F   Colony supply"};
            int[] rooms={1,0,2,5,6,4};
            for(int i=0;i<6;i++) if(GUILayout.Button(stations[i])) world.Go(rooms[i]);
            foreach(var k in new[]{DamageType.Kinetic,DamageType.Corrosive,DamageType.Toxic})
                if(GUILayout.Button("Test 20 "+k)) User.Vitals.Apply(new DamageInfo(20,k,this,id:"Lab"));
            if(GUILayout.Button("Exposure +30")) User.Vitals.Exposure.Change(30);
        }
    }
}
