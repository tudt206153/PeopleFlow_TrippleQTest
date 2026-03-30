#if UNITY_EDITOR
using System.Collections.Generic;
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEngine;

namespace Bonbongame.EditorConfig
{
    public enum RectTransformPrefabOptionForPrefab
    {
        Position,
        Scale,
        Rotation,
        SizeDelta
    }
    public enum TransformPrefabOptionForPrefab
    {
        Position,
        Scale,
        Rotation
    }
    public class ResetPrefabInPrefabWindow : EditorWindow
    {
        private GameObject targetPrefab;
        private Vector2 scrollPosition;
        private bool includeNestedPrefabs = true;
        private bool showFoundPrefabs = false;
        private List<GameObject> foundPrefabAssets = new List<GameObject>();
        private bool useSelectiveRevert = false;
        private bool useRectTransform = true;
        private bool revertEverythingExceptTransform = false;
        private RectTransformPrefabOptionForPrefab selectedRectOption = RectTransformPrefabOptionForPrefab.Position;
        private TransformPrefabOptionForPrefab selectedTransformOption = TransformPrefabOptionForPrefab.Position;

        [MenuItem("BonBonGame/Reset Prefab In All Prefabs", false, 10)]
        public static void ShowWindow()
        {
            ResetPrefabInPrefabWindow window = GetWindow<ResetPrefabInPrefabWindow>("Reset Prefab In All Prefabs");
            window.Show();
        }

        // Context menu for Project window (prefab assets)
        [MenuItem("Assets/BonBonGame/ResetPrefabInPrefab/Revert All Properties in All Prefabs", false, 30)]
        public static void RevertAllPropertiesInAllPrefabsContext()
        {
            GameObject prefabAsset = Selection.activeGameObject;
            if (prefabAsset != null && PrefabUtility.IsPartOfPrefabAsset(prefabAsset))
            {
                if (EditorUtility.DisplayDialog("Revert All Properties in All Prefabs",
                    $"Revert ALL properties of '{prefabAsset.name}' instances in ALL prefab assets that contain this prefab? This cannot be undone.",
                    "Revert All", "Cancel"))
                {
                    RevertPrefabInAllPrefabsStatic(prefabAsset);
                }
            }
        }

        [MenuItem("Assets/BonBonGame/ResetPrefabInPrefab/Revert All Properties in All Prefabs", true)]
        public static bool ValidateRevertAllPropertiesInAllPrefabsContext()
        {
            GameObject prefabAsset = Selection.activeGameObject;
            return prefabAsset != null && PrefabUtility.IsPartOfPrefabAsset(prefabAsset);
        }

        // Revert everything except Transform context menu
        [MenuItem("Assets/BonBonGame/ResetPrefabInPrefab/Revert All Except Transform Properties", false, 29)]
        public static void RevertAllExceptTransformInAllPrefabsContext()
        {
            GameObject prefabAsset = Selection.activeGameObject;
            if (prefabAsset != null && PrefabUtility.IsPartOfPrefabAsset(prefabAsset))
            {
                if (EditorUtility.DisplayDialog("Revert All Except Transform",
                    $"Revert ALL properties EXCEPT Transform/RectTransform of '{prefabAsset.name}' instances in ALL prefab assets? Position, rotation, scale, and size will be preserved. This cannot be undone.",
                    "Revert All Except Transform", "Cancel"))
                {
                    RevertAllExceptTransformInAllPrefabsStatic(prefabAsset);
                }
            }
        }

        [MenuItem("Assets/BonBonGame/ResetPrefabInPrefab/Revert All Except Transform Properties", true)]
        public static bool ValidateRevertAllExceptTransformInAllPrefabsContext()
        {
            GameObject prefabAsset = Selection.activeGameObject;
            return prefabAsset != null && PrefabUtility.IsPartOfPrefabAsset(prefabAsset);
        }

        // Selective revert context menu items for RectTransform
        [MenuItem("Assets/BonBonGame/ResetPrefabInPrefab/Selective Revert/RectTransform/Position Only", false, 31)]
        public static void RevertPositionOnlyInAllPrefabsContext()
        {
            GameObject prefabAsset = Selection.activeGameObject;
            if (prefabAsset != null && PrefabUtility.IsPartOfPrefabAsset(prefabAsset))
            {
                if (EditorUtility.DisplayDialog("Revert Position Only",
                    $"Revert only POSITION of '{prefabAsset.name}' instances in ALL prefab assets? This cannot be undone.",
                    "Revert Position", "Cancel"))
                {
                    RevertSelectivePropertyInAllPrefabsStatic(prefabAsset, RectTransformPrefabOptionForPrefab.Position, true);
                }
            }
        }

        [MenuItem("Assets/BonBonGame/ResetPrefabInPrefab/Selective Revert/RectTransform/Scale Only", false, 32)]
        public static void RevertScaleOnlyInAllPrefabsContext()
        {
            GameObject prefabAsset = Selection.activeGameObject;
            if (prefabAsset != null && PrefabUtility.IsPartOfPrefabAsset(prefabAsset))
            {
                if (EditorUtility.DisplayDialog("Revert Scale Only",
                    $"Revert only SCALE of '{prefabAsset.name}' instances in ALL prefab assets? This cannot be undone.",
                    "Revert Scale", "Cancel"))
                {
                    RevertSelectivePropertyInAllPrefabsStatic(prefabAsset, RectTransformPrefabOptionForPrefab.Scale, true);
                }
            }
        }

