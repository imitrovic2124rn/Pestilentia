using UnityEngine;
namespace Pestilentia.Ecology
{
    // Membership is re-evaluated during perception. Reports contain remembered positions only.
    internal static class HuntCircle
    {
        public static void Assess(Creature a)
        {
            a.Allies=0;a.Hold=false;int hurt=0;
            foreach(var b in a.Colony.All)
            {
                if(a==b || b.D!=a.D || b.Life.Dead || b.Paused ||
                   (a.At-b.At).sqrMagnitude>a.D.CallRange*a.D.CallRange || !CreatureSenses.Clear(a.Eye,b.Eye))continue;
                if(b.Life.Current<b.D.Vitality*.42f){hurt++;continue;}
                a.Allies++;
                if(b.Strike.Locked && b.Mind.Visible==a.Mind.Visible)a.Hold=true;
                if(!a.Mind.Visible && b.Mind.Visible && b.Mind.Relation==Relation.Prey && b.Mind.LastSeen>0)
                {
                    a.Mind.Heard=1.6f;a.Mind.Sound=b.Mind.Known;a.Mind.Event="pack call";
                }
            }
            if(hurt>a.Allies || a.Allies==0 && a.Life.Current<a.D.Vitality*.6f)a.Mind.Fear=.88f;
            a.Mind.Bias+=a.Allies==0?-.31f:.12f;
        }
        public static Vector3 Aim(Creature a)
        {
            var offset=Vector3.Cross(Vector3.up,(a.Mind.Known-a.At).normalized);
            float width=a.Mind.Distance<2?.34f:1.39f;
            return a.Mind.Known+offset*((a.Id%3)-1)*width;
        }
        public static bool Waiting(Creature a)
        {
            foreach(var b in a.Colony.All)
                if(a!=b && b.D==a.D && !b.Life.Dead && b.Strike.Locked && b.Mind.Visible==a.Mind.Visible &&
                    (b.At-a.At).sqrMagnitude<a.D.CallRange*a.D.CallRange)return true;
            return false;
        }
    }
}
