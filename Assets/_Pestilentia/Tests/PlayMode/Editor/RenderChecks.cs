using System;
using System.IO;
using UnityEngine;
using Pestilentia.Rendering;
using UnityEditor;

namespace Pestilentia.Tests
{
    internal static class RenderChecks
    {
        public static void Run(Camera camera)
        {
            var view=camera.GetComponent<RetroView>();
            if(!view || !view.HasStations) throw new Exception("Missing showcase camera.");
            var previous=RenderTexture.active;
            var output=RenderTexture.GetTemporary(1280,720,24);
            var image=new Texture2D(1280,720,TextureFormat.RGB24,false);
            bool srgb=GL.sRGBWrite;
            bool async=ShaderUtil.allowAsyncCompilation;
            try
            {
                ShaderUtil.allowAsyncCompilation=false;
                foreach(var size in new[]{new Vector2Int(1920,1080),new Vector2Int(1920,1200),new Vector2Int(3440,1440)})
                foreach(ResolutionPreset height in Enum.GetValues(typeof(ResolutionPreset)))
                {
                    view.Settings.Resolution=height;
                    view.Apply(size.x,size.y);
                    var rt=view.Target;
                    if(rt.height!=(int)height || Mathf.Abs(rt.width-(float)size.x*rt.height/size.y)>.51f ||
                        rt.filterMode!=FilterMode.Point || camera.targetTexture!=rt) throw new Exception("Incorrect target.");
                    view.Apply(size.x,size.y);
                    if(rt!=view.Target) throw new Exception("Target was reallocated.");
                }
                for(int station=0;station<3;station++)
                {
                    for(int profile=0;profile<4;profile++)
                    {
                        view.Select(profile);
                        view.Apply(1280,720);
                        if(profile==3)
                        {
                            if(view.Target || camera.targetTexture) throw new Exception("Clean did not release target.");
                            camera.targetTexture=output;
                            camera.Render();
                            camera.targetTexture=null;
                        }
                        else
                        {
                            camera.Render();
                            GL.sRGBWrite=true;
                            Graphics.Blit(view.Target,output,view.Grade);
                            GL.sRGBWrite=srgb;
                        }
                        RenderTexture.active=output;
                        image.ReadPixels(new Rect(0,0,1280,720),0,0);
                        File.WriteAllBytes($"Logs/Lab{station}_{view.ProfileName}.png",image.EncodeToPNG());
                        if(station==0 && profile==0)
                        {
                            var initial=image.GetPixels32();
                            view.Settings.Dither=false;
                            view.Apply(1280,720);
                            GL.sRGBWrite=true;
                            Graphics.Blit(view.Target,output,view.Grade);
                            GL.sRGBWrite=srgb;
                            RenderTexture.active=output;
                            image.ReadPixels(new Rect(0,0,1280,720),0,0);
                            var other=image.GetPixels32();
                            int changed=0;
                            for(int i=0;i<initial.Length;i++)
                                if(!initial[i].Equals(other[i])) changed++;
                            if(changed==0) throw new Exception("Dithering produced identical pixels.");
                            Debug.Log($"Dither comparison changed {changed} output pixels.");
                        }
                    }
                    view.NextStation();
                }
                view.Select(0);
                if(view.Settings.Resolution!=ResolutionPreset.Balanced) throw new Exception("Profile mutated.");
                view.Apply(Screen.width,Screen.height);
                Debug.Log("Retro check passed. 12 target combinations and 12 camera captures.");
            }
            finally
            {
                ShaderUtil.allowAsyncCompilation=async;
                GL.sRGBWrite=srgb;
                RenderTexture.active=previous;
                RenderTexture.ReleaseTemporary(output);
                UnityEngine.Object.Destroy(image);
            }
        }
    }
}
