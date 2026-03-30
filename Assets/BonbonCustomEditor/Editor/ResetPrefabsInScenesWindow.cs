#if UNITY_EDITOR
using System.Collections.Generic;
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;
namespace Bonbongame.EditorConfig
{
    public enum RectTransformPrefabOption
    {
        Position,
        Scale,
        Rotation,
        SizeDelta
    }
    public enum TransformPrefabOption
    {
        Position,
        Scale,
        Rotation
    }

    public enum SceneSelectionMode
    {
        AllScenes,
        BuildSettingsOnly
    }

    public class ResetPrefabInScenesInScenesWindow : EditorWindow
    {
        private GameObject targetPrefab;
        private Vector2 scrollPosition;
        private List<string> scenePaths = new List<string>();
        private bool includeInactiveObjects = true;
        private bool showSceneList = false;
        private bool useSelectiveReset = false;
        private bool useRectTransform = true; // true for RectTransform, false for regular Transform
        private bool revertEverythingExceptTransform = false; // New option to revert everything except Transform/RectTransform
        private RectTransformPrefabOption selectedRectOption = RectTransformPrefabOption.Position;
        private TransformPrefabOption selectedTransformOption = TransformPrefabOption.Position;
        private SceneSelectionMode sceneSelectionMode = SceneSelectionMode.AllScenes;

        [MenuItem("BonBonGame/Reset Prefabs In Scenes", false, 9)]
        public static void ShowWindow()
        {
            ResetPrefabInScenesInScenesWindow window = GetWindow<ResetPrefabInScenesInScenesWindow>("Reset Prefabs");
            window.minSize = new Vector2(400, 300);
            window.RefreshSceneList();
        }

        // Context menu for GameObject in hierarchy
        [MenuItem("GameObject/BonBonGame/ResetPrefabInScene/3. Reset This Prefab in Current Scene", false, 21)]
        public static void ResetPrefabInSceneInCurrentSceneContext()
        {
            GameObject selectedObject = Selection.activeGameObject;
            if (selectedObject != null && PrefabUtility.IsPartOfPrefabInstance(selectedObject))
            {
                GameObject prefabRoot = PrefabUtility.GetOutermostPrefabInstanceRoot(selectedObject);
                GameObject prefabAsset = PrefabUtility.GetCorrespondingObjectFromSource(prefabRoot);

                if (EditorUtility.DisplayDialog("Reset Prefab",
                    $"Reset prefab instance '{prefabRoot.name}' in current scene?",
                    "Reset", "Cancel"))
                {
                    ResetPrefabInSceneInstanceStatic(prefabRoot);
                    Debug.Log($"Reset prefab instance: {prefabRoot.name}");
                }
            }
        }

        [MenuItem("GameObject/BonBonGame/ResetPrefabInScene/3. Reset This Prefab in Current Scene", true, 21)]
        public static bool ValidateResetPrefabInSceneInCurrentSceneContext()
        {
            GameObject selectedObject = Selection.activeGameObject;
            return selectedObject != null && PrefabUtility.IsPartOfPrefabInstance(selectedObject);
        }

        // Context menu for Project window (prefab assets)
        [MenuItem("Assets/BonBonGame/ResetPrefabInScene/4. Reset This Prefab in Current Scene", false, 21)]
        public static void ResetPrefabInSceneAssetInCurrentSceneContext()
        {
            GameObject prefabAsset = Selection.activeObject as GameObject;
            if (prefabAsset != null && PrefabUtility.IsPartOfPrefabAsset(prefabAsset))
            {
                if (EditorUtility.DisplayDialog("Reset Prefab",
                    $"Reset all instances of prefab '{prefabAsset.name}' in current scene?",
                    "Reset", "Cancel"))
                {
                    ResetPrefabInSceneInCurrentSceneStatic(prefabAsset);
                }
            }
        }

        [MenuItem("Assets/BonBonGame/ResetPrefabInScene/4. Reset This Prefab in Current Scene", true)]
        public static bool ValidateResetPrefabInSceneAssetInCurrentSceneContext()
        {
            GameObject prefabAsset = Selection.activeObject as GameObject;
            return prefabAsset != null && PrefabUtility.IsPartOfPrefabAsset(prefabAsset);
        }

        [MenuItem("Assets/BonBonGame/ResetPrefabInScene/5. Reset This Prefab in All Scenes", false, 22)]
        public static void ResetPrefabInSceneAssetInAllScenesContext()
        {
            GameObject prefabAsset = Selection.activeObject as GameObject;
            if (prefabAsset != null && PrefabUtility.IsPartOfPrefabAsset(prefabAsset))
            {
                if (EditorUtility.DisplayDialog("Reset Prefab in All Scenes",
                    $"Reset ALL instances of prefab '{prefabAsset.name}' in ALL scenes? This cannot be undone.",
                    "Reset All", "Cancel"))
                {
                    ResetPrefabInSceneInAllScenesStatic(prefabAsset);
                }
            }
        }

        [MenuItem("Assets/BonBonGame/ResetPrefabInScene/5. Reset This Prefab in All Scenes", true)]
        public static bool ValidateResetPrefabInSceneAssetInAllScenesContext()
        {
            GameObject prefabAsset = Selection.activeObject as GameObject;
            return prefabAsset != null && PrefabUtility.IsPartOfPrefabAsset(prefabAsset);
        }

        [MenuItem("Assets/BonBonGame/ResetPrefabInScene/6. Reset This Prefab in Build Settings Scenes Only", false, 23)]
        public static void ResetPrefabInSceneAssetInBuildSettingsScenesContext()
        {
            GameObject prefabAsset = Selection.activeObject as GameObject;
            if (prefabAsset != null && PrefabUtility.IsPartOfPrefabAsset(prefabAsset))
            {
                if (EditorUtility.DisplayDialog("Reset Prefab in Build Settings Scenes",
                    $"Reset ALL instances of prefab '{prefabAsset.name}' in Build Settings scenes only? This cannot be undone.",
                    "Reset All", "Cancel"))
                {
                    ResetPrefabInSceneInBuildSettingsScenesStatic(prefabAsset);
                }
            }
        }

        [MenuItem("Assets/BonBonGame/ResetPrefabInScene/6. Reset This Prefab in Build Settings Scenes Only", true)]
        public static bool ValidateResetPrefabInSceneAssetInBuildSettingsScenesContext()
        {
            GameObject prefabAsset = Selection.activeObject as GameObject;
            return prefabAsset != null && PrefabUtility.IsPartOfPrefabAsset(prefabAsset);
        }

        // New context menu items for "Revert Everything Except Transform"
        [MenuItem("GameObject/BonBonGame/ResetPrefabInScene/4. Revert All Except Transform in Current Scene", false, 30)]
        public static void RevertAllExceptTransformInCurrentSceneContext()
        {
            GameObject selectedObject = Selection.activeGameObject;
            if (selectedObject != null && PrefabUtility.IsPartOfPrefabInstance(selectedObject))
            {
                GameObject prefabRoot = PrefabUtility.GetOutermostPrefabInstanceRoot(selectedObject);
                GameObject prefabAsset = PrefabUtility.GetCorrespondingObjectFromSource(prefabRoot);

                if (EditorUtility.DisplayDialog("Revert All Except Transform",
                    $"Revert ALL properties EXCEPT Transform/RectTransform of prefab '{prefabRoot.name}'? Position, rotation, scale, and size will be preserved.",
                    "Revert", "Cancel"))
                {
                    RevertAllExceptTransformStatic(prefabRoot);
                    Debug.Log($"Reverted all properties except Transform for prefab instance: {prefabRoot.name}");
                }
            }
        }

        [MenuItem("GameObject/BonBonGame/ResetPrefabInScene/4. Revert All Except Transform in Current Scene", true, 30)]
        public static bool ValidateRevertAllExceptTransformInCurrentSceneContext()
        {
            GameObject selectedObject = Selection.activeGameObject;
            return selectedObject != null && PrefabUtility.IsPartOfPrefabInstance(selectedObject);
        }

        [MenuItem("Assets/BonBonGame/ResetPrefabInScene/7. Revert All Except Transform in Current Scene", false, 30)]
        public static void RevertAllExceptTransformAssetInCurrentSceneContext()
        {
            GameObject prefabAsset = Selection.activeObject as GameObject;
            if (prefabAsset != null && PrefabUtility.IsPartOfPrefabAsset(prefabAsset))
            {
                if (EditorUtility.DisplayDialog("Revert All Except Transform",
                    $"Revert ALL properties EXCEPT Transform/RectTransform of all instances of prefab '{prefabAsset.name}' in current scene? Position, rotation, scale, and size will be preserved.",
                    "Revert", "Cancel"))
                {
                    RevertAllExceptTransformInCurrentSceneStatic(prefabAsset);
                }
            }
        }

        [MenuItem("Assets/BonBonGame/ResetPrefabInScene/7. Revert All Except Transform in Current Scene", true, 30)]
        public static bool ValidateRevertAllExceptTransformAssetInCurrentSceneContext()
        {
            GameObject prefabAsset = Selection.activeObject as GameObject;
            return prefabAsset != null && PrefabUtility.IsPartOfPrefabAsset(prefabAsset);
        }

        [MenuItem("Assets/BonBonGame/ResetPrefabInScene/8. Revert All Except Transform in All Scenes", false, 31)]
        public static void RevertAllExceptTransformAssetInAllScenesContext()
        {
            GameObject prefabAsset = Selection.activeObject as GameObject;
            if (prefabAsset != null && PrefabUtility.IsPartOfPrefabAsset(prefabAsset))
            {
                if (EditorUtility.DisplayDialog("Revert All Except Transform in All Scenes",
                    $"Revert ALL properties EXCEPT Transform/RectTransform of ALL instances of prefab '{prefabAsset.name}' in ALL scenes? Position, rotation, scale, and size will be preserved. This cannot be undone.",
                    "Revert All", "Cancel"))
                {
                    RevertAllExceptTransformInAllScenesStatic(prefabAsset);
                }
            }
        }

        [MenuItem("Assets/BonBonGame/ResetPrefabInScene/8. Revert All Except Transform in All Scenes", true, 31)]
        public static bool ValidateRevertAllExceptTransformAssetInAllScenesContext()
        {
            GameObject prefabAsset = Selection.activeObject as GameObject;
            return prefabAsset != null && PrefabUtility.IsPartOfPrefabAsset(prefabAsset);
        }

        [MenuItem("Assets/BonBonGame/ResetPrefabInScene/9. Revert All Except Transform in Build Settings Scenes", false, 32)]
        public static void RevertAllExceptTransformAssetInBuildSettingsScenesContext()
        {
            GameObject prefabAsset = Selection.activeObject as GameObject;
            if (prefabAsset != null && PrefabUtility.IsPartOfPrefabAsset(prefabAsset))
            {
                if (EditorUtility.DisplayDialog("Revert All Except Transform in Build Settings Scenes",
                    $"Revert ALL properties EXCEPT Transform/RectTransform of ALL instances of prefab '{prefabAsset.name}' in Build Settings scenes only? Position, rotation, scale, and size will be preserved. This cannot be undone.",
                    "Revert All", "Cancel"))
                {
                    RevertAllExceptTransformInBuildSettingsScenesStatic(prefabAsset);
                }
            }
        }

        [MenuItem("Assets/BonBonGame/ResetPrefabInScene/9. Revert All Except Transform in Build Settings Scenes", true, 32)]
        public static bool ValidateRevertAllExceptTransformAssetInBuildSettingsScenesContext()
        {
            GameObject prefabAsset = Selection.activeObject as GameObject;
            return prefabAsset != null && PrefabUtility.IsPartOfPrefabAsset(prefabAsset);
        }

        // Transform-specific selective reset menu items for Project window (prefab assets) - TOP PRIORITY
        [MenuItem("Assets/BonBonGame/ResetPrefabInScene/1. Selective Reset In Current Scene/⚡ Transform/📍 Position Only", false, 0)]
        public static void ResetPrefabInSceneAssetTransformPositionOnlyContext()
        {
            ResetSelectivePrefabAssetTransformProperty(TransformPrefabOption.Position);
        }

        [MenuItem("Assets/BonBonGame/ResetPrefabInScene/1. Selective Reset In Current Scene/⚡ Transform/📏 Scale Only", false, 1)]
        public static void ResetPrefabInSceneAssetTransformScaleOnlyContext()
        {
            ResetSelectivePrefabAssetTransformProperty(TransformPrefabOption.Scale);
        }

        [MenuItem("Assets/BonBonGame/ResetPrefabInScene/1. Selective Reset In Current Scene/⚡ Transform/🔄 Rotation Only", false, 2)]
        public static void ResetPrefabInSceneAssetTransformRotationOnlyContext()
        {
            ResetSelectivePrefabAssetTransformProperty(TransformPrefabOption.Rotation);
        }

        // Additional context menu items for Project window (prefab assets) - RectTransform
        [MenuItem("Assets/BonBonGame/ResetPrefabInScene/1. Selective Reset In Current Scene/🖼️ RectTransform/📍 Position Only", false, 3)]
        public static void ResetPrefabInSceneAssetPositionOnlyContext()
        {
            ResetSelectivePrefabAssetProperty(RectTransformPrefabOption.Position);
        }

        [MenuItem("Assets/BonBonGame/ResetPrefabInScene/1. Selective Reset In Current Scene/🖼️ RectTransform/📏 Scale Only", false, 4)]
        public static void ResetPrefabInSceneAssetScaleOnlyContext()
        {
            ResetSelectivePrefabAssetProperty(RectTransformPrefabOption.Scale);
        }

        [MenuItem("Assets/BonBonGame/ResetPrefabInScene/1. Selective Reset In Current Scene/🖼️ RectTransform/🔄 Rotation Only", false, 5)]
        public static void ResetPrefabInSceneAssetRotationOnlyContext()
        {
            ResetSelectivePrefabAssetProperty(RectTransformPrefabOption.Rotation);
        }

        [MenuItem("Assets/BonBonGame/ResetPrefabInScene/1. Selective Reset In Current Scene/🖼️ RectTransform/📐 SizeDelta Only", false, 6)]
        public static void ResetPrefabInSceneAssetSizeDeltaOnlyContext()
        {
            ResetSelectivePrefabAssetProperty(RectTransformPrefabOption.SizeDelta);
        }

        // Transform Selective Reset for All Scenes - Position, Scale, Rotation - TOP PRIORITY
        [MenuItem("Assets/BonBonGame/ResetPrefabInScene/2. Selective Reset All Scenes/⚡ Transform/📍 Position Only", false, 7)]
        public static void ResetPrefabInSceneAssetTransformPositionOnlyAllScenesContext()
        {
            ResetSelectivePrefabAssetTransformPropertyAllScenes(TransformPrefabOption.Position);
        }

        [MenuItem("Assets/BonBonGame/ResetPrefabInScene/2. Selective Reset All Scenes/⚡ Transform/📏 Scale Only", false, 8)]
        public static void ResetPrefabInSceneAssetTransformScaleOnlyAllScenesContext()
        {
            ResetSelectivePrefabAssetTransformPropertyAllScenes(TransformPrefabOption.Scale);
        }

        [MenuItem("Assets/BonBonGame/ResetPrefabInScene/2. Selective Reset All Scenes/⚡ Transform/🔄 Rotation Only", false, 9)]
        public static void ResetPrefabInSceneAssetTransformRotationOnlyAllScenesContext()
        {
            ResetSelectivePrefabAssetTransformPropertyAllScenes(TransformPrefabOption.Rotation);
        }

