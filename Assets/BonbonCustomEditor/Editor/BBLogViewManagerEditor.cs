using System.Collections;
using System.Collections.Generic;
using UnityEngine;
#if UNITY_EDITOR
using System.IO;
using UnityEditor;
#endif
namespace Bonbongame.EditorConfig
{
#if UNITY_EDITOR
    public class BBLogViewManagerEditor
    {
        [MenuItem("BonBonGame/BB_LOG_VIEW_MANAGER/Disable Log #&8", false, 100)]
        private static void CommentHasOnPostprocessPrefab()
        {
            // Define the script path relative to the project
            string scriptPath = "Assets/BonbonCustomEditor/Plugins/BBLogViewManager.cs"; // Replace this with the actual path in your project.

            if (!File.Exists(scriptPath))
            {
                EditorUtility.DisplayDialog("Error", $"File not found at path: {scriptPath}", "OK");
                return;
            }

            // Read all lines from the file
            string[] lines = File.ReadAllLines(scriptPath);

            // Check if the #define HAS_ON_POSTPROCESS_PREFAB line exists and comment it
            bool updated = false;
            for (int i = 0; i < lines.Length; i++)
            {
                if (lines[i].Contains("#define BB_LOG_VIEW_MANAGER") && !lines[i].TrimStart().StartsWith("//"))
                {
                    lines[i] = "//" + lines[i]; // Comment the line
                    updated = true;
                    break;
                }
            }

            if (!updated)
            {
                EditorUtility.DisplayDialog("Info", "Line '#define BB_LOG_VIEW_MANAGER' is already commented or not found.", "OK");
                return;
            }

            // Write the updated lines back to the file
            File.WriteAllLines(scriptPath, lines);

            // Refresh the AssetDatabase to reflect changes
            AssetDatabase.Refresh();

            EditorUtility.DisplayDialog("Success", "'#define BB_LOG_VIEW_MANAGER' has been commented successfully.", "OK");
        }
        [MenuItem("BonBonGame/BB_LOG_VIEW_MANAGER/Enable Log #&9", false, 100)]
        private static void UnCommentHasOnPostprocessPrefab()
        {
            // Define the script path relative to the project
            string scriptPath = "Assets/BonbonCustomEditor/Plugins/BBLogViewManager.cs"; // Replace this with the actual path in your project.

            if (!File.Exists(scriptPath))
            {
                EditorUtility.DisplayDialog("Error", $"File not found at path: {scriptPath}", "OK");
                return;
            }

            // Read all lines from the file
            string[] lines = File.ReadAllLines(scriptPath);

            // Check if the #define HAS_ON_POSTPROCESS_PREFAB line exists and uncomment it
            bool updated = false;
            for (int i = 0; i < lines.Length; i++)
            {
                if (lines[i].Contains("#define BB_LOG_VIEW_MANAGER") && lines[i].TrimStart().StartsWith("//"))
                {
                    lines[i] = lines[i].Replace("//", ""); // Uncomment the line
                    updated = true;
                    break;
                }
            }

            if (!updated)
            {
                EditorUtility.DisplayDialog("Info", "Line '#define BB_LOG_VIEW_MANAGER' is already uncommented or not found.", "OK");
                return;
            }

            // Write the updated lines back to the file
            File.WriteAllLines(scriptPath, lines);

            // Refresh the AssetDatabase to reflect changes
            AssetDatabase.Refresh();

            EditorUtility.DisplayDialog("Success", "'#define BB_LOG_VIEW_MANAGER' has been uncommented successfully.", "OK");
        }
    }
#endif
}
