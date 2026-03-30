using UnityEditor;
using UnityEngine;
using System.IO;
using System.Collections.Generic;

namespace Bonbongame.EditorConfig
{
    public class ScriptManagerWindow : EditorWindow
    {
        private List<ScriptInfo> scripts = new List<ScriptInfo>();
        private List<MonoScript> scriptsToSetNamespace = new List<MonoScript>();
        private string selectedFolder = "Assets/";
        private string namespaceName = "";

        private int scriptCount = 0;
        private Vector2 scrollListSetPosition;
        private Vector2 scrollListAddPosition;
        private enum ScriptType
        {
            MonoBehaviour,
            EditorWindow,
            EditorScript,
            ScriptableObject,
            Empty,
            CustomScript
        }

        private class ScriptInfo
        {
            public string scriptName = "NewScript";
            public string customScriptTypeName = "";
            public ScriptType scriptType = ScriptType.MonoBehaviour;
        }

        [MenuItem("BonBonGame/Create Script Manager %&#2", false, 2)]
        public static void ShowWindow()
        {
            GetWindow<ScriptManagerWindow>("Create Script Manager");
        }

        private void OnGUI()
        {
            GUILayout.Label("⇝⇜⇝⇜⇝⇜⇝⇜⇝⇜⇝⇜⇝⇜⇝⇜⇝⇜⇝⇜Scripts Create⇝⇜⇝⇜⇝⇜⇝⇜⇝⇜⇝⇜⇝⇜⇝⇜⇝⇜⇝⇜", new GUIStyle(GUI.skin.label) { alignment = TextAnchor.MiddleCenter, fontSize = 20 });

            selectedFolder = GetSelectedFolder();
            // Folder selection through drag and drop
            GUILayout.Label("Selected Folder: " + selectedFolder, EditorStyles.boldLabel);

            GUILayout.Label("Create New Scripts", EditorStyles.boldLabel);

            // Namespace field
            namespaceName = EditorGUILayout.TextField("Namespace", namespaceName);

            //if (scripts.Count == 0)
            //{
            //    AddNewScript();
            //}

            // Display the list of scripts
            GUILayout.BeginHorizontal();
            GUILayout.Label("Script List: ", EditorStyles.boldLabel);
            scriptCount = EditorGUILayout.IntField(scriptCount, new GUIStyle(GUI.skin.textField) { alignment = TextAnchor.MiddleCenter, fixedWidth = 35 });
            GUILayout.FlexibleSpace();
            if (GUILayout.Button("Remove List Script", GUILayout.Width(150)))
            {
                scripts.Clear();
                scriptCount = scripts.Count;
                GUI.FocusControl(null);
                Repaint();
            }
            GUILayout.EndHorizontal();

            if (scriptCount > 0 && scripts.Count < scriptCount)
                AddNewScript();
            if (scriptCount > 8)
                scrollListAddPosition = EditorGUILayout.BeginScrollView(scrollListAddPosition, GUILayout.MaxHeight(250));
            for (int i = 0; i < scripts.Count; i++)
            {
                GUILayout.BeginVertical("box");
                GUILayout.BeginHorizontal();
                GUILayout.Label("ScriptName " + (i + 1) + ":", EditorStyles.boldLabel);
                scripts[i].scriptName = EditorGUILayout.TextField(scripts[i].scriptName, GUILayout.MaxWidth(2048));
                scripts[i].scriptType = (ScriptType)EditorGUILayout.EnumPopup(scripts[i].scriptType, GUILayout.Width(150));
                if (scripts[i].scriptType == ScriptType.CustomScript)
                {
                    scripts[i].customScriptTypeName = EditorGUILayout.TextField(scripts[i].customScriptTypeName, GUILayout.Width(150));
                }
                if (GUILayout.Button("Remove Script", GUILayout.Width(150)))
                {
                    scripts.RemoveAt(i);
                    break;
                }
                GUILayout.FlexibleSpace();
                GUILayout.EndHorizontal();
                GUILayout.EndVertical();
            }
            if (scriptCount > 8)
                EditorGUILayout.EndScrollView();
            GUILayout.BeginHorizontal();
            GUILayout.FlexibleSpace();
            if (GUILayout.Button("-", GUILayout.Width(50)))
            {
                if (scripts.Count > 0)
                    scripts.RemoveAt(scripts.Count - 1);
                scriptCount = scripts.Count;
                GUI.FocusControl(null);
                Repaint();
            }
            if (GUILayout.Button("+", GUILayout.Width(50)))
            {
                AddNewScript();
                scriptCount = scripts.Count;
                GUI.FocusControl(null);
                Repaint();
            }

            GUILayout.EndHorizontal();

            if (GUILayout.Button("Create Scripts", new GUIStyle(GUI.skin.button) { fontSize = 15, alignment = TextAnchor.MiddleCenter, fixedHeight = 35 }))
            {
                if (scripts.Count > 0)
                    CreateScripts();
            }

            GUILayout.Space(50);
            GUILayout.Label("⇝⇜⇝⇜⇝⇜⇝⇜⇝⇜⇝⇜⇝⇜⇝⇜⇝⇜⇝⇜NameSpace Setter⇝⇜⇝⇜⇝⇜⇝⇜⇝⇜⇝⇜⇝⇜⇝⇜⇝⇜⇝⇜", new GUIStyle(GUI.skin.label) { alignment = TextAnchor.MiddleCenter, fontSize = 20 });
            Event evt = Event.current;
            Rect dropArea = GUILayoutUtility.GetRect(0.0f, 50.0f, GUILayout.ExpandWidth(true));

            GUIStyle textStyle = new GUIStyle(GUI.skin.box);
            textStyle.normal.textColor = new Color(1, 1, 0.5f, 1);
            textStyle.fontStyle = FontStyle.Bold;
            textStyle.fontSize = 15;
            textStyle.alignment = TextAnchor.MiddleCenter;
            GUI.Box(dropArea, "Drag and Drop Scripts Here To Set Namespace", textStyle);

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
                if (GUILayout.Button("Clear Scripts"))
                {
                    scriptsToSetNamespace.Clear();
                }
            }