        // Selective Reset for All Scenes - Position, Scale, Rotation, SizeDelta
        [MenuItem("Assets/BonBonGame/ResetPrefabInScene/2. Selective Reset All Scenes/🖼️ RectTransform/📍 Position Only", false, 10)]
        public static void ResetPrefabInSceneAssetPositionOnlyAllScenesContext()
        {
            ResetSelectivePrefabAssetPropertyAllScenes(RectTransformPrefabOption.Position);
        }

        [MenuItem("Assets/BonBonGame/ResetPrefabInScene/2. Selective Reset All Scenes/🖼️ RectTransform/📏 Scale Only", false, 11)]
        public static void ResetPrefabInSceneAssetScaleOnlyAllScenesContext()
        {
            ResetSelectivePrefabAssetPropertyAllScenes(RectTransformPrefabOption.Scale);
        }

        [MenuItem("Assets/BonBonGame/ResetPrefabInScene/2. Selective Reset All Scenes/🖼️ RectTransform/🔄 Rotation Only", false, 12)]
        public static void ResetPrefabInSceneAssetRotationOnlyAllScenesContext()
        {
            ResetSelectivePrefabAssetPropertyAllScenes(RectTransformPrefabOption.Rotation);
        }

        [MenuItem("Assets/BonBonGame/ResetPrefabInScene/2. Selective Reset All Scenes/🖼️ RectTransform/📐 SizeDelta Only", false, 13)]
        public static void ResetPrefabInSceneAssetSizeDeltaOnlyAllScenesContext()
        {
            ResetSelectivePrefabAssetPropertyAllScenes(RectTransformPrefabOption.SizeDelta);
        }

        // Selective Reset for Build Settings Scenes Only - Position, Scale, Rotation, SizeDelta
        [MenuItem("Assets/BonBonGame/ResetPrefabInScene/3. Selective Reset Build Settings Scenes/🖼️ RectTransform/📍 Position Only", false, 17)]
        public static void ResetPrefabInSceneAssetPositionOnlyBuildSettingsScenesContext()
        {
            ResetSelectivePrefabAssetPropertyBuildSettingsScenes(RectTransformPrefabOption.Position);
        }

        [MenuItem("Assets/BonBonGame/ResetPrefabInScene/3. Selective Reset Build Settings Scenes/🖼️ RectTransform/📏 Scale Only", false, 18)]
        public static void ResetPrefabInSceneAssetScaleOnlyBuildSettingsScenesContext()
        {
            ResetSelectivePrefabAssetPropertyBuildSettingsScenes(RectTransformPrefabOption.Scale);
        }

        [MenuItem("Assets/BonBonGame/ResetPrefabInScene/3. Selective Reset Build Settings Scenes/🖼️ RectTransform/🔄 Rotation Only", false, 19)]
        public static void ResetPrefabInSceneAssetRotationOnlyBuildSettingsScenesContext()
        {
            ResetSelectivePrefabAssetPropertyBuildSettingsScenes(RectTransformPrefabOption.Rotation);
        }

        [MenuItem("Assets/BonBonGame/ResetPrefabInScene/3. Selective Reset Build Settings Scenes/🖼️ RectTransform/📐 SizeDelta Only", false, 20)]
        public static void ResetPrefabInSceneAssetSizeDeltaOnlyBuildSettingsScenesContext()
        {
            ResetSelectivePrefabAssetPropertyBuildSettingsScenes(RectTransformPrefabOption.SizeDelta);
        }

        // Transform Selective Reset for Build Settings Scenes Only - Position, Scale, Rotation
        [MenuItem("Assets/BonBonGame/ResetPrefabInScene/3. Selective Reset Build Settings Scenes/🖼️ Transform/📍 Position Only", false, 14)]
        public static void ResetPrefabInSceneAssetTransformPositionOnlyBuildSettingsScenesContext()
        {
            ResetSelectivePrefabAssetTransformPropertyBuildSettingsScenes(TransformPrefabOption.Position);
        }

        [MenuItem("Assets/BonBonGame/ResetPrefabInScene/3. Selective Reset Build Settings Scenes/🖼️ Transform/📏 Scale Only", false, 15)]
        public static void ResetPrefabInSceneAssetTransformScaleOnlyBuildSettingsScenesContext()
        {
            ResetSelectivePrefabAssetTransformPropertyBuildSettingsScenes(TransformPrefabOption.Scale);
        }

        [MenuItem("Assets/BonBonGame/ResetPrefabInScene/3. Selective Reset Build Settings Scenes/🖼️ Transform/🔄 Rotation Only", false, 16)]
        public static void ResetPrefabInSceneAssetTransformRotationOnlyBuildSettingsScenesContext()
        {
            ResetSelectivePrefabAssetTransformPropertyBuildSettingsScenes(TransformPrefabOption.Rotation);
        }

        // Validation for selective reset context menu for assets (Current Scene)
        [MenuItem("Assets/BonBonGame/ResetPrefabInScene/1. Selective Reset/Position Only", true)]
        [MenuItem("Assets/BonBonGame/ResetPrefabInScene/1. Selective Reset/Scale Only", true)]
        [MenuItem("Assets/BonBonGame/ResetPrefabInScene/1. Selective Reset/Rotation Only", true)]
        [MenuItem("Assets/BonBonGame/ResetPrefabInScene/1. Selective Reset/SizeDelta Only", true)]
        public static bool ValidateSelectiveResetPrefabInSceneAssetContext()
        {
            GameObject prefabAsset = Selection.activeObject as GameObject;
            return prefabAsset != null && PrefabUtility.IsPartOfPrefabAsset(prefabAsset);
        }

        // Validation for selective reset context menu for assets (All Scenes)
        [MenuItem("Assets/BonBonGame/ResetPrefabInScene/3. Selective Reset All Scenes/Position Only", true)]
        [MenuItem("Assets/BonBonGame/ResetPrefabInScene/3. Selective Reset All Scenes/Scale Only", true)]
        [MenuItem("Assets/BonBonGame/ResetPrefabInScene/3. Selective Reset All Scenes/Rotation Only", true)]
        [MenuItem("Assets/BonBonGame/ResetPrefabInScene/3. Selective Reset All Scenes/SizeDelta Only", true)]
        public static bool ValidateSelectiveResetPrefabInSceneAssetAllScenesContext()
        {
            GameObject prefabAsset = Selection.activeObject as GameObject;
            return prefabAsset != null && PrefabUtility.IsPartOfPrefabAsset(prefabAsset);
        }

        // Validation for selective reset context menu for assets (Build Settings Scenes)
        [MenuItem("Assets/BonBonGame/ResetPrefabInScene/5. Selective Reset Build Settings Scenes/Position Only", true)]
        [MenuItem("Assets/BonBonGame/ResetPrefabInScene/5. Selective Reset Build Settings Scenes/Scale Only", true)]
        [MenuItem("Assets/BonBonGame/ResetPrefabInScene/5. Selective Reset Build Settings Scenes/Rotation Only", true)]
        [MenuItem("Assets/BonBonGame/ResetPrefabInScene/5. Selective Reset Build Settings Scenes/SizeDelta Only", true)]
        public static bool ValidateSelectiveResetPrefabInSceneAssetBuildSettingsScenesContext()
        {
            GameObject prefabAsset = Selection.activeObject as GameObject;
            return prefabAsset != null && PrefabUtility.IsPartOfPrefabAsset(prefabAsset);
        }

        // Validation for Transform selective reset context menu for assets (Current Scene)
        [MenuItem("Assets/BonBonGame/ResetPrefabInScene/2. Transform Selective Reset/Position Only", true)]
        [MenuItem("Assets/BonBonGame/ResetPrefabInScene/2. Transform Selective Reset/Scale Only", true)]
        [MenuItem("Assets/BonBonGame/ResetPrefabInScene/2. Transform Selective Reset/Rotation Only", true)]
        public static bool ValidateTransformSelectiveResetPrefabInSceneAssetContext()
        {
            GameObject prefabAsset = Selection.activeObject as GameObject;
            return prefabAsset != null && PrefabUtility.IsPartOfPrefabAsset(prefabAsset);
        }

        // Validation for Transform selective reset context menu for assets (All Scenes)
        [MenuItem("Assets/BonBonGame/ResetPrefabInScene/4. Transform Selective Reset All Scenes/Position Only", true)]
        [MenuItem("Assets/BonBonGame/ResetPrefabInScene/4. Transform Selective Reset All Scenes/Scale Only", true)]
        [MenuItem("Assets/BonBonGame/ResetPrefabInScene/4. Transform Selective Reset All Scenes/Rotation Only", true)]
        public static bool ValidateTransformSelectiveResetPrefabInSceneAssetAllScenesContext()
        {
            GameObject prefabAsset = Selection.activeObject as GameObject;
            return prefabAsset != null && PrefabUtility.IsPartOfPrefabAsset(prefabAsset);
        }

        // Validation for Transform selective reset context menu for assets (Build Settings Scenes)
        [MenuItem("Assets/BonBonGame/ResetPrefabInScene/6. Transform Selective Reset Build Settings Scenes/Position Only", true)]
        [MenuItem("Assets/BonBonGame/ResetPrefabInScene/6. Transform Selective Reset Build Settings Scenes/Scale Only", true)]
        [MenuItem("Assets/BonBonGame/ResetPrefabInScene/6. Transform Selective Reset Build Settings Scenes/Rotation Only", true)]
        public static bool ValidateTransformSelectiveResetPrefabInSceneAssetBuildSettingsScenesContext()
        {
            GameObject prefabAsset = Selection.activeObject as GameObject;
            return prefabAsset != null && PrefabUtility.IsPartOfPrefabAsset(prefabAsset);
        }

        private static void ResetSelectivePrefabAssetProperty(RectTransformPrefabOption option)
        {
            GameObject prefabAsset = Selection.activeObject as GameObject;
            if (prefabAsset != null && PrefabUtility.IsPartOfPrefabAsset(prefabAsset))
            {
                Scene currentScene = SceneManager.GetActiveScene();
                if (!currentScene.IsValid())
                {
                    EditorUtility.DisplayDialog("Error", "No active scene found!", "OK");
                    return;
                }

                if (EditorUtility.DisplayDialog("Selective Reset",
                    $"Reset only {option} property of all '{prefabAsset.name}' instances in current scene?",
                    "Reset", "Cancel"))
                {
                    int resetCount = ResetPrefabInSceneInstancesSelectiveInSceneStatic(currentScene, prefabAsset, option, true);
                    Debug.Log($"Reset {option} for {resetCount} instances of '{prefabAsset.name}' in scene '{currentScene.name}'");

                    if (resetCount > 0)
                    {
                        EditorSceneManager.MarkSceneDirty(currentScene);
                        EditorUtility.DisplayDialog("Reset Complete",
                            $"Successfully reset {option} for {resetCount} instances of '{prefabAsset.name}'", "OK");
                    }
                    else
                    {
                        EditorUtility.DisplayDialog("Reset Complete",
                            $"No instances of '{prefabAsset.name}' found in current scene", "OK");
                    }
                }
            }
        }

        private static void ResetSelectivePrefabAssetPropertyAllScenes(RectTransformPrefabOption option)
        {
            GameObject prefabAsset = Selection.activeObject as GameObject;
            if (prefabAsset != null && PrefabUtility.IsPartOfPrefabAsset(prefabAsset))
            {
                if (EditorUtility.DisplayDialog("Selective Reset All Scenes",
                    $"Reset only {option} property of ALL '{prefabAsset.name}' instances in ALL scenes? This cannot be undone.",
                    "Reset All", "Cancel"))
                {
                    List<string> scenePaths = new List<string>();
                    string[] guids = AssetDatabase.FindAssets("t:Scene");

                    foreach (string guid in guids)
                    {
                        string path = AssetDatabase.GUIDToAssetPath(guid);
                        scenePaths.Add(path);
                    }

                    if (scenePaths.Count == 0)
                    {
                        EditorUtility.DisplayDialog("Error", "No scenes found in project!", "OK");
                        return;
                    }

                    int totalResetCount = 0;
                    int processedScenes = 0;

                    // Save current scene
                    Scene originalScene = SceneManager.GetActiveScene();
                    EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo();

                    try
                    {
                        for (int i = 0; i < scenePaths.Count; i++)
                        {
                            string scenePath = scenePaths[i];

                            bool cancelled = EditorUtility.DisplayCancelableProgressBar("Selective Reset All Scenes",
                                $"Processing {option} in {Path.GetFileNameWithoutExtension(scenePath)}...",
                                (float)i / scenePaths.Count);

                            if (cancelled)
                            {
                                Debug.Log("Selective reset operation cancelled by user");
                                EditorUtility.DisplayDialog("Operation Cancelled",
                                    $"Selective reset operation was cancelled. {totalResetCount} instances were reset before cancellation.", "OK");
                                return;
                            }

                            // Open scene
                            Scene scene = EditorSceneManager.OpenScene(scenePath, OpenSceneMode.Single);

                            if (scene.IsValid())
                            {
                                int resetCount = ResetPrefabInSceneInstancesSelectiveInSceneStatic(scene, prefabAsset, option, true);
                                totalResetCount += resetCount;

                                if (resetCount > 0)
                                {
                                    EditorSceneManager.SaveScene(scene);
                                    processedScenes++;
                                    Debug.Log($"Reset {option} for {resetCount} instances of '{prefabAsset.name}' in '{scene.name}'");
                                }
                            }
                        }
                    }
                    finally
                    {
                        EditorUtility.ClearProgressBar();

                        // Restore original scene
                        if (originalScene.IsValid())
                        {
                            EditorSceneManager.OpenScene(originalScene.path, OpenSceneMode.Single);
                        }
                    }

                    Debug.Log($"Selective reset complete! Total instances reset: {totalResetCount} in {processedScenes} scenes for property: {option}");

                    if (totalResetCount > 0)
                    {
                        EditorUtility.DisplayDialog("Selective Reset Complete",
                            $"Successfully reset {option} for {totalResetCount} instances of '{prefabAsset.name}' in {processedScenes} scenes.",
                            "OK");
                    }
                    else
                    {
                        EditorUtility.DisplayDialog("Selective Reset Complete",
                            $"No instances of '{prefabAsset.name}' were found in any scenes.",
                            "OK");
                    }
                }
            }
        }

