using UnityEngine;
using UnityEditor;
using System.IO;
using System.Collections.Generic;
//using Spine.Unity;
namespace Bonbongame.EditorConfig
{
    public class ImageCropperEditor : EditorWindow
    {
        private List<(Texture2D, string)> images = new List<(Texture2D, string)>();
        private List<string> texturePaths = new List<string>();
        private Vector2 scrollPosition;
        private Vector2 scrollPositionFull;
        private int newWidthConfig;
        private int newHeightConfig;
        private bool configSize = false;
        private string dropDownSymbol = "▽";
        private string dropDownSymbol1 = "▽";
        private string dropDownSymbolAndroid = "▽";
        private string dropDownSymbolIOS = "▽";
        private bool enableTextureConfig = false;
        private bool sRGBTexture = true;
        private bool alphaIsTransparency = true;
        private bool overridden = true;
        private bool overriddenAndroid = true;
        private bool overriddenIOS = true;
        private bool forceUpdateTextureAndroid = true;
        private bool forceUpdateTextureIOS = true;
        private string[] options1 = new string[] { "32", "64", "128", "256", "512", "1024", "2048", "4096", "8192" };
        private string[] options2 = new string[] { "32", "64", "128", "256", "512", "1024", "2048", "4096", "8192" };
        private int maxTextureSizeIndexAndroid = 6;
        private int maxTextureSizeIndexIOS = 6;
        private TextureImporterFormat selectedOptionAndroid = TextureImporterFormat.ASTC_6x6;
        private TextureImporterFormat selectedOptionIOS = TextureImporterFormat.ASTC_6x6;
        private int compressionQualityAndroid = 50;
        private int compressionQualityIOS = 50;
        private bool changeTextureValue = false;
        private bool cropSizeBeforeCompress = false;
        private string[] cropOptions = new string[] { "Default Size Mode", "Canvas Size Mode" };
        private int selectedCropMode = 0;
        private bool clearListAfterCompress = false;
        private bool containCompressedTexture = false;

        [MenuItem("BonBonGame/Image Cropper %&#4", false, 4)]
        public static void ShowWindow()
        {
            ImageCropperEditor window = GetWindow<ImageCropperEditor>("Image Cropper");
            window.minSize = new Vector2(720, 512);
            window.maxSize = new Vector2(720, 512);
        }

