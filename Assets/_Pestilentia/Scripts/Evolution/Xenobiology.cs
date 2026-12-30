using System.Linq;
using UnityEngine;
using Pestilentia.Ecology;

namespace Pestilentia.Evolution
{
    internal sealed class Specimen : System.IDisposable
    {
        internal readonly CreatureDefinition Definition;
        internal readonly RenderTexture Image;
        internal readonly CreatureRig Model;
        private readonly Camera _camera;
        private readonly GameObject _root;
        private readonly Mesh[] _meshes;
        private readonly Vector3 _center;
        private readonly float _span;
        internal float Angle=145,Zoom=1;
        internal bool Alert;

        internal Specimen(Population pop,CreatureDefinition d,float variant=.5f,int width=512)
        {
            Definition=d;
            _root=new GameObject("VF-4 / specimen");
            _root.transform.position=Vector3.up*250;
            int first=pop.Meshes.Count;
            Model=new CreatureRig(pop,d,_root.transform,variant);
            _meshes=pop.Meshes.Skip(first).ToArray();
            pop.Meshes.RemoveRange(first,_meshes.Length);
            var parts=_root.GetComponentsInChildren<Renderer>();
            var bounds=parts[0].bounds;
            foreach(var part in parts){bounds.Encapsulate(part.bounds);part.shadowCastingMode=UnityEngine.Rendering.ShadowCastingMode.Off;}
            _center=bounds.center;
            _span=Mathf.Max(.25f,bounds.extents.magnitude);
            Image=new RenderTexture(width,width*7/8,24){filterMode=FilterMode.Point};
            _camera=new GameObject("Specimen lens").AddComponent<Camera>();
            _camera.transform.SetParent(_root.transform);
            _camera.orthographic=true;_camera.cullingMask=1<<30;
            _camera.clearFlags=CameraClearFlags.SolidColor;_camera.backgroundColor=new Color(.044f,.091f,.10f);
            _camera.targetTexture=Image;_camera.farClipPlane=20;
            var key=new GameObject("Inspection lamp").AddComponent<Light>();
            key.transform.SetParent(_root.transform);key.type=LightType.Point;key.cullingMask=1<<30;
            key.transform.position=_center+new Vector3(-1,1,1)*_span;
            key.range=_span*4;key.intensity=4*_span*_span;
            Tick();
        }
        internal void Tick()
        {
            Model.Preview(Time.unscaledTime,Time.unscaledDeltaTime,Alert);
            var rotation=Quaternion.Euler(14,Angle,0);
            _camera.orthographicSize=_span/Zoom;
            _camera.transform.SetPositionAndRotation(_center-rotation*Vector3.forward*8,rotation);
        }
        internal void Select(Organ? region)
        {
            foreach(var part in Model.Regions)
                if(part.Value==region)Model.Tint(part.Key,new Color(2.9f,1.86f,.35f));
                else Model.Natural(part.Key);
        }
        public void Dispose()
        {
            _root.SetActive(false);_camera.targetTexture=null;
            Image.Release();Object.Destroy(Image);Object.Destroy(_root);
            foreach(var mesh in _meshes)Object.Destroy(mesh);
        }
    }