        private static void ResetSelectivePrefabAssetPropertyBuildSettingsScenes(RectTransformPrefabOption option)
        {
            GameObject prefabAsset = Selection.activeObject as GameObject;
            if (prefabAsset != null && PrefabUtility.IsPartOfPrefabAsset(prefabAsset))
            {
                if (EditorUtility.DisplayDialog("Selective Reset Build Settings Scenes",
                    $"Reset only {option} property of ALL '{prefabAsset.name}' instances in Build Settings scenes only? This cannot be undone.",
                    "Reset All", "Cancel"))
                {
                    List<string> scenePaths = GetBuildSettingsScenePaths();

                    if (scenePaths.Count == 0)
                    {
                        EditorUtility.DisplayDialog("Error", "No scenes found in Build Settings!", "OK");
                        return;
                    }

                    int totalResetCount = 0;
                    int processedScenes = 0;

                    // Save current scene
                    Scene originalScene = SceneManager.GetActiveScene();
                    EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo();

                    try
                    {
                        for (int i = 0; i < scenePaths.Count; i++)
                        {
                            string scenePath = scenePaths[i];

                            bool cancelled = EditorUtility.DisplayCancelableProgressBar("Selective Reset Build Settings Scenes",
                                $"Processing {option} in {Path.GetFileNameWithoutExtension(scenePath)}...",
                                (float)i / scenePaths.Count);

                            if (cancelled)
                            {
                                Debug.Log("Selective reset operation cancelled by user");
                                EditorUtility.DisplayDialog("Operation Cancelled",
                                    $"Selective reset operation was cancelled. {totalResetCount} instances were reset before cancellation.", "OK");
                                return;
                            }

                            // Open scene
                            Scene scene = EditorSceneManager.OpenScene(scenePath, OpenSceneMode.Single);

                            if (scene.IsValid())
                            {
                                int resetCount = ResetPrefabInSceneInstancesSelectiveInSceneStatic(scene, prefabAsset, option, true);
                                totalResetCount += resetCount;

                                if (resetCount > 0)
                                {
                                    EditorSceneManager.SaveScene(scene);
                                    processedScenes++;
                                    Debug.Log($"Reset {option} for {resetCount} instances of '{prefabAsset.name}' in '{scene.name}' (Build Settings)");
                                }
                            }
                        }
                    }
                    finally
                    {
                        EditorUtility.ClearProgressBar();

                        // Restore original scene
                        if (originalScene.IsValid())
                        {
                            EditorSceneManager.OpenScene(originalScene.path, OpenSceneMode.Single);
                        }
                    }

                    Debug.Log($"Selective reset complete! Total instances reset: {totalResetCount} in {processedScenes} Build Settings scenes for property: {option}");

                    if (totalResetCount > 0)
                    {
                        EditorUtility.DisplayDialog("Selective Reset Complete",
                            $"Successfully reset {option} for {totalResetCount} instances of '{prefabAsset.name}' in {processedScenes} Build Settings scenes.",
                            "OK");
                    }
                    else
                    {
                        EditorUtility.DisplayDialog("Selective Reset Complete",
                            $"No instances of '{prefabAsset.name}' were found in any Build Settings scenes.",
                            "OK");
                    }
                }
            }
        }

        // Transform-specific selective reset methods
        private static void ResetSelectivePrefabAssetTransformProperty(TransformPrefabOption option)
        {
            GameObject prefabAsset = Selection.activeObject as GameObject;
            if (prefabAsset != null && PrefabUtility.IsPartOfPrefabAsset(prefabAsset))
            {
                Scene currentScene = SceneManager.GetActiveScene();
                if (!currentScene.IsValid())
                {
                    EditorUtility.DisplayDialog("Error", "No active scene found!", "OK");
                    return;
                }

                if (EditorUtility.DisplayDialog("Transform Selective Reset",
                    $"Reset only {option} property of all '{prefabAsset.name}' instances in current scene?",
                    "Reset", "Cancel"))
                {
                    int resetCount = ResetPrefabInSceneInstancesSelectiveInSceneStatic(currentScene, prefabAsset, option, true);
                    Debug.Log($"Reset {option} for {resetCount} instances of '{prefabAsset.name}' in scene '{currentScene.name}'");

                    if (resetCount > 0)
                    {
                        EditorSceneManager.MarkSceneDirty(currentScene);
                        EditorUtility.DisplayDialog("Reset Complete",
                            $"Successfully reset {option} for {resetCount} instances of '{prefabAsset.name}'", "OK");
                    }
                    else
                    {
                        EditorUtility.DisplayDialog("Reset Complete",
                            $"No instances of '{prefabAsset.name}' found in current scene", "OK");
                    }
                }
            }
        }

        private static void ResetSelectivePrefabAssetTransformPropertyAllScenes(TransformPrefabOption option)
        {
            GameObject prefabAsset = Selection.activeObject as GameObject;
            if (prefabAsset != null && PrefabUtility.IsPartOfPrefabAsset(prefabAsset))
            {
                if (EditorUtility.DisplayDialog("Transform Selective Reset All Scenes",
                    $"Reset only {option} property of ALL '{prefabAsset.name}' instances in ALL scenes? This cannot be undone.",
                    "Reset All", "Cancel"))
                {
                    List<string> scenePaths = new List<string>();
                    string[] guids = AssetDatabase.FindAssets("t:Scene");

                    foreach (string guid in guids)
                    {
                        string path = AssetDatabase.GUIDToAssetPath(guid);
                        scenePaths.Add(path);
                    }

                    if (scenePaths.Count == 0)
                    {
                        EditorUtility.DisplayDialog("Error", "No scenes found in project!", "OK");
                        return;
                    }

                    int totalResetCount = 0;
                    int processedScenes = 0;

                    // Save current scene
                    Scene originalScene = SceneManager.GetActiveScene();
                    EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo();

                    try
                    {
                        for (int i = 0; i < scenePaths.Count; i++)
                        {
                            string scenePath = scenePaths[i];

                            bool cancelled = EditorUtility.DisplayCancelableProgressBar("Transform Selective Reset All Scenes",
                                $"Processing {option} in {Path.GetFileNameWithoutExtension(scenePath)}...",
                                (float)i / scenePaths.Count);

                            if (cancelled)
                            {
                                Debug.Log("Transform selective reset operation cancelled by user");
                                EditorUtility.DisplayDialog("Operation Cancelled",
                                    $"Transform selective reset operation was cancelled. {totalResetCount} instances were reset before cancellation.", "OK");
                                return;
                            }

                            // Open scene
                            Scene scene = EditorSceneManager.OpenScene(scenePath, OpenSceneMode.Single);

                            if (scene.IsValid())
                            {
                                int resetCount = ResetPrefabInSceneInstancesSelectiveInSceneStatic(scene, prefabAsset, option, true);
                                totalResetCount += resetCount;

                                if (resetCount > 0)
                                {
                                    EditorSceneManager.SaveScene(scene);
                                    processedScenes++;
                                    Debug.Log($"Reset {option} for {resetCount} instances of '{prefabAsset.name}' in '{scene.name}'");
                                }
                            }
                        }
                    }
                    finally
                    {
                        EditorUtility.ClearProgressBar();

                        // Restore original scene
                        if (originalScene.IsValid())
                        {
                            EditorSceneManager.OpenScene(originalScene.path, OpenSceneMode.Single);
                        }
                    }

                    Debug.Log($"Transform selective reset complete! Total instances reset: {totalResetCount} in {processedScenes} scenes for property: {option}");

                    if (totalResetCount > 0)
                    {
                        EditorUtility.DisplayDialog("Transform Selective Reset Complete",
                            $"Successfully reset {option} for {totalResetCount} instances of '{prefabAsset.name}' in {processedScenes} scenes.",
                            "OK");
                    }
                    else
                    {
                        EditorUtility.DisplayDialog("Transform Selective Reset Complete",
                            $"No instances of '{prefabAsset.name}' were found in any scenes.",
                            "OK");
                    }
                }
            }
        }

        private static void ResetSelectivePrefabAssetTransformPropertyBuildSettingsScenes(TransformPrefabOption option)
        {
            GameObject prefabAsset = Selection.activeObject as GameObject;
            if (prefabAsset != null && PrefabUtility.IsPartOfPrefabAsset(prefabAsset))
            {
                if (EditorUtility.DisplayDialog("Transform Selective Reset Build Settings Scenes",
                    $"Reset only {option} property of ALL '{prefabAsset.name}' instances in Build Settings scenes only? This cannot be undone.",
                    "Reset All", "Cancel"))
                {
                    List<string> scenePaths = GetBuildSettingsScenePaths();

                    if (scenePaths.Count == 0)
                    {
                        EditorUtility.DisplayDialog("Error", "No scenes found in Build Settings!", "OK");
                        return;
                    }

                    int totalResetCount = 0;
                    int processedScenes = 0;

                    // Save current scene
                    Scene originalScene = SceneManager.GetActiveScene();
                    EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo();

                    try
                    {
                        for (int i = 0; i < scenePaths.Count; i++)
                        {
                            string scenePath = scenePaths[i];

                            bool cancelled = EditorUtility.DisplayCancelableProgressBar("Transform Selective Reset Build Settings Scenes",
                                $"Processing {option} in {Path.GetFileNameWithoutExtension(scenePath)}...",
                                (float)i / scenePaths.Count);

                            if (cancelled)
                            {
                                Debug.Log("Transform selective reset operation cancelled by user");
                                EditorUtility.DisplayDialog("Operation Cancelled",
                                    $"Transform selective reset operation was cancelled. {totalResetCount} instances were reset before cancellation.", "OK");
                                return;
                            }

                            // Open scene
                            Scene scene = EditorSceneManager.OpenScene(scenePath, OpenSceneMode.Single);

                            if (scene.IsValid())
                            {
                                int resetCount = ResetPrefabInSceneInstancesSelectiveInSceneStatic(scene, prefabAsset, option, true);
                                totalResetCount += resetCount;

                                if (resetCount > 0)
                                {
                                    EditorSceneManager.SaveScene(scene);
                                    processedScenes++;
                                    Debug.Log($"Reset {option} for {resetCount} instances of '{prefabAsset.name}' in '{scene.name}' (Build Settings)");
                                }
                            }
                        }
                    }
                    finally
                    {
                        EditorUtility.ClearProgressBar();

                        // Restore original scene
                        if (originalScene.IsValid())
                        {
                            EditorSceneManager.OpenScene(originalScene.path, OpenSceneMode.Single);
                        }
                    }

                    Debug.Log($"Transform selective reset complete! Total instances reset: {totalResetCount} in {processedScenes} Build Settings scenes for property: {option}");

                    if (totalResetCount > 0)
                    {
                        EditorUtility.DisplayDialog("Transform Selective Reset Complete",
                            $"Successfully reset {option} for {totalResetCount} instances of '{prefabAsset.name}' in {processedScenes} Build Settings scenes.",
                            "OK");
                    }
                    else
                    {
                        EditorUtility.DisplayDialog("Transform Selective Reset Complete",
                            $"No instances of '{prefabAsset.name}' were found in any Build Settings scenes.",
                            "OK");
                    }
                }
            }
        }

        public static void ResetPrefabInSceneInBuildSettingsScenesStatic(GameObject targetPrefab)
        {
            if (targetPrefab == null)
            {
                Debug.LogError("Target prefab is null!");
                return;
            }

            List<string> scenePaths = GetBuildSettingsScenePaths();

            if (scenePaths.Count == 0)
            {
                EditorUtility.DisplayDialog("Error", "No scenes found in Build Settings!", "OK");
                return;
            }

            int totalResetCount = 0;
            int processedScenes = 0;

            // Save current scene
            Scene originalScene = SceneManager.GetActiveScene();
            EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo();

            try
            {
                for (int i = 0; i < scenePaths.Count; i++)
                {
                    string scenePath = scenePaths[i];

                    bool cancelled = EditorUtility.DisplayCancelableProgressBar("Resetting Prefabs in Build Settings Scenes",
                        $"Processing {Path.GetFileNameWithoutExtension(scenePath)}...",
                        (float)i / scenePaths.Count);

                    if (cancelled)
                    {
                        Debug.Log("Reset operation cancelled by user");
                        EditorUtility.DisplayDialog("Operation Cancelled",
                            $"Reset operation was cancelled. {totalResetCount} instances were reset before cancellation.", "OK");
                        return;
                    }

                    // Open scene
                    Scene scene = EditorSceneManager.OpenScene(scenePath, OpenSceneMode.Single);

                    if (scene.IsValid())
                    {
                        int resetCount = ResetPrefabInSceneInstancesInSceneStatic(scene, targetPrefab, true);
                        totalResetCount += resetCount;

                        if (resetCount > 0)
                        {
                            EditorSceneManager.SaveScene(scene);
                            processedScenes++;
                            Debug.Log($"Reset {resetCount} instances in '{scene.name}' (Build Settings)");
                        }
                    }
                }
            }
            finally
            {
                EditorUtility.ClearProgressBar();

                // Restore original scene
                if (originalScene.IsValid())
                {
                    EditorSceneManager.OpenScene(originalScene.path, OpenSceneMode.Single);
                }
            }

            Debug.Log($"Reset complete! Total instances reset: {totalResetCount} in {processedScenes} Build Settings scenes.");

            if (totalResetCount > 0)
            {
                EditorUtility.DisplayDialog("Reset Complete",
                    $"Successfully reset {totalResetCount} prefab instances in {processedScenes} Build Settings scenes.",
                    "OK");
            }
            else
            {
                EditorUtility.DisplayDialog("Reset Complete",
                    $"No instances of '{targetPrefab.name}' were found in any Build Settings scenes.",
                    "OK");
            }
        }

        private static List<string> GetBuildSettingsScenePaths()
        {
            List<string> scenePaths = new List<string>();

            EditorBuildSettingsScene[] buildScenes = EditorBuildSettings.scenes;

            foreach (EditorBuildSettingsScene buildScene in buildScenes)
            {
                if (buildScene.enabled && !string.IsNullOrEmpty(buildScene.path))
                {
                    scenePaths.Add(buildScene.path);
                }
            }

            return scenePaths;
        }

        // Selective Reset Context Menu for GameObject
        [MenuItem("GameObject/BonBonGame/ResetPrefabInScene/1. Selective Reset/Position Only", false, 10)]
        public static void ResetPositionOnlyContext()
        {
            ResetSelectiveProperty(RectTransformPrefabOption.Position);
        }

        [MenuItem("GameObject/BonBonGame/ResetPrefabInScene/1. Selective Reset/Scale Only", false, 11)]
        public static void ResetScaleOnlyContext()
        {
            ResetSelectiveProperty(RectTransformPrefabOption.Scale);
        }

        [MenuItem("GameObject/BonBonGame/ResetPrefabInScene/1. Selective Reset/Rotation Only", false, 12)]
        public static void ResetRotationOnlyContext()
        {
            ResetSelectiveProperty(RectTransformPrefabOption.Rotation);
        }

        [MenuItem("GameObject/BonBonGame/ResetPrefabInScene/1. Selective Reset/SizeDelta Only", false, 13)]
        public static void ResetSizeDeltaOnlyContext()
        {
            ResetSelectiveProperty(RectTransformPrefabOption.SizeDelta);
        }

        // Transform-specific selective reset context menu for GameObject
        [MenuItem("GameObject/BonBonGame/ResetPrefabInScene/2. Transform Selective Reset/Position Only", false, 14)]
        public static void ResetTransformPositionOnlyContext()
        {
            ResetTransformSelectiveProperty(TransformPrefabOption.Position);
        }

        [MenuItem("GameObject/BonBonGame/ResetPrefabInScene/2. Transform Selective Reset/Scale Only", false, 15)]
        public static void ResetTransformScaleOnlyContext()
        {
            ResetTransformSelectiveProperty(TransformPrefabOption.Scale);
        }

        [MenuItem("GameObject/BonBonGame/ResetPrefabInScene/2. Transform Selective Reset/Rotation Only", false, 16)]
        public static void ResetTransformRotationOnlyContext()
        {
            ResetTransformSelectiveProperty(TransformPrefabOption.Rotation);
        }

        // Validation for selective reset context menu
        [MenuItem("GameObject/BonBonGame/ResetPrefabInScene/1. Selective Reset/Position Only", true)]
        [MenuItem("GameObject/BonBonGame/ResetPrefabInScene/1. Selective Reset/Scale Only", true)]
        [MenuItem("GameObject/BonBonGame/ResetPrefabInScene/1. Selective Reset/Rotation Only", true)]
        [MenuItem("GameObject/BonBonGame/ResetPrefabInScene/1. Selective Reset/SizeDelta Only", true)]
        public static bool ValidateSelectiveResetContext()
        {
            GameObject selectedObject = Selection.activeGameObject;
            return selectedObject != null && PrefabUtility.IsPartOfPrefabInstance(selectedObject);
        }

