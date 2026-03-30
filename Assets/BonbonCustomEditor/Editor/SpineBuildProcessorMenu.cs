using System.IO;
using UnityEditor;
namespace Bonbongame.EditorConfig
{
    public class SpineBuildProcessorMenu
    {
        [MenuItem("BonBonGame/SPINE_BUILD_PROCESS/Off Spine build processor")]
        private static void CommentHasOnPostprocessPrefab()
        {
            // Define the script path relative to the project
            string scriptPath = "Assets/Spine/Editor/spine-unity/Editor/Utility/SpineBuildProcessor.cs"; // Replace this with the actual path in your project.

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
                if (lines[i].Contains("#define HAS_ON_POSTPROCESS_PREFAB") && !lines[i].TrimStart().StartsWith("//"))
                {
                    lines[i] = "//" + lines[i]; // Comment the line
                    updated = true;
                    break;
                }
            }

            if (!updated)
            {
                EditorUtility.DisplayDialog("Info", "Line '#define HAS_ON_POSTPROCESS_PREFAB' is already commented or not found.", "OK");
                return;
            }

            // Write the updated lines back to the file
            File.WriteAllLines(scriptPath, lines);

            // Refresh the AssetDatabase to reflect changes
            AssetDatabase.Refresh();

            EditorUtility.DisplayDialog("Success", "'#define HAS_ON_POSTPROCESS_PREFAB' has been commented successfully.", "OK");
        }
        [MenuItem("BonBonGame/SPINE_BUILD_PROCESS/On Spine build processor")]
        private static void UnCommentHasOnPostprocessPrefab()
        {
            // Define the script path relative to the project
            string scriptPath = "Assets/Spine/Editor/spine-unity/Editor/Utility/SpineBuildProcessor.cs"; // Replace this with the actual path in your project.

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
                if (lines[i].Contains("#define HAS_ON_POSTPROCESS_PREFAB") && lines[i].TrimStart().StartsWith("//"))
                {
                    lines[i] = lines[i].Replace("//", ""); // Uncomment the line
                    updated = true;
                    break;
                }
            }

            if (!updated)
            {
                EditorUtility.DisplayDialog("Info", "Line '#define HAS_ON_POSTPROCESS_PREFAB' is already uncommented or not found.", "OK");
                return;
            }

            // Write the updated lines back to the file
            File.WriteAllLines(scriptPath, lines);

            // Refresh the AssetDatabase to reflect changes
            AssetDatabase.Refresh();

            EditorUtility.DisplayDialog("Success", "'#define HAS_ON_POSTPROCESS_PREFAB' has been uncommented successfully.", "OK");
        }
    }
}
