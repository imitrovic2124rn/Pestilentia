using UnityEngine;

namespace Pestilentia.Player
{
    public sealed class PlayerSpawnPoint : MonoBehaviour
    {
        [Tooltip("Recover below this world height in development builds.")]
        public float RecoveryY=-10;
        public bool Clear(PlayerMovementProfile p)
        {
            Vector3 feet=transform.position;
            return !Physics.CheckCapsule(feet+Vector3.up*p.Radius,feet+Vector3.up*(p.Height-p.Radius),
                p.Radius,p.Solids,QueryTriggerInteraction.Ignore);
        }

        private void OnDrawGizmosSelected()
        {
            Gizmos.color=Color.cyan;
            Gizmos.DrawWireSphere(transform.position+Vector3.up,.35f);
            Gizmos.DrawRay(transform.position+Vector3.up,transform.forward);
        }
    }
}
