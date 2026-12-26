using System;
using UnityEngine;

namespace Pestilentia.Weapons
{
    public enum WeaponState { Unequipped, Equipping, Ready, Firing, Cycling, Reloading, Unequipping }

    public sealed class WeaponInstance
    {
        public readonly WeaponDefinition Definition;
        public WeaponState State { get; private set; }
        public int Loaded { get; private set; }
        public int Reserve { get; private set; }
        public float Damage, Rpm, Kick, Spread;
        public double LastShot { get; private set; }=double.NegativeInfinity;
        public double Interval=>60d/Math.Max(1,Rpm);
        public event Action<Cue> Sound;
        private double _start,_end,_next;
        private bool _removed,_cycled,_continuous;
        public float Progress(double now)=>Mathf.Clamp01((float)((now-_start)/Math.Max(.00001,_end-_start)));

        public WeaponInstance(WeaponDefinition definition)
        {
            Definition=definition;
            Loaded=definition.Capacity;
            Reserve=Mathf.Clamp(definition.StartingReserve,0,definition.MaxReserve);
            ResetTuning();
        }

        internal void RestoreAmmo(int clip,int spare)
        {
            Loaded=Mathf.Clamp(clip,0,Definition.Capacity);
            Reserve=Mathf.Clamp(spare,0,Definition.MaxReserve);
        }
        public void ResetTuning()
        {
            Damage=Definition.Damage;
            Rpm=Definition.Rpm;
            Spread=Definition.Spread;
            Kick=Definition.Kick;
        }

        public bool Supply(int count)
        {
            if(count<=0 || Reserve>=Definition.MaxReserve) return false;
            Reserve+=Math.Min(count,Definition.MaxReserve-Reserve);
            return true;
        }

        internal void ResetAction(bool restock)
        {
            State=WeaponState.Unequipped;
            _next=0;
            _continuous=false;
            if(!restock) return;
            Loaded=Definition.Capacity;
            Reserve=Mathf.Clamp(Definition.StartingReserve,0,Definition.MaxReserve);
        }

        public void Refill()
        {
            Loaded=Definition.Capacity;
            Reserve=Definition.MaxReserve;
        }

        private void Begin(WeaponState state,double now,double seconds)
        {
            State=state;
            _start=now;
            _end=now+Math.Max(.001,seconds);
            _removed=_cycled=false;
        }

        public void Draw(double now)
        {
            if(State!=WeaponState.Unequipped) return;
            Begin(WeaponState.Equipping,now,Definition.Equip);
            Sound?.Invoke(Cue.Equip);
        }

        public void Stow(double now)
        {
            if(State==WeaponState.Unequipped || State==WeaponState.Unequipping) return;
            _continuous=false;
            Begin(WeaponState.Unequipping,now,Definition.Holster);
        }

        public bool Reload(double now)
        {
            if(State!=WeaponState.Ready || Loaded>=Definition.Capacity || Reserve<=0) return false;
            _continuous=false;
            Begin(WeaponState.Reloading,now,Definition.Reload);
            return true;
        }

        public void Advance(double now)
        {
            bool pump=Definition.Mode==FireMode.Pump;
            if(State==WeaponState.Reloading)
            {
                if(!pump && !_removed && Progress(now)>=.2f)
                {
                    _removed=true;
                    Sound?.Invoke(Cue.RemoveMagazine);
                }
                if(Definition.Mode==FireMode.Automatic && !_cycled && Progress(now)>=.8f)
                {
                    _cycled=true;
                    Sound?.Invoke(Cue.Cycle);
                }
                while(now>=_end)
                {
                    int amount=Math.Min(Reserve,Math.Min(Definition.Capacity-Loaded,pump?1:Definition.Capacity));
                    Loaded+=amount;
                    Reserve-=amount;
                    if(amount>0) Sound?.Invoke(pump?Cue.InsertShell:Cue.InsertMagazine);
                    if(!pump || Loaded>=Definition.Capacity || Reserve==0)
                    {
                        State=WeaponState.Ready;
                        break;
                    }
                    Begin(WeaponState.Reloading,_end,Definition.Reload);
                }
                return;
            }
            if(State==WeaponState.Firing || State==WeaponState.Cycling)
            {
                if(pump && !_cycled && Progress(now)>.28f)
                {
                    State=WeaponState.Cycling;
                    _cycled=true;
                    Sound?.Invoke(Cue.Cycle);
                }
            }
            if(now>=_end && State!=WeaponState.Unequipped)
                State=State==WeaponState.Unequipping?WeaponState.Unequipped:WeaponState.Ready;
        }

        // A held automatic trigger preserves fractional time between frames.
        public void Trigger(double now,bool press,bool held,bool infinite,Action shot)
        {
            bool automatic=Definition.Mode==FireMode.Automatic;
            bool resume=_continuous && held && !press;
            _continuous=automatic && held && (State==WeaponState.Ready || State==WeaponState.Firing);
            if(!press && !_continuous) return;
            bool interrupt=State==WeaponState.Reloading && Definition.Mode==FireMode.Pump && Loaded>0;
            if((State!=WeaponState.Ready && !interrupt) || now<_next) return;
            if(Loaded<=0 && !infinite)
            {
                if(press) Sound?.Invoke(Cue.Dry);
                _continuous=false;
                return;
            }
            double at=resume ? Math.Max(_next,now-.25) : now;
            do
            {
                if(!infinite) Loaded--;
                LastShot=at;
                Begin(WeaponState.Firing,at,Interval);
                _next=_end;
                Sound?.Invoke(Cue.Fire);
                shot();
                at=_next;
            } while(automatic && held && at<=now && (Loaded>0 || infinite));
        }
    }
}
