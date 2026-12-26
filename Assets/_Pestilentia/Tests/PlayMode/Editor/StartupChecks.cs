using System;
using Pestilentia.Core;
using Pestilentia.Debugging;
using Pestilentia.Editor;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.LowLevel;
using UnityEngine.SceneManagement;

namespace Pestilentia.Tests
{
    // Batch only. Domain reloads retain the test request in SessionState.
    public static class StartupChecks
    {
        private const string Request = "Pestilentia.StartupChecks";

        public static void Run()
        {
            if (!Application.isBatchMode) throw new InvalidOperationException("Batch mode required.");
            EditorSceneManager.OpenScene("Assets/Scenes/SampleScene.unity");
            Foundation.Setup();
            MovementSetup.Setup();
            WeaponChecks.Rules();
            StateChecks.Run();
            RetroSetup.Validate();
            EditorSceneManager.OpenScene(Foundation.PathFor("Bootstrap"));
            EditorApplication.LockReloadAssemblies();
            SessionState.SetBool(Request, true);
            Watch();
            EditorApplication.EnterPlaymode();
        }

        private static void Capture(Camera camera)
        {
            var target = RenderTexture.GetTemporary(960, 540, 24);
            var previous = RenderTexture.active;
            var originalTarget = camera.targetTexture;
            var image = new Texture2D(960, 540, TextureFormat.RGB24, false);
            try
            {
                camera.targetTexture = target;
                camera.Render();
                RenderTexture.active = target;
                image.ReadPixels(new Rect(0, 0, 960, 540), 0, 0);
                System.IO.File.WriteAllBytes("Logs/Chamber.png", image.EncodeToPNG());
            }
            finally
            {
                camera.targetTexture = originalTarget;
                RenderTexture.active = previous;
                RenderTexture.ReleaseTemporary(target);
                UnityEngine.Object.Destroy(image);
            }
        }

        [InitializeOnLoadMethod]
        private static void Watch()
        {
            if (!Application.isBatchMode || !SessionState.GetBool(Request, false)) return;
            Debug.Log("Watching startup checks.");
            var deadline = EditorApplication.timeSinceStartup + 150;
            int stage = 0;
            DevelopmentPanel first = null;
            Keyboard keyboard = null;
            InputSettings previousSettings = null;
            Vector3 original = default;
            void Tick()
            {
                if (EditorApplication.timeSinceStartup > deadline)
                {
                    Debug.LogError("Startup timeout at stage " + stage);
                    EditorApplication.UnlockReloadAssemblies();
                    EditorApplication.Exit(1);
                    return;
                }
                if (!EditorApplication.isPlaying) return;
                if (EditorApplication.isPaused) EditorApplication.isPaused = false;
                EditorApplication.QueuePlayerLoopUpdate();
                if (stage == 4)
                {
                    if (SceneManager.GetActiveScene().name != RetroSetup.Lab || !Camera.main) return;
                    stage++;
                    try
                    {
                        var astronaut=MovementChecks.Single();
                        for(int i=0;i<3;i++)
                        {
                            astronaut.Respawn(true);
                            astronaut.Motor.Tick(Vector2.up,false,false,false,.4f);
                            if(!astronaut.Motor.Grounded || astronaut.transform.position.z < -7)
                                throw new InvalidOperationException("Lab spawn or traversal failed "+i);
                        }
                        astronaut.Respawn();
                        RenderChecks.Run(Camera.main);
                    }
                    catch (Exception ex) { Debug.LogException(ex); EditorApplication.Exit(1); return; }
                    EditorApplication.update -= Tick;
                    SessionState.EraseBool(Request);
                    EditorApplication.UnlockReloadAssemblies();
                    EditorApplication.Exit(0);
                    return;
                }
                if(SceneManager.GetActiveScene().name=="MainMenu")
                {
                    SceneManager.LoadScene(SceneLoader.Chamber);
                    return;
                }
                if (SceneManager.GetActiveScene().name != SceneLoader.Chamber) return;
                var panel = UnityEngine.Object.FindAnyObjectByType<DevelopmentPanel>();
                if (!panel || !Camera.main) return;
                switch (stage)
                {
                    case 0:
                        try { MovementChecks.Run(); WeaponChecks.PhysicsChecks(); SurvivalChecks.Run(); }
                        catch(Exception ex) { Debug.LogException(ex); EditorApplication.Exit(1); return; }
                        Capture(Camera.main);
                        first = panel;
                        previousSettings = InputSystem.settings;
                        var settings = UnityEngine.Object.Instantiate(previousSettings);
                        settings.editorInputBehaviorInPlayMode = InputSettings.EditorInputBehaviorInPlayMode.AllDeviceInputAlwaysGoesToGameView;
                        settings.backgroundBehavior = InputSettings.BackgroundBehavior.IgnoreFocus;
                        InputSystem.settings = settings;
                        keyboard = InputSystem.AddDevice<Keyboard>();
                        original = Camera.main.transform.position;
                        InputSystem.QueueStateEvent(keyboard, new KeyboardState(Key.F1));
                        stage++;
                        break;
                    case 1:
                        if (!panel.Visible) return;
                        InputSystem.QueueStateEvent(keyboard, new KeyboardState(Key.F6));
                        stage++;
                        break;
                    case 2:
                        if (Camera.main.transform.position == original) return;
                        Time.timeScale = 0;
                        InputSystem.QueueStateEvent(keyboard, new KeyboardState(Key.F5));
                        stage++;
                        break;
                    case 3:
                        if (panel == first || Time.timeScale != 1 || panel.Visible) return;
                        InputSystem.RemoveDevice(keyboard);
                        if (previousSettings) InputSystem.settings = previousSettings;

                        Debug.Log("Bootstrap, F1, F6 and paused F5 reload passed.");
                        stage++;
                        SceneManager.LoadSceneAsync(RetroSetup.Lab);
                        break;
                }
            }
            EditorApplication.update += Tick;
        }
    }
}
