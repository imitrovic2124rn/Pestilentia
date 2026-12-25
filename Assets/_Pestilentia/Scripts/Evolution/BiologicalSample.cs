using UnityEngine;
namespace Pestilentia.Evolution
{
    [CreateAssetMenu(menuName="Pestilentia/Specimen")]
    public sealed class BiologicalSample : ScriptableObject
    {
        public Tissue Id;
        public string Title,Source,Significance;
        public int Limit=8,Surface;
    }
}