using UnityEngine;
using UnityEngine.SceneManagement;
using Pestilentia.Rendering;

namespace Pestilentia.Campaign
{
    [DefaultExecutionOrder(100)]
    public sealed class FlightDeck : MonoBehaviour
    {
        public static bool Replay;
        private Camera _camera;
        private FlightOptions _options;
        private Expedition _plan;
        private StageArt _garden;
        private Sequence _film;
        private Soundscape _sound;
        private string _seed="",_message;
        private int _page,_confirmedSeed;
        private bool _watch=true,_replay,_waiting,_canLoad,_backup;
        public float Timecode=>_film?.Timecode??-1;
        private void Start()
        {
            Time.timeScale=1;Cursor.lockState=CursorLockMode.None;Cursor.visible=true;
            _camera=GetComponent<Camera>();_camera.fieldOfView=61;_camera.nearClipPlane=.045f;
            _plan=Expedition.Load();_options=FlightOptions.Load();_options.Apply(_camera);
            _sound=gameObject.AddComponent<Soundscape>();_sound.Init(_options);
            Departure.Preview=false;
            _canLoad=Departure.Slot.Read(out _,out var reason);
            _backup=Departure.Slot.Read(out _,out _,true);
            _message=!_canLoad && Departure.Slot.Exists?reason:"";
            MenuScene();
            Debug.Log("Expedition menu ready");
            if(Replay){Replay=false;Play(0,true);}
        }
        private void MenuScene()
        {
            _camera.backgroundColor=new(.08f,.14f,.13f);
            _camera.GetComponent<RetroView>().RegionalDensity=1.6f;
            _garden=new StageArt();_garden.Garden();
        }
        private void OnDestroy(){_garden?.Dispose();_film?.Dispose();}
        public void Play(int seed,bool preview=false)
        {
            if(_waiting || _film!=null) return;
            _confirmedSeed=seed;_replay=preview;
            _garden.Dispose();_garden=null;
            _film=new Sequence(_camera,_plan,_options);
            _film.Cue+=_sound.Cinema;_sound.Cinema("Survey");
        }
        private void Update()
        {
            if(_waiting) return;
            if(_film==null && _page!=0 && UnityEngine.InputSystem.Keyboard.current?.escapeKey.wasPressedThisFrame==true)
            {
                if(_page==2)_options.Revert();
                _page=0;_message="";
            }
            if(_film!=null)
            {
                if(!_film.Tick(Time.unscaledDeltaTime)) return;
                _film.Dispose();_film=null;
                if(_replay){_page=0;MenuScene();}
                else{_waiting=true;Departure.Launch(_confirmedSeed);}
                return;
            }
            float wave=_options.Motion?0:Mathf.Sin(Time.unscaledTime*.23f);
            _camera.transform.SetPositionAndRotation(new(.3f*wave,2.3f,-5),Quaternion.Euler(-9,0,0));
            _garden.Dust.localPosition=new(.2f*wave,.6f*wave,0);
        }
        private void Continue(bool previous)
        {
            if(!Departure.Slot.Read(out var data,out _message,previous))return;
            _waiting=true;Departure.Launch(data.Story.Seed,data);
        }
        private void StartRun()
        {
            if(_watch) Play(_confirmedSeed);
            else{_waiting=true;Departure.Launch(_confirmedSeed);}
        }
        private int _hover=-1,_oldPage=-1;
        private float _entered;
        private bool Link(int i,string label)
        {
            var rect=GUILayoutUtility.GetRect(330,42);
            bool over=GUI.enabled && rect.Contains(Event.current.mousePosition);
            if(over && Event.current.type==EventType.Repaint && _hover!=i){_hover=i;_sound.Click();}
            float t=_options.Motion?1:.85f+.15f*Mathf.Sin(Time.unscaledTime*3);
            if(over)FieldUI.Fill(new Rect(rect.x,rect.y+19,20*t,2),FieldUI.Gold);
            var style=new GUIStyle(GUI.skin.label){fontSize=over?22:20,alignment=TextAnchor.MiddleLeft};
            style.normal.textColor=style.hover.textColor=over?FieldUI.Gold:FieldUI.Ivory;
            GUI.Label(new Rect(rect.x+30,rect.y,305,42),label,style);
            return GUI.Button(rect,GUIContent.none,GUIStyle.none);
        }
        private void OnGUI()
        {
            FieldUI.Apply();
            if(_oldPage!=_page){_oldPage=_page;_entered=Time.unscaledTime;_hover=-1;}
            float fade=_options.Motion?1:Mathf.SmoothStep(.26f,1,(Time.unscaledTime-_entered)*7);
            if(_waiting){ConsoleUI.Shade(new Rect(0,0,Screen.width,Screen.height),1);GUI.Box(new Rect(Screen.width/2-150,Screen.height/2,300,32),"Reconstructing terrain and life signs…");return;}
            if(_film!=null){_film.Draw();return;}
            var matrix=GUI.matrix;
            if(_page==2)
            {
                if(_options.Draw(_camera)) _page=0;
                GUI.matrix=matrix;return;
            }
            float s=Mathf.Min(Screen.width/886f,Screen.height/550f);
            GUI.matrix=Matrix4x4.TRS(new Vector3(Screen.width*.067f,Screen.height*.5f-235*s,0),Quaternion.identity,Vector3.one*s);
            for(int i=0;i<90;i++)ConsoleUI.Shade(new Rect(-90+i*10,-60,10,600),.94f*Mathf.SmoothStep(1,0,i/85f));
            if(!_options.Motion)for(int i=0;i<45;i++)
                FieldUI.Fill(new Rect(380+(i*91%465)+13*Mathf.Sin(i+Time.unscaledTime*.31f),515-Mathf.Repeat(i*43+Time.unscaledTime*(3+i%7),560),2,2),new Color(.9f,.82f,.45f,.32f));
            var tint=GUI.color;GUI.color=new Color(1,1,1,fade);
            GUILayout.BeginArea(new(0,5+7*(1-fade),540,460));
            GUILayout.Label("P E S T I L E N T I A",new GUIStyle(GUI.skin.label){fontSize=54});
            FieldUI.Fill(new Rect(4,74,320,1),FieldUI.Gold);
            GUILayout.Space(18);
            GUILayout.Label("P O D   1 7      /      F I E L D   S U R V E Y                       "+Application.version);
            GUILayout.Space(30);
            switch(_page)
            {
                case 0:
                    if(Link(0,"NEW EXPEDITION")) _page=1;
                    GUI.enabled=_canLoad || _backup;
                    if(Link(1,"CONTINUE")){if(_backup)_page=5;else Continue(false);}
                    GUI.enabled=true;
                    if(Link(2,"SETTINGS")) _page=2;
                    if(Link(3,"CREDITS")) _page=3;
                    if(Link(4,"QUIT"))
                    {
                        Application.Quit();
                        #if UNITY_EDITOR
                        UnityEditor.EditorApplication.isPlaying=false;
                        #endif
                    }
                    break;
                case 5:
                    if(_canLoad && ConsoleUI.Button("Current checkpoint")) Continue(false);
                    if(ConsoleUI.Button("Previous checkpoint")) Continue(true);
                    break;
                case 1:
                    if(ConsoleUI.Button("Replay opening")) Play(0,true);
                    GUILayout.Label("World seed    /    Leave blank to randomize");
                    _seed=GUILayout.TextField(_seed,11,GUILayout.Height(32));
                    if(ConsoleUI.Button("Opening cinematic     /     "+(_watch?"ON":"OFF"))) _watch=!_watch;
                    if(ConsoleUI.Button("Begin expedition"))
                    {
                        if(string.IsNullOrWhiteSpace(_seed)) _confirmedSeed=Random.Range(1,int.MaxValue);
                        else if(!int.TryParse(_seed,out _confirmedSeed)){_message="Enter an integer seed.";break;}
                        if(Departure.Slot.Exists) _page=4;else StartRun();
                    }
                    break;
                case 3:
                    GUILayout.Label("PESTILENTIA   /   Expedition edition\n\nOriginal world, creatures and field instruments\nPestilentia project\nOriginal synthesized score and effects\n\nEngine    Unity 6   /   Universal Render Pipeline\n\nThank you for exploring the Hollows.");
                    break;
                case 4:
                    GUILayout.Label("The first new checkpoint will replace the current expedition.");
                    if(ConsoleUI.Button("Confirm replacement")) StartRun();break;
            }
            if(_page!=0 && ConsoleUI.Button("Back")){_message="";_page=0;}
            GUILayout.Label(_message);
            GUILayout.EndArea();GUI.color=tint;GUI.matrix=matrix;
        }
    }
}
