using UnityEngine;
using UnityEditor;
using System.Collections.Generic;

namespace Bonbongame.EditorConfig
{
    public class MissingComponentsChecker : EditorWindow
    {
        private GameObject prefab;
        private List<(string message, GameObject obj)> missingComponentsList = new List<(string message, GameObject obj)>();
        private int missingReferentCount = 0;
        private Vector2 scrollPosition;

        [MenuItem("BonBonGame/Check Missing Components %&#7", false, 7)]
        public static void ShowWindow()
        {
            GetWindow<MissingComponentsChecker>("Missing Components Checker");
        }

        private void OnGUI()
        {
            scrollPosition = EditorGUILayout.BeginScrollView(scrollPosition);
            if (GUILayout.Button("Check for Missing Components"))
            {
                CheckForMissingComponents();
            }

            if (GUILayout.Button("Check for Missing Scripts Only"))
            {
                CheckForMissingScriptsOnly();
            }

            if (GUILayout.Button("Remove All Missing Scripts In Scene"))
            {
                RemoveMissingScriptsInScene();
                CheckForMissingScriptsOnly();
            }
            if (GUILayout.Button("Clear"))
            {
                missingComponentsList.Clear();
                missingReferentCount = 0;
            }


            GUILayout.Label("Select a Prefab to Check for Missing Components", EditorStyles.boldLabel);

            EditorGUILayout.BeginHorizontal();
            prefab = (GameObject)EditorGUILayout.ObjectField("Prefab", prefab, typeof(GameObject), false);
            if (prefab != null && GUILayout.Button("Remove", GUILayout.Width(60)))
            {
                prefab = null;
            }
            EditorGUILayout.EndHorizontal();

            if (prefab != null && GUILayout.Button("Check for Missing Components in Prefab"))
            {
                CheckForMissingComponentsInPrefab(prefab);
            }

            GUILayout.Label($"Missing Components: {missingReferentCount} missing references found",
                new GUIStyle(GUI.skin.label) { fontSize = 15, fontStyle = FontStyle.Bold });

            for (int i = 0; i < missingComponentsList.Count; i++)
            {
                var item = missingComponentsList[i];
                EditorGUILayout.BeginHorizontal();

                if (GUILayout.Button(item.message, EditorStyles.objectFieldThumb))
                {
                    EditorGUIUtility.PingObject(item.obj);
                }
                if (item.message.Contains("Missing script"))
                {
                    if (GUILayout.Button("Remove Missing Script", GUILayout.Width(200)))
                    {
                        RemoveMissingScriptFromGameObject(item.obj);
                        missingComponentsList.RemoveAt(i); // Remove from the list after processing.
                        missingReferentCount--;
                        i--; // Adjust index due to removal.
                    }
                }
                EditorGUILayout.EndHorizontal();
            }




            EditorGUILayout.EndScrollView();
        }

        public void Clear()
        {
            var assembly = System.Reflection.Assembly.GetAssembly(typeof(SceneView));
            var type = assembly.GetType("UnityEditor.LogEntries");
            var method = type.GetMethod("Clear");
            method.Invoke(new object(), null);
        }

        private void CheckForMissingComponents()
        {
            Clear();
            missingComponentsList.Clear();

            GameObject[] allObjects = FindObjectsOfType<GameObject>();
            int missingCount = 0;

            foreach (GameObject obj in allObjects)
            {
                Component[] components = obj.GetComponents<Component>();

                foreach (Component component in components)
                {
                    if (component == null)
                    {
                        string message = "Missing component in GameObject: " + obj.name;
                        Debug.Log(message, obj);
                        missingComponentsList.Add((message, obj));
                        missingCount++;
                        continue;
                    }

                    SerializedObject so = new SerializedObject(component);
                    SerializedProperty sp = so.GetIterator();

                    while (sp.NextVisible(true))
                    {
                        if (sp.propertyType == SerializedPropertyType.ObjectReference && sp.objectReferenceValue == null && sp.objectReferenceInstanceIDValue != 0)
                        {
                            string message = "Missing reference found in component: " + component.GetType().Name + " in GameObject: " + obj.name;
                            Debug.Log(message, obj);
                            missingComponentsList.Add((message, obj));
                            missingCount++;
                        }
                    }
                }
            }
            missingReferentCount = missingCount;
            //EditorUtility.DisplayDialog("Check Complete", $"Finished checking for missing components and references. {missingCount} missing references found. Check the console for details.", "OK");
        }

