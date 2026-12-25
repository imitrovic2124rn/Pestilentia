using System;
using Pestilentia.Core;
using UnityEditor;
using UnityEngine;

namespace Pestilentia.Tests
{
    public static class StateChecks
    {
        [MenuItem("Pestilentia/Test Simulation")]
        public static void Run()
        {
            if (EditorApplication.isPlayingOrWillChangePlaymode)
                throw new InvalidOperationException("Run simulation checks outside Play Mode.");
            float original = Time.timeScale;
            var simulation = new Simulation();
            void Expect(ApplicationState state, float scale)
            {
                if (simulation.State != state || !Mathf.Approximately(Time.timeScale, scale))
                    throw new InvalidOperationException($"Expected {state} at {scale}, got {simulation.State} at {Time.timeScale}");
            }
            try
            {
                simulation.Reset();
                simulation.Pause();
                Expect(ApplicationState.Initializing, 1);
                simulation.Resume();
                simulation.SetSpeed(5);
                Expect(ApplicationState.Playing, 2);
                simulation.Pause();
                simulation.Pause();
                simulation.SetSpeed(-1);
                Expect(ApplicationState.Paused, 0);
                simulation.Resume();
                Expect(ApplicationState.Playing, .1f);
                simulation.Pause();
                simulation.Reset();
                Expect(ApplicationState.Initializing, 1);
                Debug.Log("Simulation checks passed.");
            }
            finally { Time.timeScale = original; }
        }
    }
}
