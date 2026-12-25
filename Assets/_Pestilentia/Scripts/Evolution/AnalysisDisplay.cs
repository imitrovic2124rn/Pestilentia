using UnityEngine;
using Pestilentia.Ecology;
using System.Linq;

namespace Pestilentia.Evolution
{
    public sealed partial class PlayerEvolution
    {
        private Vector2 _scroll,_choices;
        private static readonly Color Mint=new(.59f,.93f,.74f),Amber=new(1,.72f,.36f);
        private static void Plate(float x,float y,float w,float h,Color color)
        {
            var old=GUI.color;GUI.color=color;GUI.DrawTexture(new Rect(x,y,w,h),Texture2D.whiteTexture);GUI.color=old;
        }
        private string Slot(int i)
        {
            var p=State.Slots[i];
            float time=State.Cooldown[(int)p];
            return (i==0?"Q  ":"G  ")+(p==Power.None?"-":p+" "+(time>0?time.ToString("F1")+"s":Ready(p)?"OK":"LOW"));
        }
        private void OnGUI()
        {
            if(!Pilot || User.Blocked || Pilot.Flying || _panel && _panel.Visible) return;
            if(Open){Analysis();return;}
            if(Event.current.type!=EventType.Repaint) return;
            if(EchoTime>0 && User.Ecology!=null)
            foreach(var a in User.Ecology.Pop.All) if(Detect(a))
            {
                var p=Pilot.View.WorldToViewportPoint(a.Eye);
                if(p.z<=0) continue;
                float x=p.x*Screen.width,y=(1-p.y)*Screen.height;
                for(int j=-1;j<=1;j+=2) Plate(x+15*j,y-7,3,14,Mint);
            }
            float cx=Screen.width*.5f,cy=Screen.height*.5f;
            if(Metabolic)
            {
                Plate(14,12,346,46,new Color(.02f,.055f,.052f,.94f));
                Plate(20,39,326*State.Energy/Max,4,Mint);
                GUI.Label(new Rect(22,15,336,25),$"BIO  {State.Energy:F0}    {Slot(0)}     {Slot(1)}");
                GUI.Label(new Rect(18,58,320,30),(Pilot.Motor.Dashing?"DASH   ":"")+(EchoTime>0?$"ECHO {EchoTime:F1}   ":"")+
                    (CloudTime>0?$"CLOUD {CloudTime:F1}   ":"")+(_healing?"REPAIR":""));
            }
            if(Scanning)
            {
                Plate(cx-125,cy+85,250,36,new Color(0,.04f,.04f,.94f));
                GUI.Label(new Rect(cx-115,cy+90,240,24),Science.Label??$"VF-4   /   seek tissue within {Profile.Range} m");
                Plate(cx-122,cy+115,244*Science.Progress,3,Mint);
            }
        }
        private void Analysis()
        {
            var old=GUI.matrix;
            int depth=GUI.depth;GUI.depth=-50;
            float s=Mathf.Min(Screen.width/960f,Screen.height/540f);
            GUI.matrix=Matrix4x4.TRS(new Vector3((Screen.width-944*s)/2,(Screen.height-524*s)/2,0),Quaternion.identity,Vector3.one*s);
            Plate(0,0,944,524,new Color(.025f,.055f,.061f,.99f));
            Plate(0,0,944,4,Mint);
            var title=new GUIStyle(GUI.skin.label){fontStyle=FontStyle.Bold,fontSize=17};
            title.normal.textColor=Mint;
            GUI.Label(new Rect(20,14,480,32),"BIOLOGICAL ANALYSIS    /    VF-4",title);
            GUI.Label(new Rect(370,14,450,30),$"ASSIMILATION   {State.Assimilation}   {Profile.Stages[Stage]}     Human {Human:P0}   Alien {Alien:P0}");
            if(GUI.Button(new Rect(839,12,87,27),"B   Close")) Close();
            GUILayout.BeginArea(new Rect(18,54,388,450));
            _scroll=GUILayout.BeginScrollView(_scroll);
            GUILayout.Label("01   /   FIELD RECORD",title);
            if(_change!=null) GUILayout.Label("INTEGRATED   /   "+_change,title);
            GUILayout.Label("V   Toggle scanner. Track a living target, cast or colony.\nE   Collect nearby tissue. Analyze a matching sample.");
            foreach(string obs in State.Observations) GUILayout.Label(obs);
            GUILayout.Space(8);GUILayout.Label("02   /   SPECIMENS     +     RESEARCH",title);
            for(int i=0;i<Profile.Samples.Length;i++)
            {
                if(!State.Found[i] && !State.Examined[i]) continue;
                var t=Profile.Samples[i];
                GUILayout.BeginHorizontal();
                GUILayout.Label($"{t.Title}   {State.Stock[i]} / {t.Limit}");
                if(!State.Examined[i]) GUILayout.Label("Needs scan");
                else if(State.Analyzed[i]) GUILayout.Label("Analyzed");
                else if(State.Stock[i]==0) GUILayout.Label("Needs sample");
                else if(GUILayout.Button("Analyze")){State.Analyze(t.Id);Signal("Discovery");}
                GUILayout.EndHorizontal();
                if(State.Examined[i]) GUILayout.Label(t.Source+"   /   "+t.Significance);
                var matches=Profile.Traits.Where(x=>State.Known(x) && x.Samples.Contains(t.Id)).Select(x=>x.Title);
                if(matches.Any()) GUILayout.Label("Compatible   "+string.Join(", ",matches));
            }
            GUILayout.EndScrollView();GUILayout.EndArea();
            Plate(419,55,1,446,Mint*.54f);
            GUILayout.BeginArea(new Rect(438,54,486,458));
            _choices=GUILayout.BeginScrollView(_choices);
            GUILayout.Label("03   /   ADAPTATIONS     + owned    * ready",title);
            var known=Profile.Traits.Where(State.Known).ToArray();
            if(known.Length==0) GUILayout.Label("Awaiting first tissue scan.");
            int oldChoice=_selection;
            if(known.Length>0)
            {
                _selection=GUILayout.SelectionGrid(Mathf.Min(_selection,known.Length-1),known.Select(x=>(State.Has(x.Id)?"+ ":State.Missing(x,Profile)==null?"* ":"")+x.Title).ToArray(),2,GUILayout.Height(26*((known.Length+1)/2)));
                if(oldChoice!=_selection) _confirm=false;
                var d=known[_selection];
                GUILayout.Label($"{d.Origin}  /  {d.Category}    +{d.Points} assimilation",title);
                GUILayout.Label(d.Description);
                GUI.contentColor=Mint;GUILayout.Label("+  "+d.Benefit);
                GUI.contentColor=Amber;GUILayout.Label("-  "+d.Cost);GUI.contentColor=Color.white;
                string Items(Tissue[] types)=>string.Join(", ",types.Select(t=>Profile.Samples[(int)t].Title));
                GUILayout.Label("Study   "+Items(d.Research)+"\nSpend   "+Items(d.Samples));
                string Names(Trait[] ids)=>ids.Length==0?"none":string.Join(", ",ids.Select(t=>Profile.Traits.First(x=>x.Id==t)).Select(x=>State.Known(x)?x.Title:"unknown"));
                GUILayout.Label("Requires "+Names(d.Requires)+"    Conflicts "+Names(d.Excludes));
                if(d.Synergy.Length>0 && d.Synergy.All(State.Has)) GUILayout.Label("Mycelial synergy   /   absorption +25%");
                if(d.Threshold>0) GUILayout.Label($"{d.Threshold}+ assimilation, {d.Observations} behaviors, {string.Join(", ",d.Categories)}");
                if(d.Ability!=Power.None) GUILayout.Label($"{d.Ability}    {d.Energy} energy    {d.Seconds}s    recharge {d.Cooldown}s");
                string missing=State.Missing(d,Profile);
                if(missing==null)
                {
                    if(!_confirm){if(GUILayout.Button("Review permanent integration")) _confirm=true;}
                    else
                    {
                        GUILayout.BeginHorizontal();
                        if(GUILayout.Button($"Confirm permanent change   /   {State.Assimilation} > {Mathf.Min(100,State.Assimilation+d.Points)}")) Adopt(d,true);
                        if(GUILayout.Button("Cancel")) _confirm=false;
                        GUILayout.EndHorizontal();
                    }
                }
                else GUILayout.Label(missing);
                if(State.Has(d.Id) && d.Ability!=Power.None)
                {
                    GUILayout.BeginHorizontal();
                    for(int i=0;i<Mathf.Min(2,Profile.Slots);i++)
                    {
                        if(!GUILayout.Button((State.Slots[i]==d.Ability?"Remove ":"Assign ")+(i==0?"Q":"G"))) continue;
                        int j=System.Array.IndexOf(State.Slots,d.Ability);
                        if(j>=0) State.Slots[j]=Power.None;
                        if(j!=i) State.Slots[i]=d.Ability;
                    }
                    GUILayout.EndHorizontal();
                }
            }
            GUILayout.EndScrollView();
            if(Metabolic) GUILayout.Label($"BIO {State.Energy:F0}/{Max:F0}     {Slot(0)}     {Slot(1)}     F   Absorb");
            GUILayout.EndArea();
            GUI.matrix=old;GUI.depth=depth;
        }
    }
}