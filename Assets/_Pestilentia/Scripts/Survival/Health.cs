using System;
using System.Collections.Generic;
using UnityEngine;

namespace Pestilentia.Survival
{
    [DisallowMultipleComponent]
    public sealed class Health : MonoBehaviour, IDamageable
    {
        [SerializeField,Min(1)] private float _maximum=100;
        [SerializeField] private Resistance[] _resistance=Array.Empty<Resistance>();
        [SerializeField,Min(0)] private float _graceSeconds;
        [SerializeField] private bool _reject;
        private readonly Dictionary<object,Resistance> _modifiers=new();
        private double _until;
        private bool _busy;
        public float Maximum { get; private set; }
        public float Current { get; private set; }
        public bool Dead=>Current<=0;
        public bool Invulnerable=>_reject || Time.timeAsDouble<_until;
        public SuitIntegrity Suit { get; private set; }
        public BiologicalExposure Exposure { get; private set; }
        public StatusEffects Effects { get; }=new();
        public int Life { get; private set; }
        public event Action Changed,Died;
        public event Action<float> Healed;
        public event Action<DamageInfo,DamageResult> Received;
        private void Awake()
        {
            Suit=GetComponent<SuitIntegrity>();
            Exposure=GetComponent<BiologicalExposure>();
            ResetLife(_maximum,_maximum);
        }
        private void FixedUpdate()
        {
            if(!Dead) Effects.Advance(Time.fixedDeltaTime);
        }
        public void Protect(float seconds)=>_until=Time.timeAsDouble+Mathf.Max(0,seconds);
        public void Modify(object key,Resistance? value)
        {
            if(value.HasValue && float.IsFinite(value.Value.Fraction)) _modifiers[key]=value.Value;
            else _modifiers.Remove(key);
        }
        public float Reduction(DamageType type)
        {
            float sum=Resistance.For(_resistance,type);
            foreach(var r in _modifiers.Values) if(r.Type==type) sum+=Mathf.Clamp(r.Fraction,-1,1);
            return Mathf.Clamp(sum,-.35f,1);
        }
        public void ResetLife(float max,float start)
        {
            if(_busy || !float.IsFinite(max) || !float.IsFinite(start)) return;
            Life++;
            Effects.Clear();
            _until=0;
            Maximum=Mathf.Max(1,max);
            Current=Mathf.Clamp(start,1,Maximum);
            Changed?.Invoke();
        }
        internal void Capacity(float max)
        {
            if(!float.IsFinite(max) || Maximum==max) return;
            Maximum=Mathf.Max(1,max);
            Current=Mathf.Min(Current,Maximum);
            Changed?.Invoke();
        }
        internal void RestoreSnapshot(float value){Current=Mathf.Clamp(value,0,Maximum);Changed?.Invoke();}
        public bool Restore()=>Heal(Maximum);
        public bool Heal(float amount)
        {
            if(_busy || Dead || !float.IsFinite(amount) || amount<=0 || Current>=Maximum) return false;
            _busy=true;
            try
            {
                float before=Current;
                Current=Mathf.Min(Maximum,Current+amount);
                Changed?.Invoke();
                Healed?.Invoke(Current-before);
                return true;
            }
            finally { _busy=false; }
        }
        public DamageResult Apply(in DamageInfo hit)
        {
            float amount=float.IsFinite(hit.Amount)?Mathf.Max(0,hit.Amount):0;
            if(_busy || !isActiveAndEnabled || Dead || Invulnerable || amount<=0 ||
                (uint)hit.Type>(uint)DamageType.Environmental) return new(amount,Current);
            float net=amount*(1-Reduction(hit.Type));
            if(net<=0) return new(amount,Current);
            _busy=true;
            try
            {
                float absorbed=Suit && !hit.BypassSuit?Suit.Absorb(net,hit.Type):0;
                float applied=Mathf.Min(Current,net-absorbed);
                Current-=applied;
                var result=new DamageResult(amount,Current,applied,absorbed);
                if(_graceSeconds>0) Protect(_graceSeconds);
                Changed?.Invoke();
                Received?.Invoke(hit,result);
                if(result.Killed)
                {
                    Effects.Clear();
                    Died?.Invoke();
                }
                return result;
            }
            finally { _busy=false; }
        }
    }
}
