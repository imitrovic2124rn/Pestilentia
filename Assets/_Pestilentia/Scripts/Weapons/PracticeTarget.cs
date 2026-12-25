using UnityEngine;

namespace Pestilentia.Weapons
{
    [RequireComponent(typeof(Survival.Health))]
    public sealed class PracticeTarget : ImpactSurface
    {
        public float Travel, Frequency=.4f;
        [Min(0)] public float DisableAt;
        public HitInfo Last { get; private set; }
        public int Hits { get; private set; }
        public float Total { get; private set; }
        private Vector3 _origin;
        private float _pulse;
        private Renderer _face;
        private MaterialPropertyBlock _block;
        private void Awake()
        {
            _origin=transform.position;
            _face=GetComponent<Renderer>();
            _block=new MaterialPropertyBlock();
        }
        internal void Record(in HitInfo hit)
        {
            Last=hit;
            Total+=hit.Result.Applied;
            Hits++;
            _pulse=.09f;
            _block.SetColor("_BaseColor",new Color(3,1,.25f));
            _face.SetPropertyBlock(_block);
            if(DisableAt>0 && Total>=DisableAt) gameObject.SetActive(false);
        }
        public void ClearHits()
        {
            Hits=0;
            Total=_pulse=0;
            Last=default;
            gameObject.SetActive(true);
            var health=GetComponent<Survival.Health>();
            health.ResetLife(health.Maximum,health.Maximum);
            _face.SetPropertyBlock(null);
        }
        private void Update()
        {
            if(Time.deltaTime<=0) return;
            if(Travel>0) transform.position=_origin+Vector3.right*(Travel*Mathf.Sin(Time.time*Frequency*Mathf.PI*2));
            if(_pulse>0 && (_pulse-=Time.deltaTime)<=0) _face.SetPropertyBlock(null);
        }
    }
}