        private void CheckForMissingScriptsOnly()
        {
            Clear();
            missingComponentsList.Clear();

            GameObject[] allObjects = FindObjectsOfType<GameObject>();
            int missingCount = 0;

            foreach (GameObject obj in allObjects)
            {
                Component[] components = obj.GetComponents<Component>();

                foreach (Component component in components)
                {
                    if (component == null)
                    {
                        string message = "Missing script in GameObject: " + obj.name;
                        Debug.Log(message, obj);
                        missingComponentsList.Add((message, obj));
                        missingCount++;
                        continue;
                    }
                }
            }
            missingReferentCount = missingCount;
        }

        private void CheckForMissingComponentsInPrefab(GameObject prefab)
        {
            Clear();
            missingComponentsList.Clear();

            if (PrefabUtility.GetPrefabAssetType(prefab) == PrefabAssetType.NotAPrefab)
            {
                Debug.LogError("Selected object is not a prefab.");
                return;
            }

            GameObject prefabInstance = (GameObject)PrefabUtility.InstantiatePrefab(prefab);
            if (prefabInstance == null)
            {
                Debug.LogError("Failed to instantiate the prefab.");
                return;
            }

            int missingCount = 0;

            Transform[] allTransforms = prefabInstance.GetComponentsInChildren<Transform>(true);
            foreach (Transform transform in allTransforms)
            {
                GameObject obj = transform.gameObject;
                Component[] components = obj.GetComponents<Component>();

                foreach (Component component in components)
                {
                    if (component == null)
                    {
                        string message = "Missing component in GameObject: " + obj.name;
                        Debug.Log(message, obj);
                        missingComponentsList.Add((message, obj));
                        missingCount++;
                        continue;
                    }

                    SerializedObject so = new SerializedObject(component);
                    SerializedProperty sp = so.GetIterator();

                    while (sp.NextVisible(true))
                    {
                        if (sp.propertyType == SerializedPropertyType.ObjectReference && sp.objectReferenceValue == null && sp.objectReferenceInstanceIDValue != 0)
                        {
                            string message = "Missing reference found in component: " + component.GetType().Name + " in GameObject: " + obj.name;
                            Debug.Log(message, obj);
                            missingComponentsList.Add((message, obj));
                            missingCount++;
                        }
                    }
                }
            }

            DestroyImmediate(prefabInstance);
            missingReferentCount = missingCount;
            //EditorUtility.DisplayDialog("Check Complete", $"Finished checking for missing components and references in the prefab. {missingCount} missing references found. Check the console for details.", "OK");
        }

        private void RemoveMissingScriptFromGameObject(GameObject obj)
        {
            if (obj == null) return;
            GameObjectUtility.RemoveMonoBehavioursWithMissingScript(obj);
            Debug.Log($"Removed missing script(s) from GameObject: {obj.name}", obj);
        }
        private void RemoveMissingScriptsInScene()
        {
            GameObject[] allGameObjects = GameObject.FindObjectsOfType<GameObject>();

            foreach (GameObject gameObject in allGameObjects)
            {
                int count = GameObjectUtility.RemoveMonoBehavioursWithMissingScript(gameObject);
                if (count > 0)
                {
                    Debug.Log($"Removed {count} missing scripts from GameObject '{gameObject.name}'.");
                }
            }
            Debug.Log("Finished removing missing scripts in the scene.");
        }
    }
}
