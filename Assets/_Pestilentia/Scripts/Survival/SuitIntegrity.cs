using System;
using UnityEngine;

namespace Pestilentia.Survival
{
    public sealed class SuitIntegrity : MonoBehaviour
    {
        private PlayerSurvivalProfile _profile;
        public float Maximum=>_profile?_profile.MaxSuit:0;
        public float Current { get; private set; }
        public float Condition=>Maximum>0?Mathf.Clamp01(Current/Maximum):0;
        public float Seal=>_profile?Condition*Mathf.Clamp01(_profile.Seal):0;
        public event Action Changed;
        internal void RestoreSnapshot(float value){Current=Mathf.Clamp(value,0,Maximum);Changed?.Invoke();}
        public void Configure(PlayerSurvivalProfile profile)
        {
            _profile=profile;
            Current=Mathf.Clamp(profile.StartSuit,0,Maximum);
            Changed?.Invoke();
        }
        public float Protection(DamageType type)=>_profile?Resistance.For(_profile.Protection,type)*Condition:0;
        internal float Absorb(float amount,DamageType type)
        {
            if(Current<=0) return 0;
            float wear=Mathf.Max(.01f,_profile.Wear);
            float absorbed=Mathf.Min(Current/wear,amount*Protection(type));
            if(absorbed>0)
            {
                Current=Mathf.Max(0,Current-absorbed*wear);
                // Proportional wear otherwise leaves an indefinitely small functional seal.
                if(Current<.01f) Current=0;
                Changed?.Invoke();
            }
            return absorbed;
        }
        public bool Repair(float amount)
        {
            if(amount<=0 || !float.IsFinite(amount) || Current>=Maximum) return false;
            Current=Mathf.Min(Maximum,Current+amount);
            Changed?.Invoke();
            return true;
        }
    }
}
