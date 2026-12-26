using UnityEngine;
using Pestilentia.Rendering;
using Pestilentia.Player;

namespace Pestilentia.Campaign
{
    [System.Serializable] public sealed class FlightOptions
    {
        public int MixVersion;
        public bool Hints=true,Motion,Flash,Invert,Toggle;
        public float Fov=75,Volume=.8f,Look=.1f,Bob=1,Dither=.38f,Brightness=.15f;
        public int Preset=1,Detail=1;
        public float Music=.35f,Ambience=.4f,Weapons=.65f,Creatures=.3f,Player=.72f,Environment=.45f,Interface=.4f,Cinema=.9f,Range=28;
        [System.NonSerialized] private int _tab;
        private static readonly int[] Heights={540,360,270,180};
        public static FlightOptions Load()
        {
            var o=new FlightOptions();
            try {JsonUtility.FromJsonOverwrite(PlayerPrefs.GetString("flight.settings","{}"),o);}
            catch(System.ArgumentException){o=new FlightOptions();}
            if(!float.IsFinite(o.Volume+o.Look+o.Fov+o.Bob+o.Dither+o.Brightness+o.Music+o.Ambience+o.Weapons+o.Creatures+o.Player+o.Environment+o.Interface+o.Cinema+o.Range))
                return new FlightOptions();
            if(o.MixVersion==0)
            {
                if(o.Volume==1)o.Volume=.8f;
                if(o.Creatures==.95f)o.Creatures=.3f;
                if(o.Music==.64f)o.Music=.35f;
                if(o.Ambience==.8f)o.Ambience=.4f;
                if(o.Player==.84f)o.Player=.72f;
                if(o.Environment==.84f)o.Environment=.45f;
                if(o.Interface==.7f)o.Interface=.4f;
                if(o.Weapons==.85f)o.Weapons=.65f;
                o.MixVersion=1;
            }
            o.Detail=Mathf.Clamp(o.Detail,0,2);o.Range=Mathf.Clamp(o.Range,8,60);
            o.Look=Mathf.Clamp(o.Look,.02f,.4f);o.Fov=Mathf.Clamp(o.Fov,55,100);
            o.Volume=Mathf.Clamp01(o.Volume);o.Bob=Mathf.Clamp01(o.Bob);
            o.Preset=Mathf.Clamp(o.Preset,0,3);
            return o;
        }
        public void Apply(Camera cam,PlayerController p=null)
        {
            AudioListener.volume=Volume;
            var r=cam.GetComponent<RetroView>().Settings;
            r.Resolution=(ResolutionPreset)Heights[Preset];r.Intensity=Dither;r.Dither=Dither>0;r.Exposure=Brightness;
            if(!p) return;
            var env=p.CampaignRun.World.Environment;
            env.Ambience=Ambience;
            if((int)env.Tier!=Detail)env.Apply((Procedural.EnvironmentTier)Detail);
            var m=p.Settings;
            m.Sensitivity=Look;m.InvertY=Invert;m.ToggleCrouch=Toggle;m.ReducedMotion=Motion;
            m.Fov=Fov;m.SprintFov=Mathf.Min(110,Fov+5);m.Effects=Bob;
            p.Biology.User.Weapons.FlashSetting(Flash);
        }
        internal void Revert()=>JsonUtility.FromJsonOverwrite(JsonUtility.ToJson(Load()),this);
        public bool Draw(Camera cam,PlayerController p=null)
        {
            ConsoleUI.Begin("INSTRUMENT SETTINGS",512);
            _tab=GUILayout.Toolbar(_tab,new[]{"DISPLAY","CONTROLS","AUDIO"},GUILayout.Height(30));
            GUILayout.Space(12);
            bool ToggleRow(string title,bool value)
            {
                if(GUILayout.Button((value?"ON      ":"OFF    ")+title,GUILayout.Height(28)))value=!value;
                return value;
            }
            float Slider(string label,float value,float lo,float hi)
            {
                GUILayout.BeginHorizontal();GUILayout.Label(label+"   "+value.ToString("0.##"),GUILayout.Width(195));
                value=GUILayout.HorizontalSlider(value,lo,hi);GUILayout.EndHorizontal();return value;
            }
            if(_tab==0)
            {
            GUILayout.Label("Internal image height");
            Preset=GUILayout.SelectionGrid(Preset,new[]{"540p","360p","270p","180p"},4);
            Dither=Slider("Dithering",Dither,0,1);Brightness=Slider("Brightness",Brightness,-1,1);
            GUILayout.Label("Habitat detail   /   lights, spores and growth");
            Detail=GUILayout.SelectionGrid(Detail,new[]{"Low","Balanced","High"},3);
            Flash=ToggleRow("Reduced flashes",Flash);
            }
            if(_tab==1)
            {
            Fov=Slider("Field of view",Fov,55,100);Look=Slider("Sensitivity",Look,.02f,.4f);
            Bob=Slider("Head motion",Bob,0,1);
            Toggle=ToggleRow("Toggle crouch",Toggle);Invert=ToggleRow("Invert vertical look",Invert);
            Hints=ToggleRow("Navigation and tutorial hints",Hints);
            Motion=ToggleRow("Reduced camera motion",Motion);
            GUILayout.Label("WASD   Move     E   Interact     V   Probe     B   Journal");
            }
            if(_tab==2)
            {
                Volume=Slider("Master",Volume,0,1);
                Music=Slider("Music",Music,0,1);Ambience=Slider("Ambience",Ambience,0,1);
                Weapons=Slider("Weapons",Weapons,0,1);Creatures=Slider("Creatures",Creatures,0,1);
                Player=Slider("Suit and movement",Player,0,1);Environment=Slider("Environment",Environment,0,1);
                Interface=Slider("Interface",Interface,0,1);Cinema=Slider("Cinematics",Cinema,0,1);
                Range=Slider("Spatial range (m)",Range,8,60);
            }
            GUILayout.FlexibleSpace();
            bool done=ConsoleUI.Button("Save settings");
            if(done){MixVersion=1;PlayerPrefs.SetString("flight.settings",JsonUtility.ToJson(this));PlayerPrefs.Save();Apply(cam,p);}
            GUILayout.EndArea();return done;
        }
    }

