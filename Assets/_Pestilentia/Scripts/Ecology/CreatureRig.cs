using UnityEngine;
using Pestilentia.Procedural;
using static Pestilentia.Procedural.StoneMesh;

namespace Pestilentia.Ecology
{
    internal sealed partial class CreatureRig
    {
        private readonly Creature _a;
        private readonly Population _pop;
        private readonly CreatureDefinition _species;
        private readonly float _pattern;
        internal readonly System.Collections.Generic.Dictionary<Transform,Organ> Regions=new();
        private readonly MaterialPropertyBlock _tone=new();
        private Transform _crest;
        private float _alert;
        private bool _restore,_scarred;
        private void Mark(Transform bone,Organ organ,Vector3 center,Vector3 size)
        {
            Regions[bone]=organ;
            if(_a)CreatureHitZone.Bind(_a,bone,organ,center,size);
        }
        internal void Tint(Transform bone,Color tint)
        {
            _tone.SetColor("_BaseColor",tint);
            _tone.SetVector("_BaseMap_ST",new Vector4(3.8f,3.8f,_pattern,.5f*_pattern));
            bone.GetComponent<MeshRenderer>().SetPropertyBlock(_tone);
        }
        internal void Natural(Transform bone)=>Tint(bone,Color.Lerp(new Color(.53f,.96f,1.13f),new Color(1.23f,.79f,.49f),_pattern));
        private Transform _core,_head;
        private readonly Transform[] _limbs=new Transform[6],_tips=new Transform[6];
        private readonly Transform[] _plates=new Transform[2];
        private readonly float _size;
        private float _phase,_brace,_crouch,_warn,_step;
        private int _piece;
        private Transform Part(StoneMesh mesh,Transform parent,string name,Vector3 local)
        {
            var world=_pop.World;
            var key=((int)_species.Kind,++_piece);
            Transform tr;
            var cache=_pop.Parts;
            if(cache.TryGetValue(key,out var existing))
            {
                var obj=new GameObject(name);
                tr=obj.transform;tr.SetParent(parent,false);
                obj.AddComponent<MeshFilter>().sharedMesh=existing.mesh;
                var renderer=obj.AddComponent<MeshRenderer>();
                renderer.sharedMaterials=existing.materials;
                renderer.shadowCastingMode=UnityEngine.Rendering.ShadowCastingMode.Off;
            }
            else
            {
                tr=mesh.Bake(parent,name,world.Profiles[world.ProfileIndex].Biome,false,_pop.Meshes).transform;
                var painted=tr.GetComponent<MeshRenderer>();
                var materials=painted.sharedMaterials;
                for(int i=0;i<materials.Length;i++)if(materials[i]==world.Profiles[world.ProfileIndex].Biome.Ash)materials[i]=_pop.Skin(_species);
                painted.sharedMaterials=materials;
                if(_a)cache.Add(key,(tr.GetComponent<MeshFilter>().sharedMesh,tr.GetComponent<MeshRenderer>().sharedMaterials));
            }
            tr.gameObject.layer=_a?10:30;tr.localPosition=local;Natural(tr);Regions[tr]=Organ.Body;return tr;
        }
        public CreatureRig(Creature a):this(a.Colony,a.D,a.transform,a.Pattern,a){}
        internal CreatureRig(Population pop,CreatureDefinition species,Transform parent,float variant,Creature a=null)
        {
            _a=a;_pop=pop;_species=species;_pattern=variant;_size=species.Height;
            if((int)species.Kind>=4){BuildResident(parent);return;}
            if(species.Altitude>0)
            {
                var sac=new StoneMesh();
                sac.Segment(Vector3.down*.31f,Vector3.up*.14f,.08f,.21f,Rot);
                sac.Segment(Vector3.up*.14f,Vector3.up*.29f,.21f,.012f,Bone);
                for(int i=0;i<5;i++)
                {
                    var dir=Quaternion.Euler(0,72*i,0)*Vector3.forward;
                    sac.Segment(dir*.14f-Vector3.up*.12f,dir*.22f+Vector3.up*.12f,.024f,.032f,Glow);
                }
                _core=Part(sac,parent,"Lantern stomach",Vector3.up*.55f);
                var bell=new StoneMesh();
                Mark(_core,Organ.Sensor,new(0,-.13f,0),new(.27f,.3f,.29f));
                Vector3 Petal(int i,float reach)
                {
                    var dir=Quaternion.Euler(0,22.5f*i,0)*Vector3.forward;
                    return dir*reach*(1+dir.x*.28f)+Vector3.up*(.34f-reach*reach*(.86f+.21f*(i%2)));
                }
                for(int i=0;i<16;i++)
                {
                    var fringe=Petal(i,.54f);
                    bell.Tri(fringe,fringe*1.27f-Vector3.up*(i%2==0?.16f:.07f),Petal(i+1,.54f),i%3==0?Ash:Film);
                    bell.Segment(Petal(i,.32f),fringe,.018f,.006f,Ash,4);
                    bell.Tri(Vector3.up*.36f,Petal(i,.32f),Petal(i+1,.32f),Film);
                    bell.Quad(Petal(i,.32f),Petal(i,.54f),Petal(i+1,.54f),Petal(i+1,.32f),i%3==0?Cap:Film);
                    if(i%4==0)
                    {
                        bell.Segment(Petal(i,.16f),Petal(i,.32f),.018f,.023f,Glow);
                        bell.Segment(Petal(i,.32f),Petal(i,.54f),.023f,.008f,Glow);
                    }
                    else if(i%2==0) bell.Segment(Petal(i,.32f),Petal(i,.54f),.024f,.006f,Bone);
                }
                _head=Part(bell,_core,"Ciliated veil",Vector3.zero);
                Mark(_head,Organ.Plate,new(0,.19f,0),new(.81f,.21f,.81f));
                for(int i=0;i<6;i++)
                {
                    var thread=new StoneMesh();
                    thread.Segment(Vector3.zero,new Vector3(.045f,-.27f,.045f),.071f,.034f,Film);
                    var tail=new Vector3(.08f,-.56f+.055f*(i%3),-.04f);
                    thread.Segment(new Vector3(.045f,-.27f,.045f),tail,.036f,.013f,Bone);
                    thread.Segment(tail,tail+Vector3.down*.084f,.029f,.006f,i%2==0?Glow:Rot);
                    thread.Segment(new Vector3(.045f,-.27f,.045f),new Vector3(.08f,-.46f+.055f*(i%3),-.04f),.019f,.004f,i%3==0?Glow:Bone);
                    _limbs[i]=Part(thread,_core,"Feeding fringe",Quaternion.Euler(0,i*60,0)*Vector3.forward*.36f);
                    Mark(_limbs[i],Organ.Support,new(.05f,-.28f,0),new(.113f,.57f,.13f));
                }
                return;
            }
            bool hunter=species.Predator;
            bool grazer=species.Territory>0;
            int shell=hunter?Dark:Bone;
            var trunk=new StoneMesh();
            for(int i=0;i<5;i++)
            {
                var start=new Vector3(0,.055f*Mathf.Sin(i),-.85f+i*.26f);
                trunk.Segment(start,start+Vector3.forward*.34f,.11f+i*.043f,.18f+i*.035f,grazer?Tissue:hunter?(i%2==0?Dark:Crust):i%2==0?Bone:Enamel,7,.78f);
                trunk.Segment(start+Vector3.up*.15f,start+new Vector3(0,.34f,-.21f),.09f,.012f,hunter?Tissue:Crust);
                if(hunter)
                {
                    foreach(int s in new[]{-1,1})
                    {
                        var rib=start+new Vector3(s*.27f,.02f,-.22f);
                        trunk.Segment(start+Vector3.up*.15f,rib,.095f,.054f,Dark);
                        trunk.Segment(rib,start+new Vector3(s*.19f,-.2f,-.36f),.062f,.006f,Tissue);
                    }
                }
            }
            _core=Part(trunk,parent,"Keel",Vector3.up*_size*.49f);
            _core.localScale=Vector3.one*_size;
            if(grazer)
            {
                for(int j=0;j<2;j++)
                {
                    var plate=new StoneMesh();
                    float side=j==0?-1:1;
                    for(int k=0;k<5;k++)
                    {
                        float z=-.72f+k*.3f;
                        var peak=new Vector3(.33f*side,.28f+.1f*Mathf.Sin(k*.84f),z);
                        var rim=new Vector3(.63f*side,-.02f,z-.15f);
                        var basePoint=new Vector3(0,peak.y+.04f,z+.06f);
                        plate.Segment(basePoint,peak,.17f,.22f,k%2==0?Bone:Enamel,6,.75f);
                        plate.Segment(peak,rim,.21f,.09f,Bone,6,.74f);
                        plate.Segment(rim,rim+new Vector3(.08f*side,-.16f,-.2f),.085f,.005f,Crust);
                        plate.Segment(peak,peak+new Vector3(.1f*side,.16f,-.21f),.08f,.012f,Crust);
                    }
                    _plates[j]=Part(plate,_core,"Mantle",Vector3.zero);
                }
            }
            var ridge=new StoneMesh();
            for(int k=0;k<6;k++)
            {
                float z=-.83f+k*.221f;
                float span=(hunter?.18f:.24f)+.021f*k;
                foreach(int side in new[]{-1,1})
                {
                    var edge=new Vector3(side*span,.14f,z);
                    ridge.Segment(new(0,.25f,z+.073f),edge,.076f,.12f,Ash,6,.62f);
                    ridge.Segment(edge,edge+new Vector3(.072f*side,-.165f,-.12f),.098f,.009f,hunter?Vein:Crust,5);
                    if(grazer)ridge.Segment(edge,edge+new Vector3(.29f*side,.3f,-.15f),.11f,.018f,Ash);
                }
            }
            _crest=Part(ridge,_core,"Interlocking scutes",Vector3.zero);
            _crest.localScale=new Vector3(.9f+.2f*_pattern,.69f+.63f*_pattern,1);
            Mark(_crest,Organ.Plate,new(0,.285f,-.22f),new(.63f,.21f,1.39f));
            foreach(var plate in _plates)if(plate)Mark(plate,Organ.Plate,new(plate==_plates[0]?-.45f:.45f,.22f,-.08f),new(.42f,.36f,1.42f));
            var skull=new StoneMesh();
            skull.Segment(Vector3.zero,Vector3.forward*.4f,.32f,.13f,shell,6,.68f);
            foreach(int s in new[]{-1,1})
            {
                var tip=new Vector3(.29f*s,.31f,.61f);
                if(grazer)
                {
                    tip=new Vector3(s*.31f,.33f,.08f);
                    skull.Segment(new Vector3(s*.19f,-.08f,.22f),new Vector3(s*.3f,.12f,.65f),.135f,.009f,Bone);
                }
                if(hunter)
                {
                    tip=new Vector3(s*.42f,.43f,-.21f);
                    var cheek=new Vector3(s*.26f,.09f,.19f);
                    var sail=new Vector3(s*.46f,.52f,-.55f);
                    skull.Segment(cheek,sail,.098f,.017f,Dark,5);
                    skull.Tri(cheek,sail,new Vector3(s*.16f,.14f,-.42f),Tissue);
                    skull.Segment(cheek+Vector3.forward*.06f,tip,.021f,.005f,Glow);
                    skull.Segment(cheek,new Vector3(s*.53f,-.04f,.61f),.085f,.01f,Dark);
                    skull.Segment(new Vector3(s*.53f,-.04f,.61f),new Vector3(s*.21f,-.16f,.83f),.055f,.007f,Bone);
                    skull.Segment(new Vector3(s*.19f,.08f,0),new Vector3(s*.13f,.16f,.5f),.14f,.035f,Dark);
                    skull.Segment(new Vector3(s*.13f,.16f,.5f),new Vector3(s*.08f,-.16f,.6f),.072f,.006f,Bone);
                    skull.Segment(new Vector3(s*.16f,-.1f,.14f),new Vector3(s*.08f,-.23f,.64f),.086f,.013f,Tissue);
                }
                skull.Segment(new Vector3(.14f*s,.08f,.22f),tip,.052f,.014f,Tissue);
                var feeler=tip+new Vector3(.13f*s,.09f,hunter?.26f:.18f);
                skull.Segment(tip,feeler,.032f,.013f,Ash,5);
                skull.Segment(feeler,feeler+new Vector3(s*.09f,grazer?.04f:.16f,.14f),.021f,.004f,Glow,4);
                for(int tooth=0;tooth<4;tooth++)
                {
                    var root=new Vector3(.17f*s,-.07f+tooth*.033f,.21f+tooth*.061f);
                    skull.Segment(root,root+new Vector3(-s*.095f,-.14f,.06f),.04f,.002f,Ash,4);
                }
                skull.Segment(tip,tip+Vector3.up*.087f,.04f,.009f,Glow);
                skull.Segment(new Vector3(s*.2f,0,.17f),new Vector3(s*.11f,-.13f,.47f),.09f,.02f,Dark);
            }
            _head=Part(skull,_core,"Sensory fork",Vector3.forward*.49f);
            Mark(_head,Organ.Sensor,new(0,.06f,.35f),new(.6f,.53f,.79f));
            _head.localScale=Vector3.one*(.94f+.12f*_pattern);
            for(int i=0;i<6;i++)
            {
                int s=i%2==0?1:-1;
                var thigh=new StoneMesh();
                Vector3 knee=new(.46f*s,.25f,(i/2-1)*.18f);
                if(hunter)
                {
                    knee+=new Vector3(.14f*s,i<2?.26f:i>=4?.11f:-.09f,i<2?-.2f:.14f);
                    var spur=knee+new Vector3(.08f*s,.16f,-.25f);
                    thigh.Segment(knee*.7f,spur,.086f,.006f,Tissue);
                }
                thigh.Segment(Vector3.zero,knee,grazer?.19f:.108f,.065f,Dark);
                thigh.Segment(knee*.28f,knee*1.1f,.123f,.04f,shell);
                _limbs[i]=Part(thigh,_core,"Scute",new Vector3(.17f*s,0,(i/2-1)*.45f));
                var shin=new StoneMesh();
                shin.Segment(Vector3.up*.04f,Vector3.down*.105f,.1f,.073f,Ash,6);
                Mark(_limbs[i],Organ.Support,knee*.64f,new(Mathf.Abs(knee.x)*.8f,.23f,.21f));
                if(hunter)
                {
                    var hock=new Vector3(-.15f*s,-knee.y-.12f,i<2?-.38f:.36f);
                    shin.Segment(Vector3.zero,hock,.106f,.065f,Dark);
                    shin.Segment(hock,new Vector3(.06f*s,-knee.y-.49f,i<2?-.24f:.21f),.068f,.008f,Crust);
                }
                else shin.Segment(Vector3.zero,new Vector3(.15f*s,-.74f,.12f),grazer?.15f:.08f,grazer?.105f:.016f,Crust);
                _tips[i]=Part(shin,_limbs[i],"Tarsus",knee);
                Mark(_tips[i],Organ.Support,new(.048f*s,-.34f,.062f),new(.19f,.72f,.24f));
            }
        }
        public void Pose(float dt)
        {
            var act=_a.Mind.Current;
            _alert=Mathf.MoveTowards(_alert,act is Act.Flee or Act.Retreat or Act.Warn?1:0,dt*4);
            if(_a.Flinch>0 || _restore || (_a.Wounds.Wear>.45f)!=_scarred)
            {
                foreach(var pair in Regions)
                {
                    if(pair.Value==_a.LastRegion && _a.Flinch>.05f)Tint(pair.Key,new Color(1.5f,.47f,.34f));
                    else if(pair.Value==Organ.Plate && _a.Wounds.Wear>.45f)Tint(pair.Key,new Color(.56f,.27f,.18f));
                    else Natural(pair.Key);
                }
            }
            _restore=_a.Flinch>.05f;_scarred=_a.Wounds.Wear>.45f;
            float t=_a.Colony.Eco.Clock.Now+_a.Id,run=_a.Motor.Speed;
            float dead=act==Act.Dead?Mathf.Clamp01((_a.Colony.Eco.Clock.Now-_a.DeathTime)*2):0;
            if((int)_species.Kind>=4){PoseResident(t,dt,run,dead,_a.Displaying);return;}
            if(_a.D.Altitude>0)
            {
                _phase+=dt*(2.6f+run*1.4f);
                float beat=Mathf.Sin(_phase);
                float defend=_a.Strike.Stage==StrikeStage.Windup?1:0;
                _brace=Mathf.MoveTowards(_brace,defend,dt*6);
                beat=Mathf.Lerp(beat,1.55f,_brace);
                _core.localPosition=Vector3.up*(.49f+.07f*beat-dead*.25f);
                _core.localRotation=Quaternion.Euler(run*5+_a.Flinch*95,0,7*Mathf.Sin(t*2)+dead*108);
                _head.localScale=new Vector3(1+.12f*beat,1-.25f*beat+.22f*(_pattern-.5f),1+.12f*beat);
                for(int i=0;i<6;i++) _limbs[i].localRotation=Quaternion.Euler(12*Mathf.Sin(_phase+i*.65f)+run*9+_brace*26,0,15*Mathf.Cos(t+i));
                return;
            }
            _brace=Mathf.MoveTowards(_brace,_a.Strike.Stage==StrikeStage.Windup?1:0,dt*7);
            _warn=Mathf.MoveTowards(_warn,act==Act.Warn?1:0,dt*5);
            float prep=_brace;
            _crest.localRotation=Quaternion.Euler(6*_alert,0,_a.Wounds.Wear*10);
            _crest.localPosition=Vector3.down*_a.Wounds.Wear*.13f;
            if(_plates[0])
                for(int k=0;k<2;k++) _plates[k].localRotation=Quaternion.Euler(0,0,(k==0?-1:1)*
                    (Mathf.Lerp(prep*20+Mathf.Sin(t*2)*2,43+Mathf.Sin(t*9)*7,_warn)));
            _crouch=Mathf.MoveTowards(_crouch,act is Act.Rest or Act.Flee or Act.Stalk?.16f:0,dt*.87f);
            float low=.1f*prep+_crouch;
            _step=Mathf.MoveTowards(_step,Mathf.Clamp01(run*2),dt*9);
            _phase+=dt*run*6.28f*(.92f+.16f*_pattern)/_a.D.Stride;
            _core.localPosition=Vector3.up*_size*(.49f-low+.015f*Mathf.Sin(t*4)+(_a.D.Kind==Species.Carapace?.036f:.014f)*_step*Mathf.Sin(2*_phase)-dead*.24f);
            _core.localRotation=Quaternion.Euler(_a.Flinch*-85-18*prep+(_a.Strike.Stage==StrikeStage.Active?14:0),_a.Reaction*_a.Flinch*92,dead*87+_a.Wounds.Limp*9);
            _head.localRotation=Quaternion.Euler(act==Act.Feed?29+19*Mathf.Sin(t*11):act==Act.Observe?-20:4*Mathf.Sin(t*6),12*Mathf.Sin(t*3)+(_a.D.Kind==Species.Skitter && act==Act.Rest?8*Mathf.Pow(Mathf.Sin(3*t),9):0),0);
            for(int i=0;i<6;i++)
            {
                int sign=i%2==0?1:-1;
                float f=_phase+((i+i/2)%2)*Mathf.PI;
                float k=_step*(i==2?1-.77f*_a.Wounds.Limp:1);
                _limbs[i].localRotation=Quaternion.Euler(0,sign*32*Mathf.Sin(f)*k,sign*(dead*65+19*Mathf.Max(0,Mathf.Cos(f))*k));
                _tips[i].localRotation=Quaternion.Euler(-19*Mathf.Sin(f)*k,0,sign*(dead*45+low*120));
            }
        }
    }
}