        // Validation for Transform selective reset context menu
        [MenuItem("GameObject/BonBonGame/ResetPrefabInScene/2. Transform Selective Reset/Position Only", true)]
        [MenuItem("GameObject/BonBonGame/ResetPrefabInScene/2. Transform Selective Reset/Scale Only", true)]
        [MenuItem("GameObject/BonBonGame/ResetPrefabInScene/2. Transform Selective Reset/Rotation Only", true)]
        public static bool ValidateTransformSelectiveResetContext()
        {
            GameObject selectedObject = Selection.activeGameObject;
            return selectedObject != null && PrefabUtility.IsPartOfPrefabInstance(selectedObject);
        }

        private static void ResetSelectiveProperty(RectTransformPrefabOption option)
        {
            GameObject selectedObject = Selection.activeGameObject;
            if (selectedObject != null && PrefabUtility.IsPartOfPrefabInstance(selectedObject))
            {
                GameObject prefabRoot = PrefabUtility.GetOutermostPrefabInstanceRoot(selectedObject);
                GameObject prefabAsset = PrefabUtility.GetCorrespondingObjectFromSource(prefabRoot);

                if (EditorUtility.DisplayDialog("Selective Reset",
                    $"Reset only {option} property of prefab '{prefabRoot.name}'?",
                    "Reset", "Cancel"))
                {
                    ResetTransformSelectiveStatic(prefabRoot, prefabAsset, option);
                    Debug.Log($"Reset {option} for prefab instance: {prefabRoot.name}");
                    EditorSceneManager.MarkSceneDirty(SceneManager.GetActiveScene());
                }
            }
        }

        private static void ResetTransformSelectiveProperty(TransformPrefabOption option)
        {
            GameObject selectedObject = Selection.activeGameObject;
            if (selectedObject != null && PrefabUtility.IsPartOfPrefabInstance(selectedObject))
            {
                GameObject prefabRoot = PrefabUtility.GetOutermostPrefabInstanceRoot(selectedObject);
                GameObject prefabAsset = PrefabUtility.GetCorrespondingObjectFromSource(prefabRoot);

                if (EditorUtility.DisplayDialog("Transform Selective Reset",
                    $"Reset only {option} property of prefab '{prefabRoot.name}'?",
                    "Reset", "Cancel"))
                {
                    ResetTransformSelectiveStatic(prefabRoot, prefabAsset, option);
                    Debug.Log($"Reset {option} for prefab instance: {prefabRoot.name}");
                    EditorSceneManager.MarkSceneDirty(SceneManager.GetActiveScene());
                }
            }
        }

        private void OnGUI()
        {
            GUILayout.Label("Reset Prefabs in All Scenes", EditorStyles.boldLabel);
            GUILayout.Space(10);

            // Prefab selection area
            GUILayout.BeginVertical("box");
            GUILayout.Label("Target Prefab:", EditorStyles.boldLabel);

            GameObject newPrefab = (GameObject)EditorGUILayout.ObjectField(
                targetPrefab,
                typeof(GameObject),
                false,
                GUILayout.Height(50)
            );

            if (newPrefab != targetPrefab)
            {
                targetPrefab = newPrefab;
                if (targetPrefab != null && !PrefabUtility.IsPartOfPrefabAsset(targetPrefab))
                {
                    Debug.LogWarning("Selected object is not a prefab asset!");
                    targetPrefab = null;
                }
            }

            GUILayout.EndVertical();
            GUILayout.Space(10);

            // Options
            GUILayout.BeginVertical("box");
            GUILayout.Label("Options:", EditorStyles.boldLabel);
            includeInactiveObjects = EditorGUILayout.Toggle("Include Inactive Objects", includeInactiveObjects);

            GUILayout.Space(5);
            bool newUseSelectiveReset = EditorGUILayout.Toggle("Selective Transform Reset", useSelectiveReset);
            if (newUseSelectiveReset != useSelectiveReset)
            {
                useSelectiveReset = newUseSelectiveReset;
                if (useSelectiveReset)
                {
                    revertEverythingExceptTransform = false; // Make mutually exclusive
                }
            }

            GUILayout.Space(5);
            bool newRevertEverythingExceptTransform = EditorGUILayout.Toggle("🔄 Revert All Except Transform", revertEverythingExceptTransform);
            if (newRevertEverythingExceptTransform != revertEverythingExceptTransform)
            {
                revertEverythingExceptTransform = newRevertEverythingExceptTransform;
                if (revertEverythingExceptTransform)
                {
                    useSelectiveReset = false; // Make mutually exclusive
                }
            }

            if (useSelectiveReset)
            {
                EditorGUI.indentLevel++;

                // Toggle between RectTransform and Transform options
                useRectTransform = EditorGUILayout.Toggle("Use RectTransform Properties", useRectTransform);

                if (useRectTransform)
                {
                    selectedRectOption = (RectTransformPrefabOption)EditorGUILayout.EnumPopup("Reset Property:", selectedRectOption);
                    // Help text for selective reset
                    string helpText = GetHelpTextForRectTransformOption(selectedRectOption);
                    EditorGUILayout.HelpBox(helpText, MessageType.Info);
                }
                else
                {
                    selectedTransformOption = (TransformPrefabOption)EditorGUILayout.EnumPopup("Reset Property:", selectedTransformOption);
                    // Help text for selective reset
                    string helpText = GetHelpTextForTransformOption(selectedTransformOption);
                    EditorGUILayout.HelpBox(helpText, MessageType.Info);
                }

                EditorGUI.indentLevel--;
            }

            if (revertEverythingExceptTransform)
            {
                EditorGUILayout.HelpBox("This will revert all properties (materials, components, scripts, etc.) EXCEPT Transform/RectTransform properties. Position, rotation, scale, and size will be preserved.", MessageType.Info);
            }

            GUILayout.Space(5);
            SceneSelectionMode newSceneMode = (SceneSelectionMode)EditorGUILayout.EnumPopup("Scene Selection:", sceneSelectionMode);
            if (newSceneMode != sceneSelectionMode)
            {
                sceneSelectionMode = newSceneMode;
                RefreshSceneList();
            }

            // Help text for scene selection
            string sceneModeHelpText = sceneSelectionMode == SceneSelectionMode.AllScenes ?
                "Process all scenes found in the project" :
                "Process only scenes included in Build Settings (enabled scenes only)";
            EditorGUILayout.HelpBox(sceneModeHelpText, MessageType.Info);

            GUILayout.EndVertical();
            GUILayout.Space(10);

            // Scene list
            GUILayout.BeginVertical("box");
            GUILayout.BeginHorizontal();
            showSceneList = EditorGUILayout.Foldout(showSceneList, $"Scenes ({scenePaths.Count})");
            if (GUILayout.Button("Refresh", GUILayout.Width(60)))
            {
                RefreshSceneList();
            }
            GUILayout.EndHorizontal();

            if (showSceneList)
            {
                scrollPosition = GUILayout.BeginScrollView(scrollPosition, GUILayout.Height(150));
                foreach (string scenePath in scenePaths)
                {
                    GUILayout.Label(Path.GetFileNameWithoutExtension(scenePath));
                }
                GUILayout.EndScrollView();
            }
            GUILayout.EndVertical();
            GUILayout.Space(10);

            // Action buttons
            GUI.enabled = targetPrefab != null;

            GUILayout.BeginVertical("box");

            string currentOption = useSelectiveReset ?
                (useRectTransform ? selectedRectOption.ToString() : selectedTransformOption.ToString()) : "";

            string buttonText;
            if (revertEverythingExceptTransform)
            {
                buttonText = "Revert All Except Transform in Current Scene";
            }
            else if (useSelectiveReset)
            {
                buttonText = $"Reset {currentOption} in Current Scene";
            }
            else
            {
                buttonText = "Reset Prefab in Current Scene";
            }

            if (GUILayout.Button(buttonText, GUILayout.Height(30)))
            {
                ResetPrefabInSceneInCurrentScene();
            }

            GUILayout.Space(5);

            string buttonText2;
            if (revertEverythingExceptTransform)
            {
                buttonText2 = $"Revert All Except Transform in {(sceneSelectionMode == SceneSelectionMode.AllScenes ? "All Scenes" : "Build Settings Scenes")}";
            }
            else if (useSelectiveReset)
            {
                buttonText2 = $"Reset {currentOption} in {(sceneSelectionMode == SceneSelectionMode.AllScenes ? "All Scenes" : "Build Settings Scenes")}";
            }
            else
            {
                buttonText2 = $"Reset Prefab in {(sceneSelectionMode == SceneSelectionMode.AllScenes ? "All Scenes" : "Build Settings Scenes")}";
            }

            if (GUILayout.Button(buttonText2, GUILayout.Height(30)))
            {
                string scopeText = sceneSelectionMode == SceneSelectionMode.AllScenes ? "all scenes" : "Build Settings scenes";
                string confirmText;
                if (revertEverythingExceptTransform)
                {
                    confirmText = $"This will revert ALL PROPERTIES EXCEPT Transform/RectTransform of all instances of '{targetPrefab.name}' in {scenePaths.Count} {scopeText}. Position, rotation, scale, and size will be preserved. This action cannot be undone.\n\nContinue?";
                }
                else if (useSelectiveReset)
                {
                    confirmText = $"This will reset {currentOption} property of all instances of '{targetPrefab.name}' in {scenePaths.Count} {scopeText}. This action cannot be undone.\n\nContinue?";
                }
                else
                {
                    confirmText = $"This will reset all instances of '{targetPrefab.name}' in {scenePaths.Count} {scopeText}. This action cannot be undone.\n\nContinue?";
                }

                if (EditorUtility.DisplayDialog("Confirm Reset", confirmText, "Yes", "Cancel"))
                {
                    ResetPrefabInSceneInAllScenes();
                }
            }
            GUILayout.EndVertical();

            GUI.enabled = true;

            // Help text
            if (targetPrefab == null)
            {
                GUILayout.Space(10);
                EditorGUILayout.HelpBox("Drag a prefab from the Project window into the Target Prefab field above.", MessageType.Info);
            }
        }

        private string GetHelpTextForRectTransformOption(RectTransformPrefabOption option)
        {
            switch (option)
            {
                case RectTransformPrefabOption.Position:
                    return "Reset only localPosition and anchoredPosition properties";
                case RectTransformPrefabOption.Scale:
                    return "Reset only localScale property";
                case RectTransformPrefabOption.Rotation:
                    return "Reset only localRotation property";
                case RectTransformPrefabOption.SizeDelta:
                    return "Reset only sizeDelta property (UI width/height)";
                default:
                    return "";
            }
        }

        private string GetHelpTextForTransformOption(TransformPrefabOption option)
        {
            switch (option)
            {
                case TransformPrefabOption.Position:
                    return "Reset only localPosition property";
                case TransformPrefabOption.Scale:
                    return "Reset only localScale property";
                case TransformPrefabOption.Rotation:
                    return "Reset only localRotation property";
                default:
                    return "";
            }
        }

        // Method to set target prefab from external context (e.g., Project window context menu)
        public void SetTargetPrefab(GameObject prefab)
        {
            if (prefab != null && PrefabUtility.IsPartOfPrefabAsset(prefab))
            {
                targetPrefab = prefab;
                Repaint(); // Refresh the window
            }
        }

        private void RefreshSceneList()
        {
            scenePaths.Clear();

            if (sceneSelectionMode == SceneSelectionMode.AllScenes)
            {
                // Get all scenes in project
                string[] guids = AssetDatabase.FindAssets("t:Scene");

                foreach (string guid in guids)
                {
                    string path = AssetDatabase.GUIDToAssetPath(guid);
                    scenePaths.Add(path);
                }

                scenePaths.Sort();
                Debug.Log($"Found {scenePaths.Count} scenes in project.");
            }
            else
            {
                // Get only Build Settings scenes
                List<string> buildScenePaths = GetBuildSettingsScenePaths();
                scenePaths.AddRange(buildScenePaths);
                Debug.Log($"Found {scenePaths.Count} scenes in Build Settings.");
            }
        }

        private void ResetPrefabInSceneInCurrentScene()
        {
            if (targetPrefab == null) return;

            Scene currentScene = SceneManager.GetActiveScene();
            if (!currentScene.IsValid())
            {
                Debug.LogError("No active scene found!");
                return;
            }

            int resetCount = ResetPrefabInSceneInstancesInScene(currentScene);
            Debug.Log($"Reset {resetCount} instances of '{targetPrefab.name}' in scene '{currentScene.name}'");

            if (resetCount > 0)
            {
                EditorSceneManager.MarkSceneDirty(currentScene);
            }
        }

        private void ResetPrefabInSceneInAllScenes()
        {
            if (targetPrefab == null || scenePaths.Count == 0) return;

            int totalResetCount = 0;
            int processedScenes = 0;

            string scopeText = sceneSelectionMode == SceneSelectionMode.AllScenes ? "all scenes" : "Build Settings scenes";

            // Save current scene
            EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo();

            try
            {
                for (int i = 0; i < scenePaths.Count; i++)
                {
                    string scenePath = scenePaths[i];

                    bool cancelled = EditorUtility.DisplayCancelableProgressBar($"Resetting Prefabs in {scopeText}",
                        $"Processing {Path.GetFileNameWithoutExtension(scenePath)}...",
                        (float)i / scenePaths.Count);

                    if (cancelled)
                    {
                        Debug.Log("Reset operation cancelled by user");
                        EditorUtility.DisplayDialog("Operation Cancelled",
                            $"Reset operation was cancelled. {totalResetCount} instances were reset before cancellation.", "OK");
                        return;
                    }

                    // Open scene
                    Scene scene = EditorSceneManager.OpenScene(scenePath, OpenSceneMode.Single);

                    if (scene.IsValid())
                    {
                        int resetCount = 0;

                        if (revertEverythingExceptTransform)
                        {
                            resetCount = RevertAllExceptTransformInSceneStatic(scene, targetPrefab, includeInactiveObjects);
                        }
                        else if (useSelectiveReset)
                        {
                            if (useRectTransform)
                            {
                                resetCount = ResetPrefabInSceneInstancesSelectiveInSceneStatic(scene, targetPrefab, selectedRectOption, includeInactiveObjects);
                            }
                            else
                            {
                                resetCount = ResetPrefabInSceneInstancesSelectiveInSceneStatic(scene, targetPrefab, selectedTransformOption, includeInactiveObjects);
                            }
                        }
                        else
                        {
                            resetCount = ResetPrefabInSceneInstancesInScene(scene);
                        }

                        totalResetCount += resetCount;

                        if (resetCount > 0)
                        {
                            EditorSceneManager.SaveScene(scene);
                            processedScenes++;
                            Debug.Log($"Reset {resetCount} instances in '{scene.name}' ({sceneSelectionMode})");
                        }
                    }
                }
            }
            finally
            {
                EditorUtility.ClearProgressBar();
            }

            Debug.Log($"Reset complete! Total instances reset: {totalResetCount} in {processedScenes} {scopeText}.");

            if (totalResetCount > 0)
            {
                EditorUtility.DisplayDialog("Reset Complete",
                    $"Successfully reset {totalResetCount} prefab instances in {processedScenes} {scopeText}.",
                    "OK");
            }
            else
            {
                EditorUtility.DisplayDialog("Reset Complete",
                    $"No instances of '{targetPrefab.name}' were found in any {scopeText}.",
                    "OK");
            }
        }

