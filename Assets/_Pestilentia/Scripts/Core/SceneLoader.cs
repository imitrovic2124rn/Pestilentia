using UnityEngine;
using UnityEngine.SceneManagement;

namespace Pestilentia.Core
{
    public sealed class SceneLoader
    {
        public const string Chamber = "Test_Chamber";
        private readonly Simulation _simulation;
        private AsyncOperation _pending;

        public SceneLoader(Simulation simulation) => _simulation = simulation;

        public const string World="Procedural_World";
        public void LoadChamber()=>Load(Chamber);
        public void Load(string scene)
        {
            if (_pending != null && !_pending.isDone) return;
            if (!Application.CanStreamedLevelBeLoaded(scene))
            {
                Debug.LogError(scene+" missing from build scenes. Run Pestilentia/Validate Project.");
                return;
            }
            _simulation.Reset();
            _pending = SceneManager.LoadSceneAsync(scene);
        }
    }
}
