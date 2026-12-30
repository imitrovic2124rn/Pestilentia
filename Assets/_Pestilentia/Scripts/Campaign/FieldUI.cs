using UnityEngine;
namespace Pestilentia.Campaign
{
    internal static class InstrumentLayout
    {
        internal static Rect Segment(Rect area,int index,int count)
        {
            float step=(area.width+6)/count;
            return new Rect(area.x+index*step,area.y,step-6,area.height);
        }
        internal static Rect Rail(Rect area)=>new(area.x+4,area.center.y-10,area.width-8,20);
        internal static Rect Handle(Rect rail,float t)=>
            new(rail.x+t*(rail.width-10),rail.center.y-8,10,16);
    }
    internal static class FieldUI
    {
        internal static readonly Color Gold=new Color32(187,163,109,255), Ink=new Color32(16,20,17,242),
            Ivory=new Color32(217,213,193,255), Moss=new Color32(130,152,121,255);
        static GUISkin _skin;
        static Texture2D Tile(Color color)
        {
            var tile=new Texture2D(1,1){hideFlags=HideFlags.HideAndDontSave};
            tile.SetPixel(0,0,color);tile.Apply();return tile;
        }
        internal static void Apply()
        {
            if(!_skin)
            {
                _skin=Object.Instantiate(GUI.skin);
                _skin.hideFlags=HideFlags.HideAndDontSave;
                _skin.font=Font.CreateDynamicFontFromOSFont(new[]{"Bahnschrift","Segoe UI","Arial"},16);
                var dim=Tile(new Color32(25,31,25,230));
                var high=Tile(new Color32(65,73,64,230));
                var clear=Tile(Color.clear);
                var brass=Tile(Gold);
                void Paint(GUIStyle g,Texture2D bg,Texture2D lit,int size=14)
                {
                    g.border=new RectOffset();g.overflow=new RectOffset();g.fontSize=size;g.font=null;
                    g.normal.background=bg;g.normal.textColor=Ivory;
                    g.hover.background=lit;g.hover.textColor=Gold;
                    g.active.background=high;g.active.textColor=Color.white;
                    g.focused=g.hover;g.onNormal=g.hover;g.onHover=g.active;g.onActive=g.active;g.onFocused=g.active;
                }
                Paint(_skin.label,clear,clear);_skin.label.hover.textColor=Ivory;
                Paint(_skin.box,dim,dim);_skin.box.alignment=TextAnchor.MiddleCenter;
                Paint(_skin.button,dim,high);_skin.button.padding=new RectOffset(8,8,5,5);
                Paint(_skin.textField,dim,high,17);
                Paint(_skin.toggle,dim,high);_skin.toggle.padding=new RectOffset(10,4,4,4);
                _skin.toggle.onNormal.textColor=Gold;
                _skin.button.alignment=TextAnchor.MiddleCenter;
                _skin.button.wordWrap=false;
                _skin.button.onNormal.background=brass;
                _skin.button.onNormal.textColor=Ink;
                _skin.button.onHover=_skin.button.onActive=_skin.button.onFocused=_skin.button.onNormal;
                Paint(_skin.verticalScrollbar,dim,dim);Paint(_skin.verticalScrollbarThumb,high,brass);
                Paint(_skin.verticalScrollbarUpButton,dim,dim);Paint(_skin.verticalScrollbarDownButton,dim,dim);
            }
            GUI.skin=_skin;
        }
        static readonly GUIStyle Rail=new GUIStyle {fixedHeight=20};
        static readonly GUIStyle Grip=new GUIStyle {fixedWidth=10,fixedHeight=20};

        internal static float Bar(Rect area,float value,float min,float max)
        {
            var r=InstrumentLayout.Rail(area);
            value=GUI.HorizontalSlider(r,value,min,max,Rail,Grip);
            var handle=InstrumentLayout.Handle(r,Mathf.InverseLerp(min,max,value));
            Fill(new Rect(r.x+5,r.center.y-2,r.width-10,4),Moss);
            Fill(new Rect(r.x+5,r.center.y-2,handle.x-r.x,4),Gold);
            Fill(handle,Ivory);
            return value;
        }
        static GUISkin _owner;
        static GUIStyle _label,_number;
        internal static float Row(string label,float value,float lo,float hi)
        {
            var r=GUILayoutUtility.GetRect(200,31,GUILayout.ExpandWidth(true));
            float split=r.width>=380?148:107;
            if(_label==null || _owner!=GUI.skin)
            {
                _owner=GUI.skin;
                _label=new GUIStyle(GUI.skin.label){alignment=TextAnchor.MiddleLeft,wordWrap=false};
                _number=new GUIStyle(_label){alignment=TextAnchor.MiddleRight};
            }
            GUI.Label(new Rect(r.x,r.y,split,r.height),label,_label);
            GUI.Label(new Rect(r.x+split,r.y,58,r.height),value.ToString("0.###"),_number);
            r.xMin+=split+68;
            return Bar(r,value,lo,hi);
        }
        internal static int Segments(int selected,string[] labels,int height=32)
        {
            var r=GUILayoutUtility.GetRect(120,height,GUILayout.ExpandWidth(true));
            for(int i=0;i<labels.Length;i++)
                if(GUI.Toggle(InstrumentLayout.Segment(r,i,labels.Length),i==selected,labels[i],GUI.skin.button))selected=i;
            return selected;
        }
        internal static void Fill(Rect rect,Color color)=>GUI.DrawTexture(rect,Texture2D.whiteTexture,ScaleMode.StretchToFill,true,0,color,0,0);
    }
}
