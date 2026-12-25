using UnityEngine;

namespace Pestilentia.Core
{
    public enum ApplicationState { Initializing, Playing, Paused }

    public sealed class Simulation
    {
        public ApplicationState State { get; private set; }
        public float Speed { get; private set; } = 1f;

        public void Reset()
        {
            State = ApplicationState.Initializing;
            Time.timeScale = Speed = 1f;
        }

        public void Resume()
        {
            State = ApplicationState.Playing;
            Time.timeScale = Speed;
        }

        public void Pause()
        {
            if (State != ApplicationState.Playing) return;
            State = ApplicationState.Paused;
            Time.timeScale = 0f;
        }

        public void SetSpeed(float speed)
        {
            Speed = Mathf.Clamp(speed, 0.1f, 2f);
            if (State == ApplicationState.Playing) Time.timeScale = Speed;
        }
    }
}
