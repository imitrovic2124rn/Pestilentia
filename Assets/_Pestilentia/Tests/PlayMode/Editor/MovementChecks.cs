using System;
using Pestilentia.Player;
using UnityEngine;

namespace Pestilentia.Tests
{
    internal static class MovementChecks
    {
        private static void Check(bool condition,string label)
        {
            if(!condition) throw new InvalidOperationException("Movement failed: "+label);
        }

        internal static PlayerController Single()
        {
            var player=UnityEngine.Object.FindAnyObjectByType<PlayerController>();
            Check(player && player.View==Camera.main && player.View.transform.IsChildOf(player.transform),"camera binding");
            Check(GameObject.FindGameObjectsWithTag("MainCamera").Length==1,"unique camera");
            return player;
        }

        internal static void Run()
        {
            var player=Single();
            var motor=player.Motor;
            var p=player.Settings;
            var body=player.GetComponent<CharacterController>();
            var marker=new GameObject("Transient test point").transform;
            int steps=0,jumps=0,landings=0;
            void Count(MovementSample e)
            {
                if(e.Kind==MovementEvent.Footstep) steps++;
                if(e.Kind==MovementEvent.JumpStarted) jumps++;
                if(e.Kind==MovementEvent.Landed) landings++;
            }
            motor.Changed+=Count;
            void Place(float x,float y,float z)
            {
                marker.position=new Vector3(x,y,z);
                motor.Place(marker);
                motor.Tick(Vector2.zero,false,false,false,.12f);
            }
            void Move(float seconds,bool low=false,bool sprint=false)
            {
                for(int i=0;i<Mathf.RoundToInt(seconds*60);i++) motor.Tick(Vector2.up,sprint,low,false,1f/60);
            }
            try
            {
                foreach(int hz in new[]{30,60,144})
                {
                    float dt=1f/hz;
                    Place(0,.06f,-21);
                    float start=player.transform.position.z;
                    for(int i=0;i<hz;i++) motor.Tick(Vector2.up,false,false,false,dt);
                    float distance=player.transform.position.z-start;
                    Check(Mathf.Abs(distance-4.49f)<.08f,"walk "+distance);
                    Place(0,.06f,-21);
                    for(int i=0;i<hz/2;i++) motor.Tick(Vector2.one,false,false,false,dt);
                    Check(Mathf.Abs(motor.Speed-p.Walk)<.04f,"diagonal "+motor.Speed);
                    Place(0,.06f,-21);
                    float baseY=player.transform.position.y,peak=0;
                    int first=jumps;
                    for(int i=0;i<hz;i++)
                    {
                        motor.Tick(Vector2.zero,false,false,i==0 || i==hz/5,dt);
                        peak=Mathf.Max(peak,player.transform.position.y-baseY);
                    }
                    Debug.Log($"Movement {hz} Hz walk {distance:F3} m jump {peak:F3} m");
                    Check(jumps==first+1 && motor.Grounded && Mathf.Abs(peak-p.JumpHeight)<.06f,"jump "+peak);
                }
                Check(steps>0 && landings>=3,"events");
                Place(0,.06f,-21);
                Move(.6f,false,true);
                Check(motor.IsSprinting && Mathf.Abs(motor.Speed-8)<.04f,"sprint");
                motor.Tick(Vector2.zero,true,false,false,.35f);
                Check(motor.State==MovementState.Idle,"idle");
                int count=steps;
                motor.Tick(Vector2.zero,false,false,true,.1f);
                motor.Tick(Vector2.right,false,false,false,.1f);
                Check(motor.HorizontalVelocity.x>.5f && motor.HorizontalVelocity.x<2 && steps==count,"air control");
                int before=jumps;
                motor.Tick(Vector2.zero,false,false,false,.35f);
                motor.Tick(Vector2.zero,false,false,true,.14f);
                Check(jumps==before+1 && motor.VerticalVelocity>0,"buffer");
                Place(-10,3.06f,20);
                for(int i=0;i<60 && motor.Grounded;i++) motor.Tick(Vector2.up,false,false,false,1f/60);
                Check(!motor.Grounded,"ledge");
                motor.Tick(Vector2.up,false,false,true,.02f);
                Check(motor.VerticalVelocity>0,"coyote");
                Place(9,.06f,-14);
                Move(1.4f,true);
                motor.Tick(Vector2.zero,false,false,false,.3f);
                Debug.Log("Crawl "+player.transform.position+" height "+body.height);
                Check(player.transform.position.z>-12 && motor.IsCrouching && body.height<1.3f,"low clearance");
                Move(2.2f);
                Check(!motor.IsCrouching && Mathf.Abs(body.height-p.Height)<.01f,"stand");
                Place(9,.06f,3);
                Move(2.5f);
                Debug.Log("Stairs "+player.transform.position);
                Check(player.transform.position.y>1.9f,"stairs");
                Place(-12,.06f,-4);
                Move(3.8f);
                Debug.Log("Ramp "+player.transform.position);
                Check(player.transform.position.y>2.9f,"incline");
                Place(13,.06f,-2);
                Move(1.4f);
                Debug.Log("Steep "+player.transform.position);
                Check(player.transform.position.y<.45f && player.transform.position.z<1,"steep");
                motor.SetModifier("A",new MovementModifier(speed:2));
                motor.SetModifier("B",new MovementModifier(speed:.75f));
                Check(motor.Factors.Speed==1.5f,"stack");
                motor.SetModifier("A",null);
                Check(motor.Factors.Speed==.75f,"remove");
                motor.SetModifier("B",null);
                p.Walk=10;
                player.ResetSettings();
                Check(Mathf.Approximately(p.Walk,4.8f),"asset isolation");
                player.Look.Turn(new Vector2(100,2000),p,.01f);
                Check(Mathf.Abs(player.transform.eulerAngles.y-10)<.01f && Mathf.Abs(player.Look.Aim.forward.y)>.99f,"look clamp");
                player.Respawn();
                Check(motor.Speed==0 && motor.VerticalVelocity==0 && motor.Grounded,"respawn");
                p.ReducedMotion=true;
                Move(.4f,false,true);
                player.GetComponent<PlayerViewEffects>().Tick(.1f);
                var effects=player.View.transform.parent;
                Check(effects.localPosition==Vector3.zero && effects.localRotation==Quaternion.identity &&
                    player.View.fieldOfView==p.Fov,"reduced motion");
                player.ResetSettings();
                player.Respawn();
                for(int i=0;i<14;i++)
                {
                    var old=player.transform.position;
                    player.Respawn(true);
                    Check(player.transform.position!=old && motor.Grounded,"spawn "+i);
                }
                Check(player.transform.position.z < -20,"spawn cycle");
                Debug.Log("Movement course passed.");
            }
            finally
            {
                motor.Changed-=Count;
                UnityEngine.Object.Destroy(marker.gameObject);
            }
        }
    }
}