        [MenuItem("Assets/BonBonGame/ResetPrefabInPrefab/Selective Revert/RectTransform/Rotation Only", false, 33)]
        public static void RevertRotationOnlyInAllPrefabsContext()
        {
            GameObject prefabAsset = Selection.activeGameObject;
            if (prefabAsset != null && PrefabUtility.IsPartOfPrefabAsset(prefabAsset))
            {
                if (EditorUtility.DisplayDialog("Revert Rotation Only",
                    $"Revert only ROTATION of '{prefabAsset.name}' instances in ALL prefab assets? This cannot be undone.",
                    "Revert Rotation", "Cancel"))
                {
                    RevertSelectivePropertyInAllPrefabsStatic(prefabAsset, RectTransformPrefabOptionForPrefab.Rotation, true);
                }
            }
        }

        [MenuItem("Assets/BonBonGame/ResetPrefabInPrefab/Selective Revert/RectTransform/SizeDelta Only", false, 34)]
        public static void RevertSizeDeltaOnlyInAllPrefabsContext()
        {
            GameObject prefabAsset = Selection.activeGameObject;
            if (prefabAsset != null && PrefabUtility.IsPartOfPrefabAsset(prefabAsset))
            {
                if (EditorUtility.DisplayDialog("Revert SizeDelta Only",
                    $"Revert only SIZE DELTA of '{prefabAsset.name}' instances in ALL prefab assets? This cannot be undone.",
                    "Revert SizeDelta", "Cancel"))
                {
                    RevertSelectivePropertyInAllPrefabsStatic(prefabAsset, RectTransformPrefabOptionForPrefab.SizeDelta, true);
                }
            }
        }

        // Selective revert context menu items for Transform
        [MenuItem("Assets/BonBonGame/ResetPrefabInPrefab/Selective Revert/Transform/Position Only", false, 35)]
        public static void RevertTransformPositionOnlyInAllPrefabsContext()
        {
            GameObject prefabAsset = Selection.activeGameObject;
            if (prefabAsset != null && PrefabUtility.IsPartOfPrefabAsset(prefabAsset))
            {
                if (EditorUtility.DisplayDialog("Revert Transform Position Only",
                    $"Revert only TRANSFORM POSITION of '{prefabAsset.name}' instances in ALL prefab assets? This cannot be undone.",
                    "Revert Position", "Cancel"))
                {
                    RevertSelectivePropertyInAllPrefabsStatic(prefabAsset, TransformPrefabOptionForPrefab.Position, false);
                }
            }
        }

        [MenuItem("Assets/BonBonGame/ResetPrefabInPrefab/Selective Revert/Transform/Scale Only", false, 36)]
        public static void RevertTransformScaleOnlyInAllPrefabsContext()
        {
            GameObject prefabAsset = Selection.activeGameObject;
            if (prefabAsset != null && PrefabUtility.IsPartOfPrefabAsset(prefabAsset))
            {
                if (EditorUtility.DisplayDialog("Revert Transform Scale Only",
                    $"Revert only TRANSFORM SCALE of '{prefabAsset.name}' instances in ALL prefab assets? This cannot be undone.",
                    "Revert Scale", "Cancel"))
                {
                    RevertSelectivePropertyInAllPrefabsStatic(prefabAsset, TransformPrefabOptionForPrefab.Scale, false);
                }
            }
        }

        [MenuItem("Assets/BonBonGame/ResetPrefabInPrefab/Selective Revert/Transform/Rotation Only", false, 37)]
        public static void RevertTransformRotationOnlyInAllPrefabsContext()
        {
            GameObject prefabAsset = Selection.activeGameObject;
            if (prefabAsset != null && PrefabUtility.IsPartOfPrefabAsset(prefabAsset))
            {
                if (EditorUtility.DisplayDialog("Revert Transform Rotation Only",
                    $"Revert only TRANSFORM ROTATION of '{prefabAsset.name}' instances in ALL prefab assets? This cannot be undone.",
                    "Revert Rotation", "Cancel"))
                {
                    RevertSelectivePropertyInAllPrefabsStatic(prefabAsset, TransformPrefabOptionForPrefab.Rotation, false);
                }
            }
        }

        // Validation for selective revert context menu
        [MenuItem("Assets/BonBonGame/ResetPrefabInPrefab/Selective Revert/RectTransform/Position Only", true)]
        [MenuItem("Assets/BonBonGame/ResetPrefabInPrefab/Selective Revert/RectTransform/Scale Only", true)]
        [MenuItem("Assets/BonBonGame/ResetPrefabInPrefab/Selective Revert/RectTransform/Rotation Only", true)]
        [MenuItem("Assets/BonBonGame/ResetPrefabInPrefab/Selective Revert/RectTransform/SizeDelta Only", true)]
        [MenuItem("Assets/BonBonGame/ResetPrefabInPrefab/Selective Revert/Transform/Position Only", true)]
        [MenuItem("Assets/BonBonGame/ResetPrefabInPrefab/Selective Revert/Transform/Scale Only", true)]
        [MenuItem("Assets/BonBonGame/ResetPrefabInPrefab/Selective Revert/Transform/Rotation Only", true)]
        public static bool ValidateSelectiveRevertContext()
        {
            GameObject prefabAsset = Selection.activeGameObject;
            return prefabAsset != null && PrefabUtility.IsPartOfPrefabAsset(prefabAsset);
        }

