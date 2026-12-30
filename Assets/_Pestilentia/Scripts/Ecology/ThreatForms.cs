using UnityEngine;
using Pestilentia.Procedural;
using static Pestilentia.Procedural.StoneMesh;

namespace Pestilentia.Ecology
{
    internal sealed partial class CreatureRig
    {
        private void BuildThreat(Transform parent,Species type,StoneMesh body,StoneMesh head,StoneMesh shell)
        {
            var right=Vector3.right;
            bool air=type==Species.SiphonWraith;
            bool brood=type==Species.BroodSentinel;
            bool ram=type==Species.Ripperback;
            float h=air?.48f:brood?.86f:ram?.58f:.46f;
            if(type==Species.Spindlemaw)
            {
                for(int i=0;i<10;i++)
                {
                    var p=F*(i*.19f-1.24f)+U*(.055f*Mathf.Max(0,i-5)*Mathf.Max(0,i-5));
                    float r=.08f+.022f*i;
                    body.Segment(p,p+F*.26f+U*(i>5?.31f:0),r,r*.8f,Ash);
                    shell.Segment(p+U*r*.66f,p+U*r*1.39f-F*.09f,r*.83f,.022f,Dark,5);
                }
                for(int s=-1;s<=1;s+=2)
                {
                    var socket=right*(s*.125f);
                    head.Segment(socket-F*.21f,socket+F*.33f,.155f,.084f,Vein);
                    head.Segment(socket+F*.31f,socket+F*.38f,.092f,.044f,Ember);
                    head.Segment(socket,socket*2+U*.24f-F*.26f,.063f,.008f,Bone);
                }
                Assemble(parent,body,head,shell,h,new(0,.9f,.56f),new(.38f,.29f,1.08f),U*.15f-F*.34f);
            }
            if(ram)
            {
                body.Segment(-F*.68f,F*.43f,.29f,.47f,Ash,9);
                for(int j=0;j<6;j++)
                {
                    var p=F*(j*.21f-.68f)+U*.24f;
                    shell.Segment(p,p-F*.28f+U*(.22f+.075f*j)+right*(j%2==0?.16f:-.06f),.255f,.018f,Enamel,5,.57f);
                }
                shell.Segment(right*.29f+F*.19f,right*.59f+F*.6f,.29f,.07f,Dark);
                head.Segment(-F*.16f,F*.44f,.37f,.18f,Ash);
                for(int s=-1;s<=1;s+=2)
                {
                    var jaw=right*s*.18f;
                    head.Segment(jaw-U*.13f,jaw+F*.6f+U*.07f,.093f,.009f,Bone);
                    head.Segment(jaw+U*.15f,jaw+U*.11f+F*.32f,.084f,.037f,Ember);
                }
                Assemble(parent,body,head,shell,h,F*.5f,new(.82f,.46f,1.16f),U*.42f);
            }
            if(air)
            {
                body.Segment(-U*.38f,U*.21f,.09f,.31f,Ash);
                shell.Segment(U*.17f,U*.4f,.34f,.09f,Enamel);
                Vector3 Rim(int i)
                {
                    float a=i*Mathf.PI/6;
                    return new Vector3(Mathf.Cos(a)*1.14f,.1f+.14f*Mathf.Sin(3*a),Mathf.Sin(a)*.72f-.24f);
                }
                for(int i=0;i<12;i++)
                {
                    var p=Rim(i);var q=Rim(i+1);
                    body.Tri(U*.24f,p,q,Film);body.Tri(U*.24f,q,p,Film);
                    body.Segment(U*.19f,p,.046f,.012f,i%3==0?Glow:Vein);
                    body.Segment(p,q,.026f,.016f,Ash);
                }
                head.Segment(Vector3.zero,-U*.43f+F*.26f,.14f,.031f,Vein);
                for(int i=-1;i<=1;i+=2)head.Segment(Vector3.zero,right*i*.28f+F*.29f,.075f,.023f,Glow);
                Assemble(parent,body,head,shell,h,F*.18f-U*.18f,new(.66f,.22f,.65f),U*.24f);
            }
            if(brood)
            {
                body.Segment(-U*.36f,U*.24f,.34f,.57f,Ash,10);
                for(int j=0;j<11;j++)
                {
                    var p=Quaternion.Euler(0,j*360f/11,0)*F;
                    shell.Segment(p*.25f+U*.3f,p*.8f-U*.11f,.215f,.1f,Enamel,5,.68f);
                    shell.Segment(p*.67f,p*.86f+U*.3f,.066f,.012f,Bone);
                    body.Segment(p*.25f+U*.21f,p*.32f+U*(.43f+.1f*(j%3)),.091f,.055f,j%2==0?Glow:Cap);
                }
                head.Segment(-F*.22f,F*.26f,.31f,.165f,Ash);
                for(int i=-2;i<=2;i++)head.Segment(F*.16f,right*i*.17f+F*.39f+U*(.24f-.06f*i*i),.062f,.021f,Pollen);
                Assemble(parent,body,head,shell,h,F*.59f,new(1.38f,.32f,1.14f),U*.18f);
            }
            for(int i=0;i<6;i++)
            {
                float s=i%2==0?1:-1,z=i/2-1;
                float reach=air?.31f:brood?.69f:ram?.39f:.5f;
                Joint(i,new(s*(brood?.32f:.14f),0,z*.29f),new(s*reach,air?-.26f:.14f,z*.19f),
                    new(-s*.13f,air?-.49f:-h-.14f,air?-.35f:.08f),Ash,air?Vein:Enamel,air?.048f:ram||brood?.159f:.079f);
            }
        }
        private void PoseThreat(float t,float dead)
        {
            float pulse=_brace*(1-dead);
            float strike=_a && _a.Strike.Stage==StrikeStage.Active?1:0;
            switch(_species.Kind)
            {
                case Species.Spindlemaw:
                    _head.localScale=new Vector3(1+.32f*pulse,1+.25f*pulse,1+.24f*strike);
                    _head.localRotation=Quaternion.Euler(6*Mathf.Sin(t*3)-12*pulse+22*strike,0,0);break;
                case Species.Ripperback:
                    _crest.localRotation=Quaternion.Euler(22*pulse-34*strike,0,0);
                    _head.localRotation=Quaternion.Euler(36*pulse-52*strike,0,0);break;
                case Species.SiphonWraith:
                    _core.localScale=new Vector3(1-.33f*pulse,1+.16f*Mathf.Sin(4*t)-dead*.6f,1);
                    _head.localScale=Vector3.one*(1+.63f*pulse);break;
                case Species.BroodSentinel:
                    _crest.localScale=new Vector3(1+.29f*pulse,1-.43f*pulse,1+.23f*pulse);
                    _head.localRotation=Quaternion.Euler(-31*pulse+43*strike,22*Mathf.Sin(t*4)*pulse,0);break;
            }
        }
    }
}
