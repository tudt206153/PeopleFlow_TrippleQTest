using System.Collections;
using System.Collections.Generic;
using UnityEditor;
using UnityEditor.Build.Reporting;
using UnityEngine;

namespace Bonbongame.EditorConfig
{
    public class ShortcutKeyConfigEditor : EditorWindow
    {
        [MenuItem("BonBonGame/ShortcutKey/ClearPlayerPref %#z")]
        public static void ClearPref()
        {
            Debug.Log("------------------------ClearAllPref-----------------------");
            aClickCount = 0;
            PlayerPrefs.DeleteAll();
        }

        [MenuItem("BonBonGame/ShortcutKey/UnpackPrefabComplete %#x")]
        public static void UnpackAll()
        {
            Debug.Log("------------------------UnpackComplete-----------------------");
            foreach (Transform transform in Selection.transforms)
            {
                RectTransform t = transform as RectTransform;

                PrefabUtility.UnpackPrefabInstance(transform.gameObject, PrefabUnpackMode.Completely,
                    InteractionMode.UserAction);
            }
        }

        [MenuItem("BonBonGame/ShortcutKey/UnpackPrefab #x")]
        public static void Unpack()
        {
            Debug.Log("------------------------Unpack-----------------------");
            foreach (Transform transform in Selection.transforms)
            {
                RectTransform t = transform as RectTransform;

                PrefabUtility.UnpackPrefabInstance(transform.gameObject, PrefabUnpackMode.OutermostRoot,
                    InteractionMode.UserAction);
            }
        }

        [MenuItem("BonBonGame/ShortcutKey/ClearConsole %#q")]
        public static void ClearConsole()
        {
            var assembly = System.Reflection.Assembly.GetAssembly(typeof(SceneView));
            var type = assembly.GetType("UnityEditor.LogEntries");
            var method = type.GetMethod("Clear");
            method.Invoke(new object(), null);
            Debug.Log("------------------------ClearConsole-----------------------");
        }

        [MenuItem("BonBonGame/ShortcutKey/Open Statistics _2")]
        static void OpenStats()
        {
            var gameView = EditorWindow.GetWindow(System.Type.GetType("UnityEditor.GameView,UnityEditor"));
            var statsButton = typeof(EditorWindow).Assembly.GetType("UnityEditor.GameView")
                .GetField("m_Stats",
                    System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.NonPublic);

            bool isStatsVisible = (bool)statsButton.GetValue(gameView);

            // Toggle the visibility of the statistics window
            statsButton.SetValue(gameView, !isStatsVisible);
        }


        [MenuItem("BonBonGame/ShortcutKey/TimeScale Up %#u")]
        static void UpTimeScale()
        {
            if (EditorApplication.isPlaying)
                if (Time.timeScale <= 10)
                    Time.timeScale += 1;
        }

        [MenuItem("BonBonGame/ShortcutKey/TimeScale Down %#d")]
        static void DownTimeScale()
        {
            if (EditorApplication.isPlaying)
                if (Time.timeScale >= 0)
                    Time.timeScale -= 1;
        }


        private static int aClickCount = 0;

        static void TriggerBuild()
        {
            Debug.Log("------------------------Triple A Build Triggered-----------------------");

            // Build for the current target platform
            BuildPlayerOptions buildPlayerOptions = new BuildPlayerOptions();
            buildPlayerOptions.scenes = GetEnabledScenes();
            buildPlayerOptions.locationPathName = GetBuildPath();
            buildPlayerOptions.target = EditorUserBuildSettings.activeBuildTarget;
            buildPlayerOptions.options = BuildOptions.None;
            if (string.IsNullOrEmpty(buildPlayerOptions.locationPathName))
            {
                Debug.LogError("Build path is not set. Please set the build path in BuildTriggerData.");
                return;
            }
            BuildReport report = BuildPipeline.BuildPlayer(buildPlayerOptions);

            if (report.summary.result == BuildResult.Succeeded)
            {
                Debug.Log("Build succeeded: " + report.summary.totalSize + " bytes");
            }
            else
            {
                Debug.LogError("Build failed");
            }
        }

        static string[] GetEnabledScenes()
        {
            List<string> scenes = new List<string>();
            foreach (EditorBuildSettingsScene scene in EditorBuildSettings.scenes)
            {
                if (scene.enabled)
                    scenes.Add(scene.path);
            }
            return scenes.ToArray();
        }

        static string GetBuildPath()
        {
            BuildTriggerData buildTriggerData = Resources.Load<BuildTriggerData>("BuildTrigger/BuildTriggerData");
            switch (EditorUserBuildSettings.activeBuildTarget)
            {
                case BuildTarget.StandaloneWindows:
                case BuildTarget.StandaloneWindows64:
                    return buildTriggerData.path + "/" + buildTriggerData.buildName + ".exe";
                case BuildTarget.Android:
                    return buildTriggerData.path + "/" + buildTriggerData.buildName + ".apk";
                case BuildTarget.iOS:
                    return buildTriggerData.path + "iOS/";
                default:
                    return "";
            }
        }

        [MenuItem("BonBonGame/ShortcutKey/Toggle Inspector Debug Mode %&d")]
        public static void ToggleInspectorDebugMode()
        {
            // Get the Inspector window type
            var inspectorType = typeof(Editor).Assembly.GetType("UnityEditor.InspectorWindow");
            var inspectorWindow = EditorWindow.GetWindow(inspectorType);

            if (inspectorWindow != null)
            {
                // Get the current mode field
                var modeField = inspectorType.GetField("m_InspectorMode",
                    System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.NonPublic);

                if (modeField != null)
                {
                    var currentMode = (InspectorMode)modeField.GetValue(inspectorWindow);
                    var newMode = currentMode == InspectorMode.Normal ? InspectorMode.Debug : InspectorMode.Normal;

                    // Set the new mode using the SetMode method
                    var setModeMethod = inspectorType.GetMethod("SetMode",
                        System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.NonPublic);

                    if (setModeMethod != null)
                    {
                        setModeMethod.Invoke(inspectorWindow, new object[] { newMode });
                        Debug.Log($"------------------------Inspector Mode: {newMode}-----------------------");
                    }
                }
            }
        }

        [MenuItem("BonBonGame/ShortcutKey/SetKeyStore _1")]
        public static void SetCustomKeystore()
        {

            //load the BuildTriggerData asset from the resources folder
            BuildTriggerData buildTriggerData = Resources.Load<BuildTriggerData>("BuildTrigger/BuildTriggerData");
            Debug.Log("Loading BuildTriggerData from Resources: " + buildTriggerData);

            if (buildTriggerData.useKeystore && aClickCount < 1)
            {
                PlayerSettings.Android.keystorePass = buildTriggerData.keystorePass;
                PlayerSettings.Android.keyaliasName = buildTriggerData.keyaliasName;
                PlayerSettings.Android.keyaliasPass = buildTriggerData.keyaliasPass;
                Debug.Log("------------------------SetKey-----------------------");
            }
            aClickCount++;
            Debug.Log($"A Click Count: {aClickCount}");
            if (aClickCount >= 5 && !string.IsNullOrEmpty(buildTriggerData.buildName))
            {
                Debug.Log("------------------------Trigger Build-----------------------");
                aClickCount = 0;
                TriggerBuild();
            }
        }
    }

}