        public static void RevertPrefabInAllPrefabsStatic(GameObject targetPrefab)
        {
            if (targetPrefab == null)
            {
                Debug.LogError("Target prefab is null!");
                return;
            }

            List<GameObject> foundPrefabs = FindPrefabsContainingTarget(targetPrefab, true);
            int totalRevertCount = 0;

            foreach (GameObject prefabAsset in foundPrefabs)
            {
                int revertCount = RevertPrefabInstancesInPrefabAsset(targetPrefab, prefabAsset);
                totalRevertCount += revertCount;
            }

            if (totalRevertCount > 0)
            {
                AssetDatabase.SaveAssets();
                Debug.Log($"Successfully reverted {totalRevertCount} instances of '{targetPrefab.name}' across {foundPrefabs.Count} prefab assets.");
            }
            else
            {
                Debug.Log($"No instances of '{targetPrefab.name}' found in any prefab assets.");
            }
        }

        // Overloaded methods for selective property revert
        public static void RevertSelectivePropertyInAllPrefabsStatic(GameObject targetPrefab, RectTransformPrefabOptionForPrefab option, bool useRectTransform)
        {
            if (targetPrefab == null)
            {
                Debug.LogError("Target prefab is null!");
                return;
            }

            List<GameObject> foundPrefabs = FindPrefabsContainingTarget(targetPrefab, true);
            int totalRevertCount = 0;

            foreach (GameObject prefabAsset in foundPrefabs)
            {
                int revertCount = RevertSelectivePrefabInstancesInPrefabAsset(targetPrefab, prefabAsset, option, useRectTransform);
                totalRevertCount += revertCount;
            }

            if (totalRevertCount > 0)
            {
                AssetDatabase.SaveAssets();
                Debug.Log($"Successfully reverted {option} property in {totalRevertCount} instances of '{targetPrefab.name}' across {foundPrefabs.Count} prefab assets.");
            }
            else
            {
                Debug.Log($"No instances of '{targetPrefab.name}' found in any prefab assets.");
            }
        }

        public static void RevertSelectivePropertyInAllPrefabsStatic(GameObject targetPrefab, TransformPrefabOptionForPrefab option, bool useRectTransform)
        {
            if (targetPrefab == null)
            {
                Debug.LogError("Target prefab is null!");
                return;
            }

            List<GameObject> foundPrefabs = FindPrefabsContainingTarget(targetPrefab, true);
            int totalRevertCount = 0;

            foreach (GameObject prefabAsset in foundPrefabs)
            {
                int revertCount = RevertSelectivePrefabInstancesInPrefabAsset(targetPrefab, prefabAsset, option, useRectTransform);
                totalRevertCount += revertCount;
            }

            if (totalRevertCount > 0)
            {
                AssetDatabase.SaveAssets();
                Debug.Log($"Successfully reverted {option} property in {totalRevertCount} instances of '{targetPrefab.name}' across {foundPrefabs.Count} prefab assets.");
            }
            else
            {
                Debug.Log($"No instances of '{targetPrefab.name}' found in any prefab assets.");
            }
        }

        public static void RevertAllExceptTransformInAllPrefabsStatic(GameObject targetPrefab)
        {
            if (targetPrefab == null)
            {
                Debug.LogError("Target prefab is null!");
                return;
            }

            List<GameObject> foundPrefabs = FindPrefabsContainingTarget(targetPrefab, true);
            int totalRevertCount = 0;

            foreach (GameObject prefabAsset in foundPrefabs)
            {
                int revertCount = RevertAllExceptTransformInPrefabAsset(targetPrefab, prefabAsset);
                totalRevertCount += revertCount;
            }

            if (totalRevertCount > 0)
            {
                AssetDatabase.SaveAssets();
                Debug.Log($"Successfully reverted all properties except Transform/RectTransform in {totalRevertCount} instances of '{targetPrefab.name}' across {foundPrefabs.Count} prefab assets.");
            }
            else
            {
                Debug.Log($"No instances of '{targetPrefab.name}' found in any prefab assets.");
            }
        }

        private static List<GameObject> FindPrefabsContainingTarget(GameObject targetPrefab, bool includeNested)
        {
            List<GameObject> foundPrefabs = new List<GameObject>();
            string[] prefabGuids = AssetDatabase.FindAssets("t:Prefab");

            EditorUtility.DisplayProgressBar("Searching Prefabs", "Finding prefabs containing target...", 0f);

            for (int i = 0; i < prefabGuids.Length; i++)
            {
                string prefabPath = AssetDatabase.GUIDToAssetPath(prefabGuids[i]);
                GameObject prefabAsset = AssetDatabase.LoadAssetAtPath<GameObject>(prefabPath);

                if (prefabAsset != null && prefabAsset != targetPrefab)
                {
                    if (PrefabContainsTarget(prefabAsset, targetPrefab, includeNested))
                    {
                        foundPrefabs.Add(prefabAsset);
                    }
                }

                EditorUtility.DisplayProgressBar("Searching Prefabs",
                    $"Checking prefab {i + 1}/{prefabGuids.Length}: {prefabAsset?.name}",
                    (float)(i + 1) / prefabGuids.Length);
            }

            EditorUtility.ClearProgressBar();
            return foundPrefabs;
        }

