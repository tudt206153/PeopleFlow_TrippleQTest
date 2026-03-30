using System.Collections;
using System.Collections.Generic;
using System.IO;
using Unity.Plastic.Newtonsoft.Json;
using Unity.Plastic.Newtonsoft.Json.Linq;
using UnityEditor;
using UnityEngine;
namespace Bonbongame.EditorConfig
{
    public class JsonMinifyEditor : EditorWindow
    {
        private List<string> jsonFilePaths = new List<string>();
        private Vector2 scrollPosition;
        [MenuItem("BonBonGame/JSON Minifier")]
        public static void ShowWindow()
        {
            EditorWindow.GetWindow(typeof(JsonMinifyEditor), false, "JSON Minifier");
        }

        private void OnGUI()
        {
            GUILayout.Label("Drag & Drop JSON files or folders containing JSON files", EditorStyles.boldLabel);

            // Create a custom drop area with larger text and centered alignment
            Rect dropArea = GUILayoutUtility.GetRect(0.0f, 50.0f, GUILayout.ExpandWidth(true));
            GUI.Box(dropArea, "Drop JSON Files or Folders Here", new GUIStyle(GUI.skin.box)
            {
                alignment = TextAnchor.MiddleCenter,
                fontSize = 20
            });

            // Handle drag-and-drop events
            Event evt = Event.current;
            if (evt.type == EventType.DragUpdated || evt.type == EventType.DragPerform)
            {
                if (dropArea.Contains(evt.mousePosition))
                {
                    DragAndDrop.visualMode = DragAndDropVisualMode.Copy;

                    if (evt.type == EventType.DragPerform)
                    {
                        DragAndDrop.AcceptDrag();
                        foreach (Object draggedObject in DragAndDrop.objectReferences)
                        {
                            string path = AssetDatabase.GetAssetPath(draggedObject);

                            if (Directory.Exists(path))
                            {
                                // If it's a folder, add all the JSON files from the folder (and subfolders)
                                AddJsonFilesFromFolder(path);
                            }
                            else if (File.Exists(path) && path.EndsWith(".json"))
                            {
                                // If it's a JSON file, add it directly to the list
                                jsonFilePaths.Add(path);
                            }
                        }
                        Event.current.Use();
                    }
                }
            }

            // Display the list of dragged files
            if (jsonFilePaths.Count > 0)
            {
                if (GUILayout.Button("Minify JSON Files"))
                {
                    ProcessJsonFiles();
                }
                if (GUILayout.Button("Clear JSON Files"))
                {
                    jsonFilePaths.Clear();
                }
                scrollPosition = GUILayout.BeginScrollView(scrollPosition);
                GUILayout.Label("Files to Minify:", EditorStyles.boldLabel);
                foreach (string filePath in jsonFilePaths)
                {
                    GUILayout.Label(Path.GetFileName(filePath));
                }
                GUILayout.EndScrollView();
            }

            GUILayout.Space(20);
        }

        // Recursively add all JSON files from a folder
        private void AddJsonFilesFromFolder(string folderPath)
        {
            string[] jsonFiles = Directory.GetFiles(folderPath, "*.json", SearchOption.AllDirectories);
            foreach (string jsonFile in jsonFiles)
            {
                if (!jsonFilePaths.Contains(jsonFile))  // Avoid duplicates
                {
                    jsonFilePaths.Add(jsonFile);
                }
            }
        }

        // Process all JSON files (minify)
        private void ProcessJsonFiles()
        {
            foreach (string filePath in jsonFilePaths)
            {
                MinifyJsonFile(filePath);
            }
        }

        private void MinifyJsonFile(string filePath)
        {
            if (!string.IsNullOrEmpty(filePath))
            {
                TextAsset jsonAsset =
                                     AssetDatabase.LoadAssetAtPath<TextAsset>(filePath);
                JObject jsonObject = JObject.Parse(jsonAsset.text);
                // Minify JSON content
                string minifiedJson = JsonConvert.SerializeObject(jsonObject, Formatting.None);
                File.WriteAllText(filePath, minifiedJson);
                AssetDatabase.ImportAsset(filePath, ImportAssetOptions.ForceUpdate);
            }
        }

        [MenuItem("Assets/BonBonGame/Minify JSON", false, 1)]
        private static void MinifySelectedJsonFile()
        {
            string path = AssetDatabase.GetAssetPath(Selection.activeObject);

            if (Path.GetExtension(path) != ".json")
            {
                EditorUtility.DisplayDialog("Error", "Please select a valid JSON file.", "OK");
                return;
            }

            if (!string.IsNullOrEmpty(path))
            {
                TextAsset jsonAsset =
                                     AssetDatabase.LoadAssetAtPath<TextAsset>(path);
                JObject jsonObject = JObject.Parse(jsonAsset.text);
                // Minify JSON content
                string minifiedJson = JsonConvert.SerializeObject(jsonObject, Formatting.None);
                File.WriteAllText(path, minifiedJson);
                AssetDatabase.ImportAsset(path, ImportAssetOptions.ForceUpdate);
            }
        }
    }
}
