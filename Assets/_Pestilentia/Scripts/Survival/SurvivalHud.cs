using UnityEngine;

namespace Pestilentia.Survival
{
    internal sealed class SurvivalHud
    {
        private readonly Health _health;
        private string _hp,_suit,_exposure,_notice,_direction;
        private float _condition,_until,_edge;
        private bool _critical,_elevated;
        private Color _impact;
        private GUIStyle _style;
        private readonly Color _paper=new(.94f,.91f,.77f),_amber=new(1,.7f,.3f),_red=new(1,.36f,.26f),
            _green=new(.61f,.86f,.5f),_ink=new(.025f,.045f,.047f,.91f);
        public DamageInfo Last { get; private set; }
        public DamageResult Result { get; private set; }
        public SurvivalHud(Health health)=>_health=health;
        public void Clear() { _edge=_until=0; Last=default; Result=default; }
        public void HealthChanged()
        {
            _critical=_health.Current<=_health.Maximum*.25f;
            _hp=$"{Mathf.CeilToInt(_health.Current)} / {_health.Maximum:0}";
        }
        public void SuitChanged()
        {
            _condition=_health.Suit.Condition;
            _suit=(_condition<=.2f?"SEAL CRITICAL  ":"SUIT  ")+Mathf.CeilToInt(_health.Suit.Current);
        }
        public void ExposureChanged()
        {
            var e=_health.Exposure;
            _elevated=e.Band!=ExposureBand.Minimal;
            _exposure=_elevated?$"BIO  {e.Current:0}   /   {e.Band}":$"BIO  {e.Current:0}";
        }
        public void Notice(string text) { _notice=text; _until=Time.time+1.4f; }
        public void Hit(DamageInfo hit,DamageResult result,Vector3 local)
        {
            Last=hit; Result=result;
            _direction=local.sqrMagnitude<.01f?"":local.y>.9f?"LANDING":Mathf.Abs(local.x)>Mathf.Abs(local.z)?
                (local.x<0?"< LEFT":"RIGHT >"):(local.z>0?"FRONT":"REAR");
            _impact=hit.Type switch {
                DamageType.Thermal=>_amber,DamageType.Biological or DamageType.Corrosive or DamageType.Toxic=>_green,_=>_red };
            _edge=Time.time+(hit.Type==DamageType.Kinetic?.16f:.32f);
            Notice(hit.Type+"  /  -"+result.Applied.ToString("0.#")+(result.Absorbed>0?"   SUIT HIT":""));
        }
        private static void Box(float x,float y,float w,float h,Color color)
        {
            GUI.color=color;
            GUI.DrawTexture(new Rect(x,y,w,h),Texture2D.whiteTexture);
            GUI.color=Color.white;
        }
        private void Text(float x,float y,float width,float height,string text,int size,Color color)
        {
            _style??=new GUIStyle(GUI.skin.label){alignment=TextAnchor.MiddleCenter,fontStyle=FontStyle.Bold,wordWrap=true};
            _style.fontSize=size;
            _style.normal.textColor=color;
            GUI.Label(new Rect(x,y,width,height),text,_style);
        }
        public void Draw(string prompt,bool reduced)
        {
            float cx=Screen.width*.5f,cy=Screen.height*.5f,y=Screen.height-92;
            Pestilentia.Campaign.FieldUI.Apply();
            Box(18,y,270,_elevated?74:60,Pestilentia.Campaign.FieldUI.Ink);
            Box(18,y,4,74,_critical?_red:_paper);
            Text(24,y,104,24,_critical?"LOW VITALS":"VITALS",13,_critical?_red:_paper);
            Text(24,y+21,104,36,_hp,20,_critical?_red:_paper);
            Text(124,y,164,24,_suit,13,_condition<=.2f?_red:_amber);
            for(int i=0;i<10;i++) Box(141+i*13,y+26,10,6,i<_condition*10?_amber:Color.gray);
            if(_elevated)Text(121,y+36,166,32,_exposure,_elevated?15:13,_elevated?_green:new Color(.64f,.72f,.6f));
            if(prompt!=null)
            {
                Box(cx-155,cy+46,310,32,_ink);
                Text(cx-155,cy+46,310,32,prompt,15,_paper);
            }
            if(Time.time<_until)
            {
                Box(cx-145,cy-105,290,29,_ink);
                Text(cx-145,cy-105,290,29,_notice,14,_paper);
            }
            if(Time.time<_edge)
            {
                Text(cx-90,cy-70,180,24,_direction,15,_impact);
                if(reduced) return;
                var tint=_impact;
                tint.a=Mathf.Min(.45f,(_edge-Time.time)*2);
                Box(0,0,7,Screen.height,tint); Box(Screen.width-7,0,7,Screen.height,tint);
                Box(0,0,Screen.width,5,tint); Box(0,Screen.height-5,Screen.width,5,tint);
            }
        }
        public int Modal(string entry,bool reload)
        {
            bool dead=entry==null;
            float x=Screen.width*.5f-224,y=Screen.height*.5f-120;
            Box(0,0,Screen.width,Screen.height,new Color(.02f,.03f,.03f,.68f));
            Box(x,y,448,240,_ink);
            Box(x,y,448,3,dead?_red:_green);
            Text(x,y+12,448,42,dead?"VITAL FUNCTIONS TERMINATED":"FIELD RECORD   /   POD 17",19,dead?_red:_green);
            Text(x+25,y+54,398,112,entry??"Emergency telemetry lost.",16,_paper);
            if(GUI.Button(new Rect(x+34,y+184,180,33),dead?"Respawn":"Dismiss   [Esc]")) return 1;
            if(dead && reload && GUI.Button(new Rect(x+228,y+184,184,33),"Reload Test Chamber")) return 2;
            return 0;
        }
    }
}
