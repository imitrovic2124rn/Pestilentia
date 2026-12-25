using System.Collections.Generic;
using UnityEngine;

namespace Pestilentia.Procedural
{
    public sealed class GeneratedWorld : MonoBehaviour
    {
        internal readonly List<Mesh> Owned=new();
        private void OnDestroy()
        {
            foreach(var mesh in Owned) if(mesh) Destroy(mesh);
            Owned.Clear();
        }
    }
}
