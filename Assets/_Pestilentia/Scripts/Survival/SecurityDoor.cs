using UnityEngine;

namespace Pestilentia.Survival
{
    public sealed class SecurityDoor : MonoBehaviour,IInteractable
    {
        public Transform Leaf;
        public bool Locked;
        [Min(.1f)] public float Seconds=.85f;
        public float Lift=2.85f;
        public LayerMask Occupants;
        private Vector3 _closed;
        private bool _open;
        private float _progress;
        private void Awake()=>_closed=Leaf.localPosition;
        private bool Occupied()=>Physics.CheckBox(transform.TransformPoint(_closed),Leaf.localScale*.5f+Vector3.one*.1f,
            transform.rotation,Occupants,QueryTriggerInteraction.Ignore);
        public string Prompt(PlayerSurvival user)
        {
            if(!user || !user.Available || (_progress>0 && _progress<1)) return null;
            if(Locked) return "[E]  Check security lock";
            return _open?"[E]  Close door":"[E]  Open door";
        }
        public bool Use(PlayerSurvival user)
        {
            if(Prompt(user)==null) return false;
            if(Locked || _open && Occupied())
            {
                user.Notify(Locked?"ACCESS DENIED":"DOORWAY OBSTRUCTED");
                return false;
            }
            _open=!_open;
            user.Notify(_open?"Seal released":"Sealing",user.Profile.Door);
            return true;
        }
        private void Update()=>Advance(Time.deltaTime);
        internal void Advance(float dt)
        {
            if(_progress==(_open?1:0)) return;
            if(!_open && Occupied()) _open=true;
            _progress=Mathf.MoveTowards(_progress,_open?1:0,dt/Mathf.Max(.1f,Seconds));
            Leaf.localPosition=_closed+Vector3.up*(Lift*Mathf.SmoothStep(0,1,_progress));
        }
    }
}
