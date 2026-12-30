#if PESTILENTIA_PLAYER_TEST && !UNITY_EDITOR
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.LowLevel;
using Pestilentia.Campaign;

namespace Pestilentia.Tests
{
    // Compiled only by ProbeBuild. The ordinary player has no command-line automation entry point.
    public sealed class StandaloneProbe : MonoBehaviour
    {
        private int _step;
        private float _start;
        private bool _resume;
        private Vector3 _spawn;
        private Keyboard _keyboard;
        private Mouse _mouse;
        private int _ammo,_reserve;
        private void Capture(string label)
        {
            var target=Camera.main.GetComponent<Rendering.RetroView>().Target;
            if(!target)return;
            // Batch players advance the game loop without a desktop presentation pass.
            var prev=RenderTexture.active;
            Camera.main.Render();
            RenderTexture.active=target;
            var copy=new Texture2D(target.width,target.height,TextureFormat.RGB24,false);
            try
            {
                copy.ReadPixels(new Rect(0,0,target.width,target.height),0,0);
                var pixels=copy.GetPixels32();
                bool contrast=false;
                for(int i=0;i<pixels.Length;i+=19)
                    if(pixels[i].r>50 || pixels[i].g>50 || pixels[i].b>50){contrast=true;break;}
                Check(contrast,"nonblack "+label);
                System.IO.File.WriteAllBytes(System.IO.Path.Combine(Application.persistentDataPath,label+".png"),copy.EncodeToPNG());
            }
            finally {RenderTexture.active=prev;Destroy(copy);}
        }
        private bool _failed;
        private void CaptureFields()
        {
            var view=Camera.main.transform;
            var original=view.position;
            var facing=view.rotation;
            var mount=view.Find("WeaponMount");
            if(mount)mount.gameObject.SetActive(false);
            try
            {
                int i=0;
                foreach(var hazard in FindObjectsByType<Survival.EnvironmentalHazard>(FindObjectsInactive.Exclude))
                {
                    var at=hazard.transform.position;
                    view.position=at+new Vector3(-.55f,3.55f,-1.35f);
                    view.LookAt(at);
                    Capture($"Habitat-{++i}-{hazard.Category}");
                }
            }
            finally
            {
                view.SetPositionAndRotation(original,facing);
                if(mount)mount.gameObject.SetActive(true);
            }
        }
        private void CaptureRack()
        {
            foreach(var lens in FindObjectsByType<Camera>(FindObjectsInactive.Exclude))
            {
                if(lens.name!="Inspection optics")continue;
                var previous=RenderTexture.active;
                lens.Render();RenderTexture.active=lens.targetTexture;
                var copy=new Texture2D(512,512,TextureFormat.RGB24,false);
                copy.ReadPixels(new Rect(0,0,512,512),0,0);
                System.IO.File.WriteAllBytes(System.IO.Path.Combine(Application.persistentDataPath,"Armoury.png"),copy.EncodeToPNG());
                RenderTexture.active=previous;Destroy(copy);
            }
        }
        private int _hold,_layout,_unsupported;
        private float _resizeAt;
        private readonly Vector2Int[] _windows={new(1280,720),new(1920,1080),new(2560,1440),new(3440,1440),new(1024,640)};
        private void Layout(FlightDeck deck)
        {
            if(_layout>=45)
            {
                Debug.Log(_unsupported==0?"PROBE LAYOUT PASS":"PROBE LAYOUT unavailable sizes "+_unsupported);
                Application.Quit(_unsupported==0?0:2);return;
            }
            var size=_windows[_layout/9];
            int preset=_layout%3,tab=_layout/3%3;
            if(_layout%9==0 && _resizeAt==0)
            {
                Screen.SetResolution(size.x,size.y,false);
                _resizeAt=Time.realtimeSinceStartup+1;
            }
            if(Time.realtimeSinceStartup<_resizeAt)return;
            if(Screen.width!=size.x || Screen.height!=size.y)
            {
                Debug.LogWarning($"Requested {size.x}x{size.y}, window is {Screen.width}x{Screen.height}");
                _unsupported++;_layout+=9;_resizeAt=0;return;
            }
            if(_hold==0)deck.PreviewSettings(tab,preset);
            if(!ScreenReady($"Settings-{_layout}-{Screen.width}x{Screen.height}"))return;
            Check(Camera.main.GetComponent<Rendering.RetroView>().Target.height==720-180*preset,"height "+preset);
            Check(Screen.width==size.x && Screen.height==size.y,"actual display "+Screen.width+"x"+Screen.height);
            _layout++;_resizeAt=0;
        }
        private bool ScreenReady(string name)
        {
            if(Application.isBatchMode)return true;
            if(++_hold==9)ScreenCapture.CaptureScreenshot(System.IO.Path.Combine(Application.persistentDataPath,name+"UI.png"));
            if(_hold<15)return false;
            _hold=0;return true;
        }

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
        private static void Boot()
        {
            if(Application.companyName!="Pestilentia QA" || !Application.isBatchMode && System.Array.IndexOf(System.Environment.GetCommandLineArgs(),"-probe14")<0)return;
            var node=new GameObject("Standalone probe");
            DontDestroyOnLoad(node);
            node.AddComponent<StandaloneProbe>();
        }
        private void Start()
        {
            Application.runInBackground=true;
            _resume=System.Array.IndexOf(System.Environment.GetCommandLineArgs(),"-resumeProbe")>=0;
            _keyboard=InputSystem.AddDevice<Keyboard>();
            _mouse=InputSystem.AddDevice<Mouse>();
        }
        private void Advance()
        {
            _step++;
            _start=Time.realtimeSinceStartup;
        }
        private void Check(bool valid,string label)
        {
            if(!valid)throw new System.Exception("Probe "+_step+" "+label);
            Debug.Log("PROBE "+label);
        }
        private void Update()
        {
            if(_failed)return;
            try { Tick(); }
            catch(System.Exception error){_failed=true;Debug.LogException(error);Application.Quit(1);}
        }
        private void Tick()
        {
            float elapsed=Time.realtimeSinceStartup-_start;
            if(elapsed>90)throw new System.Exception("Probe timeout "+_step);
            if(_step==0)
            {
                var deck=FindAnyObjectByType<FlightDeck>();
                if(!deck || Time.timeSinceLevelLoad<.7f)return;
                if(!Application.isBatchMode && System.Array.IndexOf(System.Environment.GetCommandLineArgs(),"-layout18")>=0)
                {if(elapsed>5)Layout(deck);return;}
                Check(!Debug.isDebugBuild && Application.version=="0.6.0-beta.3","non-development configuration");
                Check(Resources.LoadAll<AudioClip>("Audio").Length==77,"77 imported clips");
                if(!ScreenReady("Menu"))return;
                Capture("Menu");
                if(_resume)
                {
                    Check(FlightOptions.Load().Detail==0 && FlightOptions.Load().Fov==81,"settings from previous process");
                    deck.SendMessage("Continue",false);
                    _step=2;Advance();return;
                }
                PlayerPrefs.SetString("flight.settings",JsonUtility.ToJson(new FlightOptions{Detail=0,Fov=81,Flash=true,DisplayVersion=1,Preset=2}));
                PlayerPrefs.Save();
                deck.Play(7843);Advance();return;
            }
            if(_step==1)
            {
                var deck=FindAnyObjectByType<FlightDeck>();
                if(!deck || deck.Timecode<3)return;
                Capture("Survey");
                Check(deck.Timecode>2,"intro clock");
                InputSystem.QueueStateEvent(_keyboard,new KeyboardState(Key.Space));Advance();return;
            }
            if(_step==2)
            {
                if(!FindAnyObjectByType<Voyage>())return;
                InputSystem.QueueStateEvent(_keyboard,new KeyboardState());Advance();return;
            }
            if(_step==10)
            {
                if(FindAnyObjectByType<FlightDeck>() && Time.timeSinceLevelLoad>.6f)
                {
                    Check(FindObjectsByType<AudioListener>(FindObjectsInactive.Exclude).Length==1,"menu cleanup");
                    Debug.Log("PROBE PASS");Application.Quit(0);
                }
                return;
            }
            var v=FindAnyObjectByType<Voyage>();
            if(v && v.Choosing){if(!ScreenReady("Rack"))return;CaptureRack();Check(v.ConfirmPair(0,1),"rack");return;}
            if(!v || !v.Live || !v.Body.Available)return;
            var p=v.World.Player;
            var gun=v.Body.Weapons.Current;
            if(_step==3)
            {
                if(elapsed<3.2f)return;
                Check(v.World.Seed==7843 && v.Sites.Count==12 && v.World.Residents.All.Count>0 && v.World.Residents.Eco.Clock.Steps>0,"generated campaign, twelve stations, living clock");
                Check(!FindAnyObjectByType<Debugging.DevelopmentPanel>() && p.Settings.Fov==81 && (int)v.World.Environment.Tier==0,"settings applied and no debug panel");
                Check(p.View.GetComponent<Rendering.RetroView>().Target.height==720,"720p persisted");
                if(_resume)
                {
                    Check(Departure.Slot.Read(out var saved,out _) && gun.Loaded==saved.Clips[0] &&
                        gun.Loaded==gun.Definition.Capacity-1 && v.Body.Vitals.Current==saved.HP &&
                        Vector3.Distance(p.transform.position,saved.Position)<.18f,"resume position, health and spent round");
                    _step=9;Advance();v.Home();return;
                }
                if(!ScreenReady("Field"))return;
                var sound=p.View.GetComponent<Soundscape>();
                sound.CheckBudget(v.World.Residents.All[0]);
                int voices=0;
                foreach(var a in v.World.Residents.All)
                {
                    var original=a.transform.position;
                    a.transform.position=p.transform.position+Vector3.forward*3;
                    sound.Animal(a,"Step",a.D.Step);
                    sound.Animal(a,"Attack",a.D.Bite);
                    a.transform.position=original;
                }
                foreach(var source in sound.GetComponentsInChildren<AudioSource>())
                    if(source.isPlaying && source.spatialBlend==1 && source.priority<65)voices++;
                Check(voices>0 && voices<=4,"attack voice budget "+voices);
                Capture("Warden");CaptureFields();_spawn=p.transform.position;_ammo=gun.Loaded;
                InputSystem.QueueStateEvent(_keyboard,new KeyboardState(Key.W));Advance();return;
            }
            if(_step==4 && elapsed>.34f)
            {
                InputSystem.QueueStateEvent(_keyboard,new KeyboardState());
                Check(Vector3.Distance(_spawn,p.transform.position)>.1f,"movement input");
                InputSystem.QueueStateEvent(_mouse,new MouseState().WithButton(MouseButton.Left));Advance();return;
            }
            if(_step==5 && elapsed>.12f)
            {
                InputSystem.QueueStateEvent(_mouse,new MouseState());
                Check(gun.Loaded==_ammo-1,"weapon fired");
                v.Body.Vitals.Apply(new Survival.DamageInfo(17,Survival.DamageType.Environmental,bypassSuit:true));
                Check(v.Body.Vitals.Current<v.Body.Vitals.Maximum,"survival damage");
                Advance();return;
            }
            if(_step==6 && elapsed>.8f)
            {
                bool savedNow=v.Save();
                if(!savedNow)
                {
                    if(elapsed<5)return;
                    var point=p.transform.position;
                    throw new System.Exception($"Checkpoint blocked at {point}, grounded {p.Motor.Grounded}, clearance {Checkpoint.Safe(p,point)}, blocked {v.Body.Blocked}, unsafe dart {v.World.Residents.Eco.Volley.Threatens(point)}");
                }
                Check(savedNow,"manual checkpoint");
                v.Body.Weapons.Select(1);Advance();return;
            }
            if(_step==7 && elapsed>1)
            {
                Check(v.Body.Weapons.Slot==1,"Breach equipped");Capture("Breach");
                v.Body.Weapons.Select(2);Check(v.Body.Weapons.Slot==1,"third locked");
                v.OpenRack();Check(v.ConfirmPair(0,2),"exchange");v.Body.Weapons.Select(1);Advance();return;
            }
            if(_step==8 && elapsed>1)
            {
                Check(v.Body.Weapons.Slot==1 && v.Body.Weapons.Current.Definition.Id=="S4","Rupture equipped");Capture("Rupture");
                // Grant the case only in the isolated probe after checkpoint validation.
                v.Story.Completed.Add("kit");
                _ammo=gun.Loaded;_reserve=gun.Reserve;
                InputSystem.QueueStateEvent(_keyboard,new KeyboardState(Key.V));
                _step=10;Advance();return;
            }
            if(_step==11 && elapsed>.12f)
            {
                Check(p.Biology.Scanning,"draw started");
                InputSystem.QueueStateEvent(_keyboard,new KeyboardState(Key.R));
                InputSystem.QueueStateEvent(_mouse,new MouseState().WithButton(MouseButton.Left));
                Advance();return;
            }
            if(_step==12 && elapsed>.7f)
            {
                Check(p.Biology.ScannerReady && gun.Loaded==_ammo,"scanner ready and fire blocked");
                Capture("VF4");
                InputSystem.QueueStateEvent(_keyboard,new KeyboardState(Key.V));
                Advance();return;
            }
            if(_step==13 && elapsed>.7f)
            {
                Check(!p.Biology.Scanning && gun.Loaded==_ammo && gun.Reserve==_reserve && v.Body.Weapons.Slot==1,"held fire blocked on restore");
                InputSystem.QueueStateEvent(_mouse,new MouseState());
                InputSystem.QueueStateEvent(_keyboard,new KeyboardState());
                _step=9;Advance();v.Home();
            }
        }
    }
}
#endif