        private static bool PrefabContainsTarget(GameObject prefabAsset, GameObject targetPrefab, bool includeNested)
        {
            // Get all GameObjects in the prefab
            GameObject[] allObjects = prefabAsset.GetComponentsInChildren<Transform>(true)
                .Select(t => t.gameObject).ToArray();

            foreach (GameObject obj in allObjects)
            {
                if (PrefabUtility.IsPartOfPrefabInstance(obj))
                {
                    GameObject sourcePrefab = PrefabUtility.GetCorrespondingObjectFromSource(obj);
                    if (sourcePrefab == targetPrefab)
                    {
                        return true;
                    }

                    // Check nested prefabs if enabled
                    if (includeNested)
                    {
                        GameObject outerPrefab = PrefabUtility.GetOutermostPrefabInstanceRoot(obj);
                        if (outerPrefab != null)
                        {
                            GameObject nestedSourcePrefab = PrefabUtility.GetCorrespondingObjectFromSource(outerPrefab);
                            if (nestedSourcePrefab == targetPrefab)
                            {
                                return true;
                            }
                        }
                    }
                }
            }

            return false;
        }

        private static int RevertPrefabInstancesInPrefabAsset(GameObject targetPrefab, GameObject prefabAsset)
        {
            string prefabPath = AssetDatabase.GetAssetPath(prefabAsset);
            GameObject prefabContents = PrefabUtility.LoadPrefabContents(prefabPath);
            int revertCount = 0;

            try
            {
                // Get all GameObjects in the prefab
                GameObject[] allObjects = prefabContents.GetComponentsInChildren<Transform>(true)
                    .Select(t => t.gameObject).ToArray();

                foreach (GameObject obj in allObjects)
                {
                    if (PrefabUtility.IsPartOfPrefabInstance(obj))
                    {
                        GameObject sourcePrefab = PrefabUtility.GetCorrespondingObjectFromSource(obj);
                        if (sourcePrefab == targetPrefab)
                        {
                            // Get the root of this prefab instance
                            GameObject prefabRoot = PrefabUtility.GetOutermostPrefabInstanceRoot(obj);
                            if (prefabRoot != null)
                            {
                                // First revert all property overrides
                                PrefabUtility.RevertPrefabInstance(prefabRoot, InteractionMode.AutomatedAction);

                                // Then specifically revert Transform/RectTransform properties
                                RevertTransformProperties(prefabRoot, targetPrefab);

                                revertCount++;
                            }
                        }
                    }
                }

                // Save the changes back to the prefab
                PrefabUtility.SaveAsPrefabAsset(prefabContents, prefabPath);
            }
            finally
            {
                PrefabUtility.UnloadPrefabContents(prefabContents);
            }

            return revertCount;
        }

        private static int RevertAllExceptTransformInPrefabAsset(GameObject targetPrefab, GameObject prefabAsset)
        {
            string prefabPath = AssetDatabase.GetAssetPath(prefabAsset);
            GameObject prefabContents = PrefabUtility.LoadPrefabContents(prefabPath);
            int revertCount = 0;

            try
            {
                // Get all GameObjects in the prefab
                GameObject[] allObjects = prefabContents.GetComponentsInChildren<Transform>(true)
                    .Select(t => t.gameObject).ToArray();

                foreach (GameObject obj in allObjects)
                {
                    if (PrefabUtility.IsPartOfPrefabInstance(obj))
                    {
                        GameObject sourcePrefab = PrefabUtility.GetCorrespondingObjectFromSource(obj);
                        if (sourcePrefab == targetPrefab)
                        {
                            // Get the root of this prefab instance
                            GameObject prefabRoot = PrefabUtility.GetOutermostPrefabInstanceRoot(obj);
                            if (prefabRoot != null)
                            {
                                // Store Transform/RectTransform values before reverting
                                var transformData = StoreTransformData(prefabRoot, targetPrefab);

                                // Revert all property overrides
                                PrefabUtility.RevertPrefabInstance(prefabRoot, InteractionMode.AutomatedAction);

                                // Restore Transform/RectTransform values
                                RestoreTransformData(prefabRoot, targetPrefab, transformData);

                                revertCount++;
                            }
                        }
                    }
                }

                // Save the changes back to the prefab
                PrefabUtility.SaveAsPrefabAsset(prefabContents, prefabPath);
            }
            finally
            {
                PrefabUtility.UnloadPrefabContents(prefabContents);
            }

            return revertCount;
        }

