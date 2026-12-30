using UnityEngine;
using System.Collections.Generic;
using Pestilentia.Procedural;

namespace Pestilentia.Evolution
{
    // Off-hand telemetry gauntlet. Geometry is in camera space, independent of gun recoil.
    internal sealed class EvolutionRig
    {
        private readonly PlayerEvolution _e;
        private readonly List<Mesh> _owned=new();
        private Transform _hand,_scanner,_cloud,_mount,_meter,_needle;
        public EvolutionRig(PlayerEvolution e)=>_e=e;
        public void Dispose()
        {
            foreach(var m in _owned) Object.Destroy(m);
            _owned.Clear();
            foreach(var t in new[]{_hand,_mount,_cloud}) if(t){t.gameObject.SetActive(false);Object.Destroy(t.gameObject);}
        }
        public void Build()
        {
            Dispose();
            var cam=_e.Pilot.View.transform;
            Transform Bake(StoneMesh mesh,string name)=>mesh.Bake(cam,name,_e.Profile.Palette,false,_owned).transform;
            var s=new StoneMesh(1e-13f);
            void Rib(Vector3 start,Vector3 end,float radius,int material,float aspect=1)=>
                s.Segment(start,end,radius,radius*.86f,material,8,aspect);
            Rib(new(-.14f,-.12f,-.19f),Vector3.zero,.067f,9);
            Rib(new(-.047f,-.04f,-.064f),new(-.02f,-.016f,-.024f),.072f,6);
            Rib(new(-.04f,-.032f,-.053f),new(-.036f,-.029f,-.047f),.074f,8);
            Rib(Vector3.zero,new(.012f,.008f,.086f),.059f,9,.78f);
            for(int i=0;i<4;i++)
            {
                float x=-.029f+i*.027f;
                Rib(new(x,0,.058f),new(x+.009f,.012f,.115f),.017f,6);
                Rib(new(x+.009f,.012f,.115f),new(x+.015f,-.02f,.13f),.016f,9);
            }
            Rib(new(.036f,-.01f,.02f),new(.075f,.018f,.08f),.023f,9);
            if(_e.Visuals)
            {
                foreach(var d in _e.Profile.Traits)
                {
                    if(!_e.State.Has(d.Id)) continue;
                    int k=(int)d.Id;
                    for(int i=0;i<3;i++)
                    {
                        var v=new Vector3(-.069f+.028f*i,.023f*i,-.092f+.04f*i);
                        if(k==0 || k==7)
                        {
                            var a=v+new Vector3(-.009f,.05f,.003f);
                            var b=a+new Vector3(.028f,.03f,.028f);
                            s.Segment(a,b,.061f,.043f,d.Surface,7,.57f);
                            s.Segment(b,b+new Vector3(.006f,.007f,.006f),.043f,.035f,StoneMesh.Crust,7,.57f);
                            s.Segment(a+Vector3.left*.037f,b+Vector3.left*.036f,.012f,.003f,StoneMesh.Enamel,5);
                        }
                        else if(k==4 || k==6)
                        {
                            var root=new Vector3(-.035f+.029f*i,.038f,.045f+(k-4)*.024f);
                            s.Segment(root,root+new Vector3(-.018f,.045f,.014f),.015f,k==4?.01f:.002f,d.Surface,5);
                        }
                        else
                        {
                            float x=.012f*k-.047f+Mathf.Sin(i*2+k)*.009f;
                            var node=v+new Vector3(x,.088f,-.004f);
                            var bud=v+new Vector3(x+.024f,.111f,.036f);
                            Rib(node,bud,k==1?.009f:.004f,d.Surface);
                            if(k==2 || k==5) s.Segment(bud,bud+new Vector3(-.013f,.011f,.006f),.008f,.002f,d.Surface,5);
                        }
                    }
                }
                for(int i=0;i<_e.Stage;i++)
                {
                    var a=new Vector3(-.029f+i*.022f,.047f,.035f);
                    Rib(a,a+new Vector3(.011f,.006f,.058f),.004f,i>=2?5:12);
                }
            }
            _hand=Bake(s,"Telemetry gauntlet");
            s=new StoneMesh(1e-13f);
            _mount=new GameObject("Scanner mount").transform;
            _mount.SetParent(cam,false);
            Rib(new(0,-.04f,.08f),new(0,.112f,.08f),.033f,9);
            s.Box(new(0,.114f,.082f),new(.147f,.105f,.132f),6);
            s.Box(new(0,.117f,.016f),new(.142f,.101f,.019f),7);
            s.Box(new(0,.118f,.004f),new(.123f,.078f,.011f),9);
            for(int i=-1;i<=1;i+=2)
            {
                s.Box(new(.075f*i,.115f,.07f),new(.012f,.098f,.136f),9);
                Rib(new(.066f*i,.13f,.088f),new(.063f*i,.18f,.21f),.014f,6);
                Rib(new(.063f*i,.18f,.21f),new(.062f*i,.19f,.22f),.012f,5);
                s.Box(new(.049f*i,.166f,.066f),new(.034f,.009f,.091f),8);
                for(int j=0;j<4;j++)s.Box(new(.078f*i,.094f+j*.012f,.051f),new(.013f,.004f,.045f),6);
            }
            for(int i=-5;i<=5;i++)s.Box(new(.0095f*i,.143f,-.002f),new(.002f,i%5==0?.009f:.004f,.002f),6);
            s.Box(new(0,.119f,-.002f),new(.093f,.0015f,.002f),6);
            s.Box(new(-.052f,.091f,-.003f),new(.006f,.007f,.002f),8);
            _scanner=Bake(s,"VF-4 field spectrometer");
            _scanner.SetParent(_mount,false);
            s=new StoneMesh(1e-13f);
            s.Box(new(.046f,0,0),new(.092f,.007f,.003f),5);
            _meter=Bake(s,"Integration");_meter.SetParent(_scanner,false);
            _meter.localPosition=new Vector3(-.043f,.091f,-.003f);
            s=new StoneMesh(1e-13f);
            for(int i=-2;i<=2;i++)s.Box(new(.006f*i,0,0),new(.003f,.032f/(1+Mathf.Abs(i)),.003f),5);
            _needle=Bake(s,"Signal");_needle.SetParent(_scanner,false);
            foreach(var part in new[]{_hand,_scanner,_meter,_needle,_mount})part.gameObject.layer=2;
            s=new StoneMesh(1e-13f);
            for(int i=0;i<64;i++)
            {
                var v=Quaternion.Euler(0,i*137.5f,0)*Vector3.forward*(.12f+.86f*(i%11)/10);
                v.y=.04f+.38f*(i%7)/6;
                Rib(v,v+Vector3.up*.013f,.007f,i%5==0?5:17);
            }
            _cloud=Bake(s,"Dispersal");
            _cloud.SetParent(null,false);
            Show();
        }
        public void Show()
        {
            var p=_e.Pilot;
            bool show=(!p.Blocked || p.CampaignRun && p.CampaignRun.ShowHands) && !p.Flying;
            bool scan=show && _e.Travel>.35f && !_e.User.Vitals.Dead;
            _hand.gameObject.SetActive(scan || show && _e.Visuals && (_e.State.Owned.Count>0 || _e.Stage>0));
            _mount.gameObject.SetActive(scan);
            float h=.37f*Mathf.Tan(p.View.fieldOfView*Mathf.Deg2Rad*.5f);
            float lift=p.Settings.ReducedMotion?0:Mathf.Sin(Time.time*2)*.002f;
            float pulse=_e.EchoTime>0?Mathf.Sin(Time.time*8):_e.CloudTime>0?1:0;
            float roll=scan || p.Settings.ReducedMotion?0:pulse*5+_e.Stage*1.4f;
            _hand.localRotation=Quaternion.Euler(0,0,roll);
            _hand.localPosition=new Vector3(-h*Mathf.Min(1.25f,p.View.aspect*.71f),-h*(scan?.75f:.82f)+lift,.37f);
            float reach=Mathf.SmoothStep(0,1,_e.Extension);
            _hand.localPosition=Vector3.Lerp(_hand.localPosition,new Vector3(-.047f,-.064f,.52f),reach);
            _hand.localRotation*=Quaternion.Euler(-23*reach,17*reach,-53*reach);
            _hand.localScale=Vector3.one;
            if(scan)
            {
                var kit=_e.Profile;
                float u=Mathf.InverseLerp(.35f,1,_e.Travel);
                float ease=Mathf.Clamp01(kit.ProbeCurve.Evaluate(u));
                float arc=Mathf.Sin(Mathf.PI*ease);
                float sway=p.Settings.ReducedMotion?0:1;
                float step=Mathf.Sin(Time.time*9)*p.Motor.Intensity*sway;
                float settle=Mathf.Sin(u*6.283f)*arc*sway;
                var rest=kit.ProbeRest;
                rest.x*=Mathf.Min(1,p.View.aspect/.95f);
                rest.y+=.19f-h*.61f;
                var at=Vector3.Lerp(kit.ProbeHidden,rest,ease)+new Vector3(-.045f*arc,.035f*arc+lift+.006f*step,-.04f*settle);
                var turn=Quaternion.Slerp(Quaternion.Euler(kit.ProbeTilt),Quaternion.Euler(-5,-19,-4),ease);
                turn*=Quaternion.Euler(6*settle,0,step*1.3f);
                _mount.SetLocalPositionAndRotation(at,turn);
                _hand.SetLocalPositionAndRotation(at+turn*new Vector3(-.012f,-.042f,.027f),turn*Quaternion.Euler(-9*arc,0,-14-12*arc));
                _hand.localScale=Vector3.one;
                _meter.localScale=new Vector3(Mathf.Max(.015f,_e.Science.Progress),1,1);
                _needle.localPosition=new Vector3(.038f*Mathf.Sin(Time.time*3)*(1-_e.Science.Confidence),.119f,-.004f);
                _needle.localScale=new Vector3(1,.18f+.82f*_e.Science.Confidence,1);
            }
            _cloud.gameObject.SetActive(_e.CloudTime>0);
            if(_e.CloudTime>0)
            {
                _cloud.position=_e.CloudAt;
                _cloud.localScale=Vector3.one*_e.CloudRadius;
                _cloud.rotation=Quaternion.Euler(0,p.Settings.ReducedMotion?0:Time.time*12,0);
            }
        }
    }
}