        private int ResetPrefabInSceneInstancesInScene(Scene scene)
        {
            int resetCount = 0;

            // Get all root GameObjects in the scene
            GameObject[] rootObjects = scene.GetRootGameObjects();

            foreach (GameObject rootObj in rootObjects)
            {
                // Get all GameObjects in hierarchy (including children)
                GameObject[] allObjects = rootObj.GetComponentsInChildren<Transform>(includeInactiveObjects)
                    .Select(t => t.gameObject)
                    .ToArray();

                foreach (GameObject obj in allObjects)
                {
                    if (PrefabUtility.IsPartOfPrefabInstance(obj))
                    {
                        // Get the root of the prefab instance
                        GameObject prefabRoot = PrefabUtility.GetOutermostPrefabInstanceRoot(obj);

                        if (prefabRoot != null)
                        {
                            // Check if this prefab instance is based on our target prefab
                            GameObject prefabAsset = PrefabUtility.GetCorrespondingObjectFromSource(prefabRoot);

                            if (prefabAsset == targetPrefab)
                            {
                                // Reset the prefab instance completely
                                ResetPrefabInSceneInstanceCompletely(prefabRoot);
                                resetCount++;
                            }
                        }
                    }
                }
            }

            return resetCount;
        }

        private void ResetPrefabInSceneInstanceCompletely(GameObject prefabInstance)
        {
            if (prefabInstance == null) return;

            // Store the parent and sibling index to maintain hierarchy position
            Transform parent = prefabInstance.transform.parent;
            int siblingIndex = prefabInstance.transform.GetSiblingIndex();

            // Get the prefab asset
            GameObject prefabAsset = PrefabUtility.GetCorrespondingObjectFromSource(prefabInstance);
            if (prefabAsset == null) return;

            try
            {
                if (useSelectiveReset)
                {
                    // Selective reset - only reset specific Transform property
                    if (useRectTransform)
                    {
                        ResetTransformSelective(prefabInstance, prefabAsset, selectedRectOption);
                        Debug.Log($"Successfully reset {selectedRectOption} for prefab instance: {prefabInstance.name}");
                    }
                    else
                    {
                        ResetTransformSelective(prefabInstance, prefabAsset, selectedTransformOption);
                        Debug.Log($"Successfully reset {selectedTransformOption} for prefab instance: {prefabInstance.name}");
                    }
                }
                else if (revertEverythingExceptTransform)
                {
                    // Revert everything EXCEPT Transform/RectTransform properties
                    RevertAllPropertiesExceptTransform(prefabInstance, prefabAsset);
                    Debug.Log($"Successfully reverted all properties except Transform for prefab instance: {prefabInstance.name}");
                }
                else
                {
                    // Full reset - reset everything
                    // Method 1: Comprehensive revert using multiple approaches
                    RevertAllPrefabOverrides(prefabInstance);

                    // Method 2: Manual component-by-component reset for any missed properties
                    ResetAllComponentProperties(prefabInstance, prefabAsset);

                    // Method 3: Force reset Transform/RectTransform properties manually
                    ResetTransformToOriginal(prefabInstance, prefabAsset);

                    Debug.Log($"Successfully reset all properties for prefab instance: {prefabInstance.name}");
                }
            }
            catch (System.Exception e)
            {
                Debug.LogError($"Error resetting prefab {prefabInstance.name}: {e.Message}");
            }

            // Restore hierarchy position if it was changed
            if (parent != null && prefabInstance.transform.parent != parent)
            {
                prefabInstance.transform.SetParent(parent);
            }

            if (prefabInstance.transform.GetSiblingIndex() != siblingIndex)
            {
                prefabInstance.transform.SetSiblingIndex(siblingIndex);
            }
        }

        private void ResetTransformSelective(GameObject instance, GameObject prefabAsset, RectTransformPrefabOption option)
        {
            if (instance == null || prefabAsset == null) return;

            // Reset specific Transform/RectTransform property based on option
            Transform instanceTransform = instance.transform;
            Transform prefabTransform = prefabAsset.transform;

            // For RectTransform (UI elements)
            if (instanceTransform is RectTransform instanceRect && prefabTransform is RectTransform prefabRect)
            {
                switch (option)
                {
                    case RectTransformPrefabOption.Position:
                        instanceRect.localPosition = prefabRect.localPosition;
                        instanceRect.anchoredPosition = prefabRect.anchoredPosition;
                        break;
                    case RectTransformPrefabOption.Scale:
                        instanceRect.localScale = prefabRect.localScale;
                        break;
                    case RectTransformPrefabOption.Rotation:
                        instanceRect.localRotation = prefabRect.localRotation;
                        break;
                    case RectTransformPrefabOption.SizeDelta:
                        instanceRect.sizeDelta = prefabRect.sizeDelta;
                        break;
                }
            }
            // For regular Transform
            else
            {
                switch (option)
                {
                    case RectTransformPrefabOption.Position:
                        instanceTransform.localPosition = prefabTransform.localPosition;
                        break;
                    case RectTransformPrefabOption.Scale:
                        instanceTransform.localScale = prefabTransform.localScale;
                        break;
                    case RectTransformPrefabOption.Rotation:
                        instanceTransform.localRotation = prefabTransform.localRotation;
                        break;
                    case RectTransformPrefabOption.SizeDelta:
                        // SizeDelta is not applicable for regular Transform
                        Debug.LogWarning("SizeDelta option is only applicable for RectTransform (UI elements)");
                        break;
                }
            }

            // Recursively reset specific property for child transforms as well
            for (int i = 0; i < instanceTransform.childCount && i < prefabTransform.childCount; i++)
            {
                Transform childInstance = instanceTransform.GetChild(i);
                Transform childPrefab = prefabTransform.GetChild(i);

                if (childInstance.name == childPrefab.name)
                {
                    ResetTransformSelective(childInstance.gameObject, childPrefab.gameObject, option);
                }
            }
        }

        private void ResetTransformSelective(GameObject instance, GameObject prefabAsset, TransformPrefabOption option)
        {
            if (instance == null || prefabAsset == null) return;

            // Reset specific Transform property based on option
            Transform instanceTransform = instance.transform;
            Transform prefabTransform = prefabAsset.transform;

            switch (option)
            {
                case TransformPrefabOption.Position:
                    instanceTransform.localPosition = prefabTransform.localPosition;
                    // Also handle anchoredPosition for RectTransform
                    if (instanceTransform is RectTransform instanceRect && prefabTransform is RectTransform prefabRect)
                    {
                        instanceRect.anchoredPosition = prefabRect.anchoredPosition;
                    }
                    break;
                case TransformPrefabOption.Scale:
                    instanceTransform.localScale = prefabTransform.localScale;
                    break;
                case TransformPrefabOption.Rotation:
                    instanceTransform.localRotation = prefabTransform.localRotation;
                    break;
            }

            // Recursively reset specific property for child transforms as well
            for (int i = 0; i < instanceTransform.childCount && i < prefabTransform.childCount; i++)
            {
                Transform childInstance = instanceTransform.GetChild(i);
                Transform childPrefab = prefabTransform.GetChild(i);

                if (childInstance.name == childPrefab.name)
                {
                    ResetTransformSelective(childInstance.gameObject, childPrefab.gameObject, option);
                }
            }
        }

        private void RevertAllPrefabOverrides(GameObject prefabInstance)
        {
            // Store active states before reverting
            Dictionary<string, bool> activeStates = StoreActiveStatesStatic(prefabInstance);

            // Method 1: Revert entire prefab instance
            PrefabUtility.RevertPrefabInstance(prefabInstance, InteractionMode.AutomatedAction);

            // Method 2: Revert all object overrides in hierarchy
            Transform[] allTransforms = prefabInstance.GetComponentsInChildren<Transform>(true);

            foreach (Transform t in allTransforms)
            {
                if (PrefabUtility.IsPartOfPrefabInstance(t.gameObject))
                {
                    // Revert the GameObject itself
                    PrefabUtility.RevertObjectOverride(t.gameObject, InteractionMode.AutomatedAction);

                    // Revert all components on this GameObject
                    Component[] components = t.GetComponents<Component>();
                    foreach (Component comp in components)
                    {
                        if (comp != null)
                        {
                            PrefabUtility.RevertObjectOverride(comp, InteractionMode.AutomatedAction);
                        }
                    }
                }
            }

            // Method 3: Revert individual property overrides
            if (PrefabUtility.HasPrefabInstanceAnyOverrides(prefabInstance, false))
            {
                var propertyModifications = PrefabUtility.GetPropertyModifications(prefabInstance);
                if (propertyModifications != null)
                {
                    foreach (var modification in propertyModifications)
                    {
                        if (modification.target != null)
                        {
                            try
                            {
                                SerializedObject serializedObject = new SerializedObject(modification.target);
                                SerializedProperty property = serializedObject.FindProperty(modification.propertyPath);

                                if (property != null)
                                {
                                    PrefabUtility.RevertPropertyOverride(property, InteractionMode.AutomatedAction);
                                }
                            }
                            catch (System.Exception e)
                            {
                                Debug.LogWarning($"Could not revert property {modification.propertyPath}: {e.Message}");
                            }
                        }
                    }
                }
            }

            // Restore active states after reverting
            RestoreActiveStatesStatic(prefabInstance, activeStates);
        }

        private void RevertAllPropertiesExceptTransform(GameObject prefabInstance, GameObject prefabAsset)
        {
            if (prefabInstance == null || prefabAsset == null) return;

            // Store active states before reverting
            Dictionary<string, bool> activeStates = StoreActiveStatesStatic(prefabInstance);

            // Store current Transform/RectTransform data before revert
            Dictionary<string, TransformData> transformData = StoreTransformData(prefabInstance);

            try
            {
                // Method 1: Revert entire prefab instance first
                PrefabUtility.RevertPrefabInstance(prefabInstance, InteractionMode.AutomatedAction);

                // Method 2: Manually reset all non-Transform components
                ResetAllNonTransformComponentProperties(prefabInstance, prefabAsset);

                // Method 3: Restore Transform/RectTransform data
                RestoreTransformData(prefabInstance, transformData);
            }
            catch (System.Exception e)
            {
                Debug.LogError($"Error reverting properties except transform for {prefabInstance.name}: {e.Message}");
            }

            // Restore active states after reverting
            RestoreActiveStatesStatic(prefabInstance, activeStates);
        }

        private Dictionary<string, TransformData> StoreTransformData(GameObject rootObject)
        {
            Dictionary<string, TransformData> transformData = new Dictionary<string, TransformData>();

            Transform[] allTransforms = rootObject.GetComponentsInChildren<Transform>(true);
            foreach (Transform t in allTransforms)
            {
                string path = GetGameObjectPathStatic(t.gameObject, rootObject.transform);
                TransformData data = new TransformData();

                if (t is RectTransform rectTransform)
                {
                    data.position = rectTransform.anchoredPosition;
                    data.rotation = rectTransform.localRotation;
                    data.scale = rectTransform.localScale;
                    data.sizeDelta = rectTransform.sizeDelta;
                    data.anchorMin = rectTransform.anchorMin;
                    data.anchorMax = rectTransform.anchorMax;
                    data.anchoredPosition3D = rectTransform.anchoredPosition3D;
                    data.offsetMin = rectTransform.offsetMin;
                    data.offsetMax = rectTransform.offsetMax;
                    data.isRectTransform = true;
                }
                else
                {
                    data.position = new Vector2(t.localPosition.x, t.localPosition.y);
                    data.rotation = t.localRotation;
                    data.scale = t.localScale;
                    data.localPosition = t.localPosition;
                    data.isRectTransform = false;
                }

                transformData[path] = data;
            }

            return transformData;
        }

        private void RestoreTransformData(GameObject rootObject, Dictionary<string, TransformData> transformData)
        {
            Transform[] allTransforms = rootObject.GetComponentsInChildren<Transform>(true);
            foreach (Transform t in allTransforms)
            {
                string path = GetGameObjectPathStatic(t.gameObject, rootObject.transform);
                if (transformData.ContainsKey(path))
                {
                    TransformData data = transformData[path];

                    if (t is RectTransform rectTransform && data.isRectTransform)
                    {
                        rectTransform.anchoredPosition = data.position;
                        rectTransform.localRotation = data.rotation;
                        rectTransform.localScale = data.scale;
                        rectTransform.sizeDelta = data.sizeDelta;
                        rectTransform.anchorMin = data.anchorMin;
                        rectTransform.anchorMax = data.anchorMax;
                        rectTransform.anchoredPosition3D = data.anchoredPosition3D;
                        rectTransform.offsetMin = data.offsetMin;
                        rectTransform.offsetMax = data.offsetMax;
                    }
                    else if (!data.isRectTransform)
                    {
                        t.localPosition = data.localPosition;
                        t.localRotation = data.rotation;
                        t.localScale = data.scale;
                    }
                }
            }
        }

        private void ResetAllNonTransformComponentProperties(GameObject instance, GameObject prefabAsset)
        {
            if (instance == null || prefabAsset == null) return;

            // Get all components from both instance and prefab (excluding Transform components)
            Component[] instanceComponents = instance.GetComponentsInChildren<Component>(true)
                .Where(c => !(c is Transform) && !(c is RectTransform))
                .ToArray();
            Component[] prefabComponents = prefabAsset.GetComponentsInChildren<Component>(true)
                .Where(c => !(c is Transform) && !(c is RectTransform))
                .ToArray();

            // Create a mapping between instance and prefab components
            Dictionary<string, Component> prefabComponentMap = new Dictionary<string, Component>();

            foreach (Component prefabComp in prefabComponents)
            {
                if (prefabComp != null)
                {
                    string path = GetComponentPathStatic(prefabComp, prefabAsset.transform);
                    if (!string.IsNullOrEmpty(path))
                    {
                        prefabComponentMap[path] = prefabComp;
                    }
                }
            }

            // Reset each instance component using its corresponding prefab component
            foreach (Component instanceComp in instanceComponents)
            {
                if (instanceComp != null)
                {
                    string path = GetComponentPathStatic(instanceComp, instance.transform);
                    if (!string.IsNullOrEmpty(path) && prefabComponentMap.ContainsKey(path))
                    {
                        Component prefabComp = prefabComponentMap[path];
                        CopyAllPropertiesExceptTransform(instanceComp, prefabComp);
                    }
                }
            }
        }

        private void CopyAllPropertiesExceptTransform(Component target, Component source)
        {
            if (target == null || source == null || target.GetType() != source.GetType()) return;

            // Skip Transform and RectTransform components entirely
            if (target is Transform || target is RectTransform) return;

            SerializedObject targetSO = new SerializedObject(target);
            SerializedObject sourceSO = new SerializedObject(source);

            SerializedProperty sourceProperty = sourceSO.GetIterator();
            if (sourceProperty.NextVisible(true))
            {
                do
                {
                    // Skip script reference property
                    if (sourceProperty.name == "m_Script") continue;

                    SerializedProperty targetProperty = targetSO.FindProperty(sourceProperty.propertyPath);
                    if (targetProperty != null)
                    {
                        CopyPropertyValueStatic(targetProperty, sourceProperty);
                    }
                } while (sourceProperty.NextVisible(false));
            }

            targetSO.ApplyModifiedProperties();
        }

        private class TransformData
        {
            public Vector2 position;
            public Quaternion rotation;
            public Vector3 scale;
            public Vector2 sizeDelta;
            public Vector2 anchorMin;
            public Vector2 anchorMax;
            public Vector3 anchoredPosition3D;
            public Vector2 offsetMin;
            public Vector2 offsetMax;
            public Vector3 localPosition;
            public bool isRectTransform;
        }

