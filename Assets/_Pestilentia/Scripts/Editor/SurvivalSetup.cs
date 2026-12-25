using System.Linq;
using Pestilentia.Core;
using Pestilentia.Player;
using Pestilentia.Survival;
using Pestilentia.Weapons;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace Pestilentia.Editor
{
    public static class SurvivalSetup
    {
        private const string PlayerPath=Foundation.Root+"Prefabs/Player/Player.prefab";
        private const string ProfilePath=Foundation.Root+"ScriptableObjects/Human_Survival_Default.asset";
        private const string Items=Foundation.Root+"Prefabs/Interactables/";
        private static GameObject Node(Transform parent,string label,Vector3 at,string layer="Environment")
        {
            var go=new GameObject(label);
            go.layer=LayerMask.NameToLayer(layer);
            go.transform.SetParent(parent,false);
            go.transform.localPosition=at;
            return go;
        }
        private static GameObject Part(Transform parent,string label,Vector3 at,Vector3 size,string mat,
            bool solid=true,PrimitiveType shape=PrimitiveType.Cube)
        {
            var go=GameObject.CreatePrimitive(shape);
            go.name=label;
            go.layer=solid?LayerMask.NameToLayer("Environment"):parent.gameObject.layer;
            go.transform.SetParent(parent,false);
            go.transform.localPosition=at;
            go.transform.localScale=size;
            if(!solid) Object.DestroyImmediate(go.GetComponent<Collider>());
            go.GetComponent<Renderer>().sharedMaterial=WorldMaterial(mat);
            return go;
        }
        internal static Material WorldMaterial(string id)=>SurfaceLibrary.Get(id switch {
            "Arm_Ceramic"=>"Calcite","Arm_Shell"=>"Flesh","Arm_Grip"=>"Grate","Arm_Safety"=>"Emergency",
            "Arm_Olive"=>"Corrosion","Arm_Gunmetal"=>"Metal","Arm_Steel"=>"Paint",_=>id });
        internal static void DepthLabel(TextMesh text)
        {
            const string path=SurfaceLibrary.Art+"Materials/StencilLetter.mat";
            var mat=AssetDatabase.LoadAssetAtPath<Material>(path);
            if(!mat)
            {
                mat=new Material(Shader.Find("Pestilentia/StencilLetter"));
                AssetDatabase.CreateAsset(mat,path);
            }
            text.gameObject.AddComponent<WorldLabel>().Lettering=mat;
        }
        private static void Sign(Transform parent,string text,float x,float y,float z,float size=.042f)
        {
            var t=Node(parent,text,new(x,y,z)).AddComponent<TextMesh>();
            t.anchor=TextAnchor.MiddleCenter;
            t.alignment=TextAlignment.Center;
            t.fontSize=72;
            t.characterSize=size;
            t.font=Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
            t.GetComponent<MeshRenderer>().sharedMaterial=t.font.material;
            t.color=new Color(1,.83f,.52f);
            t.text=text;
            DepthLabel(t);
        }
        private static ResourcePickup Item(Resource kind)
        {
            string path=Items+kind+".prefab";
            var existing=AssetDatabase.LoadAssetAtPath<GameObject>(path);
            if(existing) return existing.GetComponent<ResourcePickup>();
            var obj=Node(null,kind.ToString(),Vector3.zero,"Pickup");
            var pickup=obj.AddComponent<ResourcePickup>();
            pickup.Kind=kind;
            pickup.Amount=new[]{35,40,18,45,8,1}[(int)kind];
            pickup.Label=new[]{"medical kit","repair cartridge","M-7 rounds","K-12 magazine","S-4 shells","biological sample"}[(int)kind];
            obj.AddComponent<BoxCollider>().size=new(.5f,.38f,.32f);
            void Piece(string name,Vector3 pos,Vector3 scale,string mat,PrimitiveType type=PrimitiveType.Cube)=>
                Part(obj.transform,name,pos,scale,mat,false,type);
            if(kind==Resource.Medical)
            {
                Piece("Enamel case",new(0,-.035f,0),new(.46f,.27f,.29f),"Arm_Ceramic");
                Piece("Handle",new(0,.12f,0),new(.22f,.055f,.06f),"Arm_Grip");
                Piece("Vertical",new(0,-.03f,-.15f),new(.06f,.2f,.02f),"Arm_Shell");
                Piece("Horizontal",new(0,-.03f,-.15f),new(.2f,.06f,.02f),"Arm_Shell");
            }
            else if(kind==Resource.Repair || kind==Resource.Sample)
            {
                bool sample=kind==Resource.Sample;
                Piece("Base",new(0,-.14f,0),new(.32f,.04f,.32f),"Arm_Gunmetal",PrimitiveType.Cylinder);
                Piece("Seal",new(0,.16f,0),new(.29f,.03f,.29f),"Arm_Steel",PrimitiveType.Cylinder);
                Piece("Core",Vector3.zero,new(.23f,sample?.3f:.135f,.23f),sample?"Lumen":"Hazard",
                    sample?PrimitiveType.Sphere:PrimitiveType.Cylinder);
                for(int i=-1;i<=1;i+=2) Piece("Strut",new(.13f*i,0,0),new(.025f,.3f,.03f),"Arm_Steel");
            }
            else
            {
                bool shells=kind==Resource.Shotgun;
                int n=shells?4:kind==Resource.Carbine?6:5;
                Piece("Tray",new(0,-.11f,0),new(.49f,.15f,.25f),shells?"Arm_Grip":"Arm_Olive");
                for(int i=0;i<n;i++)
                {
                    float x=(i-(n-1)*.5f)*.44f/n;
                    float h=shells?.16f:n==6?.225f:.1f;
                    Piece("Round",new(x,h*.5f-.04f,0),new(.39f/n,h*.5f,.39f/n),
                        shells?"Arm_Shell":n==6?"Arm_Steel":"Arm_Safety",PrimitiveType.Cylinder);
                    Piece("Cap",new(x,h-.04f,0),new(.39f/n,.012f,.39f/n),"Arm_Ceramic",PrimitiveType.Cylinder);
                }
            }
            var prefab=PrefabUtility.SaveAsPrefabAsset(obj,path);
            Object.DestroyImmediate(obj);
            return prefab.GetComponent<ResourcePickup>();
        }
        private static void Outfit()
        {
            var profile=AssetDatabase.LoadAssetAtPath<PlayerSurvivalProfile>(ProfilePath);
            if(!profile)
            {
                profile=ScriptableObject.CreateInstance<PlayerSurvivalProfile>();
                AssetDatabase.CreateAsset(profile,ProfilePath);
            }
            var pickups=System.Enum.GetValues(typeof(Resource)).Cast<Resource>().Select(Item).ToArray();
            var root=PrefabUtility.LoadPrefabContents(PlayerPath);
            try
            {
                if(root.GetComponent<PlayerSurvival>()) return;
                var data=new SerializedObject(root.AddComponent<PlayerSurvival>());
                data.FindProperty("_profile").objectReferenceValue=profile;
                data.FindProperty("_mask").intValue=LayerMask.GetMask("Environment","Default","Creature","Interactable","Pickup");
                var items=data.FindProperty("_resources");
                items.arraySize=pickups.Length;
                for(int i=0;i<items.arraySize;i++) items.GetArrayElementAtIndex(i).objectReferenceValue=pickups[i];
                data.ApplyModifiedPropertiesWithoutUndo();
                PrefabUtility.SaveAsPrefabAsset(root,PlayerPath);
            }
            finally { PrefabUtility.UnloadPrefabContents(root); }
        }

        [MenuItem("Pestilentia/Install survival annex")]
        public static void Setup()
        {
            if(!Application.isBatchMode && !EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo()) return;
            var previous=EditorSceneManager.GetSceneManagerSetup();
            try
            {
                Outfit();
                var scene=EditorSceneManager.OpenScene(Foundation.PathFor(SceneLoader.Chamber));
                if(GameObject.Find("Survival annex")) return;
                foreach(var target in Object.FindObjectsByType<PracticeTarget>(FindObjectsInactive.Include))
                {
                    if(!target.TryGetComponent<Health>(out var health)) health=target.gameObject.AddComponent<Health>();
                    Configure(health,100000);
                }
                Build();
                if(!EditorSceneManager.SaveScene(scene)) throw new System.Exception(scene.path);
                AssetDatabase.SaveAssets();
                Debug.Log("Survival installation passed.");
            }
            finally { if(previous.Any(s=>s.isLoaded && s.path!="")) EditorSceneManager.RestoreSceneManagerSetup(previous); }
        }
        private static void Configure(Health health,float hp,float resistance=0)
        {
            var data=new SerializedObject(health);
            data.FindProperty("_maximum").floatValue=hp;
            if(resistance>0)
            {
                var list=data.FindProperty("_resistance");
                list.arraySize=1;
                var r=list.GetArrayElementAtIndex(0);
                r.FindPropertyRelative("Type").intValue=(int)DamageType.Kinetic;
                r.FindPropertyRelative("Fraction").floatValue=resistance;
            }
            data.ApplyModifiedPropertiesWithoutUndo();
        }
        private static void Drop(Transform parent,Resource type,Vector3 at,string label=null)
        {
            var go=(GameObject)PrefabUtility.InstantiatePrefab(Item(type).gameObject,parent);
            go.transform.localPosition=at;
            if(label!=null) go.name=label;
            PrefabUtility.RecordPrefabInstancePropertyModifications(go.transform);
            PrefabUtility.RecordPrefabInstancePropertyModifications(go);
        }
        private static void Build()
        {
            var root=Node(null,"Survival annex",new(-48,0,-12)).transform;
            var data=new SerializedObject(GameObject.Find("Application Entry").GetComponent<SceneEntry>());
            var list=data.FindProperty("_spawns");
            void Spawn(string name,float x,float y,float z)
            {
                var spawn=Node(root,"Lab "+name,new(x,y+.06f,z)).AddComponent<PlayerSpawnPoint>();
                list.InsertArrayElementAtIndex(list.arraySize-1);
                list.GetArrayElementAtIndex(list.arraySize-2).objectReferenceValue=spawn;
            }
            Spawn("Medical",-12,0,-12);
            Spawn("Hazards",0,0,-12);
            Spawn("Interaction",12,0,-12);
            Spawn("Targets",-10,0,4);
            Spawn("Falls",13,11,21);
            data.ApplyModifiedPropertiesWithoutUndo();
            void Block(string name,Vector3 at,Vector3 size,string mat)=>Part(root,name,at,size,mat);
            for(int i=-4;i<=4;i++) for(int j=-3;j<=3;j++)
                Block("Deck",new(i*4,-.2f,j*5),new(4,.4f,5),(i%2==0)?"Metal":"Grate");
            Block("Landing apron",new(9,-.2f,27),new(18,.4f,19),"Metal");
            Block("Backstop",new(-9,2,17),new(18,4,.5f),"Concrete");
            for(int i=-1;i<=1;i+=2)
            {
                Block("Perimeter",new(17.8f*i,1.5f,0),new(.4f,3,35),"Metal");
                Block("Path",new(6.5f*i,.01f,-7),new(.16f,.02f,19),"Hazard");
            }
            Block("Bulkhead",new(0,1,-17.2f),new(36,2,.5f),"Metal");
            foreach(float x in new[]{-12,0,12})
            {
                Block("Lintel",new(x,3.6f,-7),new(10,.85f,.48f),"Metal");
                for(int i=-1;i<=1;i+=2)
                {
                    Block("Rib",new(x+i*4.8f,1.65f,-7),new(.38f,3.3f,.5f),"Paint");
                    Block("Guide",new(x+i*4.8f,2,-7.28f),new(.15f,1.8f,.08f),"Emergency");
                }
            }
            Sign(root,"A    /    TRAUMA",-12,3.6f,-7.26f,.06f);
            Sign(root,"B    /    EXPOSURE",0,3.6f,-7.26f,.06f);
            Sign(root,"C    /    ACCESS",12,3.6f,-7.26f,.06f);
            Block("Medical bench",new(-12,.49f,-8),new(3,.98f,.85f),"Paint");
            Drop(root,Resource.Medical,new(-12.55f,1.17f,-8));
            Drop(root,Resource.Repair,new(-11.45f,1.17f,-8));
            for(int i=0;i<2;i++)
            {
                float x=-14.55f+5.1f*i;
                Part(root,i==0?"Damage console":"Med scanner",new(x,.8f,-8),new(1,1.6f,.7f),
                    i==0?"Hazard":"Lumen").AddComponent<MedicalStation>().StressTest=i==0;
                Sign(root,i==0?"TEST":"HEAL",x,1.88f,-8.4f);
            }
            Hazards(root);
            Access(root);
            for(int i=0;i<4;i++)
            {
                float x=-14.5f+i*3;
                string label=new[]{"Standard","Resistant","Heavy","Immune"}[i];
                var plate=Part(root,label,new(x,1.65f,13),new(1.65f,1.65f,.18f),
                    new[]{"Paint","Metal","Rust","Hazard"}[i]);
                plate.AddComponent<PracticeTarget>().Kind=SurfaceKind.Metal;
                Configure(plate.GetComponent<Health>(),i==2?500:100,i==3?1:i==1?.6f:0);
                Block("Pylon",new(x,.43f,13),new(.28f,.86f,.25f),"Metal");
                Sign(root,label,x,2.85f,13,.056f);
            }
            Sign(root,"D    /    BALLISTICS",-10,3.55f,13,.06f);
            for(int i=0;i<3;i++)
            {
                float h=new[]{1.5f,5,11}[i],x=3+5*i;
                Block("Drop "+i,new(x,h*.5f,23),new(4,h,6),"Metal");
                Block("Edge",new(x,h,26),new(4,.025f,.2f),"Hazard");
                Sign(root,new[]{"SAFE","IMPACT","DANGER"}[i],x,h+.65f,19.95f,.06f);
                var ramp=Part(root,"Return incline",new(x,h*.5f-.13f,13),new(3,.2f,Mathf.Sqrt(196+h*h)+.2f),"Grate");
                ramp.transform.localRotation=Quaternion.Euler(-Mathf.Atan2(h,14)*Mathf.Rad2Deg,0,0);
            }
        }

        private static void Hazards(Transform root)
        {
            for(int i=0;i<4;i++)
            {
                float x=i%2==0?-2.65f:2.65f,z=i<2?-5:1;
                string name=new[]{"Acid pool","Spore cloud","Thermal vent","Living mat"}[i];
                var go=Node(root,name,new(x,0,z),"Trigger");
                var hazard=go.AddComponent<EnvironmentalHazard>();
                var box=go.GetComponent<BoxCollider>();
                box.isTrigger=true;
                float height=i==1?2.5f:.4f;
                box.size=new(3,height,3);
                box.center=Vector3.up*height*.5f;
                go.GetComponent<Rigidbody>().isKinematic=true;
                go.GetComponent<Rigidbody>().useGravity=false;
                hazard.Category=(HazardKind)i;
                hazard.Type=new[]{DamageType.Corrosive,DamageType.Toxic,DamageType.Thermal,DamageType.Biological}[i];
                hazard.Status=new[]{Condition.Corroding,Condition.Poisoned,Condition.None,Condition.Exposed}[i];
                hazard.Damage=new[]{14,5,16,5}[i];
                hazard.Exposure=new[]{0,16,0,10}[i];
                hazard.ExposureGate=i==1?50:0;
                hazard.Recipients=LayerMask.GetMask("Player","Creature");
                Part(go.transform,"Contact surface",new(0,.02f,0),new(3,.04f,3),
                    new[]{"Lumen","Fungus","Emergency","Flesh"}[i],false);
                for(int side=-1;side<=1;side+=2)
                {
                    Part(go.transform,"Border",new(1.5f*side,.04f,0),new(.1f,.08f,3),"Hazard",false);
                    Part(go.transform,"Border",new(0,.04f,1.5f*side),new(3,.08f,.1f),"Hazard",false);
                }
                for(int j=0;j<(i==1?52:12);j++)
                {
                    var p=new Vector3(Mathf.Sin(43*j)*1.24f,i==1?.3f+j*.037f:.06f,Mathf.Cos(11*j)*1.2f);
                    if(i==2) Part(go.transform,"Coil",new(j*.24f-1.32f,.065f,0),new(.1f,.08f,2.7f),"Arm_Safety",false);
                    else Part(go.transform,"Vesicle",p,i==1?Vector3.one*.08f:new(.32f,i==3?.32f:.11f,.36f),
                        i==0?"Calcite":i==1?"Lumen":"Membrane",false,PrimitiveType.Sphere);
                }
                Part(root,"Warning",new(x,1.3f,z+1.85f),new(2.8f,.59f,.18f),"Metal");
                Part(root,"Post",new(x,.55f,z+1.85f),new(.14f,1.1f,.14f),"Paint");
                Sign(root,name,x,1.3f,z+1.74f,.05f);
            }
        }
        private static void Access(Transform root)
        {
            for(int i=0;i<2;i++)
            {
                float x=10+4*i;
                var go=Node(root,i==0?"Airlock":"Lock demo",new(x,0,-6),"Interactable");
                var door=go.AddComponent<SecurityDoor>();
                door.Locked=i==1;
                door.Occupants=LayerMask.GetMask("Player","Creature");
                door.Leaf=Part(go.transform,"Leaf",new(0,1.4f,0),new(2.6f,2.8f,.26f),i==0?"Paint":"Rust").transform;
                for(int side=-1;side<=1;side+=2)
                    Part(go.transform,"Reader",new(side*1.5f,1.4f,0),new(.4f,2.8f,.42f),i==0?"Lumen":"Emergency");
                Part(go.transform,"Housing",new(0,3.22f,0),new(3.45f,.84f,.5f),"Metal");
                Sign(root,i==0?"CYCLE":"LOCKED",x,3.14f,-6.26f);
                var terminal=Part(root,"Log "+i,new(x,.86f,-9),new(.82f,1.72f,.45f),"Metal").AddComponent<ResearchTerminal>();
                terminal.Entry=i==0?"The filaments withdrew when I switched on the pump. I cut the power and they returned before the blades stopped. Try the spare motor outside the tray.":
                    "Filter C is clear. The seal is not. Pale grains are collecting along the warm side of the gasket. Keep the sample away from the vent.";
                Part(terminal.transform,"Display",new(0,.28f,-.53f),new(.85f,.3f,.08f),"Lumen",false);
                var shell=Part(root,"Emergency case "+i,new(x,.4f,-2),new(1.5f,.8f,.8f),"Metal").AddComponent<SupplyCase>();
                shell.Lid=Part(root,"Seal "+i,new(x,1.02f,-2),new(1.52f,.45f,.82f),"Hazard");
                shell.Lid.transform.SetParent(shell.transform,true);
                shell.Contents=Node(root,"Supplies",new(x,1,-2));
                Drop(shell.Contents.transform,i==0?Resource.Medical:Resource.Sample,new(-.36f,0,0));
                Drop(shell.Contents.transform,i==0?Resource.Pistol:Resource.Repair,new(.36f,0,0));
                shell.Contents.SetActive(false);
            }
            Part(root,"Stock",new(12,.5f,-13.8f),new(5,1,.8f),"Paint");
            for(int i=0;i<4;i++) Drop(root,(Resource)(i+2),new(10.5f+i,1.19f,-13.8f));
            Part(root,"Blind panel",new(16,1,-9),new(1.4f,2,.15f),"Concrete");
            Drop(root,Resource.Sample,new(16,1.2f,-8.6f),"Hidden specimen");
            Part(root,"Shelf",new(16,.5f,-8.6f),new(.7f,1,.5f),"Metal");
        }
    }
}