            if (scriptsToSetNamespace.Count > 0)
            {
                GUILayout.Label("Scripts to process:", EditorStyles.boldLabel);
                scrollListSetPosition = EditorGUILayout.BeginScrollView(scrollListSetPosition, GUILayout.MaxHeight(250));
                foreach (MonoScript script in scriptsToSetNamespace)
                {
                    GUILayout.Label(script.name);
                }
                EditorGUILayout.EndScrollView();
            }
        }



        private static string GetSelectedFolder()
        {
            var selectedGUIDs = Selection.assetGUIDs;
            foreach (string guid in selectedGUIDs)
            {
                string path = AssetDatabase.GUIDToAssetPath(guid);
                if (AssetDatabase.IsValidFolder(path))
                {
                    return path;
                }
                else
                {
                    return GetSelectedPathOrFallback();
                }
            }
            return null;
        }
        private static string GetSelectedPathOrFallback()
        {
            var path = "Assets";

            var obj = Selection.activeObject;
            if (obj == null) return path;

            var assetPath = AssetDatabase.GetAssetPath(obj);
            if (string.IsNullOrEmpty(assetPath)) return path;

            if (Directory.Exists(assetPath))
            {
                path = assetPath;
            }
            else
            {
                path = Path.GetDirectoryName(assetPath);
            }

            return path;
        }
        private void AddNewScript()
        {
            scripts.Add(new ScriptInfo());
        }

