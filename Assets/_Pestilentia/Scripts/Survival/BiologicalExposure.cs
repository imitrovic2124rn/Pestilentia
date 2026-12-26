using System;
using UnityEngine;

namespace Pestilentia.Survival
{
    public enum ExposureBand { Minimal, Elevated, Significant, Critical }
    public sealed class BiologicalExposure : MonoBehaviour
    {
        private SuitIntegrity _suit;
        private Vector3 _thresholds;
        public float Current { get; private set; }
        public float Maximum { get; private set; }
        public float Resistance { get; set; }
        internal float Adaptation;
        public float Effective=>Mathf.Clamp(Resistance+Adaptation,-.35f,1);
        public ExposureBand Band=>Current>=_thresholds.z?ExposureBand.Critical:Current>=_thresholds.y?
            ExposureBand.Significant:Current>=_thresholds.x?ExposureBand.Elevated:ExposureBand.Minimal;
        public event Action Changed;
        internal void RestoreSnapshot(float value){Current=Mathf.Clamp(value,0,Maximum);Changed?.Invoke();}
        public void Configure(PlayerSurvivalProfile profile)
        {
            _suit=GetComponent<SuitIntegrity>();
            Maximum=Mathf.Clamp(profile.MaxExposure,1,100);
            Resistance=profile.ExposureResistance;
            _thresholds=profile.Thresholds;
            Current=Mathf.Clamp(profile.StartExposure,0,Maximum);
            Changed?.Invoke();
        }
        public void Change(float delta,bool useSuit=true)
        {
            if(!float.IsFinite(delta)) return;
            if(delta>0) delta*=(1-Effective)*(useSuit && _suit?1-_suit.Seal:1);
            float next=Mathf.Clamp(Current+delta,0,Maximum);
            if(next==Current || !float.IsFinite(next)) return;
            Current=next;
            Changed?.Invoke();
        }
    }
}