        private void OnGUI()
        {

            scrollPositionFull = GUILayout.BeginScrollView(scrollPositionFull);
            GUIStyle warningStyle = new GUIStyle();
            warningStyle.normal.textColor = Color.yellow;
            warningStyle.fontStyle = FontStyle.Bold;
            //add warning for crop all images
            GUILayout.Label("⚠︎ Warning: Cropping all images will modify the original files. Make sure to backup your images before proceeding.", warningStyle);

            // Create red button style
            GUIStyle redButtonStyle = new GUIStyle(GUI.skin.button);
            redButtonStyle.normal.textColor = Color.red;
            redButtonStyle.hover.textColor = Color.red;
            redButtonStyle.active.textColor = Color.red;
            redButtonStyle.focused.textColor = Color.red;

            if (GUILayout.Button("Crop All with Image Size From Project", redButtonStyle))
            {
                if (EditorUtility.DisplayDialog("Confirm Crop All Images",
                    "This will crop all images in the project with image size mode. This operation cannot be undone. Are you sure you want to continue?",
                    "Yes, Crop All", "Cancel"))
                {
                    CropAllImageSizeFromProject();
                }
            }
            if (GUILayout.Button("Crop All with Canvas Size From Project", redButtonStyle))
            {
                if (EditorUtility.DisplayDialog("Confirm Crop All Images",
                    "This will crop all images in the project with canvas size mode. This operation cannot be undone. Are you sure you want to continue?",
                    "Yes, Crop All", "Cancel"))
                {
                    CropAllImageCanvasSizeInproject();
                }
            }
            if (GUILayout.Button("Config All Texture", redButtonStyle))
            {
                if (EditorUtility.DisplayDialog("Confirm Texture Configuration",
                    "This will apply texture settings to all textures in the project. This operation cannot be undone. Are you sure you want to continue?",
                    "Yes, Configure All", "Cancel"))
                {
                    containCompressedTexture = true;
                    if (cropSizeBeforeCompress)
                    {
                        if (selectedCropMode == 0)
                        {
                            CropAllImageSizeFromProject();
                        }
                        else if (selectedCropMode == 1)
                        {
                            CropAllImageCanvasSizeInproject();
                        }
                    }
                    SetAllTexture();
                }
            }
            GUILayout.Label("---------------------------------------------------------------------------------------------------------------", EditorStyles.boldLabel);
            GUILayout.Space(10);
            GUILayout.Label("Drag and Drop Images or Folders Here", EditorStyles.boldLabel);

            Rect dropArea = GUILayoutUtility.GetRect(0.0f, 50.0f, GUILayout.ExpandWidth(true));
            GUI.Box(dropArea, "Drop Here", new GUIStyle(GUI.skin.box) { alignment = TextAnchor.MiddleCenter, fontSize = 25 });

            Event evt = Event.current;
            if (evt.type == EventType.DragUpdated || evt.type == EventType.DragPerform)
            {
                if (dropArea.Contains(evt.mousePosition))
                {
                    DragAndDrop.visualMode = DragAndDropVisualMode.Copy;

                    if (evt.type == EventType.DragPerform)
                    {
                        DragAndDrop.AcceptDrag();

                        foreach (string path in DragAndDrop.paths)
                        {
                            if (Directory.Exists(path))
                            {
                                string[] files = Directory.GetFiles(path, "*.*", SearchOption.AllDirectories);
                                foreach (string file in files)
                                {
                                    LoadImage(file);
                                    texturePaths.Add(file);
                                }
                            }
                            else if (File.Exists(path))
                            {
                                LoadImage(path);
                                texturePaths.Add(path);
                            }
                        }
                    }
                    Event.current.Use();
                }
            }
            GUILayout.Space(10);
            if (images.Count > 0)
            {

                if (GUILayout.Button(!configSize ? "Default Crop with Image Size Mode" : "Custom Crop with Image Size Mode"))
                {
                    CropAllImagesSize();
                }

                if (GUILayout.Button(!configSize ? "Default Crop with Canvas Size Mode" : "Custom Crop with Canvas Size Mode"))
                {
                    CropAllImagesCanvasSize();
                }
                if (enableTextureConfig)
                {
                    if (GUILayout.Button("Compress Texture From Folder or Selected Images"))
                    {
                        containCompressedTexture = true;
                        if (cropSizeBeforeCompress)
                        {
                            if (selectedCropMode == 0)
                            {
                                CropAllImagesSize();
                            }
                            else if (selectedCropMode == 1)
                            {
                                CropAllImagesCanvasSize();
                            }
                        }
                        SetTexture();
                    }
                }
            }
            clearListAfterCompress = EditorGUILayout.Toggle("Clear List After Compress:", clearListAfterCompress);
            GUILayout.Space(10);
            GUILayout.Label("Texture Settings", EditorStyles.boldLabel);
            configSize = EditorGUILayout.Toggle(dropDownSymbol1 + " Config Size: ", configSize);
            if (configSize)
            {
                dropDownSymbol1 = "▽";
                newWidthConfig = EditorGUILayout.IntField("New Width:", newWidthConfig);
                newHeightConfig = EditorGUILayout.IntField("New Height:", newHeightConfig);
            }
            else
            {
                dropDownSymbol1 = "△";
            }
            GUILayout.Space(10);
            enableTextureConfig = EditorGUILayout.Toggle(dropDownSymbol + " Enable Texture Setting", enableTextureConfig);
            if (enableTextureConfig)
            {
                dropDownSymbol = "▽";
                EditorGUILayout.BeginHorizontal();
                GUILayout.Space(20);
                EditorGUILayout.BeginVertical();
                cropSizeBeforeCompress = EditorGUILayout.Toggle("Crop Before Compress:", cropSizeBeforeCompress);
                if (cropSizeBeforeCompress)
                {
                    EditorGUILayout.BeginHorizontal();
                    GUILayout.Space(20);
                    selectedCropMode = EditorGUILayout.Popup("Crop Mode:", selectedCropMode, cropOptions);
                    EditorGUILayout.EndHorizontal();
                }
                GUILayout.Space(10);
                changeTextureValue = EditorGUILayout.Toggle("Change Texture Values", changeTextureValue);
                if (changeTextureValue)
                {
                    EditorGUILayout.BeginHorizontal();
                    GUILayout.Space(20);
                    sRGBTexture = EditorGUILayout.Toggle("sRGB Texture:", sRGBTexture);
                    EditorGUILayout.EndHorizontal();
                    EditorGUILayout.BeginHorizontal();
                    GUILayout.Space(20);
                    alphaIsTransparency = EditorGUILayout.Toggle("Alpha Is Transparency:", alphaIsTransparency);
                    EditorGUILayout.EndHorizontal();
                }
                GUILayout.Space(10);
                overridden = EditorGUILayout.Toggle("Overridden", overridden);
                if (overridden)
                {
                    overriddenAndroid = EditorGUILayout.Toggle(dropDownSymbolAndroid + " Overridden Android:", overriddenAndroid);
                    if (overriddenAndroid)
                    {
                        dropDownSymbolAndroid = "▽";
                        EditorGUILayout.BeginHorizontal();
                        GUILayout.Space(20);
                        EditorGUILayout.BeginVertical();
                        forceUpdateTextureAndroid = EditorGUILayout.Toggle("Force Update: ", forceUpdateTextureAndroid);
                        maxTextureSizeIndexAndroid = EditorGUILayout.Popup("Max Texture Size:", maxTextureSizeIndexAndroid, options1, GUILayout.Width(300));
                        selectedOptionAndroid = (TextureImporterFormat)EditorGUILayout.EnumPopup("Texture Importer Format", selectedOptionAndroid, GUILayout.Width(500));
                        compressionQualityAndroid = EditorGUILayout.IntSlider("Compression Quality:", compressionQualityAndroid, 0, 100);
                        EditorGUILayout.EndVertical();
                        EditorGUILayout.EndHorizontal();
                    }
                    else
                    {
                        dropDownSymbolAndroid = "△";
                    }
                    overriddenIOS = EditorGUILayout.Toggle(dropDownSymbolIOS + " Overridden IOS:", overriddenIOS);
                    if (overriddenIOS)
                    {
                        dropDownSymbolIOS = "▽";
                        EditorGUILayout.BeginHorizontal();
                        GUILayout.Space(20);
                        EditorGUILayout.BeginVertical();
                        forceUpdateTextureIOS = EditorGUILayout.Toggle("Force Update: ", forceUpdateTextureIOS);
                        maxTextureSizeIndexIOS = EditorGUILayout.Popup("Max Texture Size:", maxTextureSizeIndexIOS, options2, GUILayout.Width(300));
                        selectedOptionIOS = (TextureImporterFormat)EditorGUILayout.EnumPopup("Texture Importer Format", selectedOptionIOS, GUILayout.Width(500));
                        compressionQualityIOS = EditorGUILayout.IntSlider("Compression Quality:", compressionQualityIOS, 0, 100);
                        EditorGUILayout.EndVertical();
                        EditorGUILayout.EndHorizontal();
                    }
                    else
                    {
                        dropDownSymbolIOS = "△";
                    }
                }
                EditorGUILayout.EndVertical();
                EditorGUILayout.EndHorizontal();
                GUILayout.Space(10);


            }
            else
            {
                dropDownSymbol = "△";
            }
            GUILayout.Space(35);
            if (images.Count > 0)
            {
                if (GUILayout.Button("Clear List"))
                {
                    ClearImageList();
                }
                scrollPosition = GUILayout.BeginScrollView(scrollPosition, GUILayout.Height(200));
                foreach (var (img, path) in images)
                {
                    GUILayout.Label(path, EditorStyles.label);
                }
                GUILayout.EndScrollView();
            }


            GUILayout.EndScrollView();

        }
        public void SetAllTexture()
        {
            List<string> texturePaths = new List<string>();

            string[] guids = AssetDatabase.FindAssets("t:Texture");

            foreach (string guid in guids)
            {
                string path = AssetDatabase.GUIDToAssetPath(guid);
                texturePaths.Add(path);
            }

            int textureCount = texturePaths.Count;
            for (int i = 0; i < textureCount; i++)
            {
                string path = texturePaths[i];
                TextureImporter textureImporter = AssetImporter.GetAtPath(path) as TextureImporter;

                if (textureImporter != null)
                {
                    bool hasChanges = false;

                    if (changeTextureValue)
                    {
                        textureImporter.sRGBTexture = sRGBTexture;
                        textureImporter.alphaIsTransparency = alphaIsTransparency;
                        hasChanges = true;
                    }
                    if (overridden == true)
                    {
                        if (overriddenAndroid)
                        {
                            TextureImporterPlatformSettings androidSettings = textureImporter.GetPlatformTextureSettings("Android");
                            if (!androidSettings.overridden || forceUpdateTextureAndroid)
                            {
                                textureImporter.SetPlatformTextureSettings(new TextureImporterPlatformSettings
                                {
                                    name = "Android",
                                    overridden = overriddenAndroid,
                                    maxTextureSize = System.Convert.ToInt32(options1[maxTextureSizeIndexAndroid]),
                                    compressionQuality = compressionQualityAndroid,
                                    format = selectedOptionAndroid
                                });
                                hasChanges = true;
                            }
                        }
                        else
                        {
                            TextureImporterPlatformSettings androidSettings = textureImporter.GetPlatformTextureSettings("Android");
                            if (androidSettings.overridden)
                            {
                                textureImporter.SetPlatformTextureSettings(new TextureImporterPlatformSettings
                                {
                                    name = "Android",
                                    overridden = false,
                                });
                                hasChanges = true;
                            }
                        }
                        if (overriddenIOS)
                        {
                            TextureImporterPlatformSettings iosSettings = textureImporter.GetPlatformTextureSettings("iPhone");
                            if (!iosSettings.overridden || forceUpdateTextureIOS)
                            {
                                textureImporter.SetPlatformTextureSettings(new TextureImporterPlatformSettings
                                {
                                    name = "iPhone",
                                    overridden = overriddenIOS,
                                    maxTextureSize = System.Convert.ToInt32(options1[maxTextureSizeIndexIOS]),
                                    compressionQuality = compressionQualityIOS,
                                    format = selectedOptionIOS
                                });
                                hasChanges = true;
                            }
                        }
                        else
                        {
                            TextureImporterPlatformSettings iosSettings = textureImporter.GetPlatformTextureSettings("iPhone");
                            if (iosSettings.overridden)
                            {
                                textureImporter.SetPlatformTextureSettings(new TextureImporterPlatformSettings
                                {
                                    name = "iPhone",
                                    overridden = false,
                                });
                                hasChanges = true;
                            }
                        }

                    }

                    if (hasChanges)
                    {
                        AssetDatabase.ImportAsset(path, ImportAssetOptions.ForceUpdate);
                        EditorUtility.SetDirty(textureImporter);
                        textureImporter.SaveAndReimport();
                    }
                }

                EditorUtility.DisplayProgressBar("Setting Alpha Is Transparency", "Processing " + Path.GetFileName(path), (float)i / (float)textureCount);
            }

            EditorUtility.ClearProgressBar();
            AssetDatabase.SaveAssets();
            AssetDatabase.Refresh();
            Debug.Log("Alpha Is Transparency has been set on all textures.");

            if (clearListAfterCompress)
            {
                ClearImageList();
            }
        }

