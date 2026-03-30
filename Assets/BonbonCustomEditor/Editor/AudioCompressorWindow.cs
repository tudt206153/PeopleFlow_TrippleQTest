using UnityEngine;
using UnityEditor;
using System.IO;
using System.Collections.Generic;
using System;
namespace Bonbongame.EditorConfig
{
    public class AudioCompressorWindow : EditorWindow
    {
        private List<AudioClip> audioClips = new List<AudioClip>();
        private List<string> folders = new List<string>();

        private AudioCompressionFormat compressionFormat = AudioCompressionFormat.Vorbis;
        private AudioClipLoadType loadType = AudioClipLoadType.DecompressOnLoad;
        private int quality = 50;

        private bool overrideAndroid = true;
        private bool overrideIOS = false;

        private AudioCompressionFormat androidCompressionFormat = AudioCompressionFormat.Vorbis;
        private AudioClipLoadType androidLoadType = AudioClipLoadType.DecompressOnLoad;
        private int androidQuality = 80;

        private AudioCompressionFormat iOSCompressionFormat = AudioCompressionFormat.Vorbis;
        private AudioClipLoadType iOSLoadType = AudioClipLoadType.DecompressOnLoad;
        private int iOSQuality = 80;

        private int samplingRate = -1;  // Default sampling rate

        private readonly int[] samplingRates = new int[] { -1, 8000, 11025, 22050, 32000, 44100, 48000 };  // Common sampling rates

        [MenuItem("BonBonGame/Audio Compressor %&#6", false, 6)]
        public static void ShowWindow()
        {
            GetWindow<AudioCompressorWindow>("Audio Compressor");
        }

        private void OnGUI()
        {
            GUILayout.Label("Drag and Drop Audio Clips or Folders", EditorStyles.boldLabel);
            // Drag and drop area for folders
            // Drag and drop area for audio clips
            CombinedDragAndDropArea("Drag Audio Clips or Folders Here", HandleDroppedItems);

            GUILayout.Space(10);

            // Sampling rate selection
            GUILayout.Label("Sampling Rate", EditorStyles.boldLabel);
            int selectedSamplingRate = EditorGUILayout.Popup("Sampling Rate", Array.IndexOf(samplingRates, samplingRate), Array.ConvertAll(samplingRates, item => item.ToString() == "-1" ? "Default" : item.ToString() + " Hz"));
            if (selectedSamplingRate >= 0)
            {
                samplingRate = samplingRates[selectedSamplingRate];
            }

            GUILayout.Space(10);

            // Android override settings
            overrideAndroid = EditorGUILayout.BeginToggleGroup("Override for Android", overrideAndroid);
            androidCompressionFormat = (AudioCompressionFormat)EditorGUILayout.EnumPopup("Android Compression Format", androidCompressionFormat);
            androidLoadType = (AudioClipLoadType)EditorGUILayout.EnumPopup("Android Load Type", androidLoadType);
            androidQuality = EditorGUILayout.IntSlider("Android Quality (0-100)", androidQuality, 0, 100);
            EditorGUILayout.EndToggleGroup();

            GUILayout.Space(10);

            // iOS override settings
            overrideIOS = EditorGUILayout.BeginToggleGroup("Override for iOS", overrideIOS);
            iOSCompressionFormat = (AudioCompressionFormat)EditorGUILayout.EnumPopup("iOS Compression Format", iOSCompressionFormat);
            iOSLoadType = (AudioClipLoadType)EditorGUILayout.EnumPopup("iOS Load Type", iOSLoadType);
            iOSQuality = EditorGUILayout.IntSlider("iOS Quality (0-100)", iOSQuality, 0, 100);
            EditorGUILayout.EndToggleGroup();

            GUILayout.Space(10);

            // Compress Button
            if (GUILayout.Button("Compress Audio"))
            {
                CompressAudio();
            }

            if (GUILayout.Button("Clear List"))
            {
                audioClips.Clear();
                folders.Clear();
            }

            // Display current list of files to be compressed
            GUILayout.Label("Files to Compress", EditorStyles.boldLabel);
            foreach (var clip in audioClips)
            {
                GUILayout.Label(clip.name);
            }
            foreach (var folder in folders)
            {
                GUILayout.Label(folder);
            }
        }

