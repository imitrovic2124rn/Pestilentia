using System.Collections.Generic;
using UnityEngine;

namespace Pestilentia.Survival
{
    public enum HazardKind { Pool, Cloud, Heat, Contact }
    [DisallowMultipleComponent,RequireComponent(typeof(BoxCollider),typeof(Rigidbody))]
    public sealed class EnvironmentalHazard : MonoBehaviour
    {
        public HazardKind Category;
        public DamageType Type;
        public Condition Status;
        public LayerMask Recipients;
        [Min(0)] public float Damage,Exposure,ExposureGate;
        [Min(.05f)] public float Interval=1;
        public bool Immediate=true,UseSuit=true,ClearOnExit=true;
        private sealed class Contact
        {
            public readonly HashSet<Collider> Parts=new();
            public int Life;
            public double Next,Last;
        }
        private readonly Dictionary<Health,Contact> _inside=new();
        private readonly List<Health> _stale=new();
        private string _id;
        private BoxCollider _box;
        internal bool Compound;
        private void OnDestroy()
        {
            if(Compound)foreach(var c in GetComponents<MeshCollider>())Destroy(c.sharedMesh);
        }
        private void Awake()
        {
            _id=name+" / "+GetEntityId();
            _box=GetComponent<BoxCollider>();
        }
        public bool Contains(Health h)=>_inside.TryGetValue(h,out var c) && c.Life==h.Life && !h.Dead;
        private void OnTriggerEnter(Collider other)=>Observe(other,Time.fixedTimeAsDouble);
        private void OnTriggerStay(Collider other)=>Observe(other,Time.fixedTimeAsDouble);
        internal void Observe(Collider other,double now)
        {
            if(!isActiveAndEnabled || (!Compound && !_box.enabled) || Time.timeScale<=0 ||
                (Recipients.value & (1<<other.gameObject.layer))==0) return;
            var h=other.GetComponentInParent<Health>();
            if(!h || !h.isActiveAndEnabled || h.Dead) return;
            double step=Mathf.Max(.05f,Interval);
            if(!_inside.TryGetValue(h,out var c) || c.Life!=h.Life)
                _inside[h]=c=new Contact { Life=h.Life, Next=now+(Immediate?0:step) };
            c.Parts.Add(other);
            c.Last=now;
            if(now+.000001<c.Next) return;
            c.Next+=step;
            if(h.Exposure) h.Exposure.Change(Exposure,UseSuit);
            if(Damage>0 && (ExposureGate<=0 || h.Exposure && h.Exposure.Current>=ExposureGate))
                h.Apply(new DamageInfo(Damage,Type,this,null,h.transform.position,
                    (h.transform.position-transform.position).normalized,Vector3.up,_id,!UseSuit));
            if(!h.Dead && isActiveAndEnabled)
                h.Effects.Refresh(Status,_id,(float)step*1.5f,(float)step,Mathf.Max(Exposure,Damage));
        }
        private void OnTriggerExit(Collider other)
        {
            var h=other.GetComponentInParent<Health>();
            if(!Compound && h && _inside.TryGetValue(h,out var c) && c.Parts.Remove(other) && c.Parts.Count==0) Leave(h);
        }
        private void Leave(Health h)
        {
            _inside.Remove(h);
            if(h && ClearOnExit) h.Effects.Remove(_id);
        }
        private void FixedUpdate()
        {
            // Destroyed colliders and teleports may skip OnTriggerExit.
            foreach(var pair in _inside)
                if(!pair.Key || (!Compound && !_box.enabled) || !Contains(pair.Key) ||
                    Time.fixedTimeAsDouble-pair.Value.Last>Time.fixedDeltaTime*1.5) _stale.Add(pair.Key);
            foreach(var h in _stale) Leave(h);
            _stale.Clear();
        }
        private void OnDisable()
        {
            foreach(var h in _inside.Keys) if(h) h.Effects.Remove(_id);
            _inside.Clear();
        }
    }
}