        private void SetTexture()
        {
            int textureCount = texturePaths.Count;
            for (int i = 0; i < textureCount; i++)
            {
                string path = texturePaths[i];
                TextureImporter textureImporter = AssetImporter.GetAtPath(path) as TextureImporter;

                if (textureImporter != null)
                {
                    bool hasChanges = false;

                    if (changeTextureValue)
                    {
                        textureImporter.sRGBTexture = sRGBTexture;
                        textureImporter.alphaIsTransparency = alphaIsTransparency;
                        hasChanges = true;
                    }
                    if (overridden == true)
                    {
                        if (overriddenAndroid)
                        {
                            TextureImporterPlatformSettings androidSettings = textureImporter.GetPlatformTextureSettings("Android");
                            if (!androidSettings.overridden || forceUpdateTextureAndroid)
                            {
                                textureImporter.SetPlatformTextureSettings(new TextureImporterPlatformSettings
                                {
                                    name = "Android",
                                    overridden = overriddenAndroid,
                                    maxTextureSize = System.Convert.ToInt32(options1[maxTextureSizeIndexAndroid]),
                                    compressionQuality = compressionQualityAndroid,
                                    format = selectedOptionAndroid
                                });
                                hasChanges = true;
                            }
                        }
                        else
                        {
                            TextureImporterPlatformSettings androidSettings = textureImporter.GetPlatformTextureSettings("Android");
                            if (androidSettings.overridden)
                            {
                                textureImporter.SetPlatformTextureSettings(new TextureImporterPlatformSettings
                                {
                                    name = "Android",
                                    overridden = false,
                                });
                                hasChanges = true;
                            }
                        }
                        if (overriddenIOS)
                        {
                            TextureImporterPlatformSettings iosSettings = textureImporter.GetPlatformTextureSettings("iPhone");
                            if (!iosSettings.overridden || forceUpdateTextureIOS)
                            {
                                textureImporter.SetPlatformTextureSettings(new TextureImporterPlatformSettings
                                {
                                    name = "iPhone",
                                    overridden = overriddenIOS,
                                    maxTextureSize = System.Convert.ToInt32(options1[maxTextureSizeIndexIOS]),
                                    compressionQuality = compressionQualityIOS,
                                    format = selectedOptionIOS
                                });
                                hasChanges = true;
                            }
                        }
                        else
                        {
                            TextureImporterPlatformSettings iosSettings = textureImporter.GetPlatformTextureSettings("iPhone");
                            if (iosSettings.overridden)
                            {
                                textureImporter.SetPlatformTextureSettings(new TextureImporterPlatformSettings
                                {
                                    name = "iPhone",
                                    overridden = false,
                                });
                                hasChanges = true;
                            }
                        }

                    }

                    if (hasChanges)
                    {
                        AssetDatabase.ImportAsset(path, ImportAssetOptions.ForceUpdate);
                        EditorUtility.SetDirty(textureImporter);
                        textureImporter.SaveAndReimport();
                    }
                }

                EditorUtility.DisplayProgressBar("Setting Alpha Is Transparency", "Processing " + Path.GetFileName(path), (float)i / (float)textureCount);
            }

            EditorUtility.ClearProgressBar();
            AssetDatabase.SaveAssets();
            AssetDatabase.Refresh();
            Debug.Log("Alpha Is Transparency has been set on all textures.");

            if (clearListAfterCompress)
            {
                ClearImageList();
            }
        }

