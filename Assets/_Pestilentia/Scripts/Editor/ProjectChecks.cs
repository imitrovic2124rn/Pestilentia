using System;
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
    public static class ProjectChecks
    {
        [MenuItem("Pestilentia/Validate Project")]
        public static void Validate()
        {
            int errors = 0;
            void Check(bool ok, string message)
            {
                if (ok) return;
                Debug.LogError("Pestilentia | " + message);
                errors++;
            }
            foreach (var layer in Foundation.Layers)
                Check(LayerMask.NameToLayer(layer) >= 0, "Missing layer " + layer);
            Check(GraphicsSettings.defaultRenderPipeline is UniversalRenderPipelineAsset, "Set a URP graphics default.");
            for (int i = 0; i < QualitySettings.names.Length; i++)
            {
                var pipeline = QualitySettings.GetRenderPipelineAssetAt(i) as UniversalRenderPipelineAsset;
                Check(pipeline && pipeline.scriptableRenderer != null, "Invalid URP quality " + QualitySettings.names[i]);
            }
            var input = AssetDatabase.LoadAssetAtPath<InputActionAsset>(Foundation.InputPath);
            Check(input, "Missing " + Foundation.InputPath);
            if (input)
            {
                var expected = Foundation.CreateActions();
                foreach (var map in expected.actionMaps)
                foreach (var action in map.actions)
                {
                    var actual = input.FindAction(map.name + "/" + action.name);
                    Check(actual != null && actual.type == action.type &&
                        action.bindings.All(b => actual.bindings.Any(a => a.path == b.path && (a.name ?? "") == (b.name ?? ""))),
                        "Check bindings for " + map.name + "/" + action.name);
                }
                UnityEngine.Object.DestroyImmediate(expected);
            }
            var build = EditorBuildSettings.scenes.Where(s => s.enabled).Select(s => s.path).ToArray();
            int index = 0;
            foreach (string name in Foundation.Scenes)
            {
                string path = Foundation.PathFor(name);
                Check(build.ElementAtOrDefault(index++) == path, "Check build order for " + path);
                if (!AssetDatabase.LoadAssetAtPath<SceneAsset>(path))
                {
                    Check(false, "Missing " + path);
                    continue;
                }
                var scene = SceneManager.GetSceneByPath(path);
                bool preview = !scene.isLoaded;
                if (preview) scene = EditorSceneManager.OpenPreviewScene(path);
                try
                {
                    var roots = scene.GetRootGameObjects();
                    var objects = roots.SelectMany(r => r.GetComponentsInChildren<Transform>(true)).ToArray();
                    foreach (var t in objects)
                        Check(GameObjectUtility.GetMonoBehavioursWithMissingScriptCount(t.gameObject) == 0, name + " missing script on " + t.name);
                    if (name != "MainMenu")
                    {
                        var entries = objects.Select(t => t.GetComponent<SceneEntry>()).Where(e => e).ToArray();
                        Check(entries.Length == 1, name + " needs one SceneEntry.");
                        foreach (var entry in entries)
                        {
                            var data = new SerializedObject(entry);
                            Check(entry.isActiveAndEnabled && data.FindProperty("_actions").objectReferenceValue == input &&
                                data.FindProperty("_bootstrap").boolValue == (name == "Bootstrap"), name + " entry wiring");
                        }
                    }
                    if (name == "Bootstrap") continue;
                    Check(objects.Any(t => t.CompareTag("MainCamera") && t.GetComponent<Camera>() &&
                        t.GetComponent<UniversalAdditionalCameraData>()), name + " requires a URP camera.");
                    if (name != SceneLoader.Chamber) continue;
                    foreach (var key in new[] {"Floor","Spawn A","Spawn B","Upper gallery","Incline","Step 10","Key"})
                        Check(objects.Any(t => t.name == key), "Missing chamber object " + key);
                    foreach (var t in objects)
                    {
                        if (!t.TryGetComponent<MeshRenderer>(out var renderer)) continue;
                        if(t.GetComponent<TextMesh>() && t.root.name=="Survival annex") continue;
                        bool fixture=t.GetComponentInParent<Survival.IInteractable>(true)!=null ||
                            t.GetComponentInParent<Survival.EnvironmentalHazard>(true);
                        bool own=t.GetComponent<BoxCollider>() && t.gameObject.layer==LayerMask.NameToLayer("Environment");
                        bool child=t.parent && t.parent.GetComponent<Weapons.PracticeTarget>();
                        Check(own || child || fixture && t.GetComponentInParent<BoxCollider>(true), "Collision on " + t.name);
                        Check(renderer.sharedMaterial && renderer.sharedMaterial.shader.name == "Universal Render Pipeline/Lit", "Material on " + t.name);
                    }
                }
                finally { if (preview) EditorSceneManager.ClosePreviewScene(scene); }
            }
            if (errors > 0) throw new InvalidOperationException($"Pestilentia validation found {errors} errors.");
            Debug.Log("Pestilentia validation passed.");
        }
    }
}