        private void ResetAllComponentProperties(GameObject instance, GameObject prefabAsset)
        {
            if (instance == null || prefabAsset == null) return;

            // Get all components from both instance and prefab
            Component[] instanceComponents = instance.GetComponentsInChildren<Component>(true);
            Component[] prefabComponents = prefabAsset.GetComponentsInChildren<Component>(true);

            // Create a mapping between instance and prefab components
            Dictionary<string, Component> prefabComponentMap = new Dictionary<string, Component>();

            foreach (Component prefabComp in prefabComponents)
            {
                if (prefabComp != null)
                {
                    string path = GetComponentPath(prefabComp, prefabAsset.transform);
                    if (!prefabComponentMap.ContainsKey(path))
                    {
                        prefabComponentMap[path] = prefabComp;
                    }
                }
            }

            // Reset each component using SerializedObject
            foreach (Component instanceComp in instanceComponents)
            {
                if (instanceComp != null)
                {
                    string path = GetComponentPath(instanceComp, instance.transform);

                    if (prefabComponentMap.TryGetValue(path, out Component prefabComp) && prefabComp != null)
                    {
                        try
                        {
                            // Use SerializedObject to copy all properties
                            SerializedObject instanceSO = new SerializedObject(instanceComp);
                            SerializedObject prefabSO = new SerializedObject(prefabComp);

                            // Copy all serialized properties
                            SerializedProperty iterator = prefabSO.GetIterator();

                            while (iterator.NextVisible(true))
                            {
                                if (iterator.propertyPath != "m_Script") // Don't copy script reference
                                {
                                    SerializedProperty instanceProperty = instanceSO.FindProperty(iterator.propertyPath);
                                    if (instanceProperty != null && instanceProperty.propertyType == iterator.propertyType)
                                    {
                                        // Copy property value based on type
                                        CopyPropertyValue(instanceProperty, iterator);
                                    }
                                }
                            }

                            instanceSO.ApplyModifiedProperties();
                        }
                        catch (System.Exception e)
                        {
                            Debug.LogWarning($"Could not reset component {instanceComp.GetType().Name} on {instanceComp.gameObject.name}: {e.Message}");
                        }
                    }
                }
            }
        }

        private string GetComponentPath(Component component, Transform root = null)
        {
            if (component == null) return "";

            string componentType = component.GetType().Name;

            // Use provided root, or fall back to component's root if none provided
            Transform actualRoot = root ?? component.transform.root;

            // Generate the path using the improved GameObject path method
            string gameObjectPath = GetGameObjectPathStatic(component.gameObject, actualRoot);

            return $"{gameObjectPath}/{componentType}";
        }

        private void CopyPropertyValue(SerializedProperty target, SerializedProperty source)
        {
            if (target == null || source == null) return;

            switch (source.propertyType)
            {
                case SerializedPropertyType.Integer:
                    target.intValue = source.intValue;
                    break;
                case SerializedPropertyType.Boolean:
                    target.boolValue = source.boolValue;
                    break;
                case SerializedPropertyType.Float:
                    target.floatValue = source.floatValue;
                    break;
                case SerializedPropertyType.String:
                    target.stringValue = source.stringValue;
                    break;
                case SerializedPropertyType.Color:
                    target.colorValue = source.colorValue;
                    break;
                case SerializedPropertyType.ObjectReference:
                    target.objectReferenceValue = source.objectReferenceValue;
                    break;
                case SerializedPropertyType.LayerMask:
                    target.intValue = source.intValue;
                    break;
                case SerializedPropertyType.Enum:
                    target.enumValueIndex = source.enumValueIndex;
                    break;
                case SerializedPropertyType.Vector2:
                    target.vector2Value = source.vector2Value;
                    break;
                case SerializedPropertyType.Vector3:
                    target.vector3Value = source.vector3Value;
                    break;
                case SerializedPropertyType.Vector4:
                    target.vector4Value = source.vector4Value;
                    break;
                case SerializedPropertyType.Rect:
                    target.rectValue = source.rectValue;
                    break;
                case SerializedPropertyType.ArraySize:
                    target.intValue = source.intValue;
                    break;
                case SerializedPropertyType.Character:
                    target.intValue = source.intValue;
                    break;
                case SerializedPropertyType.AnimationCurve:
                    target.animationCurveValue = source.animationCurveValue;
                    break;
                case SerializedPropertyType.Bounds:
                    target.boundsValue = source.boundsValue;
                    break;
                case SerializedPropertyType.Quaternion:
                    target.quaternionValue = source.quaternionValue;
                    break;
                case SerializedPropertyType.ExposedReference:
                    target.exposedReferenceValue = source.exposedReferenceValue;
                    break;
                case SerializedPropertyType.FixedBufferSize:
                    target.intValue = source.intValue;
                    break;
                case SerializedPropertyType.Vector2Int:
                    target.vector2IntValue = source.vector2IntValue;
                    break;
                case SerializedPropertyType.Vector3Int:
                    target.vector3IntValue = source.vector3IntValue;
                    break;
                case SerializedPropertyType.RectInt:
                    target.rectIntValue = source.rectIntValue;
                    break;
                case SerializedPropertyType.BoundsInt:
                    target.boundsIntValue = source.boundsIntValue;
                    break;
                case SerializedPropertyType.Generic:
                    // For generic types (like arrays, custom classes), copy child properties
                    if (source.isArray && target.isArray)
                    {
                        target.arraySize = source.arraySize;
                        for (int i = 0; i < source.arraySize; i++)
                        {
                            SerializedProperty sourceElement = source.GetArrayElementAtIndex(i);
                            SerializedProperty targetElement = target.GetArrayElementAtIndex(i);
                            CopyPropertyValue(targetElement, sourceElement);
                        }
                    }
                    else
                    {
                        // For custom classes/structs, copy all child properties
                        SerializedProperty sourceChild = source.Copy();
                        SerializedProperty targetChild = target.Copy();

                        if (sourceChild.NextVisible(true))
                        {
                            do
                            {
                                SerializedProperty targetChildProp = targetChild.FindPropertyRelative(sourceChild.name);
                                if (targetChildProp != null)
                                {
                                    CopyPropertyValue(targetChildProp, sourceChild);
                                }
                            } while (sourceChild.NextVisible(false));
                        }
                    }
                    break;
            }
        }

        private void ResetTransformToOriginal(GameObject instance, GameObject prefabAsset)
        {
            if (instance == null || prefabAsset == null) return;

            // Reset Transform/RectTransform properties to match the prefab
            Transform instanceTransform = instance.transform;
            Transform prefabTransform = prefabAsset.transform;

            // For RectTransform (UI elements)
            if (instanceTransform is RectTransform instanceRect && prefabTransform is RectTransform prefabRect)
            {
                instanceRect.localPosition = prefabRect.localPosition;
                instanceRect.localRotation = prefabRect.localRotation;
                instanceRect.localScale = prefabRect.localScale;
                instanceRect.anchorMin = prefabRect.anchorMin;
                instanceRect.anchorMax = prefabRect.anchorMax;
                instanceRect.anchoredPosition = prefabRect.anchoredPosition;
                instanceRect.sizeDelta = prefabRect.sizeDelta;
                instanceRect.pivot = prefabRect.pivot;
            }
            // For regular Transform
            else
            {
                instanceTransform.localPosition = prefabTransform.localPosition;
                instanceTransform.localRotation = prefabTransform.localRotation;
                instanceTransform.localScale = prefabTransform.localScale;
            }

            // Recursively reset child transforms as well
            for (int i = 0; i < instanceTransform.childCount && i < prefabTransform.childCount; i++)
            {
                Transform childInstance = instanceTransform.GetChild(i);
                Transform childPrefab = prefabTransform.GetChild(i);

                if (childInstance.name == childPrefab.name)
                {
                    ResetTransformToOriginal(childInstance.gameObject, childPrefab.gameObject);
                }
            }
        }

        private void ResetCommonModifiedProperties(GameObject instance, GameObject prefabAsset)
        {
            if (instance == null || prefabAsset == null) return;

            // Reset active state
            instance.SetActive(prefabAsset.activeSelf);

            // Use a more direct approach to reset all property overrides
            if (PrefabUtility.HasPrefabInstanceAnyOverrides(instance, false))
            {
                // Get all property modifications
                var propertyModifications = PrefabUtility.GetPropertyModifications(instance);
                if (propertyModifications != null)
                {
                    // Revert all property overrides on this prefab instance
                    foreach (var modification in propertyModifications)
                    {
                        if (modification.target != null)
                        {
                            SerializedObject serializedObject = new SerializedObject(modification.target);
                            SerializedProperty property = serializedObject.FindProperty(modification.propertyPath);

                            if (property != null)
                            {
                                PrefabUtility.RevertPropertyOverride(property, InteractionMode.AutomatedAction);
                            }
                        }
                    }
                }
            }
        }

        // Static methods for context menu actions
        public static void ResetPrefabInSceneInstanceStatic(GameObject prefabInstance)
        {
            if (prefabInstance == null) return;

            // Store the parent and sibling index to maintain hierarchy position
            Transform parent = prefabInstance.transform.parent;
            int siblingIndex = prefabInstance.transform.GetSiblingIndex();

            // Store active states of all objects in hierarchy before reset
            Dictionary<string, bool> activeStates = StoreActiveStatesStatic(prefabInstance);

            // Get the prefab asset
            GameObject prefabAsset = PrefabUtility.GetCorrespondingObjectFromSource(prefabInstance);
            if (prefabAsset == null) return;

            try
            {
                // Use the same comprehensive reset logic
                RevertAllPrefabOverridesStatic(prefabInstance);
                ResetAllComponentPropertiesStatic(prefabInstance, prefabAsset);
                ResetTransformToOriginalStatic(prefabInstance, prefabAsset);

                // Restore the active states after reset
                RestoreActiveStatesStatic(prefabInstance, activeStates);

                Debug.Log($"Successfully reset prefab instance: {prefabInstance.name} (Active states preserved)");
            }
            catch (System.Exception e)
            {
                Debug.LogError($"Error resetting prefab {prefabInstance.name}: {e.Message}");
            }

            // Restore hierarchy position if it was changed
            if (parent != null && prefabInstance.transform.parent != parent)
            {
                prefabInstance.transform.SetParent(parent);
            }

            if (prefabInstance.transform.GetSiblingIndex() != siblingIndex)
            {
                prefabInstance.transform.SetSiblingIndex(siblingIndex);
            }
        }

        public static void ResetPrefabInSceneInCurrentSceneStatic(GameObject targetPrefab)
        {
            if (targetPrefab == null) return;

            Scene currentScene = SceneManager.GetActiveScene();
            if (!currentScene.IsValid())
            {
                Debug.LogError("No active scene found!");
                return;
            }

            int resetCount = ResetPrefabInSceneInstancesInSceneStatic(currentScene, targetPrefab, true);
            Debug.Log($"Reset {resetCount} instances of '{targetPrefab.name}' in scene '{currentScene.name}'");

            if (resetCount > 0)
            {
                EditorSceneManager.MarkSceneDirty(currentScene);
            }
        }

        public static void ResetPrefabInSceneInAllScenesStatic(GameObject targetPrefab)
        {
            if (targetPrefab == null) return;

            List<string> scenePaths = new List<string>();
            string[] guids = AssetDatabase.FindAssets("t:Scene");

            foreach (string guid in guids)
            {
                string path = AssetDatabase.GUIDToAssetPath(guid);
                scenePaths.Add(path);
            }

            if (scenePaths.Count == 0) return;

            int totalResetCount = 0;
            int processedScenes = 0;

            // Save current scene
            EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo();

            try
            {
                for (int i = 0; i < scenePaths.Count; i++)
                {
                    string scenePath = scenePaths[i];

                    bool cancelled = EditorUtility.DisplayCancelableProgressBar("Resetting Prefabs",
                        $"Processing {Path.GetFileNameWithoutExtension(scenePath)}...",
                        (float)i / scenePaths.Count);

                    if (cancelled)
                    {
                        Debug.Log("Reset operation cancelled by user");
                        EditorUtility.DisplayDialog("Operation Cancelled",
                            $"Reset operation was cancelled. {totalResetCount} instances were reset before cancellation.", "OK");
                        return;
                    }

                    // Open scene
                    Scene scene = EditorSceneManager.OpenScene(scenePath, OpenSceneMode.Single);

                    if (scene.IsValid())
                    {
                        int resetCount = ResetPrefabInSceneInstancesInSceneStatic(scene, targetPrefab, true);
                        totalResetCount += resetCount;

                        if (resetCount > 0)
                        {
                            EditorSceneManager.SaveScene(scene);
                            processedScenes++;
                            Debug.Log($"Reset {resetCount} instances in '{scene.name}'");
                        }
                    }
                }
            }
            finally
            {
                EditorUtility.ClearProgressBar();
            }

            Debug.Log($"Reset complete! Total instances reset: {totalResetCount} in {processedScenes} scenes.");

            if (totalResetCount > 0)
            {
                EditorUtility.DisplayDialog("Reset Complete",
                    $"Successfully reset {totalResetCount} prefab instances in {processedScenes} scenes.",
                    "OK");
            }
            else
            {
                EditorUtility.DisplayDialog("Reset Complete",
                    $"No instances of '{targetPrefab.name}' were found in any scenes.",
                    "OK");
            }
        }

        private static int ResetPrefabInSceneInstancesInSceneStatic(Scene scene, GameObject targetPrefab, bool includeInactiveObjects)
        {
            int resetCount = 0;

            // Get all root GameObjects in the scene
            GameObject[] rootObjects = scene.GetRootGameObjects();

            foreach (GameObject rootObj in rootObjects)
            {
                // Get all GameObjects in hierarchy (including children)
                GameObject[] allObjects = rootObj.GetComponentsInChildren<Transform>(includeInactiveObjects)
                    .Select(t => t.gameObject)
                    .ToArray();

                foreach (GameObject obj in allObjects)
                {
                    if (PrefabUtility.IsPartOfPrefabInstance(obj))
                    {
                        // Get the root of the prefab instance
                        GameObject prefabRoot = PrefabUtility.GetOutermostPrefabInstanceRoot(obj);

                        if (prefabRoot != null)
                        {
                            // Check if this prefab instance is based on our target prefab
                            GameObject prefabAsset = PrefabUtility.GetCorrespondingObjectFromSource(prefabRoot);

                            if (prefabAsset == targetPrefab)
                            {
                                // Reset the prefab instance completely
                                ResetPrefabInSceneInstanceStatic(prefabRoot);
                                resetCount++;
                            }
                        }
                    }
                }
            }

            return resetCount;
        }

        private static int CountPrefabInstancesInScene(Scene scene, GameObject targetPrefab, bool includeInactiveObjects)
        {
            int instanceCount = 0;

            // Get all root GameObjects in the scene
            GameObject[] rootObjects = scene.GetRootGameObjects();

            foreach (GameObject rootObj in rootObjects)
            {
                // Get all GameObjects in hierarchy (including children)
                GameObject[] allObjects = rootObj.GetComponentsInChildren<Transform>(includeInactiveObjects)
                    .Select(t => t.gameObject)
                    .ToArray();

                foreach (GameObject obj in allObjects)
                {
                    if (PrefabUtility.IsPartOfPrefabInstance(obj))
                    {
                        // Get the root of the prefab instance
                        GameObject prefabRoot = PrefabUtility.GetOutermostPrefabInstanceRoot(obj);

                        if (prefabRoot != null)
                        {
                            // Check if this prefab instance is based on our target prefab
                            GameObject prefabAsset = PrefabUtility.GetCorrespondingObjectFromSource(prefabRoot);

                            if (prefabAsset == targetPrefab)
                            {
                                instanceCount++;
                            }
                        }
                    }
                }
            }

            return instanceCount;
        }