        private void LoadImage(string path)
        {
            if (Path.GetExtension(path).ToLower() == ".png" || Path.GetExtension(path).ToLower() == ".jpg")
            {
                byte[] fileData = File.ReadAllBytes(path);
                Texture2D tex = new Texture2D(2, 2);
                tex.LoadImage(fileData);
                images.Add((tex, path));
            }
        }

        private void CropAllImagesSize()
        {
            foreach (var (img, path) in images)
            {
                CropImageSize(img, path);
            }
            AssetDatabase.Refresh();
            if (clearListAfterCompress && !containCompressedTexture)
            {
                ClearImageList();
            }
        }
        private void CropAllImagesCanvasSize()
        {
            foreach (var (img, path) in images)
            {
                CropImageCanvasSize(img, path);
            }
            AssetDatabase.Refresh();
            if (clearListAfterCompress && !containCompressedTexture)
            {
                ClearImageList();
            }
        }
        private void ClearImageList()
        {
            images.Clear();
            texturePaths.Clear();
            containCompressedTexture = false;
        }
        public void CropAllImageCanvasSizeInproject()
        {
            List<string> texturePaths = new List<string>();

            string[] guids = AssetDatabase.FindAssets("t:Texture");

            foreach (string guid in guids)
            {
                string path = AssetDatabase.GUIDToAssetPath(guid);
                texturePaths.Add(path);
            }
            int textureCount = texturePaths.Count;
            for (int i = 0; i < textureCount; i++)
            {
                string path = texturePaths[i];
                Texture2D img = AssetDatabase.LoadAssetAtPath<Texture2D>(path);
                int width = img.width;
                int height = img.height;

                int newWidth = GetDividableBy4(width);
                int newHeight = GetDividableBy4(height);
                if (configSize)
                {
                    newWidth = newWidthConfig;
                    newHeight = newHeightConfig;
                }
                else
                {
                    if (newWidth < width) newWidth += 4;
                    if (newHeight < height) newHeight += 4;
                }

                Texture2D croppedImg = ScaleWithPadding(img, width, height, newWidth, newHeight);

                // Save cropped image, replacing the old image
                byte[] bytes = croppedImg.EncodeToPNG();
                File.WriteAllBytes(path, bytes);
            }
            AssetDatabase.Refresh();
        }
        private void CropImageCanvasSize(Texture2D img, string path)
        {
            int width = img.width;
            int height = img.height;

            int newWidth = GetDividableBy4(width);
            int newHeight = GetDividableBy4(height);
            if (configSize)
            {
                newWidth = newWidthConfig;
                newHeight = newHeightConfig;
            }
            else
            {
                if (newWidth < width) newWidth += 4;
                if (newHeight < height) newHeight += 4;
            }

            Texture2D croppedImg = ScaleWithPadding(img, width, height, newWidth, newHeight);

            // Save cropped image, replacing the old image
            byte[] bytes = croppedImg.EncodeToPNG();
            File.WriteAllBytes(path, bytes);
        }
        public void CropAllImageSizeFromProject()
        {
            List<string> texturePaths = new List<string>();

            string[] guids = AssetDatabase.FindAssets("t:Texture");

            foreach (string guid in guids)
            {
                string path = AssetDatabase.GUIDToAssetPath(guid);
                texturePaths.Add(path);
            }
            int textureCount = texturePaths.Count;
            for (int i = 0; i < textureCount; i++)
            {
                string path = texturePaths[i];
                Texture2D img = AssetDatabase.LoadAssetAtPath<Texture2D>(path);
                int width = img.width;
                int height = img.height;

                int newWidth = GetDividableBy4(width);
                int newHeight = GetDividableBy4(height);
                if (configSize)
                {
                    newWidth = newWidthConfig;
                    newHeight = newHeightConfig;
                }
                else
                {
                    if (newWidth < width) newWidth += 4;
                    if (newHeight < height) newHeight += 4;
                }

                // Resize image to new size (like Image Size in Photoshop - scales the content)
                Texture2D resizedImg = ResizeTexture(img, newWidth, newHeight);

                // Save resized image, replacing the old image
                byte[] bytes = resizedImg.EncodeToPNG();
                File.WriteAllBytes(path, bytes);
            }
            AssetDatabase.Refresh();
        }
        private void CropImageSize(Texture2D img, string path)
        {
            int width = img.width;
            int height = img.height;

            int newWidth = GetDividableBy4(width);
            int newHeight = GetDividableBy4(height);
            if (configSize)
            {
                newWidth = newWidthConfig;
                newHeight = newHeightConfig;
            }
            else
            {
                if (newWidth < width) newWidth += 4;
                if (newHeight < height) newHeight += 4;
            }

            // Resize image to new size (like Image Size in Photoshop - scales the content)
            Texture2D resizedImg = ResizeTexture(img, newWidth, newHeight);

            // Save resized image, replacing the old image
            byte[] bytes = resizedImg.EncodeToPNG();
            File.WriteAllBytes(path, bytes);
        }

