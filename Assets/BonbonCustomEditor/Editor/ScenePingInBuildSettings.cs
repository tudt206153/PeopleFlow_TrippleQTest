using UnityEditor;
using UnityEngine;

namespace Bonbongame.EditorConfig
{
    //[InitializeOnLoad]
    public class ScenePingInBuildSettings : Editor
    {
        // Add a menu item in the top bar for custom functionality
        [MenuItem("Assets/Ping Scene in Build Settings", false, 2)]
        public static void PingSceneInBuildSettings()
        {
            // Get the selected object in the Project view
            var selectedObject = Selection.activeObject;

            // Check if the selected object is a SceneAsset
            if (selectedObject != null && selectedObject is SceneAsset)
            {
                // Get the path of the selected scene
                string selectedScenePath = AssetDatabase.GetAssetPath(selectedObject);

                // Search for the scene in the Build Settings
                EditorBuildSettingsScene[] buildScenes = EditorBuildSettings.scenes;

                bool sceneFoundInBuild = false;
                for (int i = 0; i < buildScenes.Length; i++)
                {
                    if (buildScenes[i].path == selectedScenePath)
                    {
                        sceneFoundInBuild = true;
                        // Ping the scene in the Build Settings (shows a message or handles action)
                        Debug.Log($"Scene '{selectedObject.name}' is in Build Settings at index {i}.");

                        // Optionally, we can force the Build Settings window to open
                        EditorWindow.GetWindow(typeof(EditorWindow), false, "Build Settings").Show();

                        return; // Stop the loop once we find the scene
                    }
                }

                if (!sceneFoundInBuild)
                {
                    Debug.LogWarning($"Scene '{selectedObject.name}' is not in Build Settings.");
                }
            }
            else
            {
                Debug.LogError("Please select a Scene in the Project view.");
            }
        }
    }
}
