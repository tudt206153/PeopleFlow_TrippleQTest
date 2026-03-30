using UnityEditor;
using UnityEngine;
using System.IO;
using UnityEditor.SceneManagement;
using UnityEngine.SceneManagement;
namespace Bonbongame.EditorConfig
{
    public class FolderStructureCreator : Editor
    {
        //[MenuItem("Assets/GameCreate/Game Folder/Folder", false, 2)]
        //private static void CreateFolderStructure()
        //{
        //    // Get the selected folder in the project window
        //    string path = GetSelectedPathOrFallback();

        //    // Create the main folder
        //    string mainFolderPath = Path.Combine(path, "New Folder");
        //    Directory.CreateDirectory(mainFolderPath);
        //    // Refresh the asset database to show the new folders in the Project window
        //    AssetDatabase.Refresh();
        //    FocusOnNewFolder(mainFolderPath);
        //}
        [MenuItem("Assets/Game Folder/Custom Folder 2D", false, 2)]
        private static void CreateFolderStructure2D()
        {
            // Get the selected folder in the project window
            string path = GetSelectedPathOrFallback();

            // Create the main folder
            string mainFolderPath = Path.Combine(path, "New Folder");
            Directory.CreateDirectory(mainFolderPath);

            // Subfolders to create
            string[] subfolders = { "Animations", "Prefabs", "Scripts", "Sounds", "Spines", "Sprites" };

            // Create each subfolder
            foreach (string folder in subfolders)
            {
                Directory.CreateDirectory(Path.Combine(mainFolderPath, folder));
            }
            CreateSceneInFolder(mainFolderPath);
            // Refresh the asset database to show the new folders in the Project window
            AssetDatabase.Refresh();
            FocusOnNewFolder(mainFolderPath);
        }
        [MenuItem("Assets/Game Folder/Custom Folder 3D", false, 2)]
        private static void CreateFolderStructure3D()
        {
            // Get the selected folder in the project window
            string path = GetSelectedPathOrFallback();

            // Create the main folder
            string mainFolderPath = Path.Combine(path, "New Folder");
            Directory.CreateDirectory(mainFolderPath);

            // Subfolders to create
            string[] subfolders = { "Animations", "Prefabs", "Scripts", "Sounds", "Spines", "Sprites", "Models" };

            // Create each subfolder
            foreach (string folder in subfolders)
            {
                Directory.CreateDirectory(Path.Combine(mainFolderPath, folder));
            }
            CreateSceneInFolder(mainFolderPath);
            // Refresh the asset database to show the new folders in the Project window
            AssetDatabase.Refresh();
            FocusOnNewFolder(mainFolderPath);
        }

        // Helper method to get the selected path or use the Assets folder as fallback
        private static string GetSelectedPathOrFallback()
        {
            string path = "Assets";

            foreach (Object obj in Selection.GetFiltered(typeof(Object), SelectionMode.Assets))
            {
                path = AssetDatabase.GetAssetPath(obj);
                if (!string.IsNullOrEmpty(path) && File.Exists(path))
                {
                    path = Path.GetDirectoryName(path);
                    break;
                }
            }
            return path;
        }
        private static void CreateSceneInFolder(string folderPath)
        {
            // Save the current active scene
            Scene currentScene = SceneManager.GetActiveScene();
            string currentScenePath = currentScene.path;

            // Path for the new scene
            string scenePath = Path.Combine(folderPath, "NewScene.unity");

            // Create a new empty scene
            Scene newScene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene);

            // Save the new scene to the specified path without opening it
            EditorSceneManager.SaveScene(newScene, scenePath);

            // Reopen the original scene to revert back to the current scene
            EditorSceneManager.OpenScene(currentScenePath, OpenSceneMode.Single);
        }
        // Method to focus on the newly created folder and allow renaming
        private static void FocusOnNewFolder(string folderPath)
        {
            // Get the relative path to the newly created folder
            string relativePath = folderPath.Substring(folderPath.IndexOf("Assets"));

            // Load the newly created folder as an Object
            Object folderObject = AssetDatabase.LoadAssetAtPath<Object>(relativePath);

            // Ping the object to highlight it in the Project window
            EditorGUIUtility.PingObject(folderObject);

            // Start renaming the folder
            Selection.activeObject = folderObject;

            EditorApplication.delayCall += () =>
            {
                // Trigger rename by selecting the object and simulating the rename action
                if (Selection.activeObject == folderObject)
                {
                    RenameSelectedObject();
                }
            };
        }

        private static void RenameSelectedObject()
        {
            // Focus the Project window to ensure the rename operation works
            EditorWindow projectWindow = EditorWindow.focusedWindow;
            projectWindow.Focus();

            // Send the rename command
            EditorApplication.delayCall += () =>
            {
                EditorWindow.focusedWindow.SendEvent(new Event { keyCode = KeyCode.F2, type = EventType.KeyDown });
            };
        }
    }
}
