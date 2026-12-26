using UnityEngine;
namespace Pestilentia.Campaign
{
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
                Paint(_skin.horizontalSlider,high,high);_skin.horizontalSlider.fixedHeight=4;
                _skin.horizontalSlider.margin=new RectOffset(4,4,10,7);
                Paint(_skin.horizontalSliderThumb,brass,brass);_skin.horizontalSliderThumb.fixedWidth=9;
                Paint(_skin.verticalScrollbar,dim,dim);Paint(_skin.verticalScrollbarThumb,high,brass);
                Paint(_skin.verticalScrollbarUpButton,dim,dim);Paint(_skin.verticalScrollbarDownButton,dim,dim);
            }
            GUI.skin=_skin;
        }
        internal static void Fill(Rect rect,Color color)=>GUI.DrawTexture(rect,Texture2D.whiteTexture,ScaleMode.StretchToFill,true,0,color,0,0);
    }
}
