//#define BB_LOG_VIEW_MANAGER

using System.Collections;
using System.Collections.Generic;
using UnityEngine;
namespace BBLogViewPlugin
{
    public class BBLogViewManager : MonoBehaviour
    {
        public static BBLogViewManager instance;
        public string log = "";
        private void Awake()
        {
            if (instance == null)
            {
                instance = this;
                DontDestroyOnLoad(gameObject);
            }
            else
            {
                Destroy(gameObject);
            }
        }
        public void Log(string message)
        {
            log = message;
        }
#if BB_LOG_VIEW_MANAGER
        
        
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
        static void Initialize()
        {
            CreateBBLogViewManager();
        }

        private static void CreateBBLogViewManager()
        {
            var bbLogViewManager = GameObject.Find("BBLogViewManager");
            if (bbLogViewManager != null)
            {
                // If the BonBonRuntime object already exists, we skip creating a new one.
                Debug.LogError("BBLogViewManager object already exists in the scene. Skipping creation.");
                return;
            }
            GameObject bbLogViewManagerRuntime = new GameObject("BBLogViewManager");
            bbLogViewManagerRuntime.AddComponent<BBLogViewManager>();
            Debug.LogError("BBLogViewManager object created for Android device");
        }

        
        
        void OnGUI()
        {
            // Display the log in a GUI Text label
            if (string.IsNullOrEmpty(log))
            {
                return; // No log to display
            }
            GUIStyle style = new GUIStyle();
            style.fontSize = 75;
            style.normal.textColor = Color.red;
            style.wordWrap = true;
            style.alignment = TextAnchor.UpperLeft;
            Rect rect = new Rect(100, 150, Screen.width - 20, Screen.height - 20);
            GUI.Label(rect, log, style);

        }
#endif
    }
}
