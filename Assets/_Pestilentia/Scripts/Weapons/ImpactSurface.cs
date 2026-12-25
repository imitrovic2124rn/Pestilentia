using UnityEngine;

namespace Pestilentia.Weapons
{
    public enum SurfaceKind { Default, Metal, Concrete, Organic }
    public class ImpactSurface : MonoBehaviour
    {
        public SurfaceKind Kind;
    }
}
