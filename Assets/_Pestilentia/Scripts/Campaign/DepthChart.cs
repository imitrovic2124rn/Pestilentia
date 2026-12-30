using System.Linq;
using UnityEngine;
using UnityEngine.InputSystem;
using Pestilentia.Procedural;

namespace Pestilentia.Campaign
{
    public sealed partial class Voyage
    {
        private float _angle=24,_scale=2.4f;
        private int _layer=-1,_focus;
        private Vector2 _pan,_notes;
        private Vector3 _origin;
        private readonly Color _mint=new(.49f,.94f,.81f);
        private readonly Color _gold=new(1,.71f,.31f);
        internal bool ReadingChart=>_chart;
        internal void FitChart()
        {
            var g=World.Graph;
            var bounds=new Bounds(g.Nodes[Story.Visited[0]].Center,Vector3.zero);
            foreach(int id in Story.Visited)bounds.Encapsulate(g.Nodes[id].Center);
            _origin=bounds.center;_pan=default;_angle=24;
            _scale=Mathf.Clamp(495f/Mathf.Max(1,bounds.size.magnitude),.45f,3.2f);
            _focus=Story.Visited[^1];_layer=-1;
        }
        private void CenterChart()
        {
            _origin=World.Player.transform.position;_pan=Vector2.zero;
            _focus=World.Regions.Current?.Id??0;
            if(!Story.Visited.Contains(_focus))_focus=Story.Visited[0];
        }
        private bool ToolsInput()
        {
            if(_tuning)return true;
            var key=Keyboard.current?.mKey;
            if(key!=null && key.wasPressedThisFrame)
            {
                if(_chart)Back();
                else if(Live && World.Player.GameplayInput && Body.Available)
                {
                    _chart=true;CenterChart();_sim.Pause();World.Player.Modal(true);
                }
                return true;
            }
            return _chart;
        }
        internal Vector2 Project(Vector3 p)
        {
            var q=Quaternion.Euler(0,_angle,0)*(p-_origin);
            return new Vector2(326,231)+_pan+_scale*new Vector2(q.x,-q.z*.64f-q.y*1.55f);
        }
        private static void Stripe(Vector2 a,Vector2 b,Color color,float width)
        {
            var delta=b-a;
            float start=0,end=1;
            bool Clip(float p,float q)
            {
                if(Mathf.Abs(p)<.0001f)return q>=0;
                if(p<0)start=Mathf.Max(start,q/p);else end=Mathf.Min(end,q/p);
                return start<=end;
            }
            if(!Clip(-delta.x,a.x) || !Clip(delta.x,652-a.x) || !Clip(-delta.y,a.y) || !Clip(delta.y,462-a.y))return;
            a+=start*delta;delta*=end-start;
            if(delta.sqrMagnitude<.01f)return;
            var old=GUI.matrix;
            GUIUtility.RotateAroundPivot(Mathf.Atan2(delta.y,delta.x)*Mathf.Rad2Deg,a);
            Paint(new Rect(a.x,a.y-width*.5f,delta.magnitude,width),color);
            GUI.matrix=old;
        }
        private static void Paint(Rect rect,Color color)
        {
            var old=GUI.color;GUI.color=color;GUI.DrawTexture(rect,Texture2D.whiteTexture);GUI.color=old;
        }
        internal void DrawChart(int width=0,int height=0)
        {
            var prior=GUI.matrix;
            if(width==0){width=Screen.width;height=Screen.height;}
            float fit=Mathf.Min(width/1000f,height/620f);
            GUI.matrix=Matrix4x4.TRS(new Vector3((width-1000*fit)/2,(height-620*fit)/2),Quaternion.identity,Vector3.one*fit);
            ConsoleUI.Shade(new Rect(-2000,-1200,5000,3000),.98f);
            GUI.color=_mint;GUI.Label(new Rect(20,10,620,28),"POD 17     /     FIELD CARTOGRAPHY          •          "+Plan.Chapters[Task.Chapter]);GUI.color=Color.white;
            GUI.Label(new Rect(20,40,132,30),"Ecological depth");
            _layer=GUI.Toolbar(new Rect(148,39,510,29),_layer+1,new[]{"ALL","0","1","2","3","4","5"})-1;
            if(GUI.Button(new Rect(831,12,145,32),"M   /   Return"))Back();
            var g=World.Graph;
            var space=new Rect(20,79,652,462);
            Paint(space,new Color(.035f,.079f,.08f));
            GUI.BeginGroup(space);
            var ev=Event.current;
            if(new Rect(0,0,652,462).Contains(ev.mousePosition))
            {
                if(ev.type==EventType.ScrollWheel){_scale=Mathf.Clamp(_scale*Mathf.Exp(-ev.delta.y*.072f),.45f,9);ev.Use();}
                if(ev.type==EventType.MouseDrag)
                {
                    if(ev.button==1)_angle+=ev.delta.x*.6f;else _pan+=ev.delta;
                    ev.Use();
                }
            }
            if(ev.type==EventType.Repaint)
            {
                for(int i=-10;i<=10;i++)
                {
                    var a=new Vector3(i*30,0,-300);var b=a+Vector3.forward*600;
                    var grid=new Color(.11f,.25f,.24f,.42f);
                    Stripe(Project(a),Project(b),grid,1);
                    Stripe(Project(new(a.z,0,a.x)),Project(new(b.z,0,b.x)),grid,1);
                }
                foreach(int index in Story.Routes)
                {
                    if((uint)index>=g.Links.Count)continue;
                    var path=g.Links[index];
                    if(!Story.Visited.Contains(path.A) || !Story.Visited.Contains(path.B))continue;
                    bool bright=_layer<0 || g.Nodes[path.A].Band==_layer || g.Nodes[path.B].Band==_layer;
                    for(int i=1;i<path.Shelf.Length;i++)
                        Stripe(Project(path.Shelf[i-1]),Project(path.Shelf[i]),_gold,1);
                    for(int i=1;i<path.Path.Length;i++)
                        Stripe(Project(path.Path[i-1]),Project(path.Path[i]),bright?_mint:new Color(.2f,.34f,.32f),bright?3:1);
                }
                foreach(var gate in _gates)
                    if(gate.path.Closed && (Story.Visited.Contains(gate.path.A)||Story.Visited.Contains(gate.path.B)))
                    {
                        var v=Project(gate.seal.transform.position);Paint(new Rect(v.x-6,v.y-6,12,12),_gold);
                    }
            }
            foreach(var id in Story.Visited)
            {
                var n=g.Nodes[id];var v=Project(n.Center);
                if(_layer>=0 && _layer!=n.Band)continue;
                if(ev.type==EventType.Repaint)Stripe(v,Project(new(n.Center.x,0,n.Center.z)),new(.49f,.6f,.57f,.48f),1);
                GUI.backgroundColor=id==_focus?_gold:_mint;
                if(GUI.Button(new Rect(v.x-23,v.y-12,46,24),"R"+id+(id==Task.Room?" *":Plan.Steps.Any(o=>o.Room==id && Ready(o.Id))?" +":""))){_focus=id;_notes=default;}
                GUI.backgroundColor=Color.white;
            }
            var here=Project(World.Player.transform.position);
            if(ev.type==EventType.Repaint)
            {
                Vector2 facing=(Project(World.Player.transform.position+World.Player.transform.forward)-here).normalized;
                Stripe(here,here+facing*18,Color.white,2);
            }
            Paint(new Rect(here.x-3,here.y-3,6,6),Color.white);
            GUI.EndGroup();
            if(GUI.Button(new Rect(20,550,86,32),"Rotate −"))_angle-=22.5f;
            if(GUI.Button(new Rect(110,550,86,32),"Rotate +"))_angle+=22.5f;
            if(GUI.Button(new Rect(204,550,120,32),"On player"))CenterChart();
            if(GUI.Button(new Rect(332,550,85,32),"Reset")){FitChart();}
            _scale=Pestilentia.Campaign.FieldUI.Bar(new Rect(438,563,221,20),_scale,.45f,9);
            GUI.Label(new Rect(20,587,670,28),"Drag pan   /   RMB orbit   /   Wheel zoom      White • pilot    Amber • seal    Mint • surveyed route");
            GUILayout.BeginArea(new Rect(692,66,286,525));
            var room=g.Nodes[_focus];
            ConsoleUI.Heading("R"+room.Id+"    /    "+room.Role,18);
            GUILayout.Label($"D{room.Band}    {DepthBands.At(room).Title}\nFloor {room.Center.y:F1} m     Pilot {World.Player.transform.position.y:F1} m");
            GUILayout.Label(World.Environment.HabitatName(room));
            GUILayout.Label("Pilot depth   D"+(World.Regions.Current?.Band??0));
            GUILayout.Space(10);ConsoleUI.Heading(Story.Tracked==""?"PRIMARY":"TRACKED",16);
            GUILayout.Label(Task.Task);
            GUILayout.Label(Story.Visited.Contains(Task.Room)?"Located   /   R"+Task.Room:"Location unconfirmed");
            _notes=GUILayout.BeginScrollView(_notes);
            Opportunities();
            foreach(var l in g.Links)
            {
                if(l.A!=_focus && l.B!=_focus)continue;
                int id=l.A==_focus?l.B:l.A;
                float delta=g.Nodes[id].Center.y-room.Center.y;
                if(Story.Visited.Contains(id))GUILayout.Label(delta>.4f?$"Ascent  +{delta:F1} m":delta<-.4f?$"Descent  {delta:F1} m":"Level");
                GUILayout.Label(l.Kind+"    /    "+(l.Closed?"SEALED":Story.Visited.Contains(id)?"R"+id:"Uncharted"));
            }
            foreach(var gate in _gates)
                if(gate.path.A==_focus || gate.path.B==_focus)GUILayout.Label(gate.key+"    /    "+(gate.path.Closed?"required":"released"));
            foreach(var step in Plan.Steps)
                if(step.Room==_focus && Story.Completed.Contains(step.Id))GUILayout.Label("+   "+step.Task);
            foreach(var item in Story.Chart)
                if(item.StartsWith(_focus+"|"))GUILayout.Label("VF-4    "+item.Split('|')[1]);
            foreach(var side in Story.Side)GUILayout.Label("Fieldwork   /   "+side);
            GUILayout.EndScrollView();GUILayout.EndArea();
            GUI.matrix=prior;
        }
    }
}