        // Helper method to reset all prefab instances in a scene
        private static int ResetAllPrefabsInScene(Scene scene)
        {
            int resetCount = 0;

            // Get all root GameObjects in the scene
            GameObject[] rootObjects = scene.GetRootGameObjects();

            foreach (GameObject rootObj in rootObjects)
            {
                // Get all GameObjects in hierarchy (including children)
                GameObject[] allObjects = rootObj.GetComponentsInChildren<Transform>(true)
                    .Select(t => t.gameObject)
                    .ToArray();

                foreach (GameObject obj in allObjects)
                {
                    if (PrefabUtility.IsPartOfPrefabInstance(obj))
                    {
                        // Get the root of the prefab instance
                        GameObject prefabRoot = PrefabUtility.GetOutermostPrefabInstanceRoot(obj);

                        if (prefabRoot != null)
                        {
                            // Reset the prefab instance completely
                            ResetPrefabInSceneInstanceStatic(prefabRoot);
                            resetCount++;
                        }
                    }
                }
            }

            return resetCount;
        }

        // Helper method to count all prefab types in a scene
        private static Dictionary<string, int> CountAllPrefabTypesInScene(Scene scene)
        {
            Dictionary<string, int> prefabCounts = new Dictionary<string, int>();

            // Get all root GameObjects in the scene
            GameObject[] rootObjects = scene.GetRootGameObjects();

            foreach (GameObject rootObj in rootObjects)
            {
                // Get all GameObjects in hierarchy (including children)
                GameObject[] allObjects = rootObj.GetComponentsInChildren<Transform>(true)
                    .Select(t => t.gameObject)
                    .ToArray();

                foreach (GameObject obj in allObjects)
                {
                    if (PrefabUtility.IsPartOfPrefabInstance(obj))
                    {
                        // Get the root of the prefab instance
                        GameObject prefabRoot = PrefabUtility.GetOutermostPrefabInstanceRoot(obj);

                        if (prefabRoot != null)
                        {
                            // Get the prefab asset to identify the prefab type
                            GameObject prefabAsset = PrefabUtility.GetCorrespondingObjectFromSource(prefabRoot);

                            if (prefabAsset != null)
                            {
                                string prefabName = prefabAsset.name;

                                if (prefabCounts.ContainsKey(prefabName))
                                {
                                    prefabCounts[prefabName]++;
                                }
                                else
                                {
                                    prefabCounts[prefabName] = 1;
                                }
                            }
                        }
                    }
                }
            }

            return prefabCounts;
        }

        private static int ResetPrefabInSceneInstancesSelectiveInSceneStatic(Scene scene, GameObject targetPrefab, RectTransformPrefabOption option, bool includeInactiveObjects)
        {
            int resetCount = 0;

            // Get all root GameObjects in the scene
            GameObject[] rootObjects = scene.GetRootGameObjects();

            foreach (GameObject rootObj in rootObjects)
            {
                // Get all GameObjects in hierarchy (including children)
                GameObject[] allObjects = rootObj.GetComponentsInChildren<Transform>(includeInactiveObjects)
                    .Select(t => t.gameObject)
                    .ToArray();

                foreach (GameObject obj in allObjects)
                {
                    if (PrefabUtility.IsPartOfPrefabInstance(obj))
                    {
                        // Get the root of the prefab instance
                        GameObject prefabRoot = PrefabUtility.GetOutermostPrefabInstanceRoot(obj);

                        if (prefabRoot != null)
                        {
                            // Check if this prefab instance is based on our target prefab
                            GameObject prefabAsset = PrefabUtility.GetCorrespondingObjectFromSource(prefabRoot);

                            if (prefabAsset == targetPrefab)
                            {
                                // Reset only the specific property
                                ResetTransformSelectiveStatic(prefabRoot, prefabAsset, option);
                                resetCount++;
                            }
                        }
                    }
                }
            }

            return resetCount;
        }

        private static int ResetPrefabInSceneInstancesSelectiveInSceneStatic(Scene scene, GameObject targetPrefab, TransformPrefabOption option, bool includeInactiveObjects)
        {
            int resetCount = 0;

            // Get all root GameObjects in the scene
            GameObject[] rootObjects = scene.GetRootGameObjects();

            foreach (GameObject rootObj in rootObjects)
            {
                // Get all GameObjects in hierarchy (including children)
                GameObject[] allObjects = rootObj.GetComponentsInChildren<Transform>(includeInactiveObjects)
                    .Select(t => t.gameObject)
                    .ToArray();

                foreach (GameObject obj in allObjects)
                {
                    if (PrefabUtility.IsPartOfPrefabInstance(obj))
                    {
                        // Get the root of the prefab instance
                        GameObject prefabRoot = PrefabUtility.GetOutermostPrefabInstanceRoot(obj);

                        if (prefabRoot != null)
                        {
                            // Check if this prefab instance is based on our target prefab
                            GameObject prefabAsset = PrefabUtility.GetCorrespondingObjectFromSource(prefabRoot);

                            if (prefabAsset == targetPrefab)
                            {
                                // Reset only the specific property
                                ResetTransformSelectiveStatic(prefabRoot, prefabAsset, option);
                                resetCount++;
                            }
                        }
                    }
                }
            }

            return resetCount;
        }

        private static void RevertAllPrefabOverridesStatic(GameObject prefabInstance)
        {
            // Store active states before reverting
            Dictionary<string, bool> activeStates = StoreActiveStatesStatic(prefabInstance);

            // Method 1: Revert entire prefab instance
            PrefabUtility.RevertPrefabInstance(prefabInstance, InteractionMode.AutomatedAction);

            // Method 2: Revert all object overrides in hierarchy
            Transform[] allTransforms = prefabInstance.GetComponentsInChildren<Transform>(true);

            foreach (Transform t in allTransforms)
            {
                if (PrefabUtility.IsPartOfPrefabInstance(t.gameObject))
                {
                    // Revert the GameObject itself
                    PrefabUtility.RevertObjectOverride(t.gameObject, InteractionMode.AutomatedAction);

                    // Revert all components on this GameObject
                    Component[] components = t.GetComponents<Component>();
                    foreach (Component comp in components)
                    {
                        if (comp != null)
                        {
                            PrefabUtility.RevertObjectOverride(comp, InteractionMode.AutomatedAction);
                        }
                    }
                }
            }

            // Restore active states after reverting
            RestoreActiveStatesStatic(prefabInstance, activeStates);

            // Method 3: Revert individual property overrides
            if (PrefabUtility.HasPrefabInstanceAnyOverrides(prefabInstance, false))
            {
                var propertyModifications = PrefabUtility.GetPropertyModifications(prefabInstance);
                if (propertyModifications != null)
                {
                    foreach (var modification in propertyModifications)
                    {
                        if (modification.target != null)
                        {
                            try
                            {
                                SerializedObject serializedObject = new SerializedObject(modification.target);
                                SerializedProperty property = serializedObject.FindProperty(modification.propertyPath);

                                if (property != null)
                                {
                                    PrefabUtility.RevertPropertyOverride(property, InteractionMode.AutomatedAction);
                                }
                            }
                            catch (System.Exception e)
                            {
                                Debug.LogWarning($"Could not revert property {modification.propertyPath}: {e.Message}");
                            }
                        }
                    }
                }
            }
        }

        private static void ResetAllComponentPropertiesStatic(GameObject instance, GameObject prefabAsset)
        {
            if (instance == null || prefabAsset == null) return;

            // Get all components from both instance and prefab
            Component[] instanceComponents = instance.GetComponentsInChildren<Component>(true);
            Component[] prefabComponents = prefabAsset.GetComponentsInChildren<Component>(true);

            // Create a mapping between instance and prefab components
            Dictionary<string, Component> prefabComponentMap = new Dictionary<string, Component>();

            foreach (Component prefabComp in prefabComponents)
            {
                if (prefabComp != null)
                {
                    string path = GetComponentPathStatic(prefabComp, prefabAsset.transform);
                    if (!prefabComponentMap.ContainsKey(path))
                    {
                        prefabComponentMap[path] = prefabComp;
                    }
                }
            }

            // Reset each component using SerializedObject
            foreach (Component instanceComp in instanceComponents)
            {
                if (instanceComp != null)
                {
                    string path = GetComponentPathStatic(instanceComp, instance.transform);

                    if (prefabComponentMap.TryGetValue(path, out Component prefabComp) && prefabComp != null)
                    {
                        try
                        {
                            // Use SerializedObject to copy all properties
                            SerializedObject instanceSO = new SerializedObject(instanceComp);
                            SerializedObject prefabSO = new SerializedObject(prefabComp);

                            // Copy all serialized properties
                            SerializedProperty iterator = prefabSO.GetIterator();

                            while (iterator.NextVisible(true))
                            {
                                if (iterator.propertyPath != "m_Script") // Don't copy script reference
                                {
                                    SerializedProperty instanceProperty = instanceSO.FindProperty(iterator.propertyPath);
                                    if (instanceProperty != null && instanceProperty.propertyType == iterator.propertyType)
                                    {
                                        // Copy property value based on type
                                        CopyPropertyValueStatic(instanceProperty, iterator);
                                    }
                                }
                            }

                            instanceSO.ApplyModifiedProperties();
                        }
                        catch (System.Exception e)
                        {
                            Debug.LogWarning($"Could not reset component {instanceComp.GetType().Name} on {instanceComp.gameObject.name}: {e.Message}");
                        }
                    }
                }
            }
        }

        private static void ResetTransformToOriginalStatic(GameObject instance, GameObject prefabAsset)
        {
            if (instance == null || prefabAsset == null) return;

            // Reset Transform/RectTransform properties to match the prefab
            Transform instanceTransform = instance.transform;
            Transform prefabTransform = prefabAsset.transform;

            // For RectTransform (UI elements)
            if (instanceTransform is RectTransform instanceRect && prefabTransform is RectTransform prefabRect)
            {
                instanceRect.localPosition = prefabRect.localPosition;
                instanceRect.localRotation = prefabRect.localRotation;
                instanceRect.localScale = prefabRect.localScale;
                instanceRect.anchorMin = prefabRect.anchorMin;
                instanceRect.anchorMax = prefabRect.anchorMax;
                instanceRect.anchoredPosition = prefabRect.anchoredPosition;
                instanceRect.sizeDelta = prefabRect.sizeDelta;
                instanceRect.pivot = prefabRect.pivot;
            }
            // For regular Transform
            else
            {
                instanceTransform.localPosition = prefabTransform.localPosition;
                instanceTransform.localRotation = prefabTransform.localRotation;
                instanceTransform.localScale = prefabTransform.localScale;
            }

            // Recursively reset child transforms as well
            for (int i = 0; i < instanceTransform.childCount && i < prefabTransform.childCount; i++)
            {
                Transform childInstance = instanceTransform.GetChild(i);
                Transform childPrefab = prefabTransform.GetChild(i);

                if (childInstance.name == childPrefab.name)
                {
                    ResetTransformToOriginalStatic(childInstance.gameObject, childPrefab.gameObject);
                }
            }
        }

        private static void ResetTransformSelectiveStatic(GameObject instance, GameObject prefabAsset, RectTransformPrefabOption option)
        {
            if (instance == null || prefabAsset == null) return;

            // Reset specific Transform/RectTransform property based on option
            Transform instanceTransform = instance.transform;
            Transform prefabTransform = prefabAsset.transform;

            // For RectTransform (UI elements)
            if (instanceTransform is RectTransform instanceRect && prefabTransform is RectTransform prefabRect)
            {
                switch (option)
                {
                    case RectTransformPrefabOption.Position:
                        instanceRect.localPosition = prefabRect.localPosition;
                        instanceRect.anchoredPosition = prefabRect.anchoredPosition;
                        break;
                    case RectTransformPrefabOption.Scale:
                        instanceRect.localScale = prefabRect.localScale;
                        break;
                    case RectTransformPrefabOption.Rotation:
                        instanceRect.localRotation = prefabRect.localRotation;
                        break;
                    case RectTransformPrefabOption.SizeDelta:
                        instanceRect.sizeDelta = prefabRect.sizeDelta;
                        break;
                }
            }
            // For regular Transform
            else
            {
                switch (option)
                {
                    case RectTransformPrefabOption.Position:
                        instanceTransform.localPosition = prefabTransform.localPosition;
                        break;
                    case RectTransformPrefabOption.Scale:
                        instanceTransform.localScale = prefabTransform.localScale;
                        break;
                    case RectTransformPrefabOption.Rotation:
                        instanceTransform.localRotation = prefabTransform.localRotation;
                        break;
                    case RectTransformPrefabOption.SizeDelta:
                        // SizeDelta is not applicable for regular Transform
                        Debug.LogWarning("SizeDelta option is only applicable for RectTransform (UI elements)");
                        break;
                }
            }

            // Recursively reset specific property for child transforms as well
            Transform[] allChildInstances = instanceTransform.GetComponentsInChildren<Transform>(true);
            foreach (Transform childInstance in allChildInstances)
            {
                if (childInstance == instanceTransform) continue; // Skip self

                // Get the corresponding prefab object for this child instance
                GameObject childPrefabObject = PrefabUtility.GetCorrespondingObjectFromSource(childInstance.gameObject);
                if (childPrefabObject != null)
                {
                    ResetTransformSelectiveStatic(childInstance.gameObject, childPrefabObject, option);
                }
            }
        }

        private static void ResetTransformSelectiveStatic(GameObject instance, GameObject prefabAsset, TransformPrefabOption option)
        {
            if (instance == null || prefabAsset == null) return;

            // Reset specific Transform property based on option
            Transform instanceTransform = instance.transform;
            Transform prefabTransform = prefabAsset.transform;

            switch (option)
            {
                case TransformPrefabOption.Position:
                    instanceTransform.localPosition = prefabTransform.localPosition;
                    // Also handle anchoredPosition for RectTransform
                    if (instanceTransform is RectTransform instanceRect && prefabTransform is RectTransform prefabRect)
                    {
                        instanceRect.anchoredPosition = prefabRect.anchoredPosition;
                    }
                    break;
                case TransformPrefabOption.Scale:
                    instanceTransform.localScale = prefabTransform.localScale;
                    break;
                case TransformPrefabOption.Rotation:
                    instanceTransform.localRotation = prefabTransform.localRotation;
                    break;
            }

            // Recursively reset specific property for child transforms as well
            Transform[] allChildInstances = instanceTransform.GetComponentsInChildren<Transform>(true);
            foreach (Transform childInstance in allChildInstances)
            {
                if (childInstance == instanceTransform) continue; // Skip self

                // Get the corresponding prefab object for this child instance
                GameObject childPrefabObject = PrefabUtility.GetCorrespondingObjectFromSource(childInstance.gameObject);
                if (childPrefabObject != null)
                {
                    ResetTransformSelectiveStatic(childInstance.gameObject, childPrefabObject, option);
                }
            }
        }

        private static string GetComponentPathStatic(Component component, Transform root = null)
        {
            if (component == null) return "";

            string componentType = component.GetType().Name;

            // Use provided root, or fall back to component's root if none provided
            Transform actualRoot = root ?? component.transform.root;

            // Generate the path using the improved GameObject path method
            string gameObjectPath = GetGameObjectPathStatic(component.gameObject, actualRoot);

            return $"{gameObjectPath}/{componentType}";
        }

