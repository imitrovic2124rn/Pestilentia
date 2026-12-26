using UnityEngine;
using Pestilentia.Player;
using UnityEngine.InputSystem;

namespace Pestilentia.Core
{
    [Unity.Scripting.LifecycleManagement.NoAutoStaticsCleanup]
    [DisallowMultipleComponent]
    public sealed class SceneEntry : MonoBehaviour
    {
        [SerializeField] private bool _bootstrap;
        [SerializeField] private InputActionAsset _actions;
        [SerializeField] private PlayerController _player;
        [SerializeField] private PlayerSpawnPoint[] _spawns;
        private static SceneEntry _active;
        private readonly Simulation _simulation = new Simulation();

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        private static void Clear() => _active = null;

        private void Awake()
        {
            if (_active != null)
            {
                enabled = false;
                return;
            }
            _active = this;
            _simulation.Reset();
            var loader = new SceneLoader(_simulation);
            if (_bootstrap)
            {
                loader.Load("MainMenu");
                return;
            }
            _simulation.Resume();
            Debugging.DevelopmentPanel panel=null;
            if (_actions == null) Debug.LogError("SceneEntry requires PestilentiaInputActions.", this);
            else
            {
                if(Debug.isDebugBuild)
                {
                    panel=gameObject.AddComponent<Debugging.DevelopmentPanel>();
                    panel.Initialize(_actions,_simulation,loader);
                }
                PlayerController Spawn(PlayerSpawnPoint[] points)
                {
                    var player=Instantiate(_player);
                    player.Initialize(_simulation,_actions,Camera.main,points,panel);
                    if(panel) panel.Bind(player);
                    return player;
                }
                if(TryGetComponent<Procedural.WorldGenerationCoordinator>(out var world))
                {
                    bool story=Campaign.Departure.Story!=null && gameObject.scene.name==SceneLoader.World;
                    if(story)
                    {
                        world.UseDefaultSeed=false;world.Seed=Campaign.Departure.Story.Seed;world.ProfileIndex=1;
                        Evolution.PlayerEvolution.ExpeditionState(Campaign.Departure.Restore?.Biology);
                    }
                    world.Initialize(panel,Spawn);
                    if(story) gameObject.AddComponent<Campaign.Voyage>().Begin(world,_simulation,panel);
                }
                else if(_player && _spawns.Length>0 && Camera.main) Spawn(_spawns);
            }

        }

        private void OnDestroy()
        {
            if (_active != this) return;
            _simulation.Reset();
            _active = null;
        }
    }
}
