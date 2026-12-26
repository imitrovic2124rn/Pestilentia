using UnityEngine;
using UnityEngine.InputSystem;
using Pestilentia.Rendering;

namespace Pestilentia.Campaign
{
    public sealed class Sequence
    {
        private readonly StageArt _set=new();
        private readonly Camera _cam;
        private readonly Expedition _plan;
        private readonly FlightOptions _options;
        private readonly string _ending;
        private readonly Vector3 _origin;
        private float _held,_fade;
        private string _line;
        private int _beat=-1;
        public float Timecode {get;private set;}
        public event System.Action<string> Cue;
        public Sequence(Camera camera,Expedition plan,FlightOptions options,string ending=null,Vector3 origin=default)
        {
            _cam=camera;_plan=plan;_options=options;_ending=ending;_origin=origin;
            if(ending==null)
            {
                _set.Vessel();_set.Canopy();
                camera.backgroundColor=new(.009f,.013f,.025f);
                camera.GetComponent<RetroView>().RegionalDensity=.06f;
            }
            else
            {
                _set.Recovery();_set.Root.position=origin;
                if(ending=="EXODUS"){_set.Canopy();_set.Surface.localPosition=new(0,65,0);}
                camera.transform.SetParent(null,true);
            }
            Tick(0);
        }
        public void Dispose()=>_set.Dispose();
        public bool Tick(float dt)
        {
            Timecode+=dt;
            var k=Keyboard.current;
            _held=k!=null && k.spaceKey.isPressed?_held+dt:0;
            float length=_ending==null?_plan.Beat[^1]:_plan.EndSeconds;
            if(_held>=1 || Timecode>=length || Debug.isDebugBuild && k!=null && k.f9Key.wasPressedThisFrame) return true;
            _fade=Mathf.Clamp01(Mathf.Max(1-Timecode,Timecode-length+1));
            if(_ending==null) Opening();else Finale(Timecode/length);
            return false;
        }
        private void Pose(Vector3 pos,Vector3 at,float roll=0)
        {
            _cam.transform.SetPositionAndRotation(_origin+pos,Quaternion.LookRotation(at-pos)*Quaternion.Euler(0,0,_options.Motion?0:roll));
        }
        private void Opening()
        {
            float t=Timecode;
            int i=0;while(t>=_plan.Beat[i])i++;
            float start=i==0?0:_plan.Beat[i-1];
            float u=(t-start)/(_plan.Beat[i]-start);
            if(i!=_beat){_beat=i;Cue?.Invoke(new[]{"Survey","Alarm","Evacuation","Launch","Entry","Impact"}[i]);}
            bool alarm=i>0;
            _set.Light.color=alarm?new Color(1,.38f,.18f):new Color(.76f,.88f,1);
            _set.Light.intensity=i==1 && u<.18f && !_options.Flash?.14f:1.3f;
            _set.Hatch.localPosition=Vector3.up*3.6f*Mathf.Clamp01((t-21)/4);
            _set.Restraint.localPosition=Vector3.down*.9f*(1-Mathf.Clamp01((t-29)/2));
            _set.Dust.gameObject.SetActive(i==1 && !_options.Flash);
            _set.Dust.localPosition=new(.94f,3.25f-2.7f*Mathf.Repeat(u*2,1),6.8f+4*u);
            bool low=t>=55;
            _set.Surface.gameObject.SetActive(low);
            _set.Planet.gameObject.SetActive(i>=3 && !low);
            if(low)
            {
                float drop=Mathf.InverseLerp(55,62,t);
                _set.Surface.localPosition=new(0,Mathf.Lerp(-17,-.6f,drop),Mathf.Lerp(26,16,drop));
                _cam.backgroundColor=new(.23f,.31f,.29f);
                _fade=Mathf.Max(_fade,1-(t-55)*2);
            }
            else if(t>54.5f) _fade=(t-54.5f)*2;
            _set.Tender.gameObject.SetActive(i==2);
            _set.Tender.position=new(-15+Mathf.Clamp01((t-31)/5)*9,1,18+u*5);
            _set.Tender.rotation=Quaternion.Euler(0,58,0);
            _set.Display.text=i<3?"POD 17    /    SEALED":i==3?(u<.33f?"EVAC   074   118":"ERROR   907   661"):"ALT    "+Mathf.RoundToInt((1-u)*7400);
            switch(i)
            {
                case 0:
                    Pose(new(-.54f,1.61f,.16f+u*1.7f),Vector3.Lerp(new(-1.58f,1.48f,2.42f),new(.56f,1.58f,10),u*u));
                    _line=u<.45f?"ASTRONAUT   /   SCIENCE WATCH      03":"Deep-field survey   /   Sample carousel sealed";
                    break;
                case 1:
                    Pose(new(0,1.58f,1.86f+u*5.54f),new(.16f,1.58f,12),Mathf.Sin(t*3)*2);
                    _line=u<.33f?"BUS FAILURE    /    Cause unresolved":u<.66f?"Navigation network offline":"EVACUATE    /    Follow amber lights to Pod 17";break;
                case 2:
                    if(t<31) Pose(new(0,1.56f,Mathf.Lerp(7.4f,13.05f,(t-24)/7)),new(0,1.47f,15));
                    else Pose(new(-9,3,12),new(-13+u*3,1,21),-5);
                    _line=t<31?"Restraints engaged   /   Emergency kit aboard":"POD 17    /    Separation confirmed";break;
                case 3:
                case 4:
                    float travel=Mathf.InverseLerp(36,62,t);
                    _set.Planet.position=new(6*(1-travel),-2,39);
                    _set.Planet.localScale=Vector3.one*(3+20*travel);
                    _set.Planet.rotation=Quaternion.Euler(0,t*.7f,0);
                    Pose(new(0,1.57f,13.01f),new(0,1.45f,16),i==4?Mathf.Sin(t*6)*1.65f:0);
                    _line=i==3?(u<.25f?"Emergency route calculated":u<.55f?"Coordinate mismatch   /   Correction failed":"Destination unknown   /   Guidance lost"):
                        u<.6f?"Atmospheric entry    /    Manual control unavailable":"BRACE    /    Descent uncontrolled";
                    if(i==4)
                    {
                        _cam.GetComponent<RetroView>().RegionalDensity=low?.94f:.06f+u*u*.5f;
                        _set.Light.color=Color.Lerp(new(.55f,.75f,.53f),new(1,.48f,.22f),u);
                    }
                    break;
                default:
                    _fade=Mathf.Clamp01(.42f+u*4);
                    Pose(new(0,1.46f,13.06f),new(0,1.05f,16),4);
                    _line=u<.36f?"IMPACT    /    Vital signal lost":"";break;
            }
        }
        private void Finale(float u)
        {
            bool root=_ending=="SYMBIOSIS",leave=_ending=="EXODUS";
            _set.Tender.gameObject.SetActive(!root);
            _set.Lock.gameObject.SetActive(!leave);
            _set.Tender.localPosition=new(0,4.15f,1+Mathf.Min(u,.35f)*3);
            if(!leave && u>.34f) _set.Tender.gameObject.SetActive(false);
            _set.Lock.localPosition=new(-1.22f,0,-1.22f);
            _set.Lock.localScale=Vector3.one*(.1f+u*1.9f+(_options.Motion?0:Mathf.Sin(Timecode*2)*.05f));
            if(root)Pose(new(.6f-u,1.6f,1.9f-u),new(-1.22f,1.2f+u*2,-1.22f));
            else
            {
                _fade=Mathf.Max(_fade,1-Mathf.Abs(u-.34f)*26);
                if(u<.34f) Pose(new(.28f,1.6f,-2.5f),new(0,2.8f,1+u*3));
                else if(leave)
                {
                    float lift=(u-.34f)*36;
                    _set.Tender.localPosition=new(0,72+lift,4);
                    Pose(new(-6,70+lift*.84f,-5),new(0,70+lift*.67f,5));
                }
                else Pose(new(.55f,1.5f,2),new(-1.22f,1.35f,-1.22f));
            }
            _line=u>.68f?System.Array.Find(_plan.Endings,c=>c.Id==_ending).Final:
                root?"I open the seal. The strands close the gap.":leave?"Recovery cradle locked    /    Ascent":"Telemetry delivered    /    Recall declined";
        }
        public void Draw()
        {
            GUI.depth=-300;
            ConsoleUI.Shade(new(0,0,Screen.width,Screen.height),_fade);
            float y=Screen.height-88;
            ConsoleUI.Shade(new(0,y,Screen.width,88),.96f);
            var style=new GUIStyle(GUI.skin.label){alignment=TextAnchor.MiddleCenter,fontSize=Mathf.Clamp(Screen.width/70,13,22),wordWrap=true};
            style.normal.textColor=new(1,.78f,.5f);
            GUI.Label(new(10,y,Screen.width-20,52),_line,style);
            GUI.Label(new(Screen.width/2-90,y+52,220,24),"Hold Space to skip    "+Mathf.RoundToInt(_held*100)+"%");
        }
    }
}