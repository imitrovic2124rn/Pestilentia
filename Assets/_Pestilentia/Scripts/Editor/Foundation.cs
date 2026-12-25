using System;
using System.IO;
using System.Linq;
using Pestilentia.Core;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;
using UnityEngine.SceneManagement;

namespace Pestilentia.Editor
{
    public static class Foundation
    {
        internal const string Root = "Assets/_Pestilentia/";
        internal const string InputPath = Root + "Settings/PestilentiaInputActions.inputactions";
        internal static readonly string[] Layers = { "Player", "Environment", "Creature", "Projectile", "Interactable", "Trigger", "Pickup" };
        internal static readonly string[] Scenes = { "Bootstrap", SceneLoader.Chamber, "MainMenu" };
        internal static string PathFor(string name) => Root + "Scenes/" + name + ".unity";

        [MenuItem("Pestilentia/Open Test Chamber")]
        private static void OpenTest() => Open(SceneLoader.Chamber);

        [MenuItem("Pestilentia/Open Bootstrap Scene")]
        private static void OpenBootstrap() => Open("Bootstrap");

        private static void Open(string name)
        {
            if (EditorApplication.isPlayingOrWillChangePlaymode) return;
            if (EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo())
                EditorSceneManager.OpenScene(PathFor(name));
        }

        [MenuItem("Pestilentia/Set Up Foundation")]
        public static void Setup()
        {
            if (EditorApplication.isPlayingOrWillChangePlaymode) return;
            var tags = new SerializedObject(AssetDatabase.LoadAllAssetsAtPath("ProjectSettings/TagManager.asset")[0]);
            var layers = tags.FindProperty("layers");
            foreach (string name in Layers)
            {
                if (LayerMask.NameToLayer(name) >= 0) continue;
                int index = 8;
                while (index < layers.arraySize && !string.IsNullOrEmpty(layers.GetArrayElementAtIndex(index).stringValue)) index++;
                if (index >= layers.arraySize) throw new InvalidOperationException("No free layer for " + name);
                layers.GetArrayElementAtIndex(index).stringValue = name;
            }
            tags.ApplyModifiedProperties();
            if (!GraphicsSettings.defaultRenderPipeline)
                GraphicsSettings.defaultRenderPipeline = AssetDatabase.LoadAssetAtPath<UniversalRenderPipelineAsset>("Assets/Settings/PC_RPAsset.asset");

            if (!File.Exists(InputPath))
            {
                var actions = CreateActions();
                File.WriteAllText(InputPath, actions.ToJson());
                UnityEngine.Object.DestroyImmediate(actions);
                AssetDatabase.ImportAsset(InputPath, ImportAssetOptions.ForceSynchronousImport);
            }
            var asset = AssetDatabase.LoadAssetAtPath<InputActionAsset>(InputPath);
            if (!asset) throw new InvalidOperationException("Failed to import " + InputPath);
            foreach (string name in Scenes)
            {
                string path = PathFor(name);
                if (File.Exists(path)) continue;
                var previous = SceneManager.GetActiveScene();
                var scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Additive);
                try
                {
                    SceneManager.SetActiveScene(scene);
                    if (name != "MainMenu")
                    {
                        var entry = new SerializedObject(new GameObject("Application Entry").AddComponent<SceneEntry>());
                        entry.FindProperty("_bootstrap").boolValue = name == "Bootstrap";
                        entry.FindProperty("_actions").objectReferenceValue = asset;
                        entry.ApplyModifiedPropertiesWithoutUndo();
                    }
                    if (name == SceneLoader.Chamber) Chamber.Build();
                    if (name == "MainMenu") Chamber.CameraAt(new Vector3(0, 1, 0), Quaternion.identity);
                    if (!EditorSceneManager.SaveScene(scene, path)) throw new IOException(path);
                }
                finally
                {
                    SceneManager.SetActiveScene(previous);
                    EditorSceneManager.CloseScene(scene, true);
                }
            }
            var paths = Scenes.Select(PathFor).ToArray();
            EditorBuildSettings.scenes = paths.Select(p => new EditorBuildSettingsScene(p, true))
                .Concat(EditorBuildSettings.scenes.Where(s => !paths.Contains(s.path))).ToArray();
            AssetDatabase.SaveAssets();
            ProjectChecks.Validate();
        }

        internal static InputActionAsset CreateActions()
        {
            var asset = ScriptableObject.CreateInstance<InputActionAsset>();
            asset.name = "PestilentiaInputActions";
            var player = asset.AddActionMap("Player");
            var ui = asset.AddActionMap("UI");
            var dev = asset.AddActionMap("Development");
            void Axis(InputActionMap map, string name, string up, string down, string left, string right)
            {
                map.AddAction(name, InputActionType.Value, expectedControlLayout: "Vector2")
                    .AddCompositeBinding("2DVector").With("Up", "<Keyboard>/" + up)
                    .With("Down", "<Keyboard>/" + down).With("Left", "<Keyboard>/" + left)
                    .With("Right", "<Keyboard>/" + right);
            }
            void Button(InputActionMap map, string name, string path) => map.AddAction(name, InputActionType.Button, path);
            Axis(player, "Move", "w", "s", "a", "d");
            player.AddAction("Look", InputActionType.Value, "<Mouse>/delta");
            Button(player, "Jump", "<Keyboard>/space");
            Button(player, "Sprint", "<Keyboard>/leftShift");
            Button(player, "Crouch", "<Keyboard>/leftCtrl");
            Button(player, "PrimaryFire", "<Mouse>/leftButton");
            Button(player, "SecondaryFire", "<Mouse>/rightButton");
            Button(player, "Reload", "<Keyboard>/r");
            Button(player, "Interact", "<Keyboard>/e");
            Button(player, "Inventory", "<Keyboard>/tab");
            Axis(ui, "Navigate", "upArrow", "downArrow", "leftArrow", "rightArrow");
            Button(ui, "Submit", "<Keyboard>/enter");
            Button(ui, "Cancel", "<Keyboard>/escape");
            ui.AddAction("Point", InputActionType.PassThrough, "<Mouse>/position");
            ui.AddAction("Click", InputActionType.PassThrough, "<Mouse>/leftButton");
            Button(dev, "ToggleDebugPanel", "<Keyboard>/f1");
            Button(dev, "ReloadTestScene", "<Keyboard>/f5");
            Button(dev, "ToggleDebugCamera", "<Keyboard>/f6");
            return asset;
        }
    }
}