        // Resize texture - scales the image content to fit new dimensions (like Image Size in Photoshop)
        private Texture2D ResizeTexture(Texture2D src, int newWidth, int newHeight)
        {
            RenderTexture renderTexture = RenderTexture.GetTemporary(newWidth, newHeight, 0, RenderTextureFormat.ARGB32);
            renderTexture.filterMode = FilterMode.Bilinear;

            RenderTexture previous = RenderTexture.active;
            RenderTexture.active = renderTexture;

            // Draw the source texture scaled to fill the entire render texture
            Graphics.Blit(src, renderTexture);

            Texture2D newImg = new Texture2D(newWidth, newHeight, TextureFormat.ARGB32, false);
            newImg.ReadPixels(new Rect(0, 0, newWidth, newHeight), 0, 0);
            newImg.Apply();

            RenderTexture.active = previous;
            RenderTexture.ReleaseTemporary(renderTexture);

            return newImg;
        }

        private Texture2D ScaleWithPadding(Texture2D src, int currentWidth, int currentHeight, int newWidth, int newHeight)
        {
            // Use RenderTexture approach to avoid issues with non-readable textures
            RenderTexture renderTexture = RenderTexture.GetTemporary(newWidth, newHeight, 0, RenderTextureFormat.ARGB32);
            renderTexture.filterMode = FilterMode.Point;

            RenderTexture previous = RenderTexture.active;
            RenderTexture.active = renderTexture;

            GL.PushMatrix();
            GL.LoadPixelMatrix(0, newWidth, newHeight, 0);

            // Clear with transparent color
            GL.Clear(true, true, Color.clear);

            // Calculate position to center the texture (handles both padding and cropping)
            float xOffset = (newWidth - currentWidth) * 0.5f;
            float yOffset = (newHeight - currentHeight) * 0.5f;

            // Draw texture at centered position with original size
            Graphics.DrawTexture(new Rect(xOffset, yOffset, currentWidth, currentHeight), src);

            GL.PopMatrix();

            Texture2D newImg = new Texture2D(newWidth, newHeight, TextureFormat.ARGB32, false);
            newImg.ReadPixels(new Rect(0, 0, newWidth, newHeight), 0, 0);
            newImg.Apply();

            RenderTexture.active = previous;
            RenderTexture.ReleaseTemporary(renderTexture);

            return newImg;
        }
        public static Texture2D ScaleWithPadding(Texture2D sourceTexture, int newWidth, int newHeight)
        {
            RenderTexture renderTexture = RenderTexture.GetTemporary(newWidth, newHeight, 0, RenderTextureFormat.ARGB32);
            renderTexture.filterMode = FilterMode.Point; // Use Point filtering to avoid edge artifacts

            RenderTexture previous = RenderTexture.active;
            RenderTexture.active = renderTexture;

            GL.PushMatrix();
            GL.LoadPixelMatrix(0, newWidth, newHeight, 0);

            GL.Clear(true, true, Color.clear);

            // Calculate position to center the texture without scaling
            int sourceWidth = sourceTexture.width;
            int sourceHeight = sourceTexture.height;
            float xOffset = (newWidth - sourceWidth) * 0.5f;
            float yOffset = (newHeight - sourceHeight) * 0.5f;

            // Draw texture at centered position with original size
            Graphics.DrawTexture(new Rect(xOffset, yOffset, sourceWidth, sourceHeight), sourceTexture);

            GL.PopMatrix();

            Texture2D newTexture = new Texture2D(newWidth, newHeight, TextureFormat.ARGB32, false);
            newTexture.ReadPixels(new Rect(0, 0, newWidth, newHeight), 0, 0);
            newTexture.Apply();

            RenderTexture.active = previous;
            RenderTexture.ReleaseTemporary(renderTexture);

            return newTexture;
        }
        private int GetDividableBy4(int value)
        {
            return (value / 4) * 4;
        }
    }
}
