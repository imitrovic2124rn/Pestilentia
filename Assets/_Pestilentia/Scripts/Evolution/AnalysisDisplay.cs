using UnityEngine;
using UnityEngine.InputSystem;
using Pestilentia.Campaign;
using Pestilentia.Ecology;
using System.Linq;

namespace Pestilentia.Evolution
{
    public sealed partial class PlayerEvolution
    {
        private int _section;
        private Vector2 _scroll,_choices,_detail;
        internal string Controls=>$"{_input["Analysis"].GetBindingDisplayString()} assign powers    {Key(0)} / {Key(1)} activate    {_input["Metabolize"].GetBindingDisplayString()} absorb";
        private string Key(int i)=>_input[i==0?"Adaptation1":"Adaptation2"].GetBindingDisplayString();
        private void Diagram(MutationDefinition d)
        {
            var r=GUILayoutUtility.GetRect(250,94);
            FieldUI.Fill(r,FieldUI.Ink);
            for(int k=0;k<9;k++)FieldUI.Fill(new Rect(r.x+15+k*30,r.y,1,r.height),new Color(.5f,.6f,.5f,.09f));
            int arms=3+(int)d.Id%6;
            for(int i=0;i<180;i++)
            {
                float a=i*Mathf.PI/90;
                float radius=24+13*Mathf.Cos(arms*a)+3*Mathf.Sin((int)d.Id*3*a);
                var p=r.center+new Vector2(Mathf.Sin(a),Mathf.Cos(a))*radius;
                FieldUI.Fill(new Rect(p.x,p.y,2,2),State.Has(d.Id)?FieldUI.Gold:Mint);
            }
        }
        private static readonly Color Mint=new(.59f,.93f,.74f),Amber=new(1,.72f,.36f);
        private static void Plate(float x,float y,float w,float h,Color color)
        {
            var old=GUI.color;GUI.color=color;GUI.DrawTexture(new Rect(x,y,w,h),Texture2D.whiteTexture);GUI.color=old;
        }
        private string Slot(int i)
        {
            var p=State.Slots[i];
            float time=State.Cooldown[(int)p];
            return (Key(i)+"  ")+(p==Power.None?"-":p+" "+(time>0?time.ToString("F1")+"s":Ready(p)?"OK":"LOW"));
        }
        private void OnGUI()
        {
            if(!Pilot || Pilot.CampaignRun && Pilot.CampaignRun.Cinematic || User.Blocked || Pilot.Flying || _panel && _panel.Visible) return;
            FieldUI.Apply();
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
            if(Metabolic && !Scanning)
            {
                float bottom=Screen.height-(Screen.width<1020?159:80);
                Plate(cx-172,bottom,344,46,FieldUI.Ink);
                Plate(cx-163,bottom+32,326*State.Energy/Max,4,Mint);
                GUI.Label(new Rect(cx-163,bottom+4,336,25),$"BIO  {State.Energy:F0}    {Slot(0)}     {Slot(1)}");
                GUI.Label(new Rect(cx-163,bottom+40,320,30),(Pilot.Motor.Dashing?"DASH   ":"")+(EchoTime>0?$"ECHO {EchoTime:F1}   ":"")+
                    (CloudTime>0?$"CLOUD {CloudTime:F1}   ":"")+(_healing?"REPAIR":""));
            }
            if(Scanning)
            {
                float width=Mathf.Min(395,Screen.width-24),left=Screen.width-width-12;
                var eco=User.Ecology;
                var room=eco?.Pop.World.Regions.Current;
                string context=room==null?"Survey mode":eco.Pop.World.Environment.HabitatName(room);
                Plate(left,16,width,117,FieldUI.Ink);
                GUI.Label(new Rect(left+10,21,width-20,22),"VF-4    /    "+InstrumentState+"     •     "+context);
                GUI.Label(new Rect(left+10,45,width-20,24),Science.Label??$"Seek biological activity within {Profile.Range} m");
                float pressure=room!=null && room.Id<eco.Regions.Length?eco.Regions[room.Id].Pressure:0;
                string stress=pressure>.7f?"High":pressure>.38f?"Moderate":"Low";
                GUI.Label(new Rect(left+10,69,width-20,50),Science.Details??(room==null?"":$"Local habitat   /   {eco.Pop.World.Environment.Zone(room).Cover}    •    {room.Role}\nResource pressure   /   {stress}"));
                Plate(left+8,120,width-16,3,new Color(.23f,.32f,.28f));
                Plate(left+8,120,(width-16)*Science.Progress,3,Science.Loss>0?FieldUI.Gold:Mint);
                Plate(cx-5,cy,11,1,Mint);Plate(cx,cy-5,1,11,Mint);
                if(Science.Progress>0 && Science.Loss<=0)
                {
                    var p=Pilot.View.WorldToScreenPoint(Science.Point);
                    float x=p.x,y=Screen.height-p.y;
                    if(p.z>0)for(int i=-1;i<=1;i+=2)
                    {
                        Plate(x+18*i,y-8,2,16,Mint);
                        Plate(x+15*i-3,y-8,7,2,Mint);
                    }
                }
            }
        }
        private void Analysis()
        {
            var old=GUI.matrix;
            int depth=GUI.depth;GUI.depth=-50;
            float s=Mathf.Min(Screen.width/960f,Screen.height/540f);
            GUI.matrix=Matrix4x4.TRS(new Vector3((Screen.width-944*s)/2,(Screen.height-524*s)/2,0),Quaternion.identity,Vector3.one*s);
            Plate(0,0,944,524,FieldUI.Ink);
            Plate(0,0,944,4,Mint);
            if(_archive){ArchiveView();GUI.matrix=old;GUI.depth=depth;return;}
            if(GUI.Button(new Rect(260,12,101,27),"Xenobiology")) _archive=true;
            var title=new GUIStyle(GUI.skin.label){fontStyle=FontStyle.Bold,fontSize=17};
            title.normal.textColor=Mint;
            GUI.Label(new Rect(20,14,480,32),"BIOLOGICAL ANALYSIS",title);
            GUI.Label(new Rect(370,14,450,30),$"ASSIMILATION   {State.Assimilation}   {Profile.Stages[Stage]}     Human {Human:P0}   Alien {Alien:P0}");
            if(GUI.Button(new Rect(839,12,87,27),"B   Close")) Close();
            GUILayout.BeginArea(new Rect(18,54,266,450));
            _scroll=GUILayout.BeginScrollView(_scroll);
            _section=Pestilentia.Campaign.FieldUI.Segments(_section,new[]{"Samples","Journal","Life"});
            GUILayout.Space(10);
            if(_section==1 && Pilot.CampaignRun) Pilot.CampaignRun.Journal();
            GUILayout.Label("01   /   FIELD RECORD",title);
            if(_change!=null) GUILayout.Label("INTEGRATED   /   "+_change+"\nReopen with "+_input["Analysis"].GetBindingDisplayString()+" to review or change slots.",title);
            GUILayout.Label("V   Toggle scanner. Track a living target, cast or colony.\nE   Collect nearby tissue. Analyze a matching sample.");
            if(_section==2)
            {
                if(State.Observations.Count==0)GUILayout.Label("Observe living residents with the scanner.");
                foreach(string obs in State.Observations) GUILayout.Label(obs);
            }
            if(_section==0)
            {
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
            }
            GUILayout.EndScrollView();GUILayout.EndArea();
            Plate(294,55,1,446,Mint*.54f);
            GUILayout.BeginArea(new Rect(306,54,305,458));
            _choices=GUILayout.BeginScrollView(_choices);
            GUILayout.Label("03   /   ADAPTATIONS",title);
            var known=Profile.Traits.Where(State.Known).ToArray();
            if(known.Length==0) GUILayout.Label("Scan a living organism or a tissue cast with [ V ] to reveal its adaptations.");
            int oldChoice=_selection;
            if(known.Length>0)
            {
                string Entry(MutationDefinition item)
                {
                    int slot=item.Ability==Power.None?-1:System.Array.IndexOf(State.Slots,item.Ability);
                    string prefix=slot>=0?"[ "+Key(slot)+" ]":State.Has(item.Id)?"OWNED":State.Missing(item,Profile)==null?"READY":"STUDY";
                    return prefix+"    /    "+item.Title;
                }
                _selection=GUILayout.SelectionGrid(Mathf.Min(_selection,known.Length-1),known.Select(Entry).ToArray(),1,GUILayout.Height(32*known.Length));
                if(oldChoice!=_selection){_confirm=false;_detail=Vector2.zero;}
                GUILayout.EndScrollView();GUILayout.EndArea();
                Plate(621,55,1,446,Mint*.54f);
                GUILayout.BeginArea(new Rect(633,54,293,458));
                _detail=GUILayout.BeginScrollView(_detail);
                var d=known[_selection];
                GUILayout.Label(d.Title,title);
                if(_change!=null && _change.StartsWith(d.Title))GUILayout.Label("INTEGRATED   /   "+(d.Ability==Power.None?"Passive effect applied.":"Review your assigned control below."));
                Diagram(d);
                int assigned=System.Array.IndexOf(State.Slots,d.Ability);
                GUILayout.Label(d.Ability==Power.None?"PASSIVE   /   Automatic on integration":
                    $"ACTIVE   /   {d.Energy} energy   /   {d.Cooldown}s recharge\n"+(assigned>=0?$"Press [ {Key(assigned)} ] to activate":$"Assign to [ {Key(0)} ] or [ {Key(1)} ] after integration"));
                GUILayout.Label($"{d.Origin}  /  {d.Category}    +{d.Points} assimilation",title);
                GUILayout.Label(d.Description);
                if(d.Ability==Power.Dash)GUILayout.Label($"Burst up to {Profile.DashDistance} m. Move to direct the dash.");
                if(d.Ability==Power.Echo)GUILayout.Label($"Marks moving organisms within {d.Radius} m and line of sight.");
                if(d.Ability==Power.Spores)GUILayout.Label($"Creates a {d.Radius} m cloud. Skitters flee, hunters hesitate, Carapaces resist.");
                if(d.Ability==Power.Snare)GUILayout.Label("Reduces movement by 63% or 20% against Carapaces.");
                if(d.Ability==Power.None)GUILayout.Label("Uses no slot. Passive effects apply automatically.");
                GUI.contentColor=Mint;GUILayout.Label("+  "+d.Benefit);
                GUI.contentColor=Amber;GUILayout.Label("-  "+d.Cost);GUI.contentColor=Color.white;
                string Items(Tissue[] types)=>string.Join(", ",types.Select(t=>Profile.Samples[(int)t].Title));
                GUILayout.Label("Study   "+Items(d.Research)+"\nSpend   "+(d.Samples.Length==0?"Analysis only":Items(d.Samples)));
                string Names(Trait[] ids)=>ids.Length==0?"none":string.Join(", ",ids.Select(t=>Profile.Traits.First(x=>x.Id==t)).Select(x=>State.Known(x)?x.Title:"unknown"));
                GUILayout.Label("Requires "+Names(d.Requires)+"    Conflicts "+Names(d.Excludes));
                if(d.Synergy.Length>0 && d.Synergy.All(State.Has)) GUILayout.Label("Mycelial synergy   /   absorption +25%");
                if(d.Threshold>0) GUILayout.Label($"{d.Threshold}+ assimilation, {d.Observations} behaviors, {string.Join(", ",d.Categories)}");
                if(d.Ability!=Power.None) GUILayout.Label((d.Ability is Power.Strike or Power.Snare?"Windup   ":"Duration   ")+d.Seconds+" s");
                string missing=State.Missing(d,Profile);
                if(missing==null)
                {
                    if(!_confirm){if(GUILayout.Button("Review permanent integration")) _confirm=true;}
                    else
                    {
                        GUILayout.Label($"Assimilation   {State.Assimilation} > {Mathf.Min(100,State.Assimilation+d.Points)}");
                        GUILayout.BeginHorizontal();
                        if(GUILayout.Button("Confirm integration")){if(Adopt(d,true))_detail=Vector2.zero;}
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
                        if(!GUILayout.Button((State.Slots[i]==d.Ability?"Remove ":"Assign ")+Key(i))) continue;
                        int j=System.Array.IndexOf(State.Slots,d.Ability);
                        if(j>=0) State.Slots[j]=Power.None;
                        if(j!=i) State.Slots[i]=d.Ability;
                    }
                    GUILayout.EndHorizontal();
                }
            }
            GUILayout.EndScrollView();
            if(Metabolic && !Scanning) GUILayout.Label($"BIO {State.Energy:F0}/{Max:F0}     F   Absorb");
            GUILayout.EndArea();
            GUI.matrix=old;GUI.depth=depth;
        }
    }
}
