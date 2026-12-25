using Pestilentia.Player;
using UnityEngine;

namespace Pestilentia.Survival
{
    internal sealed class SurvivalDiagnostics
    {
        private readonly PlayerSurvival _user;
        private readonly PlayerController _player;
        private readonly ResourcePickup[] _items;
        private EnvironmentalHazard[] _volumes;
        internal void Refresh()=>_volumes=Object.FindObjectsByType<EnvironmentalHazard>(FindObjectsInactive.Exclude);
        private readonly string[] _points={"Medical","Hazards","Interaction","Targets","Falls"};
        private readonly string[] _types=System.Enum.GetNames(typeof(DamageType));
        private readonly string[] _kinds=System.Enum.GetNames(typeof(Resource));
        private bool _expanded;
        private int _type,_item;
        public SurvivalDiagnostics(PlayerSurvival user,PlayerController player,ResourcePickup[] items)
        {
            _user=user; _player=player; _items=items;
            _volumes=Object.FindObjectsByType<EnvironmentalHazard>(FindObjectsInactive.Include);
        }
        public void Draw()
        {
            _expanded=GUILayout.Toggle(_expanded,"SURVIVAL   /   Test stations and vitals");
            if(!_expanded) return;
            if(_player.gameObject.scene.name==Core.SceneLoader.Chamber) foreach(var label in _points)
                if(GUILayout.Button("Go to "+label)) _player.GoToPoint("Lab "+label);
            var h=_user.Vitals;
            var s=h.Suit;
            var e=h.Exposure;
            var hud=_user.Hud;
            GUILayout.Label($"HP {h.Current:F1}/{h.Maximum}   Suit {s.Current:F1}/{s.Maximum}\nBIO {e.Current:F1}/{e.Maximum}  {e.Band}   Dead {h.Dead}\nSamples {_user.Samples}   Focus {(_user.Target as Component)?.name}\nLast {hud.Last.Type} {hud.Last.Id}  {hud.Last.Amount:F1}\nApplied {hud.Result.Applied:F1}   Prevented {hud.Result.Prevented:F1}");
            for(int i=0;i<_types.Length;i++)
                GUILayout.Label($"{_types[i]}   natural {h.Reduction((DamageType)i):P0}   suit {s.Protection((DamageType)i):P0}");
            foreach(var v in _volumes) if(v && v.Contains(h)) GUILayout.Label("Inside "+v.name);
            foreach(var status in h.Effects.Active)
                GUILayout.Label($"{status.Kind}   {status.Source}   {status.Remaining:F1}s   x{status.Intensity}");
            _type=GUILayout.SelectionGrid(_type,_types,2);
            if(GUILayout.Button("Apply 25")) h.Apply(new DamageInfo(25,(DamageType)_type,id:"Diagnostics"));
            if(GUILayout.Button("Restore health")) h.Restore();
            if(GUILayout.Button("Repair suit")) s.Repair(s.Maximum);
            if(GUILayout.Button("Exposure +25")) e.Change(25,false);
            if(GUILayout.Button("Exposure -25")) e.Change(-25);
            if(GUILayout.Button("Clear effects")) h.Effects.Clear();
            if(GUILayout.Button("Test poison")) h.Effects.Refresh(Condition.Poisoned,"Test",8,1,2);
            if(GUILayout.Button(h.Invulnerable?"End protection":"Invulnerable for 15 s")) h.Protect(h.Invulnerable?0:15);
            _user.Falls=GUILayout.Toggle(_user.Falls,"Fall damage");
            if(GUILayout.Button("Force death (respects immunity)"))
                h.Apply(new DamageInfo(float.MaxValue,DamageType.Environmental,id:"Diagnostics",bypassSuit:true));
            if(GUILayout.Button("Respawn")) _player.Respawn();
            if(GUILayout.Button("Reset survival"))
            {
                _user.ClearSamples();
                _user.Falls=true;
                _user.ResetLife();
            }
            _item=GUILayout.SelectionGrid(_item,_kinds,2);
            if(GUILayout.Button("Spawn supply"))
            {
                var eye=_player.View.transform;
                Vector3 pos=eye.position+_player.transform.forward*1.25f;
                if(Physics.Raycast(pos,Vector3.down,out var hit,5,_player.Settings.Solids,QueryTriggerInteraction.Ignore))
                    Object.Instantiate(_items[_item],hit.point+Vector3.up*.2f,_player.transform.rotation,
                        hit.collider.GetComponentInParent<Procedural.GeneratedWorld>()?.transform);
            }
        }
    }
}
