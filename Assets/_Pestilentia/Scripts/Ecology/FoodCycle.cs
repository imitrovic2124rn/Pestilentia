using UnityEngine;
using Pestilentia.Survival;
using Pestilentia.Procedural;

namespace Pestilentia.Ecology
{
    public sealed partial class Ecosystem
    {
        internal int FoodSerial;
        public Meal Source(int room,Vector3 point,FoodKind kind,float max,Creature body=null)
        {
            var f=new Meal{Room=room,Owner=this,Id=++FoodSerial,Point=point,Kind=kind,Body=body,
                Created=Clock.Now,Amount=max,Max=max,Recovery=body?0:kind==FoodKind.Crown?1.35f:1};
            Pop.Foods.Add(f);
            return f;
        }
        public Meal Inspect(Ray ray,float reach)
        {
            Meal best=null;
            foreach(var f in Pop.Foods)
            {
                if(f.Exhausted || f.Kind==FoodKind.Elevated || f.Amount<.5f) continue;
                var center=f.Point+Vector3.up*.17f;
                float d=Vector3.Dot(center-ray.origin,ray.direction);
                if(d<0 || d>reach || (center-ray.GetPoint(d)).sqrMagnitude>.15f || !CreatureSenses.Clear(ray.origin,center)) continue;
                best=f;reach=d;
            }
            return best;
        }
        public bool Harvest(Meal f,PlayerSurvival user)
        {
            if(!user || user.gameObject!=Pop.World.Player.gameObject || Observer || Clock.Paused || f==null || f.Owner!=this || f.Exhausted || f.Kind==FoodKind.Elevated || f.Amount<.5f || !user.Biology.Store(user.Biology.TypeOf(f),1)) return false;
            Data.Samples++;Take(f,.5f,null);
            if(f.Exhausted) Data.Depleted++;
            Disturb(f.Room,.08f,"sample",f.Point,true);
            user.Notify(user.Biology.Sample(f).Title+" collected",user.Profile.Collection);
            return true;
        }
        internal bool Absorb(Meal f)
        {
            if(f==null || f.Owner!=this || Observer || Clock.Paused || f.Exhausted || f.Amount<.5f) return false;
            Take(f,.5f,null);
            if(f.Exhausted) Data.Depleted++;
            Disturb(f.Room,.12f,"absorb",f.Point,true);
            return true;
        }
        public void Refresh(Meal f)
        {
            bool empty=f.Amount<.025f || f.Exhausted && f.Amount<f.Max*.16f;
            if(empty!=f.Exhausted) Data.Log(empty?"Depletion":"Recovery",f.Room,null,f.Kind+" #"+f.Id,f.Amount,f.Point);
            f.Exhausted=empty;
            if(f.Visual) f.Visual.localScale=Vector3.one*Mathf.Lerp(.22f,1,f.Amount/f.Max);
        }
        private float Take(Meal f,float amount,Creature a)
        {
            if(f.Exhausted) return 0;
            float got=f.Eat(amount);
            Data.Consumed+=got;
            if(f.Remains) Data.Scavenged+=got;
            if(!a || Clock.Now-f.LastFed>=2)
            {
                Data.Log(a?(f.Remains?"Scavenge":"Feed"):"Harvest",f.Room,a,f.Kind+" #"+f.Id,got,f.Point);
                f.LastFed=Clock.Now;
            }
            Refresh(f);return got;
        }
        public void Feed(Creature a,Meal f,float dt)
        {
            var diet=a.Diet;
            float energy=diet.Value(f.Kind);
            if(a.Life.Dead || f.Room!=a.Region || energy<=0 || f.Exhausted || f.Owner!=this || a.Mind.Hunger<=0) return;
            float taken=Take(f,Mathf.Min(.22f*diet.Demand*dt,a.Mind.Hunger/energy),a);
            a.Mind.Hunger=Mathf.Max(0,a.Mind.Hunger-taken*energy);
            a.Eaten+=taken;
            if(diet.Spread>0)
            {
                // Leave some carried material at another colony after moving away.
                if(a.Pollen<=0) a.LoadedAt=f.Point;
                a.Pollen=Mathf.Min(.25f,a.Pollen+taken*diet.Spread);
            }
        }
        public float Appeal(Creature a,Meal f)
        {
            float value=a.Diet.Value(f.Kind);
            if(value<=0 || f.Exhausted || f.Room!=a.Motor.Room.Id || f.Amount<=0) return 0;
            int competitors=0;
            foreach(var b in Pop.All)
                if(a!=b && !b.Life.Dead && b.Mind.Food==f && b.Mind.Current==Act.Feed) competitors++;
            return value*(.4f+.6f*f.Amount/f.Max)/(1+competitors*a.Diet.Competition);
        }
        private void Renew(float dt)
        {
            foreach(var a in Pop.All)
            {
                if(a.Life.Dead || a.Paused || a.Pollen<=0 || (a.At-a.LoadedAt).sqrMagnitude<4) continue;
                var here=Regions[a.Region];
                float gain=Mathf.Min(2-here.Nutrients,a.Pollen*.5f);
                here.Nutrients+=gain;
                a.Pollen-=gain;
                a.LoadedAt=a.At;
                if(gain>.003f) Data.Log("Distribution",a.Region,a,"local",gain);
            }
            int remains=0;
            for(int i=Pop.Foods.Count-1;i>=0;i--)
            {
                var f=Pop.Foods[i];
                var r=Regions[f.Room];
                if(!f.Remains)
                {
                    float baseGain=dt*Profile.Regrowth*f.Recovery*r.Production*(1-.74f*r.Shock)*(1-.45f*r.Hazard);
                    float gained=f.Add(baseGain);
                    float extra=f.Add(Mathf.Min(r.Nutrients,baseGain));
                    r.Nutrients-=extra;
                    Data.Regrown+=gained+extra;
                    Refresh(f);continue;
                }
                if(f.Body) f.Point=f.Body.At;
                float decay=Mathf.Max(1,Profile.Decay);
                if(Clock.Now-f.Created>=decay*.45f || f.Amount<f.Max*.45f) f.Kind=FoodKind.Detritus;
                float lost=f.Eat(dt*f.Max/decay);
                r.Nutrients=Mathf.Min(2,r.Nutrients+lost*Profile.Recycle);
                if(f.Body) f.Body.transform.localScale=Vector3.one*Mathf.Lerp(.45f,1,f.Amount/f.Max);
                if(f.Amount>.025f && ++remains<=Profile.CorpseLimit) continue;
                Data.Log("Decomposed",f.Room,f.Body,"biomass",f.Amount);
                f.Amount=0;f.Owner=null;Pop.Foods.RemoveAt(i);
                if(f.Body) Pop.Remove(f.Body);
            }
        }
        public void Death(Creature a,DamageInfo hit)
        {
            int room=a.Motor.Room.Id;
            var r=Regions[room];int k=(int)a.D.Kind;
            r.Dead[k]++;Data.Deaths++;
            bool player=hit.Instigator==Pop.World.Player.gameObject;
            if(player) Data.Kills[k]++;
            var killer=hit.Source as Creature;
            string cause=player?"Player":killer?killer.name:hit.Id??hit.Type.ToString();
            Data.Log("Death",room,a,cause);
            if(a.D.Territory>0) Data.Log("Abandon",room,a,"death");
            var drop=a.At;
            if((a.D.Altitude>0 || a.Canopy!=null) && Physics.Raycast(drop+Vector3.up*.1f,Vector3.down,out var floor,16,CreatureMotor.Solid,QueryTriggerInteraction.Ignore))drop=floor.point;
            var f=Source(room,drop,FoodKind.Carrion,a.Diet.Mass,a);
            if(killer && killer.D.Predator && killer.D.Relations[k]==Relation.Prey)
            {
                Data.Hunts++;
                Data.Log("Hunt",room,killer,a.name);
                Feed(killer,f,1.6f);
            }
            Disturb(room,.18f,cause,a.At,player);
            Survey();
        }
        public void Disturb(int room,float amount,string kind,Vector3 at,bool player=false)
        {
            if(player && Observer) return;
            var r=Regions[room];
            float prior=r.Shock;
            r.Shock=Mathf.Clamp01(prior+amount);
            if(player) Data.Footprint+=r.Shock-prior;
            Data.Log("Disturbance",room,null,kind,r.Shock-prior,at);
        }
    }
}