        // Selective revert methods for specific properties
        private static int RevertSelectivePrefabInstancesInPrefabAsset(GameObject targetPrefab, GameObject prefabAsset, RectTransformPrefabOptionForPrefab option, bool useRectTransform)
        {
            string prefabPath = AssetDatabase.GetAssetPath(prefabAsset);
            GameObject prefabContents = PrefabUtility.LoadPrefabContents(prefabPath);
            int revertCount = 0;

            try
            {
                // Get all GameObjects in the prefab
                GameObject[] allObjects = prefabContents.GetComponentsInChildren<Transform>(true)
                    .Select(t => t.gameObject).ToArray();

                foreach (GameObject obj in allObjects)
                {
                    if (PrefabUtility.IsPartOfPrefabInstance(obj))
                    {
                        GameObject sourcePrefab = PrefabUtility.GetCorrespondingObjectFromSource(obj);
                        if (sourcePrefab == targetPrefab)
                        {
                            // Get the root of this prefab instance
                            GameObject prefabRoot = PrefabUtility.GetOutermostPrefabInstanceRoot(obj);
                            if (prefabRoot != null)
                            {
                                // Revert specific Transform/RectTransform property
                                RevertSelectiveTransformProperty(prefabRoot, targetPrefab, option, useRectTransform);
                                revertCount++;
                            }
                        }
                    }
                }

                // Save the changes back to the prefab
                PrefabUtility.SaveAsPrefabAsset(prefabContents, prefabPath);
            }
            finally
            {
                PrefabUtility.UnloadPrefabContents(prefabContents);
            }

            return revertCount;
        }

        private static int RevertSelectivePrefabInstancesInPrefabAsset(GameObject targetPrefab, GameObject prefabAsset, TransformPrefabOptionForPrefab option, bool useRectTransform)
        {
            string prefabPath = AssetDatabase.GetAssetPath(prefabAsset);
            GameObject prefabContents = PrefabUtility.LoadPrefabContents(prefabPath);
            int revertCount = 0;

            try
            {
                // Get all GameObjects in the prefab
                GameObject[] allObjects = prefabContents.GetComponentsInChildren<Transform>(true)
                    .Select(t => t.gameObject).ToArray();

                foreach (GameObject obj in allObjects)
                {
                    if (PrefabUtility.IsPartOfPrefabInstance(obj))
                    {
                        GameObject sourcePrefab = PrefabUtility.GetCorrespondingObjectFromSource(obj);
                        if (sourcePrefab == targetPrefab)
                        {
                            // Get the root of this prefab instance
                            GameObject prefabRoot = PrefabUtility.GetOutermostPrefabInstanceRoot(obj);
                            if (prefabRoot != null)
                            {
                                // Revert specific Transform property
                                RevertSelectiveTransformProperty(prefabRoot, targetPrefab, option, useRectTransform);
                                revertCount++;
                            }
                        }
                    }
                }

                // Save the changes back to the prefab
                PrefabUtility.SaveAsPrefabAsset(prefabContents, prefabPath);
            }
            finally
            {
                PrefabUtility.UnloadPrefabContents(prefabContents);
            }

            return revertCount;
        }

        private static void RevertSelectiveTransformProperty(GameObject prefabInstance, GameObject targetPrefab, RectTransformPrefabOptionForPrefab option, bool useRectTransform)
        {
            // Get all child objects in the prefab instance
            Transform[] allTransforms = prefabInstance.GetComponentsInChildren<Transform>(true);

            foreach (Transform transform in allTransforms)
            {
                GameObject obj = transform.gameObject;

                // Check if this object corresponds to our target prefab
                if (PrefabUtility.IsPartOfPrefabInstance(obj))
                {
                    GameObject sourcePrefab = PrefabUtility.GetCorrespondingObjectFromSource(obj);
                    if (sourcePrefab != null && IsPartOfTargetPrefab(sourcePrefab, targetPrefab))
                    {
                        // Get the corresponding transform from the original prefab
                        Transform sourceTransform = PrefabUtility.GetCorrespondingObjectFromSource(transform);
                        if (sourceTransform != null)
                        {
                            if (transform is RectTransform rectTransform && sourceTransform is RectTransform sourceRectTransform && useRectTransform)
                            {
                                // Revert specific RectTransform property
                                switch (option)
                                {
                                    case RectTransformPrefabOptionForPrefab.Position:
                                        rectTransform.anchoredPosition = sourceRectTransform.anchoredPosition;
                                        rectTransform.anchoredPosition3D = sourceRectTransform.anchoredPosition3D;
                                        break;
                                    case RectTransformPrefabOptionForPrefab.Scale:
                                        rectTransform.localScale = sourceRectTransform.localScale;
                                        break;
                                    case RectTransformPrefabOptionForPrefab.Rotation:
                                        rectTransform.localRotation = sourceRectTransform.localRotation;
                                        break;
                                    case RectTransformPrefabOptionForPrefab.SizeDelta:
                                        rectTransform.sizeDelta = sourceRectTransform.sizeDelta;
                                        break;
                                }
                            }
                        }
                    }
                }
            }
        }

