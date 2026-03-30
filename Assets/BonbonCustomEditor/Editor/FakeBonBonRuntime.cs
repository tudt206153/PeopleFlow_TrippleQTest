
#if UNITY_EDITOR
using System.IO;
using UnityEditor;
#endif

namespace BBLogViewPluginEditor
{
#if UNITY_EDITOR
    public class FakeBonBonRuntimeEditor
    {
        [MenuItem("BonBonGame/FakeBonBonRuntime/Disable #&5")]
        private static void CommentFakeBonBonRuntime()
        {
            CommentDefine("FAKE_BONBON_RUNTIME");
            CommentDefine("BB_ADS_REMOVED");
            CommentDefine("BB_ADS_CREATED");
        }

        [MenuItem("BonBonGame/FakeBonBonRuntime/Enable No Ads #&6")]
        private static void UnCommentFakeBonBonRuntimeContainAds()
        {
            UnCommentDefine("FAKE_BONBON_RUNTIME");
            UnCommentDefine("BB_ADS_REMOVED");
            CommentDefine("BB_ADS_CREATED");

        }
        [MenuItem("BonBonGame/FakeBonBonRuntime/Enable Contain Ads #&7")]
        private static void UnCommentFakeBonBonRuntimeNoAds()
        {
            UnCommentDefine("FAKE_BONBON_RUNTIME");
            CommentDefine("BB_ADS_REMOVED");
            UnCommentDefine("BB_ADS_CREATED");
        }
        public static void CommentDefine(string defineName)
        {
            // Define the script path relative to the project
            string scriptPath = "Assets/4.MainScript/FakeBonBonRuntime.cs"; // Replace this with the actual path in your project.
            if (!File.Exists(scriptPath))
            {
                EditorUtility.DisplayDialog("Error", $"File not found at path: {scriptPath}", "OK");
                return;
            }

            // Read all lines from the file
            string[] lines = File.ReadAllLines(scriptPath);

            // Check if the define line exists and comment it
            bool updated = false;
            for (int i = 0; i < lines.Length; i++)
            {
                if (lines[i].Contains($"#define {defineName}") && !lines[i].TrimStart().StartsWith("//"))
                {
                    lines[i] = "//" + lines[i]; // Comment the line
                    updated = true;
                    break;
                }
            }

            if (!updated)
            {
                EditorUtility.DisplayDialog("Info", $"Line '#define {defineName}' is already commented or not found.", "OK");
                return;
            }

            // Write the updated lines back to the file
            File.WriteAllLines(scriptPath, lines);

            // Refresh the AssetDatabase to reflect changes
            AssetDatabase.Refresh();

            EditorUtility.DisplayDialog("Success", $"'{defineName}' has been commented successfully.", "OK");
        }
        public static void UnCommentDefine(string defineName)
        {
            // Define the script path relative to the project
            string scriptPath = "Assets/4.MainScript/FakeBonBonRuntime.cs"; // Replace this with the actual path in your project.
            if (!File.Exists(scriptPath))
            {
                EditorUtility.DisplayDialog("Error", $"File not found at path: {scriptPath}", "OK");
                return;
            }

            // Read all lines from the file
            string[] lines = File.ReadAllLines(scriptPath);

            // Check if the define line exists and uncomment it
            bool updated = false;
            for (int i = 0; i < lines.Length; i++)
            {
                if (lines[i].Contains($"#define {defineName}") && lines[i].TrimStart().StartsWith("//"))
                {
                    lines[i] = lines[i].Replace("//", ""); // Uncomment the line
                    updated = true;
                    break;
                }
            }

            if (!updated)
            {
                EditorUtility.DisplayDialog("Info", $"Line '#define {defineName}' is already uncommented or not found.", "OK");
                return;
            }

            // Write the updated lines back to the file
            File.WriteAllLines(scriptPath, lines);

            // Refresh the AssetDatabase to reflect changes
            AssetDatabase.Refresh();

            EditorUtility.DisplayDialog("Success", $"'{defineName}' has been uncommented successfully.", "OK");
        }
    }
#endif
}

