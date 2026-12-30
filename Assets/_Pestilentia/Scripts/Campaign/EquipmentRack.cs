using UnityEngine;
using Pestilentia.Survival;
namespace Pestilentia.Campaign
{
    public sealed class EquipmentRack:MonoBehaviour,IInteractable
    {
        private Voyage _owner;
        private Camera _lens;
        private RenderTexture _feed;
        private readonly GameObject[] _models=new GameObject[3];
        private int _first,_second;
        private Weapons.PlayerWeaponController Guns=>_owner.Body.Weapons;
        public string Prompt(PlayerSurvival user)=>user==_owner.Body && user.Available && _owner.Live?"[E]   Emergency armoury":null;
        public bool Use(PlayerSurvival user)
        {
            if(Prompt(user)==null)return false;
            _owner.OpenRack();return true;
        }
        internal static EquipmentRack Install(Voyage owner)
        {
            var go=new GameObject("17    /    EMERGENCY ARMOURY");
            go.transform.SetParent(owner.World.Root.transform,false);
            go.transform.position=new Vector3(-5,1.4f,-1.14f);
            go.layer=12;
            var hit=go.AddComponent<BoxCollider>();hit.size=new Vector3(1.8f,1.48f,.27f);hit.isTrigger=false;
            var rack=go.AddComponent<EquipmentRack>();rack._owner=owner;
            for(int i=0;i<3;i++)
            {
                var model=rack._models[i]=Instantiate(rack.Guns.Loadout[i].Definition.Model,go.transform);
                model.SetActive(true);model.transform.localRotation=Quaternion.Euler(0,88,0);
                var bounds=new Bounds();bool start=true;
                foreach(var r in model.GetComponentsInChildren<Renderer>())
                {
                    r.gameObject.layer=31;
                    var physical=new MaterialPropertyBlock();
                    physical.SetFloat("_WorldDepth",1);
                    r.SetPropertyBlock(physical);
                    if(start)bounds=r.bounds;else bounds.Encapsulate(r.bounds);
                    start=false;
                }
                float scale=Mathf.Min(1.22f/Mathf.Max(.01f,bounds.size.x),.386f/Mathf.Max(.01f,bounds.size.y));
                model.transform.localScale*=scale;
                model.transform.position=go.transform.position+Vector3.up*(1-i)*.46f+(model.transform.position-bounds.center)*scale;
            }
            return rack;
        }
        internal void Display(bool open)
        {
            var carried=Guns.Carried;
            _first=carried.Length==0?-1:carried[0];_second=carried.Length==0?-1:carried[1];
            for(int i=0;i<3;i++)
            {
                foreach(var child in _models[i].GetComponentsInChildren<Transform>(true))child.gameObject.layer=open?31:12;
                _models[i].SetActive(open || i!=_first && i!=_second);
            }
            if(!open)
            {
                if(_lens){_lens.gameObject.SetActive(false);_lens.enabled=false;_lens.targetTexture=null;Destroy(_lens.gameObject);}
                if(_feed)Destroy(_feed);
                return;
            }
            _lens=new GameObject("Inspection optics").AddComponent<Camera>();
            _lens.transform.SetParent(transform,false);
            _lens.transform.localPosition=Vector3.forward*2;
            _lens.transform.localRotation=Quaternion.Euler(0,180,0);
            _lens.orthographic=true;_lens.orthographicSize=.7f;_lens.cullingMask=1<<31;
            _lens.clearFlags=CameraClearFlags.SolidColor;_lens.backgroundColor=FieldUI.Ink;
            _lens.targetTexture=_feed=new RenderTexture(512,512,24){filterMode=FilterMode.Point};
        }
        private void OnDestroy(){if(_feed)Destroy(_feed);}
        internal void Draw()
        {
            var old=GUI.matrix;
            float s=Mathf.Min(Screen.width/1010f,Screen.height/610f);
            ConsoleUI.Shade(new Rect(0,0,Screen.width,Screen.height),.89f);
            GUI.matrix=Matrix4x4.TRS(new Vector3(Screen.width*.5f-480*s,Screen.height*.5f-280*s),Quaternion.identity,Vector3.one*s);
            GUI.Label(new Rect(0,0,900,44),"POD  17     /     EMERGENCY ARMOURY",new GUIStyle(GUI.skin.label){fontSize=28});
            GUI.DrawTexture(new Rect(0,48,414,414),_feed);
            string Name(int i)=>i<0?"Choose":Guns.Loadout[i].Definition.DisplayName;
            for(int i=0;i<3;i++)
            {
                var gun=Guns.Loadout[i];var d=gun.Definition;
                float y=48+138*i;
                FieldUI.Fill(new Rect(0,y,951,1),i==_first || i==_second?FieldUI.Gold:FieldUI.Moss);
                GUI.Label(new Rect(438,y+6,501,30),Name(i).ToUpperInvariant(),new GUIStyle(GUI.skin.label){fontSize=21});
                GUI.Label(new Rect(438,y+37,501,28),i==0?"Precision sidearm    /    economical, low sustained fire":i==1?"Automatic carbine    /    suppressive fire, burns through reserves":"Pump shotgun    /    heavy close defence, poor reach");
                GUI.Label(new Rect(438,y+62,501,25),$"{d.Damage} x {d.Pellets} DMG      {d.Rpm} RPM      {gun.Loaded}/{d.Capacity} loaded      {gun.Reserve} spare");
                if(GUI.Button(new Rect(438,y+92,230,31),_first==i?"I     /     PRIMARY":"Set primary")){if(_second==i)_second=_first;_first=i;}
                if(GUI.Button(new Rect(679,y+92,270,31),_second==i?"II     /     SECONDARY":"Set secondary")){if(_first==i)_first=_second;_second=i;}
            }
            bool exchange=Guns.Carried.Length==2;
            GUI.Label(new Rect(0,477,950,30),$"I     {Name(_first)}         II     {Name(_second)}          /          Unselected firearm and ammunition stay here.");
            if(exchange && (Guns.Carried[0]!=_first || Guns.Carried[1]!=_second))
            {
                int stored=3-_first-_second;
                GUI.Label(new Rect(438,495,510,23),"Return to rack    /    "+Name(stored));
            }
            GUI.enabled=_first>=0 && _second>=0;
            if(GUI.Button(new Rect(438,516,510,38),exchange?"CONFIRM REPLACEMENT":"CONFIRM LOADOUT"))_owner.ConfirmPair(_first,_second);
            GUI.enabled=true;
            if(GUI.Button(new Rect(0,516,390,38),exchange?"Cancel":"Main menu")){if(exchange)_owner.CloseRack();else _owner.Home();}
            GUI.matrix=old;
        }
    }
}
