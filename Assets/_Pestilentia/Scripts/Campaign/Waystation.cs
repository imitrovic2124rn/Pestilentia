using UnityEngine;
using Pestilentia.Survival;
using Pestilentia.Procedural;
using System.Collections.Generic;
using static Pestilentia.Procedural.StoneMesh;

namespace Pestilentia.Campaign
{
    public sealed class Waystation : MonoBehaviour,IInteractable
    {
        public string Id {get;private set;}
        private Voyage _owner;
        public string Prompt(PlayerSurvival user)=>user.Available && user==_owner.Body && _owner.Live?_owner.Prompt(Id):null;
        public bool Use(PlayerSurvival user)=>Prompt(user)!=null && _owner.Operate(Id);

        public static Dictionary<string,Waystation> Place(Voyage v)
        {
            var w=v.World;var g=w.Graph;
            var result=new Dictionary<string,Waystation>();
            var root=w.Root.transform;
            var b=w.Profiles[1].Biome;
            void Bind(GameObject obj,string id)
            {
                var station=obj.AddComponent<Waystation>();
                station._owner=v;station.Id=id;
                result.Add(id,station);
            }
            var box=root.GetComponentInChildren<ResearchTerminal>();
            var gate=root.GetComponentInChildren<RegionExit>();
            box.enabled=false;gate.enabled=false;
            Bind(box.gameObject,"blackbox");Bind(gate.gameObject,"uplink");
            void Build(string id,int room,float side,float z)
            {
                if(v.Plan.Route!=null && v.Plan.Route.Sites.TryGetValue(id,out int site))room=site;
                var p=g.Nodes[room].Center+new Vector3(side,0,z);
                var m=new StoneMesh(.00000001f);
                var y=Vector3.up;
                bool living=id=="assay" || id=="nexus";
                if(living)
                {
                    bool large=id=="nexus";
                    for(int i=0;i<(large?13:5);i++)
                    {
                        var a=Quaternion.Euler(0,137*i,0)*Vector3.forward;
                        var low=a*.28f;
                        var joint=y*1.2f-a*.12f;
                        var crown=y*(large?4.2f:1.9f)+a*(large?1.25f:.48f);
                        var tip=crown+y*(.45f+i%4*.42f)+a*.66f;
                        m.Segment(low,joint,.098f,.08f,Fibre);
                        m.Segment(joint,crown,.085f,.15f,i%3==0?Vein:Tissue);
                        m.Segment(crown,tip,.15f,.014f,i%2==0?Glow:Bone);
                        m.Segment(low,low+a*1.08f,.08f,.006f,Vein);
                        if(large)
                        {
                            m.Segment(crown,y*3,.09f,.04f,Glow);
                            m.Segment(tip,tip+y*.65f,.07f,.01f,Pollen);
                        }
                    }
                    m.Segment(y*.78f,y*1.24f,.25f,.18f,Glow);
                }
                else
                {
                    m.Box(y*.46f,new(.48f,.92f,.42f),Dark);
                    m.Box(y*.92f,new(.64f,.36f,.56f),Rust);
                    m.Box(y*.98f,new(.66f,.065f,.58f),Signal);
                    for(int i=-1;i<=1;i++)m.Box(new(i*.15f,1.13f,0),new(.09f,.06f,.34f),i==1?Glow:Metal);
                    if(id=="cell" || id=="bus" || id=="vent")
                    for(int i=-1;i<=1;i+=2)
                    {
                        var v=Vector3.right*i*.23f;
                        m.Segment(v+y*.29f,v+y*1.32f,.114f,.11f,id=="cell"?Signal:id=="bus"?Metal:Glow,7);
                        m.Segment(v+y*1.32f,v+y*1.42f,.13f,.135f,Dark,7);
                    }
                    if(id=="bearing" || id=="listen")
                    {
                        m.Segment(y,y*2,.056f,.035f,Metal);
                        for(int i=-3;i<=3;i++)m.Box(y*(1.58f+.045f*i*i)+Vector3.right*i*.15f,new(.15f,.11f,.46f),i==0?Glow:Rust,i*14);
                    }
                    if(id=="relay")
                    {
                        m.Segment(y,y*3,.06f,.04f,Metal);
                        for(int i=-3;i<=3;i++)m.Box(y*(2.25f+i*.21f),new(1.55f-.24f*Mathf.Abs(i),.065f,.07f),i==3?Signal:Metal,0,25);
                    }
                    if(id=="coil")
                    {
                        for(int i=0;i<5;i++)m.Segment(y*(1.1f+i*.11f),y*(1.16f+i*.11f),.23f,.23f,Signal);
                        for(int i=1;i<6;i++)m.Box(new(.16f*i,.08f,.12f*i),new(.18f,.16f,.65f),Metal,i*17,i*29);
                    }
                }
                if(id=="nexus" && !g.Legacy)
                {
                    for(int j=0;j<8;j++)
                    {
                        var ray=Quaternion.Euler(0,j*45,0)*Vector3.forward;
                        HollowForms.Tube(m,y*1.3f,ray*4+y*5,y*7+ray*.42f,.19f,.075f,Vein,10);
                        HollowForms.Tube(m,y*2,ray*3.48f+y*5,y*6.8f,.046f,.032f,Glow,8);
                    }
                }
                var o=m.Bake(root,id,b,false,w.Root.Owned).gameObject;
                o.transform.position=p;o.layer=12;
                var collider=o.AddComponent<BoxCollider>();collider.center=y*.7f;collider.size=new(.5f,1.4f,.5f);
                if(living && !g.Legacy){collider.center=y*(id=="nexus"?2.55f:1.1f);collider.size=new(.88f,collider.center.y*2,.88f);}
                Bind(o,id);
            }
            if(!g.Legacy)
            {
                Build("cell",2,-1.15f,1.1f);
                Build("vent",2,1.15f,-1.1f);
                Build("bearing",3,1.15f,1.1f);
                Build("listen",5,1.15f,-1.1f);
                Build("bus",6,-1.15f,1.1f);
            }
            Build("kit",0,-.95f,-2.45f);
            Build("assay",4,1.12f,1.12f);
            Build("coil",5,-1.12f,1.12f);
            Build("relay",6,1.12f,-1.12f);
            Build("nexus",7,-1.22f,-1.22f);
            var beacon=new StoneMesh();
            var top=g.Exit.Center+new Vector3(0,4.34f,4);
            beacon.Segment(top,top+Vector3.up*2,.075f,.035f,Metal);
            for(int j=0;j<4;j++) beacon.Box(top+Vector3.up*(.4f+j*.35f),new(1.2f-j*.2f,.08f,.14f),Signal);
            beacon.Bake(root,"Recovery lock",b,false,w.Root.Owned);
            Physics.SyncTransforms();
            foreach(var pair in result)
            {
                var t=pair.Value;
                var origin=g.Nodes[v.Plan.Route!=null && v.Plan.Route.Sites.TryGetValue(pair.Key,out int at)?at:pair.Key switch{"cell" or "vent"=>2,"bearing"=>3,"listen"=>5,"bus"=>6,"assay"=>4,"coil"=>5,"relay"=>6,"nexus" or "uplink"=>7,_=>0}].Center;
                if(pair.Key=="blackbox") origin+=Vector3.back*1.7f;
                if(pair.Key=="kit") origin+=Vector3.back*2.45f;
                if(pair.Key=="uplink") origin+=Vector3.forward*2.6f;
                var center=t.GetComponent<Collider>().bounds.center;
                var eye=origin+Vector3.up*1.68f;
                if(!Physics.Raycast(eye,center-eye,out var hit,2.5f,Ecology.CreatureMotor.Solid,QueryTriggerInteraction.Ignore) || hit.collider.gameObject!=t.gameObject)
                    throw new System.InvalidOperationException("Unreachable station "+pair.Key+" seed "+g.Seed);
            }
            return result;
        }
    }
}
