using UnityEngine;
using Pestilentia.Procedural;
using static Pestilentia.Procedural.StoneMesh;

namespace Pestilentia.Ecology
{
    internal sealed partial class CreatureRig
    {
        private static readonly Vector3 U=Vector3.up,F=Vector3.forward;
        private void BuildResident(Transform parent)
        {
            var type=_species.Kind;
            var body=new StoneMesh();var head=new StoneMesh();var armor=new StoneMesh();
            if((int)type>=9){BuildThreat(parent,type,body,head,armor);return;}
            if(type==Species.CeilingLurker)
            {
                for(int i=0;i<9;i++)
                {
                    var p=F*(i*.21f-1.15f)-U*(.015f*(i-5)*(i-5));
                    body.Segment(p,p+F*.26f,.08f+i*.016f,.14f+i*.011f,Dark,7,.53f);
                    armor.Segment(p-U*.065f,p+F*.21f-U*.065f,.16f+i*.014f,.11f+i*.012f,Ash,7,.52f);
                    armor.Segment(p-U*.08f,p-U*.26f-F*.09f,.045f,.005f,i%3==0?Glow:Crust,4);
                }
                for(int j=-2;j<=2;j++)head.Segment(Vector3.zero,new(j*.142f,-.44f,.24f-.033f*j*j),.065f,.008f,j==0?Glow:Bone,5);
                Assemble(parent,body,head,armor,.52f,new(0,-.1f,.56f),new(.52f,.19f,1.85f),new(0,-.11f,-.22f));
                for(int i=0;i<6;i++)
                {
                    int sign=i%2==0?1:-1;
                    var joint=new Vector3(sign*.43f,-.16f,.11f*(i/2-1));
                    Joint(i,new(0,0,(i/2-1)*.49f),joint,new(sign*.22f,.63f,.1f),Dark,Bone);
                }
            }
            if(type==Species.Bloodweaver)
            {
                for(int i=0;i<8;i++)
                {
                    var p=new Vector3(.05f*Mathf.Sin(i),.065f*Mathf.Sin(i*.47f),i*.137f-.66f);
                    float r=.079f+.136f*Mathf.Sin(.38f*i);
                    body.Segment(p,p+F*.21f,r,r*.84f,Vein,8);
                    armor.Segment(p+U*r*.63f,p+U*r*1.22f,r,.54f*r,Ash,6);
                    armor.Segment(p+U*r,p+U*r*1.5f-F*.12f,.04f,.008f,Rot,4);
                }
                for(int j=0;j<7;j++)
                {
                    var dir=Quaternion.Euler(0,0,j*360/7)*U*.11f;
                    head.Segment(dir,dir*1.27f+F*.2f,.046f,.012f,Bone,4);
                    head.Segment(dir*1.27f+F*.2f,F*.23f+dir*.66f,.015f,.003f,Tissue,4);
                }
                head.Segment(Vector3.zero,F*.31f,.095f,.027f,Vein);
                Assemble(parent,body,head,armor,.19f,new(0,.06f,.44f),new(.37f,.18f,.85f),new(0,.21f,-.09f));
                for(int i=0;i<6;i++)
                {
                    int sign=i%2==0?1:-1;
                    Joint(i,new(0,0,(i/2-1)*.28f),new(sign*.29f,.097f,-.1f),new(sign*.064f,-.28f,.14f),Vein,Dark,.052f);
                }
            }
            if(type==Species.RiftHound)
            {
                body.Segment(-F*.76f,F*.46f,.115f,.33f,Dark,8,.72f);
                for(int i=0;i<6;i++)
                {
                    var p=F*(.36f-.21f*i)+U*(.24f-.03f*i);
                    foreach(int sign in new[]{-1,1})
                    {
                        var edge=p+new Vector3(sign*(.35f-.035f*i),-.16f,-.19f);
                        armor.Segment(p,edge,.1f,.045f,Ash,5);
                        armor.Segment(edge,edge-U*.18f+F*.04f,.051f,.004f,Vein,5);
                        if(i==1 || i==3)armor.Tri(edge,p,p-U*.12f+F*.16f,Film);
                    }
                }
                for(int j=0;j<3;j++)
                {
                    var ray=Quaternion.Euler(0,0,120*j)*U*.24f;
                    head.Segment(Vector3.zero,ray+F*.29f,.14f,.065f,Ash);
                    head.Segment(ray+F*.29f,ray*.32f+F*.63f,.055f,.009f,Enamel);
                    head.Segment(ray*.3f,ray*.58f+F*.36f,.053f,.019f,Glow);
                }
                Assemble(parent,body,head,armor,.51f,F*.41f,new(.62f,.29f,1.03f),new(0,.16f,-.16f));
                for(int i=0;i<6;i++)
                {
                    int sign=i%2==0?1:-1;
                    Joint(i,new(0,0,(i/2-1)*.49f),new(.39f*sign,i<2?.26f:.04f,i<2?-.19f:.18f),new(.05f*sign,i<2?-.77f:-.55f,i<2?.33f:-.21f),Ash,Dark);
                }
            }
            if(type==Species.MimicBloom)
            {
                body.Segment(-U*.31f,U*.11f,.46f,.18f,Rot,9);
                for(int j=0;j<13;j++)
                {
                    var axis=Quaternion.Euler(0,j*360/13,0)*F;
                    var p=axis*(.65f+.16f*Mathf.Sin(5*j))-U*.28f;
                    body.Segment(U*.06f,p,.105f,.008f,j%2==0?Vein:Crust,5);
                    armor.Segment(axis*.39f-U*.13f,axis*.51f+U*(.12f+.09f*Mathf.Cos(j)),.12f,.01f,Ash,5);
                    head.Segment(axis*.17f,axis*.145f+U*.3f,.057f,.019f,Tissue,6);
                    head.Segment(axis*.145f+U*.3f,U*.46f+axis*.21f,.024f,.002f,Bone,4);
                }
                head.Segment(Vector3.zero,U*.34f,.11f,.058f,Glow);
                Assemble(parent,body,head,armor,.32f,U*.09f,new(.84f,.28f,.82f),new(0,.03f,0));
                for(int i=0;i<6;i++)
                {
                    var leaf=new StoneMesh();
                    var peak=U*(.66f+.04f*(i%3))-F*.29f;
                    for(int s=-1;s<=1;s+=2)
                    {
                        var rib=new Vector3(s*.18f,.31f,.05f);
                        leaf.Tri(Vector3.zero,rib,peak,Ash);leaf.Tri(peak,rib,Vector3.zero,Ash);
                        leaf.Segment(rib,peak,.044f,.009f,Cap,4);
                    }
                    leaf.Segment(Vector3.zero,peak,.06f,.006f,Fibre);
                    var q=Quaternion.Euler(0,60*i,0);
                    _limbs[i]=Part(leaf,_core,"Valve",q*F*.31f);
                    _limbs[i].localRotation=q;
                    Mark(_limbs[i],Organ.Plate,new(0,.33f,-.082f),new(.31f,.62f,.18f));
                }
            }
            if(type==Species.PaleWanderer)
            {
                body.Segment(-U*.24f,U*.24f,.24f,.118f,Ash);
                body.Segment(U*.24f,U*.57f+F*.26f,.12f,.071f,Bone);
                for(int i=0;i<7;i++)
                {
                    var axis=Quaternion.Euler(0,360*i/7,0)*F;
                    armor.Segment(axis*.08f+U*.21f,axis*.31f-U*.33f,.105f,.013f,Enamel);
                    var antler=axis*.24f+U*(.38f+.13f*Mathf.Sin(i*4));
                    head.Segment(Vector3.zero,antler,.061f,.009f,Ash);
                    head.Segment(antler*.65f,antler+axis*.19f-U*.15f,.035f,.004f,i%2==0?Glow:Bone,5);
                }
                Assemble(parent,body,head,armor,1.41f,new(0,.56f,.25f),new(.54f,.46f,.57f),Vector3.zero);
                for(int i=0;i<6;i++)
                {
                    int sign=i%2==0?1:-1;
                    Joint(i,new(0,0,(i/2-1)*.13f),new(sign*.41f,-.41f,(i/2-1)*.36f),new(-sign*.12f,-1,.09f),Bone,Ash,.066f);
                }
            }
        }
        private void Assemble(Transform root,StoneMesh body,StoneMesh head,StoneMesh armor,float height,Vector3 neck,Vector3 size,Vector3 offset)
        {
            _core=Part(body,root,"Viscera",U*height);
            _head=Part(head,_core,"Receptors",neck);
            _crest=Part(armor,_core,"Scutes",Vector3.zero);
            _crest.localScale=new Vector3(.92f+.16f*_pattern,.81f+.38f*_pattern,1);
            Mark(_crest,Organ.Plate,offset,size);
            var b=_head.GetComponent<MeshFilter>().sharedMesh.bounds;
            Mark(_head,Organ.Sensor,b.center,b.size*.84f);
            _head.localScale=Vector3.one*(.93f+.14f*_pattern);
        }
        private void Joint(int i,Vector3 root,Vector3 bend,Vector3 end,int outer,int inner,float r=.092f)
        {
            var upper=new StoneMesh();var lower=new StoneMesh();
            upper.Segment(Vector3.zero,bend,r*1.26f,r*.68f,outer,6);
            upper.Segment(bend*.73f,bend*1.1f,r,r*.41f,inner,5);
            lower.Segment(Vector3.zero,end,r*.76f,r*.27f,inner,6);
            lower.Segment(end,end+F*.12f,r*.51f,.005f,Bone,5);
            _limbs[i]=Part(upper,_core,"Fulcrum",root);
            _tips[i]=Part(lower,_limbs[i],"Hook",bend);
            Mark(_tips[i],Organ.Support,end*.5f,new(Mathf.Abs(end.x)+r,Mathf.Abs(end.y)+r,Mathf.Abs(end.z)+r));
        }
        private void PoseResident(float t,float dt,float speed,float dead,bool alert)
        {
            _brace=Mathf.MoveTowards(_brace,alert?1:0,dt*4);
            bool bloom=_species.Kind==Species.MimicBloom;
            _phase+=dt*(1+speed*4);
            _core.localRotation=Quaternion.Euler(-_brace*9+(_a?_a.Flinch*72:0),0,dead*(bloom?21:69));
            _core.localScale=new Vector3(1,1-dead*.52f+.025f*Mathf.Sin(3*t),1);
            _head.localRotation=Quaternion.Euler(_a && _a.Mind.Current==Act.Feed?34+13*Mathf.Sin(13*t):7*Mathf.Sin(2*t),Mathf.Sin(t)*16,0);
            if((int)_species.Kind>=9)PoseThreat(t,dead);
            if(bloom)_head.localScale=Vector3.one*Mathf.Lerp(.25f,1.34f,_brace);
            for(int i=0;i<6;i++)
            {
                float pulse=Mathf.Sin(_phase+(i+i/2)*Mathf.PI)*(i==2 && _a?1-_a.Wounds.Limp*.74f:1);
                if(bloom)_limbs[i].localRotation=Quaternion.Euler(74*_brace+4*Mathf.Sin(t*2+i)+83*dead,i*60,0);
                else
                {
                    if(_species.Kind==Species.SiphonWraith)
                    {
                        _limbs[i].localRotation=Quaternion.Euler(19*Mathf.Sin(t*3+i)+38*_brace,0,(i%2==0?1:-1)*(18+dead*48));
                        _tips[i].localRotation=Quaternion.Euler(28*Mathf.Sin(t*3+i-1),0,0);
                        continue;
                    }
                    float k=_species.Kind==Species.CeilingLurker?3+_brace*18:Mathf.Clamp(speed*14,1,23);
                    _limbs[i].localRotation=Quaternion.Euler(k*pulse,0,(i%2==0?1:-1)*(dead*54+_brace*8));
                    _tips[i].localRotation=Quaternion.Euler(-.72f*k*pulse,0,dead*31);
                }
            }
        }
        internal void Preview(float t,float dt,bool alert)
        {
            if((int)_species.Kind>=4)PoseResident(t,dt,0,0,alert);
            else if(_species.Kind==Species.VeilDrifter)_head.localScale=new Vector3(1,1+.15f*Mathf.Sin(3*t),1);
            else
            {
                _head.localRotation=Quaternion.Euler(5*Mathf.Sin(t)-(alert?21:0),12*Mathf.Sin(t*2),0);
                _crest.localRotation=Quaternion.Euler(alert?9:0,0,0);
                if(_plates[0])for(int i=0;i<2;i++)_plates[i].localRotation=Quaternion.Euler(0,0,(i==0?-1:1)*(alert?43:2));
            }
        }
    }
}
