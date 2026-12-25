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
                        case SiteKind.Hazard: Hazard(p,(HazardKind)site.Variant,ref rng); break;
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
        private void Hazard(Vector3 p,HazardKind kind,ref Stream rng)
        {
            var obj=ObjectAt(kind.ToString(),p,"Trigger");
            var v=obj.AddComponent<EnvironmentalHazard>();
            obj.GetComponent<Rigidbody>().isKinematic=true;
            obj.GetComponent<Rigidbody>().useGravity=false;
            var box=obj.GetComponent<BoxCollider>();
            box.isTrigger=true;
            float h=kind==HazardKind.Cloud?2.8f:.4f;
            box.size=new(2.36f,h,2.36f);
            box.center=Up*h*.5f;
            v.Recipients=LayerMask.GetMask("Player","Creature");
            v.Category=kind;

            switch(kind)
            {
                case HazardKind.Pool: v.Damage=14; v.Type=DamageType.Corrosive; v.Status=Condition.Corroding; break;
                case HazardKind.Cloud: v.Damage=5; v.Exposure=16; v.ExposureGate=50; v.Type=DamageType.Toxic; v.Status=Condition.Poisoned; break;
                case HazardKind.Heat: v.Damage=16; v.Type=DamageType.Thermal; break;
                default: v.Damage=5; v.Exposure=10; v.Type=DamageType.Biological; v.Status=Condition.Exposed; break;
            }
            HollowRelief.Warning(_fine,p,kind,ref rng);
        }
    }
}
