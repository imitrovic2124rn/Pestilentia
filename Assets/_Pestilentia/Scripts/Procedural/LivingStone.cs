using UnityEngine;
using static UnityEngine.Mathf;
using static Pestilentia.Procedural.StoneMesh;
using static Pestilentia.Procedural.HollowForms;

namespace Pestilentia.Procedural
{
    // Decorative seams stay outside the central route. The deck and its parapets share the collision mesh.
    internal static class LivingStone
    {
        private static readonly Vector3 U=Vector3.up;
        internal static void Portal(StoneMesh m,Vector3 a,Vector3 b,Vector3 normal,bool onward,Archetype zone,int index)
        {
            bool vascular=zone==Archetype.VeinPassage;
            var lintel=(a+b)*.5f+U*(4.03f+.31f*Sin(index*2))-.19f*normal;
            var axis=(b-a).normalized;
            int shell=vascular?Vein:Bone;
            for(int k=-1;k<=1;k+=2)
            {
                var foot=(k<0?a:b)-normal*.22f;
                var elbow=foot+U*(2.53f+.16f*k)+axis*k*.32f;
                var upper=lintel+axis*k*.54f;
                var claw=foot+U*3.85f-normal*.47f;
                Tube(m,foot-U*.15f,elbow-normal*.31f,elbow,.32f,.225f,shell,5,7);
                Tube(m,elbow,claw,lintel,.26f,.124f,shell,6,7);
                Tube(m,foot+U*.33f,elbow-axis*k*.5f,upper,.103f,.036f,vascular?Cap:Fibre,6);
                Tube(m,elbow,claw+normal*.38f,upper,.152f,.04f,Crust,5);
                for(int j=0;j<4;j++)
                {
                    float t=(j+1)*.19f;
                    var p=Vector3.Lerp(Vector3.Lerp(elbow,claw,t),Vector3.Lerp(claw,lintel,t),t);
                    var q=p-U*(.24f+.36f*Sin(j+1)*Sin(j+1))-axis*k*.15f;
                    m.Segment(p,q,.089f,.014f,shell,5);
                    if((j+index)%3==0)m.Form(q,q-U*.106f,.043f,.013f,vascular?Ember:Glow,5);
                }
                if(onward)
                {
                    Tube(m,upper-U*.12f,upper+U*.94f-axis*k*.4f,upper+U*1.48f+axis*k*.23f,.165f,.014f,Fibre);
                    Tube(m,elbow-normal*.29f,claw-normal*.27f,lintel-normal*.18f,.048f,.028f,Glow,6,4);
                }
            }
            if(onward)
            {
                m.Form(lintel-U*.55f,lintel,.023f,.23f,Glow,7);
                m.Form(lintel,lintel+U*.52f,.23f,.025f,Vein,7);
            }
        }

        internal static void Buttress(StoneMesh m,RegionNode n,Vector3 a,Vector3 b,Vector3 lo,Vector3 hi,
            Vector3 top,Archetype zone,ref Stream draw)
        {
            var normal=(n.Center-(a+b)*.5f).normalized;
            var wall=(b-a).normalized;
            bool dry=zone==Archetype.CalcifiedChamber;
            bool vein=zone==Archetype.VeinPassage;
            int rock=dry?Bone:vein?Vein:Crust;
            var toe=Vector3.Lerp(a,b,draw.Range(.22f,.78f));
            var knuckle=Vector3.Lerp(lo,hi,.5f)+normal*draw.Range(.16f,.51f);
            var root=toe+normal*draw.Range(.38f,.84f);
            var lip=knuckle+U*draw.Range(.21f,.75f);
            m.Form(root-U*.26f,knuckle,draw.Range(.41f,.8f),.38f,Stone,6,.83f);
            m.Form(knuckle,lip,.52f,.29f,rock,6,.86f);
            Tube(m,root-U*.13f,knuckle+normal*.83f,lip+wall*.21f,.23f,.076f,rock,4,5);
            for(int i=0;i<3;i++)
            {
                var p=Vector3.Lerp(a,b,draw.Range(.08f,.92f))+normal*draw.Range(.17f,.88f);
                float r=draw.Range(.115f,.49f);
                m.Form(p-U*.14f,p+U*r*draw.Range(.55f,1.5f),r,r*.37f,i==1?rock:Stone,5,.71f);
            }
            if(draw.Chance(dry?.61f:.32f))
            {
                var peak=top+U*draw.Range(.8f,3.4f)-normal*.6f;
                m.Form(lip-U*.37f,peak,.62f,.11f,rock,6,.65f);
                m.Form(lip,Vector3.Lerp(lip,peak,.68f)+wall*.67f,.41f,.023f,Stone,5);
                if(!dry)
                {
                    var end=peak-U*.87f+normal*.58f;
                    Tube(m,peak,peak+normal*.74f,end,.097f,.025f,Vein,4);
                    m.Form(end-U*.32f,end,.06f,.13f,zone==Archetype.SporeBasin?Pollen:Glow,5);
                }
            }
        }

        internal static void Crossing(StoneMesh solid,StoneMesh m,Link link,int i,Vector3 a,Vector3 b,Vector3 c,Vector3 d,Vector3 side,bool vascular)
        {
            for(int k=-1;k<=1;k+=2)
            {
                var start=k<0?a:b;var end=k<0?c:d;
                var outwards=side*k;
                var mid=(start+end)*.5f;
                var inward=-outwards;
                if(link.Bridge)
                {
                    var post=start+U*(.62f+.11f*Sin(i+k));
                    var next=end+U*(.62f+.11f*Sin(i+1+k));
                    solid.Segment(start-U*.22f,post,.24f,.14f,Crust,6);
                    solid.Segment(post,next,.16f,.16f,Bone,6);
                    solid.Segment(start+U*.14f,end+U*.14f,.28f,.28f,Crust,6);
                    solid.Quad(start,start+U*.67f,end+U*.67f,end,Vein);
                    solid.Quad(end,end+U*.67f,start+U*.67f,start,Vein);
                    Tube(m,post,mid+outwards*.59f+U*.97f,next,.078f,.048f,Fibre);
                    var deep=mid+outwards*3.6f-U*3.15f;
                    Tube(m,post,mid+outwards*1.76f,deep,.31f,.64f,Stone,5,6);
                    m.Form(deep-U*.32f,deep+U*4.2f,.91f,.06f,Crust,6);
                    m.Form(post,post+U*(i%2==0?.74f:.38f)+outwards*.25f,.16f,.022f,i%2==0?Bone:Glow,5);
                }
                else
                {
                    var foot=mid+inward*.17f;
                    m.Form(foot-U*.15f,mid+U*(.46f+.19f*Sin(i+k)),.37f,.17f,Crust,6);
                    Tube(m,start+U*.23f,mid+inward*.53f+U*.41f,end+U*.23f,.167f,.145f,vascular?Vein:Stone,4,6);
                }
                // Silicified fibres follow the grade on either side of the walkable strip.
                var inner=inward*(.49f+.12f*Sin(i*2+k));
                Tube(m,start+inner+U*.018f,mid+inner*1.29f+U*.05f,end+inner+U*.014f,.053f,.022f,vascular?Vein:Fibre,4,4);
            }
        }
    }
}