        private static void RevertSelectiveTransformProperty(GameObject prefabInstance, GameObject targetPrefab, TransformPrefabOptionForPrefab option, bool useRectTransform)
        {
            // Get all child objects in the prefab instance
            Transform[] allTransforms = prefabInstance.GetComponentsInChildren<Transform>(true);

            foreach (Transform transform in allTransforms)
            {
                GameObject obj = transform.gameObject;

                // Check if this object corresponds to our target prefab
                if (PrefabUtility.IsPartOfPrefabInstance(obj))
                {
                    GameObject sourcePrefab = PrefabUtility.GetCorrespondingObjectFromSource(obj);
                    if (sourcePrefab != null && IsPartOfTargetPrefab(sourcePrefab, targetPrefab))
                    {
                        // Get the corresponding transform from the original prefab
                        Transform sourceTransform = PrefabUtility.GetCorrespondingObjectFromSource(transform);
                        if (sourceTransform != null)
                        {
                            if (!useRectTransform || !(transform is RectTransform))
                            {
                                // Revert specific Transform property
                                switch (option)
                                {
                                    case TransformPrefabOptionForPrefab.Position:
                                        transform.localPosition = sourceTransform.localPosition;
                                        break;
                                    case TransformPrefabOptionForPrefab.Scale:
                                        transform.localScale = sourceTransform.localScale;
                                        break;
                                    case TransformPrefabOptionForPrefab.Rotation:
                                        transform.localRotation = sourceTransform.localRotation;
                                        break;
                                }
                            }
                        }
                    }
                }
            }
        }

        private static void RevertTransformProperties(GameObject prefabInstance, GameObject targetPrefab)
        {
            // Get all child objects in the prefab instance
            Transform[] allTransforms = prefabInstance.GetComponentsInChildren<Transform>(true);

            foreach (Transform transform in allTransforms)
            {
                GameObject obj = transform.gameObject;

                // Check if this object corresponds to our target prefab
                if (PrefabUtility.IsPartOfPrefabInstance(obj))
                {
                    GameObject sourcePrefab = PrefabUtility.GetCorrespondingObjectFromSource(obj);
                    if (sourcePrefab != null && IsPartOfTargetPrefab(sourcePrefab, targetPrefab))
                    {
                        // Get the corresponding transform from the original prefab
                        Transform sourceTransform = PrefabUtility.GetCorrespondingObjectFromSource(transform);
                        if (sourceTransform != null)
                        {
                            // Revert Transform properties
                            if (transform is RectTransform rectTransform && sourceTransform is RectTransform sourceRectTransform)
                            {
                                // Revert RectTransform properties
                                rectTransform.anchoredPosition = sourceRectTransform.anchoredPosition;
                                rectTransform.anchoredPosition3D = sourceRectTransform.anchoredPosition3D;
                                rectTransform.anchorMin = sourceRectTransform.anchorMin;
                                rectTransform.anchorMax = sourceRectTransform.anchorMax;
                                rectTransform.sizeDelta = sourceRectTransform.sizeDelta;
                                rectTransform.pivot = sourceRectTransform.pivot;
                                rectTransform.localRotation = sourceRectTransform.localRotation;
                                rectTransform.localScale = sourceRectTransform.localScale;
                            }
                            else
                            {
                                // Revert regular Transform properties
                                transform.localPosition = sourceTransform.localPosition;
                                transform.localRotation = sourceTransform.localRotation;
                                transform.localScale = sourceTransform.localScale;
                            }
                        }
                    }
                }
            }
        }

        private static bool IsPartOfTargetPrefab(GameObject sourcePrefab, GameObject targetPrefab)
        {
            // Check if the source prefab is the target prefab or part of it
            if (sourcePrefab == targetPrefab)
                return true;

            // Check if it's a nested prefab within the target prefab
            GameObject currentPrefab = sourcePrefab;
            while (currentPrefab != null)
            {
                if (currentPrefab == targetPrefab)
                    return true;

                // Try to get the parent prefab
                GameObject parentPrefab = PrefabUtility.GetCorrespondingObjectFromSource(currentPrefab);
                if (parentPrefab == currentPrefab) // Avoid infinite loop
                    break;
                currentPrefab = parentPrefab;
            }

            return false;
        }

        // Helper class to store transform data
        private class TransformData
        {
            public Vector3 localPosition;
            public Quaternion localRotation;
            public Vector3 localScale;
            // RectTransform specific
            public Vector2 anchoredPosition;
            public Vector3 anchoredPosition3D;
            public Vector2 anchorMin;
            public Vector2 anchorMax;
            public Vector2 sizeDelta;
            public Vector2 pivot;
            public bool isRectTransform;
        }

        private static Dictionary<Transform, TransformData> StoreTransformData(GameObject prefabInstance, GameObject targetPrefab)
        {
            Dictionary<Transform, TransformData> transformDataDict = new Dictionary<Transform, TransformData>();

            // Get all child objects in the prefab instance
            Transform[] allTransforms = prefabInstance.GetComponentsInChildren<Transform>(true);

            foreach (Transform transform in allTransforms)
            {
                GameObject obj = transform.gameObject;

                // Check if this object corresponds to our target prefab
                if (PrefabUtility.IsPartOfPrefabInstance(obj))
                {
                    GameObject sourcePrefab = PrefabUtility.GetCorrespondingObjectFromSource(obj);
                    if (sourcePrefab != null && IsPartOfTargetPrefab(sourcePrefab, targetPrefab))
                    {
                        TransformData data = new TransformData();

                        if (transform is RectTransform rectTransform)
                        {
                            data.isRectTransform = true;
                            data.anchoredPosition = rectTransform.anchoredPosition;
                            data.anchoredPosition3D = rectTransform.anchoredPosition3D;
                            data.anchorMin = rectTransform.anchorMin;
                            data.anchorMax = rectTransform.anchorMax;
                            data.sizeDelta = rectTransform.sizeDelta;
                            data.pivot = rectTransform.pivot;
                            data.localRotation = rectTransform.localRotation;
                            data.localScale = rectTransform.localScale;
                        }
                        else
                        {
                            data.isRectTransform = false;
                            data.localPosition = transform.localPosition;
                            data.localRotation = transform.localRotation;
                            data.localScale = transform.localScale;
                        }

                        transformDataDict[transform] = data;
                    }
                }
            }

            return transformDataDict;
        }

