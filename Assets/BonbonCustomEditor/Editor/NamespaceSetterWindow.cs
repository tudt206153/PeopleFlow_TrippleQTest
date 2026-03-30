using UnityEditor;
using UnityEngine;
using System.Collections.Generic;
using System.IO;
using System.Text.RegularExpressions;
namespace Bonbongame.EditorConfig
{
    public class NamespaceSetterWindow : EditorWindow
    {
        private List<MonoScript> scriptsToSetNamespace = new List<MonoScript>();
        private string namespaceName = "DefaultNamespace";
        private Vector2 scrollPosition;
        [MenuItem("BonBonGame/Namespace Setter %&#8", false, 8)]
        public static void ShowWindow()
        {
            GetWindow<NamespaceSetterWindow>("Namespace Setter");
        }

        private void OnGUI()
        {
            scrollPosition = EditorGUILayout.BeginScrollView(scrollPosition);
            GUILayout.Label("Set Namespace for Multiple Scripts", EditorStyles.boldLabel);

            namespaceName = EditorGUILayout.TextField("Namespace", namespaceName);
            Event evt = Event.current;
            Rect dropArea = GUILayoutUtility.GetRect(0.0f, 50.0f, GUILayout.ExpandWidth(true));
            GUI.Box(dropArea, "Drag and Drop Scripts Here", new GUIStyle(GUI.skin.box) { alignment = TextAnchor.MiddleCenter, fontSize = 25 });

            switch (evt.type)
            {
                case EventType.DragUpdated:
                case EventType.DragPerform:
                    if (!dropArea.Contains(evt.mousePosition))
                        return;

                    DragAndDrop.visualMode = DragAndDropVisualMode.Copy;

                    if (evt.type == EventType.DragPerform)
                    {
                        DragAndDrop.AcceptDrag();

                        foreach (Object draggedObject in DragAndDrop.objectReferences)
                        {
                            MonoScript script = draggedObject as MonoScript;
                            if (script != null && !scriptsToSetNamespace.Contains(script))
                            {
                                scriptsToSetNamespace.Add(script);
                            }
                        }
                    }
                    Event.current.Use();
                    break;
            }

            if (scriptsToSetNamespace.Count > 0)
            {
                if (GUILayout.Button("Set Namespace"))
                {
                    SetNamespace();
                }
            }
            if (GUILayout.Button("Clear Scripts"))
            {
                scriptsToSetNamespace.Clear();
            }
            if (scriptsToSetNamespace.Count > 0)
            {
                GUILayout.Label("Scripts to process:", EditorStyles.boldLabel);
                foreach (MonoScript script in scriptsToSetNamespace)
                {
                    GUILayout.Label(script.name);
                }
            }
            EditorGUILayout.EndScrollView();
        }

        private void SetNamespace()
        {
            foreach (MonoScript script in scriptsToSetNamespace)
            {
                string path = AssetDatabase.GetAssetPath(script);
                string[] lines = File.ReadAllLines(path);
                List<string> updatedLines = new List<string>();
                bool namespaceFound = false;
                bool insideNamespace = false;
                int lastUsingIndex = -1;
                string currentNamespace = null;

                // Find the last using directive and check for existing namespace
                for (int i = 0; i < lines.Length; i++)
                {
                    if (lines[i].Trim().StartsWith("using"))
                    {
                        lastUsingIndex = i;
                    }
                    else if (lines[i].Trim().StartsWith("namespace"))
                    {
                        namespaceFound = true;
                        currentNamespace = lines[i].Trim();
                        if (currentNamespace != $"namespace {namespaceName}")
                        {
                            updatedLines.Add($"namespace {namespaceName}");
                        }
                        else
                        {
                            updatedLines.Add(lines[i]);
                        }
                        insideNamespace = true;
                        continue;
                    }

                    if (insideNamespace && lines[i].Trim() == "}")
                    {
                        insideNamespace = false;
                        updatedLines.Add("}");
                        continue;
                    }

                    if (insideNamespace)
                    {
                        updatedLines.Add("    " + lines[i].TrimStart());
                    }
                    else
                    {
                        updatedLines.Add(lines[i]);
                    }
                }

                // If no namespace was found, add it after the last using directive
                if (!namespaceFound)
                {
                    updatedLines.Insert(lastUsingIndex + 1, $"namespace {namespaceName}");
                    updatedLines.Insert(lastUsingIndex + 2, "{");
                    updatedLines.Add("}");
                }

                // Remove any blank lines immediately after the opening '{' of the namespace
                for (int i = 0; i < updatedLines.Count - 1; i++)
                {
                    if (updatedLines[i].StartsWith($"namespace {namespaceName}") || updatedLines[i].Trim() == "{")
                    {
                        while (i + 1 < updatedLines.Count && string.IsNullOrWhiteSpace(updatedLines[i + 1]))
                        {
                            updatedLines.RemoveAt(i + 1);
                        }
                    }
                }

                File.WriteAllLines(path, updatedLines.ToArray());
                AssetDatabase.Refresh();
            }
        }
    }
}