    internal static class ConsoleUI
    {
        public static void Shade(Rect r,float alpha)
        {
            var old=GUI.color;GUI.color=new Color(.063f,.078f,.067f,alpha);
            GUI.DrawTexture(r,Texture2D.whiteTexture);GUI.color=old;
        }
        public static void Begin(string title,int height)
        {
            float scale=Mathf.Min(Screen.width/850f,Screen.height/560f);
            GUI.matrix=Matrix4x4.TRS(new Vector3(Screen.width*.5f-225*scale,Screen.height*.5f-height*scale*.5f),Quaternion.identity,Vector3.one*scale);
            Shade(new Rect(0,0,450,height),.96f);
            GUI.DrawTexture(new Rect(0,0,450,3),Texture2D.whiteTexture,ScaleMode.StretchToFill,true,0,FieldUI.Moss,0,0);
            GUILayout.BeginArea(new Rect(21,15,408,height-25));
            Heading(title,21);
            GUILayout.Space(8);
        }
        public static void Heading(string title,int size)
        {
            var style=new GUIStyle(GUI.skin.label){fontSize=size,fontStyle=FontStyle.Bold};
            style.normal.textColor=FieldUI.Gold;
            GUILayout.Label(title,style);
        }
        public static bool Button(string name)
        {
            if(!GUILayout.Button(name,GUILayout.Height(32)))return false;
            var cam=Camera.main;
            if(cam && cam.TryGetComponent<Soundscape>(out var audio))audio.Click();
            return true;
        }
    }
}