    public sealed partial class PlayerEvolution
    {
        private Specimen _specimen;
        private bool _archive;
        private Organ? _region;
        private Vector2 _notes;
        private void EndArchive()
        {
            _archive=false;_specimen?.Dispose();_specimen=null;_region=null;
        }
        internal CreatureDefinition[] Surveyed(Population pop)=>pop.Definitions.Where(x=>State.Observations.Any(o=>o.StartsWith(x.Title+" / "))).ToArray();
        private void ArchiveView()
        {
            GUI.Label(new Rect(18,13,530,28),"VF-4     /     XENOBIOLOGY ARCHIVE     •     LIVE SURVEY");
            if(GUI.Button(new Rect(710,10,110,27),"Analysis")){EndArchive();return;}
            if(GUI.Button(new Rect(838,10,87,27),"B   Close")){Close();return;}
            var pop=User.Ecology.Pop;
            var chart=Surveyed(pop);
            GUI.Label(new Rect(18,53,168,25),"OBSERVED    "+chart.Length+" / 13");
            if(chart.Length==0){GUI.Label(new Rect(220,222,650,60),"Hold the scanner on a living organism to record its first behavior.");return;}
            int y=87;
            foreach(var x in chart)
            {
                bool pick=GUI.Button(new Rect(16,y,162,29),(_specimen?.Definition==x?"•  ":"")+x.Title);
                if(pick || _specimen==null)
                {
                    _specimen?.Dispose();_specimen=new Specimen(pop,x);_region=null;_notes=default;
                }
                y+=32;
            }
            var v=_specimen;var d=v.Definition;
            var t=Profile.Species[(int)d.Kind];bool studied=State.Analyzed[(int)t];
            GUI.Label(new Rect(195,53,430,24),d.Title.ToUpperInvariant()+"     /     "+(studied?"ANALYZED":"OBSERVED"));
            var frame=new Rect(194,86,428,375);
            GUI.DrawTexture(frame,v.Image);
            var e=Event.current;
            if(frame.Contains(e.mousePosition) && e.type==EventType.MouseDrag){v.Angle=Mathf.Repeat(v.Angle+e.delta.x+180,360)-180;e.Use();}
            GUI.Label(new Rect(194,475,60,26),"Rotate");
            v.Angle=Pestilentia.Campaign.FieldUI.Bar(new Rect(251,478,118,20),v.Angle,-180,180);
            GUI.Label(new Rect(381,475,45,26),"Zoom");
            v.Zoom=Pestilentia.Campaign.FieldUI.Bar(new Rect(425,478,112,20),v.Zoom,.6f,2.3f);
            if(GUI.Button(new Rect(548,471,74,30),"Reset")){v.Zoom=1;v.Angle=145;v.Select(_region=null);v.Alert=false;}
            GUILayout.BeginArea(new Rect(638,51,289,456));
            _notes=GUILayout.BeginScrollView(_notes);
            GUILayout.Label("FIELD NOTES    /    "+string.Join(", ",d.Habitats.Select(h=>System.Text.RegularExpressions.Regex.Replace(h.ToString(),"([a-z])([A-Z])","$1 $2"))));
            GUILayout.Label(d.Ecology);
            foreach(var note in State.Observations.Where(o=>o.StartsWith(d.Title+" / ")))GUILayout.Label(note);
            GUILayout.Space(8);
            GUILayout.Label("TISSUE    /    "+Profile.Samples[(int)t].Title);
            if(!studied)GUILayout.Label("Analyze this sample to resolve anatomy. Do related species share these defenses?");
            else
            {
                GUILayout.Label(d.Study);
                foreach(var x in chart.Where(x=>d.Relations[(int)x.Kind]!=Relation.Ignore))
                    GUILayout.Label(x.Title+"  /  "+d.Relations[(int)x.Kind]);
                foreach(var m in Profile.Traits.Where(m=>State.Known(m) && m.Samples.Contains(t)))GUILayout.Label("Potential adaptation  /  "+m.Title);
                v.Alert=GUILayout.Toggle(v.Alert,"Display posture");
                GUILayout.Label("ANATOMY    /    select a region");
                GUILayout.BeginHorizontal();
                foreach(var part in v.Model.Regions.Values.Distinct())
                    if(GUILayout.Button(part.ToString()))v.Select(_region=part);
                GUILayout.EndHorizontal();
                GUILayout.Label(_region switch {
                    Organ.Plate=>"Protective tissue. Repeated impacts wear down the mantle.",
                    Organ.Sensor=>d.Kind==Species.MimicBloom?"Receptive core. Petals shield it when closed.":"Sensitive organ. Trauma reduces detection.",
                    Organ.Support=>"Structural tissue. Injury impairs movement or attack.",
                    Organ.Body=>"Core tissue. Damage draws on the same vitality as the appendages.",
                    _=>"Hypothesis  /  Does this anatomy vary with local food supply?"});
            }
            GUILayout.EndScrollView();GUILayout.EndArea();
        }
    }
}