        private void CombinedDragAndDropArea(string message, System.Action<string[]> handleDroppedItems)
        {
            GUILayout.Box(message, GUILayout.Height(50), GUILayout.ExpandWidth(true));

            var evt = Event.current;
            var dropArea = GUILayoutUtility.GetLastRect();

            if (evt.type == EventType.DragUpdated || evt.type == EventType.DragPerform)
            {
                if (!dropArea.Contains(evt.mousePosition))
                    return;

                DragAndDrop.visualMode = DragAndDropVisualMode.Copy;

                if (evt.type == EventType.DragPerform)
                {
                    DragAndDrop.AcceptDrag();

                    var droppedItems = DragAndDrop.paths;
                    handleDroppedItems(droppedItems);
                }
            }
        }

        private void HandleDroppedItems(string[] paths)
        {
            foreach (var path in paths)
            {
                if (Directory.Exists(path))
                {
                    AddFolder(path);
                }
                else if (File.Exists(path))
                {
                    AddAudioClip(path);
                }
            }
        }

        private void AddAudioClip(string path)
        {
            if (path.EndsWith(".wav") || path.EndsWith(".mp3") || path.EndsWith(".ogg"))
            {
                var clip = AssetDatabase.LoadAssetAtPath<AudioClip>(path);
                if (clip != null)
                {
                    audioClips.Add(clip);
                }
            }
        }

        private void AddFolder(string path)
        {
            folders.Add(path);
        }

        private void CompressAudio()
        {
            foreach (var clip in audioClips)
            {
                CompressAudioClip(clip);
            }

            foreach (var folder in folders)
            {
                var files = Directory.GetFiles(folder, "*.*", SearchOption.AllDirectories);
                foreach (var file in files)
                {
                    if (file.EndsWith(".wav") || file.EndsWith(".mp3") || file.EndsWith(".ogg"))
                    {
                        var clip = AssetDatabase.LoadAssetAtPath<AudioClip>(file);
                        if (clip != null)
                        {
                            CompressAudioClip(clip);
                        }
                    }
                }
            }

            AssetDatabase.SaveAssets();
            AssetDatabase.Refresh();
        }

        private void CompressAudioClip(AudioClip clip)
        {
            var path = AssetDatabase.GetAssetPath(clip);
            var importer = AssetImporter.GetAtPath(path) as AudioImporter;

            if (importer != null)
            {
                // Default settings
                var settings = importer.defaultSampleSettings;
                settings.compressionFormat = compressionFormat;
                settings.loadType = loadType;
                settings.quality = quality / 100f;
                if (samplingRate != -1)
                {
                    settings.sampleRateSetting = AudioSampleRateSetting.OverrideSampleRate;
                    settings.sampleRateOverride = (uint)samplingRate;
                }
                else
                {
                    settings.sampleRateSetting = AudioSampleRateSetting.PreserveSampleRate;
                    settings.sampleRateOverride = (uint)samplingRate;
                }

                importer.defaultSampleSettings = settings;

                // Android override
                if (overrideAndroid)
                {
                    var androidSettings = importer.GetOverrideSampleSettings("Android");
                    androidSettings.compressionFormat = androidCompressionFormat;
                    androidSettings.loadType = androidLoadType;
                    androidSettings.quality = androidQuality / 100f;
                    if (samplingRate != -1)
                    {
                        androidSettings.sampleRateSetting = AudioSampleRateSetting.OverrideSampleRate;
                        androidSettings.sampleRateOverride = (uint)samplingRate;
                    }
                    else
                    {
                        androidSettings.sampleRateSetting = AudioSampleRateSetting.PreserveSampleRate;
                    }
                    importer.SetOverrideSampleSettings("Android", androidSettings);
                }
                else
                {
                    importer.ClearSampleSettingOverride("Android");
                }

                // iOS override
                if (overrideIOS)
                {
                    var iOSSettings = importer.GetOverrideSampleSettings("iOS");
                    iOSSettings.compressionFormat = iOSCompressionFormat;
                    iOSSettings.loadType = iOSLoadType;
                    iOSSettings.quality = iOSQuality / 100f;
                    if (samplingRate != -1)
                    {
                        iOSSettings.sampleRateSetting = AudioSampleRateSetting.OverrideSampleRate;
                        iOSSettings.sampleRateOverride = (uint)samplingRate;
                    }
                    else
                    {
                        iOSSettings.sampleRateSetting = AudioSampleRateSetting.PreserveSampleRate;
                    }
                    importer.SetOverrideSampleSettings("iOS", iOSSettings);
                }
                else
                {
                    importer.ClearSampleSettingOverride("iOS");
                }

                AssetDatabase.ImportAsset(path);
                Debug.Log($"Compressed: {clip.name} to {compressionFormat} with quality {quality}%, load type {loadType}, and sample rate {samplingRate} Hz");
            }
        }
    }
}