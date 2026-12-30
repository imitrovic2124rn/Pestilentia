using Pestilentia.Survival;
using UnityEngine;
using static Pestilentia.Procedural.StoneMesh;

namespace Pestilentia.Procedural
{
    internal sealed class HollowContent
    {
        private readonly StoneMesh _solid,_fine;
        private readonly Transform _root;
        private readonly WorldGenerationCoordinator _world;
        private static readonly Vector3 Up=Vector3.up;
        public HollowContent(Transform root,StoneMesh solid,StoneMesh fine,WorldGenerationCoordinator world)
        {
            _root=root; _solid=solid; _fine=fine; _world=world;
        }
        private GameObject ObjectAt(string label,Vector3 point,string layer="Interactable")
        {
            var go=new GameObject(label);
            go.transform.SetParent(_root,false);
            go.transform.position=point;
            go.layer=LayerMask.NameToLayer(layer);
            return go;
        }
        private GameObject UsePoint(string label,Vector3 center,Vector3 size)
        {
            var go=ObjectAt(label,center);
            go.AddComponent<BoxCollider>().size=size;
            return go;
        }
        internal void Populate(LevelGraph g,BiomeDefinition biome,float density)
        {
            foreach(var n in g.Nodes)
            {
                var rng=g.Random(10,n.Id);
                foreach(var site in n.Sites)
                {
                    var p=site.At;
                    switch(site.Kind)
                    {
                        case SiteKind.Capsule: Capsule(p); break;
                        case SiteKind.Console:
                            _fine.Box(p+Up*.55f,new(.38f,1.1f,.36f),Rust);
                            _fine.Box(p+Up*1.25f,new(.94f,.62f,.46f),Metal);
                            _fine.Box(p+new Vector3(0,1.3f,-.24f),new(.8f,.36f,.05f),Signal);
                            _fine.Box(p+new Vector3(.48f,1.3f,0),new(.04f,.42f,.29f),Glow);
                            UsePoint("Flight recorder",p+Up*.8f,new(1,1.6f,.56f)).AddComponent<ResearchTerminal>().Entry=
                                "EVACUATION  /  POD 17\nNavigation coordinates do not match the evacuation manifest. Emergency landing confirmed. Destination unknown. No carrier signal.";
                            break;
                        case SiteKind.Gate: Gate(p); break;
                        case SiteKind.Supply:
                            var pickup=Object.Instantiate(biome.Supplies[site.Variant],p+Up*.19f,Quaternion.identity,_root);
                            if(pickup.Kind==Resource.Repair)
                            {
                                _fine.Box(p+Up*.01f,new(1,.04f,.76f),Rust,0,22);
                                _fine.Box(p+new Vector3(.36f,.1f,0),new(.12f,.22f,.65f),Signal);
                            }
                            break;
                        case SiteKind.Hazard: Hazard(biome,n,p,(HazardKind)site.Variant,g.Random(120,n.Id)); break;
                        case SiteKind.Crown:
                            HollowForms.Crown(_solid,_fine,p,n.Id==0?7.15f:8.7f,rng.Range(0,6.28f),n.Id==0?1:0);
                            break;
                        case SiteKind.Growth:
                            HollowForms.Veil(_fine,p,Up,rng.Range(.65f,1.27f),rng.Pick(3));
                            break;
                        case SiteKind.Ribs:
                            HollowForms.Fossil(_solid,_fine,p,rng.Range(0,6.28f),n.Roof?5.1f:6.4f);
                            break;
                        case SiteKind.Spire:
                            HollowForms.Crown(_solid,_fine,p,rng.Range(5.9f,7.6f),rng.Range(0,6.28f),rng.Pick(2));
                            break;
                        default:
                            if(n.Role==Role.Exploration || n.Role==Role.Cache)
                                HollowForms.Crown(_solid,_fine,p,3.4f,rng.Range(0,6.28f),2);
                            else HollowForms.Talus(_solid,_fine,p,rng.Range(1.4f,3.4f),ref rng);
                            break;
                    }
                }
            }
        }
        private void Gate(Vector3 p)
        {
            for(int k=-1;k<=1;k+=2)
            for(int i=0;i<4;i++)
            {
                var foot=p+new Vector3(k*(2.12f-i*.13f),0,i*.6f);
                var elbow=foot+new Vector3(-k*.06f,2.05f-i*.12f+k*.2f,0);
                var shoulder=p+new Vector3(k*(1.55f-i*.14f),3.64f-i*.18f,i*.6f-.24f);
                var crest=p+new Vector3(k*.27f+.14f,4.3f-i*.22f+k*.18f,i*.6f-.44f);
                _solid.Form(foot,elbow,.55f,.33f,Bone);
                _solid.Form(elbow,shoulder,.34f,.24f,Bone);
                _solid.Form(shoulder,crest,.26f,.07f,Bone);
                _fine.Form(foot+Vector3.back*.45f,elbow+Vector3.back*.3f,.14f,.07f,Glow);
                _fine.Form(elbow+Vector3.back*.3f,shoulder+Vector3.back*.22f,.08f,.03f,Glow);
                for(int j=1;j<=3;j++)
                {
                    var start=Vector3.Lerp(shoulder,crest,j*.25f);
                    _fine.Form(start-Up*(.4f+.24f*j),start,.01f,.1f,Tissue,5);
                }
            }
            _fine.Box(p+new Vector3(0,1.55f,.27f),new(3,3.1f,.25f),Dark);
            for(int i=-5;i<=5;i++)
            {
                var pivot=p+new Vector3(i*.27f+.19f,1.4f,-.08f);
                _fine.Form(p+Vector3.right*(i*.26f),pivot,.18f,.125f,i==0?Glow:Tissue,5);
                _fine.Form(pivot,p+new Vector3(i*.22f-.1f,4.15f-.12f*Mathf.Abs(i),0),.13f,.23f,i==0?Glow:Tissue,5);
            }
            UsePoint("Lower fissure",p+Up*1.7f,new(3.2f,3.4f,.85f)).AddComponent<RegionExit>().World=_world;
        }
        private void Capsule(Vector3 p)
        {
            for(int i=-4;i<=4;i++)
            {
                _fine.Box(p+new Vector3(i*.305f,2.56f,-2.68f),new(.18f,.19f,.035f),i%2==0?Signal:Dark,-26);
                _fine.Box(p+new Vector3(i*.305f,.23f,-1.45f),new(.035f,.025f,1.44f),Metal);
            }
            _fine.Box(p+new Vector3(0,1.42f,-1.49f),new(1.93f,1.64f,.12f),Dark);
            for(int j=-8;j<=8;j++)
                _fine.Box(p+new Vector3(j*.108f,1.42f,-1.567f),new(.026f,1.49f,.041f),Metal);
            for(int sign=-1;sign<=1;sign+=2)
            {
                _fine.Box(p+new Vector3(sign*.96f,1.42f,-1.74f),new(.085f,1.56f,.18f),Rust);
                _fine.Box(p+new Vector3(sign*.96f,1.42f,-1.64f),new(.03f,1.36f,.034f),Signal);
                for(int i=0;i<3;i++)
                    _fine.Box(p+new Vector3(sign*.64f,.87f+.46f*i,-1.71f),new(.39f,.073f,.16f),Enamel);
            }
            HollowRelief.Wreck(_fine,p);
            // Octagonal pressure shell, open front vestibule and a buckled rear heat shield.
            _solid.Box(p+new Vector3(0,.1f,-.4f),new(3.6f,.2f,4.8f),Dark);
            _solid.Box(p+new Vector3(0,1.55f,1.75f),new(3.2f,2.8f,.32f),Rust,-5);
            _solid.Box(p+new Vector3(0,.58f,.55f),new(1.1f,.82f,1.4f),Metal);
            _fine.Box(p+new Vector3(0,1.48f,1.05f),new(1.1f,1.35f,.28f),Dark,6);
            for(int k=-1;k<=1;k+=2)
            {
                _solid.Box(p+new Vector3(k*1.64f,1.45f,-.25f),new(.34f,2.65f,4.5f),Metal,-k*5);
                _solid.Box(p+new Vector3(k*1.28f,3,-.25f),new(.36f,1.36f,4.6f),Rust,k*48);
                _solid.Box(p+new Vector3(k*1.31f,1.38f,-2.37f),new(.85f,2.55f,.3f),Metal);
                _fine.Box(p+new Vector3(k*.89f,1.44f,-2.54f),new(.09f,2.44f,.11f),Signal);
                for(int i=0;i<5;i++)
                {
                    var plate=p+new Vector3(k*1.89f,1.54f,-1.94f+i*.88f);
                    _solid.Box(plate,new(.23f,2.27f,.79f),i==3?Rust:Enamel,k*(i==3?17:5),i==3?11:0);
                    _fine.Box(plate+new Vector3(.13f*k,.44f,0),new(.12f,.38f,.72f),i==1?Signal:Dark,-k*5);
                }
                _solid.Box(p+new Vector3(k*2,.44f,1.4f),new(.57f,1.26f,.82f),Rust,k*39);
            }
            _solid.Box(p+new Vector3(0,3.41f,-.21f),new(1.93f,.34f,4.72f),Metal,4);
            _solid.Box(p+new Vector3(0,2.94f,-2.45f),new(2.28f,.62f,.43f),Dark);
            _fine.Box(p+new Vector3(0,2.94f,-2.68f),new(1.8f,.25f,.08f),Signal);
            _fine.Box(p+new Vector3(0,3.81f,.4f),new(.9f,.5f,.82f),Signal,8);
            for(int i=0;i<3;i++)
                _fine.Box(p+new Vector3(1.31f,1.8f-i*.22f,-2.545f),new(.51f,.11f,.04f),Bone,-12);
            _solid.Box(p+new Vector3(-2.64f,.48f,-1.15f),new(.17f,1.97f,1.85f),Rust,-66,15);
            for(int i=0;i<6;i++)
                _fine.Box(p+new Vector3((i-3)*.49f,.012f,3.5f),new(.36f,.03f,3+i*.36f),Dark,0,-5);
            var lamp=ObjectAt("Amber distress lamp",p+new Vector3(.68f,2.6f,-2.98f)).AddComponent<Light>();
            lamp.color=new Color(1,.35f,.05f); lamp.intensity=5; lamp.range=6; lamp.type=LightType.Point;
        }
        private void Hazard(BiomeDefinition biome,RegionNode n,Vector3 p,HazardKind kind,Stream rng)
        {
            var obj=ObjectAt(kind.ToString(),p,"Trigger");
            var v=obj.AddComponent<EnvironmentalHazard>();
            obj.GetComponent<Rigidbody>().isKinematic=true;
            obj.GetComponent<Rigidbody>().useGravity=false;
            var box=obj.GetComponent<BoxCollider>();
            box.isTrigger=true;
            float h=kind==HazardKind.Cloud?2.8f:.4f;
            box.enabled=false;v.Compound=true;
            v.Recipients=LayerMask.GetMask("Player","Creature");
            v.Category=kind;

            switch(kind)
            {
                case HazardKind.Pool: v.Damage=14; v.Type=DamageType.Corrosive; v.Status=Condition.Corroding; break;
                case HazardKind.Cloud: v.Damage=5; v.Exposure=16; v.ExposureGate=50; v.Type=DamageType.Toxic; v.Status=Condition.Poisoned; break;
                case HazardKind.Heat: v.Damage=16; v.Type=DamageType.Thermal; break;
                default: v.Damage=5; v.Exposure=10; v.Type=DamageType.Biological; v.Status=Condition.Exposed; break;
            }
            var zone=RegionAtmosphere.For(n);
            int pattern=(rng.Pick(7)+(int)n.Role+(int)n.Shape+(int)zone)%7;
            if(rng.Chance(.5f))
                pattern=kind==HazardKind.Cloud?6:zone==Archetype.VeinPassage?1:
                    zone==Archetype.SporeBasin?2:n.Roof?5:pattern;
            for(int j=0;j<7;j++)
            {
                if(((int)biome.Patterns & (1<<pattern))!=0 && (pattern!=6 || kind==HazardKind.Cloud || biome.Patterns==BiomeDefinition.Spread.Corridor))break;
                pattern=(pattern+1)%7;
            }
            obj.name+=" / "+(BiomeDefinition.Spread)(1<<pattern);
            var outward=(p-n.Center).normalized;
            outward=Quaternion.Euler(0,rng.Range(-23,23),0)*outward;
            var side=Vector3.Cross(Up,outward);
            float scale=rng.Range(.82f,1.04f)*Mathf.Clamp(biome.HazardScale,.75f,1.1f);
            var corner=n.Center+new Vector3(Mathf.Sign(outward.x)*n.X*.69f,0,Mathf.Sign(outward.z)*n.Z*.69f);
            float reach=Vector3.Distance(corner,p);
            for(int i=0;i<7;i++)
            {
                float t=(i%2==0?-1:1)*((i+1)/2);
                float x=0,z=0,r=.55f;
                switch(pattern)
                {
                    case 0: x=rng.Range(-2,2);z=rng.Range(-2,2);r=rng.Range(.28f,.56f);break;
                    case 1: x=i>=5?0:t*.61f;z=i>=5?-(i-4)*.61f:Mathf.Abs(t)*.4f;r=.51f-.05f*Mathf.Abs(t);break;
                    case 2: x=.87f*Mathf.Cos(i*1.047f);z=.87f*Mathf.Sin(i*1.047f);r=i==0?1.24f:.63f;break;
                    case 3: z=(reach-.34f)*i/(6*scale);x=Mathf.Sin(i)*.23f;r=.64f;break;
                    case 4: x=t*1.65f;z=.35f*Mathf.Sin(t);r=.59f;break;
                    case 5: x=t*1.27f;z=Mathf.Cos(t);r=rng.Range(.38f,.91f);break;
                    case 6: z=t*.86f;x=.42f*Mathf.Sin(t);r=.65f;break;
                }
                var center=i==0?p:p+scale*(side*(x+rng.Range(-.21f,.21f))+outward*(z+rng.Range(-.16f,.16f)));
                r*=scale;
                if(pattern==3 && i>0)center=Vector3.Lerp(p,corner,(reach-.34f)*i/(6*reach))+side*x;
                if(i>0 && !Placement.Fits(n,center,r,p,pattern==3?.81f:.68f))continue;
                bool wall=pattern==3 && i==6;
                if(wall)
                {
                    for(int j=-2;j<=2;j++)
                    {
                        var foot=center+side*(j*.18f);
                        var tip=corner+Up*(1.65f-.18f*Mathf.Abs(j))+side*j*.12f;
                        _fine.Form(foot,tip,.165f,.051f,Vein,6);
                        _fine.Form(tip-Up*.37f,tip,.136f,.038f,kind==HazardKind.Cloud?Pollen:Ember,6);
                    }
                }
                HollowRelief.Warning(_fine,center+Up*(i*.003f),kind,ref rng,obj,p,r,wall?Mathf.Max(1.65f,h):h);
            }
        }
    }
}