        private static void RestoreTransformData(GameObject prefabInstance, GameObject targetPrefab, Dictionary<Transform, TransformData> transformDataDict)
        {
            foreach (var kvp in transformDataDict)
            {
                Transform transform = kvp.Key;
                TransformData data = kvp.Value;

                if (transform != null) // Check if transform still exists
                {
                    if (data.isRectTransform && transform is RectTransform rectTransform)
                    {
                        rectTransform.anchoredPosition = data.anchoredPosition;
                        rectTransform.anchoredPosition3D = data.anchoredPosition3D;
                        rectTransform.anchorMin = data.anchorMin;
                        rectTransform.anchorMax = data.anchorMax;
                        rectTransform.sizeDelta = data.sizeDelta;
                        rectTransform.pivot = data.pivot;
                        rectTransform.localRotation = data.localRotation;
                        rectTransform.localScale = data.localScale;
                    }
                    else if (!data.isRectTransform)
                    {
                        transform.localPosition = data.localPosition;
                        transform.localRotation = data.localRotation;
                        transform.localScale = data.localScale;
                    }
                }
            }
        }

        private void OnGUI()
        {
            GUILayout.Label("Reset Prefab In All Prefabs", EditorStyles.boldLabel);
            GUILayout.Space(10);

            EditorGUI.BeginChangeCheck();
            GameObject newPrefab = EditorGUILayout.ObjectField("Target Prefab", targetPrefab, typeof(GameObject), false) as GameObject;

            if (EditorGUI.EndChangeCheck())
            {
                if (newPrefab != targetPrefab)
                {
                    if (newPrefab != null && !PrefabUtility.IsPartOfPrefabAsset(newPrefab))
                    {
                        Debug.LogWarning("Selected object is not a prefab asset. Please select a prefab from the Project window.");
                        newPrefab = null;
                    }
                    targetPrefab = newPrefab;
                    foundPrefabAssets.Clear();
                }
            }

            GUILayout.Space(5);
            includeNestedPrefabs = EditorGUILayout.Toggle("Include Nested Prefabs", includeNestedPrefabs);

            GUILayout.Space(5);
            useSelectiveRevert = EditorGUILayout.Toggle("Use Selective Revert", useSelectiveRevert);

            GUILayout.Space(5);
            revertEverythingExceptTransform = EditorGUILayout.Toggle("Revert All Except Transform", revertEverythingExceptTransform);

            // Ensure only one option is selected at a time
            if (useSelectiveRevert && revertEverythingExceptTransform)
            {
                if (Event.current.type == EventType.Repaint)
                {
                    useSelectiveRevert = false;
                }
            }

            if (useSelectiveRevert && !revertEverythingExceptTransform)
            {
                GUILayout.Space(5);
                useRectTransform = EditorGUILayout.Toggle("Use RectTransform", useRectTransform);

                if (useRectTransform)
                {
                    selectedRectOption = (RectTransformPrefabOptionForPrefab)EditorGUILayout.EnumPopup("RectTransform Property", selectedRectOption);

                    // Show help text for selected option
                    string helpText = GetHelpTextForRectTransformOption(selectedRectOption);
                    EditorGUILayout.HelpBox(helpText, MessageType.Info);
                }
                else
                {
                    selectedTransformOption = (TransformPrefabOptionForPrefab)EditorGUILayout.EnumPopup("Transform Property", selectedTransformOption);

                    // Show help text for selected option
                    string helpText = GetHelpTextForTransformOption(selectedTransformOption);
                    EditorGUILayout.HelpBox(helpText, MessageType.Info);
                }
            }

            if (revertEverythingExceptTransform)
            {
                GUILayout.Space(5);
                EditorGUILayout.HelpBox("This will revert ALL properties except Transform/RectTransform. Position, rotation, scale, anchors, and size delta will be preserved.", MessageType.Info);
            }

            GUILayout.Space(10);

            EditorGUILayout.BeginHorizontal();
            if (GUILayout.Button("Find Prefabs Containing Target", GUILayout.Height(25)))
            {
                if (targetPrefab != null)
                {
                    foundPrefabAssets = FindPrefabsContainingTarget(targetPrefab, includeNestedPrefabs);
                    showFoundPrefabs = foundPrefabAssets.Count > 0;
                }
                else
                {
                    Debug.LogWarning("Please select a target prefab first.");
                }
            }

            if (foundPrefabAssets.Count > 0)
            {
                showFoundPrefabs = EditorGUILayout.Toggle("Show Found Prefabs", showFoundPrefabs, GUILayout.Width(130));
            }
            EditorGUILayout.EndHorizontal();

            if (foundPrefabAssets.Count > 0)
            {
                GUILayout.Space(5);
                EditorGUILayout.LabelField($"Found {foundPrefabAssets.Count} prefab(s) containing '{targetPrefab.name}'", EditorStyles.helpBox);

                if (showFoundPrefabs)
                {
                    GUILayout.Space(5);
                    GUILayout.Label("Found Prefabs:", EditorStyles.boldLabel);

                    scrollPosition = EditorGUILayout.BeginScrollView(scrollPosition, GUILayout.Height(150));
                    foreach (GameObject prefab in foundPrefabAssets)
                    {
                        EditorGUILayout.BeginHorizontal();
                        EditorGUILayout.ObjectField(prefab, typeof(GameObject), false);
                        EditorGUILayout.EndHorizontal();
                    }
                    EditorGUILayout.EndScrollView();
                }
            }

            GUILayout.Space(15);

            GUI.enabled = targetPrefab != null && foundPrefabAssets.Count > 0;

            string buttonText;
            if (revertEverythingExceptTransform)
            {
                buttonText = "Revert All Except Transform in Found Prefabs";
            }
            else if (useSelectiveRevert)
            {
                buttonText = $"Revert {(useRectTransform ? selectedRectOption.ToString() : selectedTransformOption.ToString())} Only in Found Prefabs";
            }
            else
            {
                buttonText = "Revert All Properties in Found Prefabs";
            }

            if (GUILayout.Button(buttonText, GUILayout.Height(35)))
            {
                string confirmText;
                if (revertEverythingExceptTransform)
                {
                    confirmText = $"Revert ALL properties EXCEPT Transform/RectTransform of '{targetPrefab.name}' instances in {foundPrefabAssets.Count} prefab asset(s)? Position, rotation, scale, and size will be preserved. This cannot be undone.";
                }
                else if (useSelectiveRevert)
                {
                    confirmText = $"Revert only {(useRectTransform ? selectedRectOption.ToString() : selectedTransformOption.ToString())} of '{targetPrefab.name}' instances in {foundPrefabAssets.Count} prefab asset(s)? This cannot be undone.";
                }
                else
                {
                    confirmText = $"Revert ALL properties of '{targetPrefab.name}' instances in {foundPrefabAssets.Count} prefab asset(s)? This cannot be undone.";
                }

                if (EditorUtility.DisplayDialog("Confirm Revert", confirmText, "Revert", "Cancel"))
                {
                    if (revertEverythingExceptTransform)
                    {
                        RevertAllExceptTransformInAllPrefabsStatic(targetPrefab);
                    }
                    else if (useSelectiveRevert)
                    {
                        if (useRectTransform)
                        {
                            RevertSelectivePropertyInAllPrefabsStatic(targetPrefab, selectedRectOption, true);
                        }
                        else
                        {
                            RevertSelectivePropertyInAllPrefabsStatic(targetPrefab, selectedTransformOption, false);
                        }
                    }
                    else
                    {
                        RevertPrefabInAllPrefabsStatic(targetPrefab);
                    }

                    foundPrefabAssets.Clear();
                    showFoundPrefabs = false;
                }
            }

            GUI.enabled = true;

            if (targetPrefab == null)
            {
                GUILayout.Space(10);
                EditorGUILayout.HelpBox("Select a prefab asset to find and revert its instances in other prefabs.", MessageType.Info);
            }
            else if (foundPrefabAssets.Count == 0)
            {
                GUILayout.Space(10);
                EditorGUILayout.HelpBox("Click 'Find Prefabs Containing Target' to search for prefabs that contain the selected prefab.", MessageType.Info);
            }
        }

