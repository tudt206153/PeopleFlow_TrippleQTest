using UnityEditor;
using UnityEngine;
using System.IO;
namespace Bonbongame.EditorConfig
{
    [InitializeOnLoad]
    public class SaveToSelectionFolder : MonoBehaviour
    {
        // The folder where the selected objects will be saved
        private static string selectionFolder = "Assets/SelectionFolder";
        static SaveToSelectionFolder()
        {
            // Subscribe to the project window GUI event
            EditorApplication.projectWindowItemOnGUI += OnProjectWindowItemGUI;
        }
        private static void OnProjectWindowItemGUI(string guid, Rect selectionRect)
        {
            // Check for a mouse click within the project window
            if (Event.current.type == EventType.MouseDown && Event.current.button == 0)
            {
                if (selectionRect.Contains(Event.current.mousePosition))
                {
                    // Get the selected object path
                    string path = AssetDatabase.GUIDToAssetPath(guid);
                    if (AssetDatabase.IsValidFolder(path))
                    {
                        
                        selectionFolder = path;
                        Debug.Log(selectionFolder);
                    }
                    else
                    {
                        Debug.Log("Not a folder");
                    }
                } 
            }
        }

        // Right-click context menu item that appears when you right-click on the object in the scene or hierarchy
        [ContextMenu("Save To Selection Folder")]
        static void SaveObjectToSelectionFolder()
        {
            // Get the selected GameObject in the Editor
            GameObject selectedObject = Selection.activeGameObject;

            // Check if there is a selected object
            if (selectedObject == null)
            {
                Debug.LogError("No object selected to save!");
                return;
            }
            if (string.IsNullOrEmpty(selectionFolder) || !Directory.Exists(selectionFolder))
            {
                EditorUtility.DisplayDialog("Error", "Please select a valid folder.", "OK");
                return;
            }
            // Create the folder if it doesn't exist
            //if (!AssetDatabase.IsValidFolder(selectionFolder))
            //{
            //    Directory.CreateDirectory(selectionFolder);
            //    AssetDatabase.Refresh();  // Refresh the AssetDatabase to recognize the new folder
            //}

            // Create a unique asset name for the object
            string uniqueName = AssetDatabase.GenerateUniqueAssetPath(selectionFolder + "/" + selectedObject.name + ".prefab");

            // Save the object as a prefab in the folder
            PrefabUtility.SaveAsPrefabAsset(selectedObject, uniqueName);

            // Log the saved object
            Debug.Log($"Object '{selectedObject.name}' saved to {uniqueName}");
        }
        [MenuItem("GameObject/Save To Selection Folder", false, -1)]
        static void SaveToSelectionFolderContextMenu()
        {
            SaveObjectToSelectionFolder();
        }

        // Validate the context menu to ensure it's enabled only when a GameObject is selected
        [MenuItem("GameObject/Save To Selection Folder", true)]
        static bool ValidateSaveToSelectionFolderContextMenu()
        {
            return Selection.activeGameObject != null;
        }
    }
}
