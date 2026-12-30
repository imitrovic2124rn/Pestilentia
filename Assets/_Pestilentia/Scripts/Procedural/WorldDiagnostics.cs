using UnityEngine;
using System.Linq;
using Draw=UnityEngine.Gizmos;

namespace Pestilentia.Procedural
{
    internal sealed class WorldDiagnostics
    {
        private readonly WorldGenerationCoordinator _w;
        private readonly string[] _profiles;
        private string _seed;
        private int _choice,_region;
        private bool _map,_bounds,_links=true,_anchors;
        public WorldDiagnostics(WorldGenerationCoordinator world)
        {
            _w=world;
            _profiles=world.Profiles?.Select(p=>p?p.name:"Missing").ToArray()??System.Array.Empty<string>();
        }
        public void Refresh()
        {
            _choice=Mathf.Clamp(_w.ProfileIndex,0,_profiles.Length-1);
            _seed=_w.Seed.ToString();
            _region=0;
        }
        public void Controls()
        {
            _w.Residents?.Eco.Panel?.Controls();
            _w.Residents?.Inspector?.Controls();
            _w.Environment?.Controls();
            GUILayout.Label("WORLD GENERATION");
            var g=_w.Graph;
            var current=_w.Regions.Current;
            string stats=_w.Report+"\n"+_w.Validation+"\nRegion "+current?.Id+"   "+current?.Role;
            GUILayout.Label(stats);
            if(GUILayout.Button("Copy seed and diagnostics")) GUIUtility.systemCopyBuffer=stats;
            if(_profiles.Length==0) return;
            _choice=GUILayout.SelectionGrid(_choice,_profiles,1);
            _seed=GUILayout.TextField(_seed??"",11);
            if(GUILayout.Button("Randomize seed")) _seed=System.Guid.NewGuid().GetHashCode().ToString();
            if(int.TryParse(_seed,out var value))
            {
                if(GUILayout.Button("Generate selected profile and seed")) _w.Queue(value,_choice);
            }
            else GUILayout.Label("Enter a signed 32-bit integer");
            if(GUILayout.Button("Repeat current seed")) _w.Queue(_w.Seed,_w.ProfileIndex);
            if(g==null || _w.State!=GenerationState.Ready) return;
            if(GUILayout.Button("Validate collision and graph")) _w.ValidateCurrent();
            _map=GUILayout.Toggle(_map,"Top-down graph");
            _bounds=GUILayout.Toggle(_bounds,"Region bounds");
            _links=GUILayout.Toggle(_links,"Connections");
            _anchors=GUILayout.Toggle(_anchors,"Habitat anchors");
            GUILayout.BeginHorizontal();
            if(GUILayout.Button("Landing")) _w.Go(0);
            if(GUILayout.Button("Fissure")) _w.Go(g.Main-1);
            GUILayout.EndHorizontal();
            _region=Mathf.RoundToInt(Pestilentia.Campaign.FieldUI.Row("Region",_region,0,g.Nodes.Count-1));
            if(GUILayout.Button($"Go to {_region}  /  {g.Nodes[_region].Role}")) _w.Go(_region);
        }
        private static Color Tint(RegionNode n)=>n.Role switch {
            Role.Crash=>Color.green,Role.Exit=>Color.magenta,Role.Cache=>Color.cyan,Role.Risk=>new Color(1,.35f,.2f),
            Role.Landmark=>Color.yellow,_=>n.Depth==0?Color.white:Color.gray };
        internal static void Line(Vector2 a,Vector2 b,Color color)
        {
            var old=GUI.matrix;
            GUIUtility.RotateAroundPivot(Mathf.Atan2(b.y-a.y,b.x-a.x)*Mathf.Rad2Deg,a);
            GUI.color=color;
            GUI.DrawTexture(new Rect(a.x,a.y,(a-b).magnitude,2),Texture2D.whiteTexture);
            GUI.matrix=old;
            GUI.color=Color.white;
        }
        public void Map()
        {
            var panel=_w.Residents?.Eco.Panel;
            bool heat=panel!=null && panel.Layer>0;
            if((!_map && !heat) || Event.current.type!=EventType.Repaint) return;
            var g=_w.Graph;
            Bounds b=g.Nodes[0].Bounds;
            foreach(var n in g.Nodes) b.Encapsulate(n.Bounds);
            float w=Screen.width-390,h=Screen.height-100;
            if(w<120 || h<120) return;
            float scale=Mathf.Min((w-42)/b.size.x,(h-42)/b.size.z);
            Vector2 Point(Vector3 p)=>new(370+w*.5f+(p.x-b.center.x)*scale,25+h*.5f-(p.z-b.center.z)*scale);
            GUI.color=new Color(.025f,.045f,.04f,.94f);
            GUI.DrawTexture(new Rect(365,15,w+10,h+56),Texture2D.whiteTexture);
            GUI.color=Color.white;
            if(_links || heat) foreach(var l in g.Links)
                for(int j=1;j<l.Path.Length;j++) Line(Point(l.Path[j-1]),Point(l.Path[j]),
                    l.B<g.Main && l.A==l.B-1?Color.yellow:Color.gray);
            void Dot(Vector3 at,Color c,float r)
            {
                Vector2 v=Point(at);
                GUI.color=c;
                GUI.DrawTexture(new Rect(v.x-r,v.y-r,r*2,r*2),Texture2D.whiteTexture);
                GUI.color=Color.white;
            }
            foreach(var n in g.Nodes)
            {
                var p=Point(n.Center);
                if(_bounds)
                {
                    GUI.color=new Color(.6f,.85f,.82f,.18f);
                    GUI.DrawTexture(new Rect(p.x-n.X*scale,p.y-n.Z*scale,n.X*2*scale,n.Z*2*scale),Texture2D.whiteTexture);
                    GUI.color=Color.white;
                }
                Dot(n.Center,heat?panel.Shade(n.Id):Tint(n),heat?10:5);
                GUI.Label(new Rect(p.x+5,p.y-13,32,22),n.Id.ToString());
                if(_anchors) foreach(var a in n.Anchors) Dot(a.At,Color.green,2);
                foreach(var s in n.Sites) if(s.Kind==SiteKind.Hazard) Dot(s.At,Color.red,3);
            }
            if(heat && panel.Layer==6)
                foreach(var a in _w.Residents.All)
                    if(!a.Life.Dead && a.Destination>=0)
                    {
                        var last=a.At;
                        foreach(var q in a.Motor.Path){Line(Point(last),Point(q),Color.cyan);last=q;}
                    }
            if(_w.Player) Dot(_w.Player.transform.position,Color.blue,4);
            if(_w.Failure.HasValue) Dot(_w.Failure.Value,Color.red,8);
            GUI.Label(new Rect(375,h+30,w,38),heat?"Low grey / High gold     Cyan paths show active migration":"Green landing   /   Pink exit   /   Gold route and landmark   /   Cyan cache   /   Red risk   /   Grey branch   /   Blue player");
        }
        public void Gizmos()
        {
            var g=_w.Graph;
            foreach(var n in g.Nodes)
            {
                Draw.color=Tint(n);
                if(_bounds) Draw.DrawWireCube(n.Bounds.center,n.Bounds.size);
                if(_anchors) foreach(var a in n.Anchors) Draw.DrawWireSphere(a.At,a.Radius);
                Draw.color=Color.red;
                foreach(var s in n.Sites) if(s.Kind==SiteKind.Hazard) Draw.DrawWireSphere(s.At,s.Radius);
            }
            if(_links) foreach(var l in g.Links)
            {
                Draw.color=l.A==l.B-1 && l.B<g.Main?Color.yellow:Color.gray;
                for(int j=1;j<l.Path.Length;j++) Draw.DrawLine(l.Path[j-1],l.Path[j]);
                Draw.DrawSphere(l.From,.27f); Draw.DrawSphere(l.To,.27f);
            }
            Draw.color=Color.green; Draw.DrawSphere(g.Spawn,.5f);
            if(_w.Failure.HasValue) { Draw.color=Color.red; Draw.DrawSphere(_w.Failure.Value,.7f); }
        }
    }
}