        private static void CopyPropertyValueStatic(SerializedProperty target, SerializedProperty source)
        {
            if (target == null || source == null) return;

            switch (source.propertyType)
            {
                case SerializedPropertyType.Integer:
                    target.intValue = source.intValue;
                    break;
                case SerializedPropertyType.Boolean:
                    target.boolValue = source.boolValue;
                    break;
                case SerializedPropertyType.Float:
                    target.floatValue = source.floatValue;
                    break;
                case SerializedPropertyType.String:
                    target.stringValue = source.stringValue;
                    break;
                case SerializedPropertyType.Color:
                    target.colorValue = source.colorValue;
                    break;
                case SerializedPropertyType.ObjectReference:
                    target.objectReferenceValue = source.objectReferenceValue;
                    break;
                case SerializedPropertyType.LayerMask:
                    target.intValue = source.intValue;
                    break;
                case SerializedPropertyType.Enum:
                    target.enumValueIndex = source.enumValueIndex;
                    break;
                case SerializedPropertyType.Vector2:
                    target.vector2Value = source.vector2Value;
                    break;
                case SerializedPropertyType.Vector3:
                    target.vector3Value = source.vector3Value;
                    break;
                case SerializedPropertyType.Vector4:
                    target.vector4Value = source.vector4Value;
                    break;
                case SerializedPropertyType.Rect:
                    target.rectValue = source.rectValue;
                    break;
                case SerializedPropertyType.ArraySize:
                    target.intValue = source.intValue;
                    break;
                case SerializedPropertyType.Character:
                    target.intValue = source.intValue;
                    break;
                case SerializedPropertyType.AnimationCurve:
                    target.animationCurveValue = source.animationCurveValue;
                    break;
                case SerializedPropertyType.Bounds:
                    target.boundsValue = source.boundsValue;
                    break;
                case SerializedPropertyType.Quaternion:
                    target.quaternionValue = source.quaternionValue;
                    break;
                case SerializedPropertyType.ExposedReference:
                    target.exposedReferenceValue = source.exposedReferenceValue;
                    break;
                case SerializedPropertyType.FixedBufferSize:
                    target.intValue = source.intValue;
                    break;
                case SerializedPropertyType.Vector2Int:
                    target.vector2IntValue = source.vector2IntValue;
                    break;
                case SerializedPropertyType.Vector3Int:
                    target.vector3IntValue = source.vector3IntValue;
                    break;
                case SerializedPropertyType.RectInt:
                    target.rectIntValue = source.rectIntValue;
                    break;
                case SerializedPropertyType.BoundsInt:
                    target.boundsIntValue = source.boundsIntValue;
                    break;
                case SerializedPropertyType.Generic:
                    // For generic types (like arrays, custom classes), copy child properties
                    if (source.isArray && target.isArray)
                    {
                        target.arraySize = source.arraySize;
                        for (int i = 0; i < source.arraySize; i++)
                        {
                            SerializedProperty sourceElement = source.GetArrayElementAtIndex(i);
                            SerializedProperty targetElement = target.GetArrayElementAtIndex(i);
                            CopyPropertyValueStatic(targetElement, sourceElement);
                        }
                    }
                    else
                    {
                        // For custom classes/structs, copy all child properties
                        SerializedProperty sourceChild = source.Copy();
                        SerializedProperty targetChild = target.Copy();

                        if (sourceChild.NextVisible(true))
                        {
                            do
                            {
                                SerializedProperty targetChildProp = targetChild.FindPropertyRelative(sourceChild.name);
                                if (targetChildProp != null)
                                {
                                    CopyPropertyValueStatic(targetChildProp, sourceChild);
                                }
                            } while (sourceChild.NextVisible(false));
                        }
                    }
                    break;
            }
        }

        // Helper methods to preserve active states during reset
        private static Dictionary<string, bool> StoreActiveStatesStatic(GameObject prefabInstance)
        {
            Dictionary<string, bool> activeStates = new Dictionary<string, bool>();

            // Store root object state (use activeSelf to get the actual state of this object, not hierarchy)
            string rootPath = prefabInstance.name;
            activeStates[rootPath] = prefabInstance.activeSelf;

            // Store all children states
            Transform[] allTransforms = prefabInstance.GetComponentsInChildren<Transform>(true);
            foreach (Transform t in allTransforms)
            {
                if (t.gameObject != prefabInstance) // Skip root as it's already stored
                {
                    string path = GetGameObjectPathStatic(t.gameObject, prefabInstance.transform);
                    activeStates[path] = t.gameObject.activeSelf; // Use activeSelf, not activeInHierarchy
                }
            }

            return activeStates;
        }

        private static void RestoreActiveStatesStatic(GameObject prefabInstance, Dictionary<string, bool> activeStates)
        {
            // Restore root object state
            string rootPath = prefabInstance.name;
            if (activeStates.ContainsKey(rootPath))
            {
                prefabInstance.SetActive(activeStates[rootPath]);
            }

            // Restore all children states
            Transform[] allTransforms = prefabInstance.GetComponentsInChildren<Transform>(true);
            foreach (Transform t in allTransforms)
            {
                if (t.gameObject != prefabInstance) // Skip root as it's already restored
                {
                    string path = GetGameObjectPathStatic(t.gameObject, prefabInstance.transform);
                    if (activeStates.ContainsKey(path))
                    {
                        t.gameObject.SetActive(activeStates[path]);
                    }
                }
            }
        }

        private static string GetGameObjectPathStatic(GameObject obj, Transform root)
        {
            if (obj.transform == root)
                return root.name;

            List<string> path = new List<string>();
            Transform current = obj.transform;

            while (current != null && current != root)
            {
                // Check if there are siblings with the same name
                string nameWithIndex = current.name;
                if (current.parent != null)
                {
                    int siblingsWithSameName = 0;
                    for (int i = 0; i < current.parent.childCount; i++)
                    {
                        if (current.parent.GetChild(i).name == current.name)
                        {
                            siblingsWithSameName++;
                        }
                    }

                    // If there are multiple siblings with the same name, add index for uniqueness
                    if (siblingsWithSameName > 1)
                    {
                        nameWithIndex = $"{current.name}[{current.GetSiblingIndex()}]";
                    }
                }

                path.Insert(0, nameWithIndex);
                current = current.parent;
            }

            if (current == root)
            {
                path.Insert(0, root.name);
                return string.Join("/", path.ToArray());
            }

            return obj.name; // Fallback
        }

        // Static methods for "Revert Everything Except Transform" functionality
        public static void RevertAllExceptTransformStatic(GameObject prefabInstance)
        {
            if (prefabInstance == null) return;

            GameObject prefabAsset = PrefabUtility.GetCorrespondingObjectFromSource(prefabInstance);
            if (prefabAsset == null) return;

            // Store the parent and sibling index to maintain hierarchy position
            Transform parent = prefabInstance.transform.parent;
            int siblingIndex = prefabInstance.transform.GetSiblingIndex();

            try
            {
                // Create a temporary window instance to access the non-static method
                ResetPrefabInScenesInScenesWindow tempWindow = CreateInstance<ResetPrefabInScenesInScenesWindow>();
                tempWindow.RevertAllPropertiesExceptTransform(prefabInstance, prefabAsset);
            }
            catch (System.Exception e)
            {
                Debug.LogError($"Error reverting properties except transform for {prefabInstance.name}: {e.Message}");
            }

            // Restore hierarchy position if it was changed
            if (parent != null && prefabInstance.transform.parent != parent)
            {
                prefabInstance.transform.SetParent(parent);
            }

            if (prefabInstance.transform.GetSiblingIndex() != siblingIndex)
            {
                prefabInstance.transform.SetSiblingIndex(siblingIndex);
            }

            EditorSceneManager.MarkSceneDirty(SceneManager.GetActiveScene());
        }

        public static void RevertAllExceptTransformInCurrentSceneStatic(GameObject targetPrefab)
        {
            if (targetPrefab == null)
            {
                Debug.LogError("Target prefab is null!");
                return;
            }

            Scene currentScene = SceneManager.GetActiveScene();
            if (!currentScene.IsValid())
            {
                EditorUtility.DisplayDialog("Error", "No active scene found!", "OK");
                return;
            }

            int resetCount = RevertAllExceptTransformInSceneStatic(currentScene, targetPrefab, true);
            Debug.Log($"Reverted all properties except Transform for {resetCount} instances of '{targetPrefab.name}' in scene '{currentScene.name}'");

            if (resetCount > 0)
            {
                EditorSceneManager.MarkSceneDirty(currentScene);
                EditorUtility.DisplayDialog("Revert Complete",
                    $"Successfully reverted all properties except Transform for {resetCount} instances of '{targetPrefab.name}'", "OK");
            }
            else
            {
                EditorUtility.DisplayDialog("Revert Complete",
                    $"No instances of '{targetPrefab.name}' found in current scene", "OK");
            }
        }

        public static void RevertAllExceptTransformInAllScenesStatic(GameObject targetPrefab)
        {
            if (targetPrefab == null)
            {
                Debug.LogError("Target prefab is null!");
                return;
            }

            List<string> scenePaths = new List<string>();
            string[] guids = AssetDatabase.FindAssets("t:Scene");

            foreach (string guid in guids)
            {
                string path = AssetDatabase.GUIDToAssetPath(guid);
                if (!string.IsNullOrEmpty(path))
                {
                    scenePaths.Add(path);
                }
            }

            if (scenePaths.Count == 0)
            {
                EditorUtility.DisplayDialog("Error", "No scenes found in project!", "OK");
                return;
            }

            int totalResetCount = 0;
            int processedScenes = 0;

            // Save current scene
            Scene originalScene = SceneManager.GetActiveScene();
            EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo();

            try
            {
                for (int i = 0; i < scenePaths.Count; i++)
                {
                    string scenePath = scenePaths[i];

                    bool cancelled = EditorUtility.DisplayCancelableProgressBar("Reverting All Except Transform",
                        $"Processing {Path.GetFileNameWithoutExtension(scenePath)}...",
                        (float)i / scenePaths.Count);

                    if (cancelled)
                    {
                        Debug.Log("Revert operation cancelled by user");
                        EditorUtility.DisplayDialog("Operation Cancelled",
                            $"Revert operation was cancelled. {totalResetCount} instances were reverted before cancellation.", "OK");
                        return;
                    }

                    try
                    {
                        Scene scene = EditorSceneManager.OpenScene(scenePath, OpenSceneMode.Single);
                        if (scene.IsValid())
                        {
                            int resetCount = RevertAllExceptTransformInSceneStatic(scene, targetPrefab, true);
                            if (resetCount > 0)
                            {
                                totalResetCount += resetCount;
                                processedScenes++;
                                EditorSceneManager.SaveScene(scene);
                                Debug.Log($"Reverted all properties except Transform for {resetCount} instances in scene: {scene.name}");
                            }
                        }
                    }
                    catch (System.Exception e)
                    {
                        Debug.LogError($"Error processing scene {scenePath}: {e.Message}");
                    }
                }
            }
            finally
            {
                EditorUtility.ClearProgressBar();
                if (originalScene.IsValid())
                {
                    EditorSceneManager.OpenScene(originalScene.path, OpenSceneMode.Single);
                }
            }

            Debug.Log($"Revert complete! Total instances reverted: {totalResetCount} in {processedScenes} scenes.");

            if (totalResetCount > 0)
            {
                EditorUtility.DisplayDialog("Revert Complete",
                    $"Successfully reverted all properties except Transform for {totalResetCount} prefab instances in {processedScenes} scenes.",
                    "OK");
            }
            else
            {
                EditorUtility.DisplayDialog("Revert Complete",
                    $"No instances of '{targetPrefab.name}' were found in any scenes.",
                    "OK");
            }
        }

        public static void RevertAllExceptTransformInBuildSettingsScenesStatic(GameObject targetPrefab)
        {
            if (targetPrefab == null)
            {
                Debug.LogError("Target prefab is null!");
                return;
            }

            List<string> scenePaths = GetBuildSettingsScenePaths();

            if (scenePaths.Count == 0)
            {
                EditorUtility.DisplayDialog("Error", "No scenes found in Build Settings!", "OK");
                return;
            }

            int totalResetCount = 0;
            int processedScenes = 0;

            // Save current scene
            Scene originalScene = SceneManager.GetActiveScene();
            EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo();

            try
            {
                for (int i = 0; i < scenePaths.Count; i++)
                {
                    string scenePath = scenePaths[i];

                    bool cancelled = EditorUtility.DisplayCancelableProgressBar("Reverting All Except Transform in Build Settings Scenes",
                        $"Processing {Path.GetFileNameWithoutExtension(scenePath)}...",
                        (float)i / scenePaths.Count);

                    if (cancelled)
                    {
                        Debug.Log("Revert operation cancelled by user");
                        EditorUtility.DisplayDialog("Operation Cancelled",
                            $"Revert operation was cancelled. {totalResetCount} instances were reverted before cancellation.", "OK");
                        return;
                    }

                    try
                    {
                        Scene scene = EditorSceneManager.OpenScene(scenePath, OpenSceneMode.Single);
                        if (scene.IsValid())
                        {
                            int resetCount = RevertAllExceptTransformInSceneStatic(scene, targetPrefab, true);
                            if (resetCount > 0)
                            {
                                totalResetCount += resetCount;
                                processedScenes++;
                                EditorSceneManager.SaveScene(scene);
                                Debug.Log($"Reverted all properties except Transform for {resetCount} instances in scene: {scene.name} (Build Settings)");
                            }
                        }
                    }
                    catch (System.Exception e)
                    {
                        Debug.LogError($"Error processing scene {scenePath}: {e.Message}");
                    }
                }
            }
            finally
            {
                EditorUtility.ClearProgressBar();
                if (originalScene.IsValid())
                {
                    EditorSceneManager.OpenScene(originalScene.path, OpenSceneMode.Single);
                }
            }

            Debug.Log($"Revert complete! Total instances reverted: {totalResetCount} in {processedScenes} Build Settings scenes.");

            if (totalResetCount > 0)
            {
                EditorUtility.DisplayDialog("Revert Complete",
                    $"Successfully reverted all properties except Transform for {totalResetCount} prefab instances in {processedScenes} Build Settings scenes.",
                    "OK");
            }
            else
            {
                EditorUtility.DisplayDialog("Revert Complete",
                    $"No instances of '{targetPrefab.name}' were found in any Build Settings scenes.",
                    "OK");
            }
        }

        private static int RevertAllExceptTransformInSceneStatic(Scene scene, GameObject targetPrefab, bool includeInactiveObjects)
        {
            int resetCount = 0;

            // Get all root GameObjects in the scene
            GameObject[] rootObjects = scene.GetRootGameObjects();

            foreach (GameObject rootObj in rootObjects)
            {
                // Get all GameObjects in hierarchy (including children)
                GameObject[] allObjects = rootObj.GetComponentsInChildren<Transform>(includeInactiveObjects)
                    .Select(t => t.gameObject)
                    .ToArray();

                foreach (GameObject obj in allObjects)
                {
                    if (PrefabUtility.IsPartOfPrefabInstance(obj))
                    {
                        // Get the root of the prefab instance
                        GameObject prefabRoot = PrefabUtility.GetOutermostPrefabInstanceRoot(obj);

                        if (prefabRoot != null)
                        {
                            // Check if this prefab instance is based on our target prefab
                            GameObject prefabAsset = PrefabUtility.GetCorrespondingObjectFromSource(prefabRoot);

                            if (prefabAsset == targetPrefab)
                            {
                                // Revert all properties except Transform
                                RevertAllExceptTransformStatic(prefabRoot);
                                resetCount++;
                            }
                        }
                    }
                }
            }

            return resetCount;
        }
    }
}
#endif
