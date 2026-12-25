using UnityEngine;

namespace Pestilentia.Weapons
{
    public enum FireMode { Semi, Automatic, Pump }
    public enum Cue { Fire, Dry, RemoveMagazine, InsertMagazine, Cycle, InsertShell, Equip, Impact }

    [CreateAssetMenu(menuName="Pestilentia/Weapon")]
    public sealed class WeaponDefinition : ScriptableObject
    {
        public string Id, DisplayName, Category;
        [TextArea] public string Description;
        public FireMode Mode;
        [Min(1)] public float Damage=28, Rpm=320, Range=90;
        [Min(1)] public int Capacity=12, Pellets=1;
        [Min(0)] public int StartingReserve=48, MaxReserve=96;
        [Min(.05f),Tooltip("Seconds per magazine or individual shell.")] public float Reload=1.35f;
        [Min(.01f)] public float Equip=.2f, Holster=.14f;
        public LayerMask HitMask;
        [Header("Accuracy and impulse in degrees")]
        [Range(0,15)] public float Spread=.8f;
        [Min(1)] public float Moving=1.65f, Airborne=2.25f;
        public bool Focus=true;
        [Range(.1f,1)] public float FocusSpread=.42f, FocusSpeed=.78f;
        [Range(0,20)] public float Zoom=8;
        [Min(0)] public float Kick=1.4f, Horizontal=.32f, Bloom=.35f, Noise=1;
        [Min(.1f)] public float Recovery=10;
        [Header("Presentation")]
        public GameObject Model;
        public Vector3 Hold=new Vector3(.127f,-.135f,.34f);
        [Range(.01f,.14f)] public float Push=.045f;
        [Range(0,2)] public float Flash=1, Impact=1, Sway=1;
        public bool ReducedFlash;
        [Header("Optional sounds")]
        public AudioClip Fire, Dry, RemoveMagazine, InsertMagazine, Cycle, InsertShell, Draw, Hit;
        public AudioClip Clip(Cue cue) => cue switch
        {
            Cue.Fire=>Fire, Cue.Dry=>Dry, Cue.RemoveMagazine=>RemoveMagazine,
            Cue.InsertMagazine=>InsertMagazine, Cue.Cycle=>Cycle, Cue.InsertShell=>InsertShell,
            Cue.Equip=>Draw, _=>Hit
        };
    }
}
