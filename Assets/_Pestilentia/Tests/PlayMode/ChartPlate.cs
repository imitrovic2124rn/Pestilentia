#if UNITY_EDITOR
using UnityEngine;
using Pestilentia.Campaign;
namespace Pestilentia.Tests
{
    public sealed class ChartPlate:MonoBehaviour
    {
        public Voyage Session;
        private int _frames;
        private RenderTexture _surface;
        private void OnGUI()
        {
            if(!Session || _frames>=4)return;
            if(!_surface)_surface=new RenderTexture(1000,620,24);
            var old=RenderTexture.active;
            bool paint=Event.current.type==EventType.Repaint;
            if(paint)
            {
                GL.PushMatrix();RenderTexture.active=_surface;
                GL.Clear(true,true,Color.black);GL.LoadPixelMatrix(0,1000,620,0);
            }
            FieldUI.Apply();Session.DrawChart(1000,620);
            if(!paint)return;
            if(++_frames==4)
            {
                var tex=new Texture2D(1000,620,TextureFormat.RGB24,false);
                tex.ReadPixels(new Rect(0,0,1000,620),0,0);
                System.IO.File.WriteAllBytes("Chart"+Session.Story.Seed+".png",tex.EncodeToPNG());
                Destroy(tex);
            }
            RenderTexture.active=old;GL.PopMatrix();
        }
        private void OnDestroy(){if(_surface)Destroy(_surface);}
    }
}
#endif