        // Method to set target prefab from external context
        public void SetTargetPrefab(GameObject prefab)
        {
            if (prefab != null && PrefabUtility.IsPartOfPrefabAsset(prefab))
            {
                targetPrefab = prefab;
                foundPrefabAssets.Clear();
                showFoundPrefabs = false;
            }
        }

        private string GetHelpTextForRectTransformOption(RectTransformPrefabOptionForPrefab option)
        {
            switch (option)
            {
                case RectTransformPrefabOptionForPrefab.Position:
                    return "Revert anchored position and anchored position 3D only.";
                case RectTransformPrefabOptionForPrefab.Scale:
                    return "Revert local scale only.";
                case RectTransformPrefabOptionForPrefab.Rotation:
                    return "Revert local rotation only.";
                case RectTransformPrefabOptionForPrefab.SizeDelta:
                    return "Revert size delta (width/height) only.";
                default:
                    return "Select a property to revert.";
            }
        }

        private string GetHelpTextForTransformOption(TransformPrefabOptionForPrefab option)
        {
            switch (option)
            {
                case TransformPrefabOptionForPrefab.Position:
                    return "Revert local position only.";
                case TransformPrefabOptionForPrefab.Scale:
                    return "Revert local scale only.";
                case TransformPrefabOptionForPrefab.Rotation:
                    return "Revert local rotation only.";
                default:
                    return "Select a property to revert.";
            }
        }
    }
}
#endif