        private void CreateScripts()
        {
            if (string.IsNullOrEmpty(selectedFolder) || !Directory.Exists(selectedFolder))
            {
                EditorUtility.DisplayDialog("Error", "Please select a valid folder.", "OK");
                return;
            }

            foreach (var script in scripts)
            {
                string folderPath = selectedFolder;

                // Create an Editor folder if the script type requires it
                if (script.scriptType == ScriptType.EditorScript || script.scriptType == ScriptType.EditorWindow)
                {
                    folderPath = Path.Combine(selectedFolder, "Editor");
                    if (!Directory.Exists(folderPath))
                    {
                        Directory.CreateDirectory(folderPath);
                    }
                }

                string filePath = Path.Combine(folderPath, script.scriptName + ".cs");

                if (File.Exists(filePath))
                {
                    EditorUtility.DisplayDialog("Error", "Script " + script.scriptName + " already exists!", "OK");
                    continue;
                }

                string scriptContent = GetScriptTemplate(script.scriptType);
                File.WriteAllText(filePath, scriptContent.Replace("NewScript", script.scriptName));
                if (script.scriptType == ScriptType.CustomScript)
                {
                    File.WriteAllText(filePath, scriptContent.Replace("NewScript : CustomScriptTypeName", script.scriptName + " : " + script.customScriptTypeName));
                }
                else
                {
                    File.WriteAllText(filePath, scriptContent.Replace("NewScript", script.scriptName));
                }
            }
            AssetDatabase.Refresh();
        }

        private string GetScriptTemplate(ScriptType scriptType)
        {
            string template = "";

            switch (scriptType)
            {
                case ScriptType.MonoBehaviour:
                    template = @"using UnityEngine;
using System.Collections;
using System.Collections.Generic;

" + GetNamespaceStart() + @"
    public class NewScript : MonoBehaviour
    {
        // Start is called before the first frame update
        void Start()
        {
        
        }

        // Update is called once per frame
        void Update()
        {
        
        }
    }
" + GetNamespaceEnd();
                    break;

                case ScriptType.EditorWindow:
                    template = @"using UnityEditor;
using UnityEngine;
using System.Collections;
using System.Collections.Generic;

" + GetNamespaceStart() + @"
    public class NewScript : EditorWindow
    {
        [MenuItem(""Window/NewScript"")]
        public static void ShowWindow()
        {
            GetWindow<NewScript>(""NewScript"");
        }

        private void OnGUI()
        {
            GUILayout.Label(""Hello, World!"", EditorStyles.boldLabel);
        }
    }
" + GetNamespaceEnd();
                    break;

                case ScriptType.EditorScript:
                    template = @"using UnityEditor;
using UnityEngine;
using System.Collections;
using System.Collections.Generic;

" + GetNamespaceStart() + @"
    [CustomEditor(typeof(MonoBehaviour), true)]
    public class NewScript : Editor
    {
        public override void OnInspectorGUI()
        {
            base.OnInspectorGUI();

            if (GUILayout.Button(""My Custom Button""))
            {
                Debug.Log(""Button clicked!"");
            }
        }
    }
" + GetNamespaceEnd();
                    break;
                case ScriptType.ScriptableObject:
                    template = @"using UnityEngine;
using System.Collections;
using System.Collections.Generic;

" + GetNamespaceStart() + @"
    [CreateAssetMenu(menuName = ""CustomScriptableObject/NewScript"")]
    public class NewScript : ScriptableObject
    {
        
    }
" + GetNamespaceEnd();
                    break;
                case ScriptType.Empty:
                    template = @"using UnityEngine;
using System.Collections;
using System.Collections.Generic;

" + GetNamespaceStart() + @"
    public class NewScript
    {
        
    }
" + GetNamespaceEnd();
                    break;

                case ScriptType.CustomScript:
                    template = @"using UnityEngine;
using System.Collections;
using System.Collections.Generic;

" + GetNamespaceStart() + @"
    public class NewScript : CustomScriptTypeName
    {
        
    }
" + GetNamespaceEnd();
                    break;
            }

            return template;
        }

        private string GetNamespaceStart()
        {
            if (string.IsNullOrEmpty(namespaceName))
            {
                return "";
            }

            return $"namespace {namespaceName}\n{{";
        }

        private string GetNamespaceEnd()
        {
            if (string.IsNullOrEmpty(namespaceName))
            {
                return "";
            }

            return "\n}";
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