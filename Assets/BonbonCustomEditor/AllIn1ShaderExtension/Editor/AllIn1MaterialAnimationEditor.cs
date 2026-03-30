using UnityEngine;
using UnityEditor;
using DG.Tweening;
using UnityEngine.UI;

namespace Bonbongame.AllIn1ShaderExtension
{
    [CustomEditor(typeof(AllIn1MaterialAnimation))]
    [CanEditMultipleObjects]
    public class AllIn1MaterialAnimationEditor : Editor
    {
        public override void OnInspectorGUI()
        {
            AllIn1MaterialAnimation animationTarget = (AllIn1MaterialAnimation)target;
            serializedObject.Update();

            // Show script reference
            EditorGUI.BeginDisabledGroup(true);
            EditorGUILayout.ObjectField("Script", MonoScript.FromMonoBehaviour(animationTarget), typeof(MonoScript), false);
            EditorGUI.EndDisabledGroup();
            EditorGUILayout.Space();

            animationTarget.runAtStart = EditorGUILayout.Toggle("Run At Start", animationTarget.runAtStart);
            animationTarget.defaultTargetMaterial = (Material)EditorGUILayout.ObjectField("Default Target Material", animationTarget.defaultTargetMaterial, typeof(Material), true);
            animationTarget.targetMaterial = (Material)EditorGUILayout.ObjectField("Target Material", animationTarget.targetMaterial, typeof(Material), true);

            EditorGUILayout.BeginHorizontal();

            if (GUILayout.Button("Create New Material", GUILayout.Height(25)))
            {
                Material newMat = new Material(Shader.Find("AllIn1SpriteShader/AllIn1SpriteShader"));
                newMat.name = "New AllIn1SpriteShader Material";
                animationTarget.targetMaterial = newMat;

                // Auto-assign to component if material is null
                AssignMaterialToComponent(animationTarget, newMat);
            }

            if (GUILayout.Button("Assign to Component", GUILayout.Height(25)))
            {
                AddMaterialToComponent(animationTarget);
            }

            EditorGUILayout.EndHorizontal();

            // Show helpful info about current component status
            ShowComponentStatus(animationTarget);
            EditorGUILayout.Space();
            animationTarget.SetKeyword("FADE_ON", animationTarget.useFadeBurn);
            animationTarget.SetKeyword("SHINE_ON", animationTarget.useShine);
            animationTarget.SetKeyword("OUTBASE_ON", animationTarget.useOutlineAnimation);
            animationTarget.SetKeyword("OUTTEX_ON", animationTarget.useOutlineAnimation);
            #region Fade Burn
            // Fade Burn section
            EditorGUILayout.LabelField("Fade Burn Animation", EditorStyles.boldLabel);
            EditorGUILayout.BeginHorizontal();
            animationTarget.useFadeBurn = EditorGUILayout.Toggle("Use Fade Burn", animationTarget.useFadeBurn);
            if (GUILayout.Button("Reset Fade Burn Values", GUILayout.Width(150)))
            {
                animationTarget.ResetFadeBurn();
            }
            EditorGUILayout.EndHorizontal();
            // Show fade burn properties only if useFadeBurn is true
            if (animationTarget.useFadeBurn)
            {
                EditorGUI.indentLevel++;

                animationTarget.fadeBurnStartValue = EditorGUILayout.FloatField("Start Value", animationTarget.fadeBurnStartValue);
                animationTarget.fadeBurnEndValue = EditorGUILayout.FloatField("End Value", animationTarget.fadeBurnEndValue);
                animationTarget.fadeBurnSpeed = EditorGUILayout.FloatField("Speed", animationTarget.fadeBurnSpeed);
                animationTarget.fadeBurnDelay = EditorGUILayout.FloatField("Delay", animationTarget.fadeBurnDelay);


                EditorGUILayout.Space();

                animationTarget.fadeBurnLoop = EditorGUILayout.Toggle("Loop", animationTarget.fadeBurnLoop);
                if (animationTarget.fadeBurnLoop)
                {
                    EditorGUI.indentLevel++;
                    animationTarget.fadeBurnLoopTimes = EditorGUILayout.IntField("Loop Times", animationTarget.fadeBurnLoopTimes);

                    animationTarget.fadeBurnLoopType = (LoopType)EditorGUILayout.EnumPopup("Loop Type", animationTarget.fadeBurnLoopType);
                    EditorGUI.indentLevel--;
                }

                animationTarget.fadeBurnEase = (Ease)EditorGUILayout.EnumPopup("Ease", animationTarget.fadeBurnEase);

                EditorGUI.indentLevel--;

                EditorGUILayout.Space();
            }
            #endregion

            #region Shine
            // Shine section
            EditorGUILayout.LabelField("Shine Animation", EditorStyles.boldLabel);
            EditorGUILayout.BeginHorizontal();
            animationTarget.useShine = EditorGUILayout.Toggle("Use Shine", animationTarget.useShine);
            if (GUILayout.Button("Reset Shine Values", GUILayout.Width(150)))
            {
                animationTarget.ResetShine();
            }
            EditorGUILayout.EndHorizontal();

            // Show shine properties only if useShine is true
            if (animationTarget.useShine)
            {
                EditorGUI.indentLevel++;

                animationTarget.shineStartValue = EditorGUILayout.FloatField("Start Value", animationTarget.shineStartValue);
                animationTarget.shineEndValue = EditorGUILayout.FloatField("End Value", animationTarget.shineEndValue);
                animationTarget.shineSpeed = EditorGUILayout.FloatField("Speed", animationTarget.shineSpeed);
                animationTarget.shineDelay = EditorGUILayout.FloatField("Delay", animationTarget.shineDelay);

                EditorGUILayout.Space();

                animationTarget.shineLoop = EditorGUILayout.Toggle("Loop", animationTarget.shineLoop);
                if (animationTarget.shineLoop)
                {
                    EditorGUI.indentLevel++;
                    animationTarget.shineLoopTimes = EditorGUILayout.IntField("Loop Times", animationTarget.shineLoopTimes);
                    animationTarget.shineDelayBetweenLoops = EditorGUILayout.FloatField("Delay Between Loops", animationTarget.shineDelayBetweenLoops);
                    animationTarget.shineLoopType = (LoopType)EditorGUILayout.EnumPopup("Loop Type", animationTarget.shineLoopType);
                    EditorGUI.indentLevel--;
                }

                animationTarget.shineEase = (Ease)EditorGUILayout.EnumPopup("Ease", animationTarget.shineEase);

                EditorGUI.indentLevel--;

                EditorGUILayout.Space();
            }
            #endregion

            #region Outline Animation
            // Outline Animation section
            EditorGUILayout.LabelField("Outline Animation", EditorStyles.boldLabel);
            EditorGUILayout.BeginHorizontal();
            animationTarget.useOutlineAnimation = EditorGUILayout.Toggle("Use Outline Animation", animationTarget.useOutlineAnimation);
            if (GUILayout.Button("Reset Outline Values", GUILayout.Width(150)))
            {
                animationTarget.ResetOutlineAnimation();
            }
            EditorGUILayout.EndHorizontal();
            if (animationTarget.useOutlineAnimation)
            {
                animationTarget.speedX = EditorGUILayout.Slider("Speed X", animationTarget.speedX, -50f, 50f);
                animationTarget.speedY = EditorGUILayout.Slider("Speed Y", animationTarget.speedY, -50f, 50f);
                animationTarget.OutlineAnimation();
            }

            #endregion

            serializedObject.ApplyModifiedProperties();
            if (GUI.changed)
            {
                EditorUtility.SetDirty(animationTarget);
            }
        }

        private void AddMaterialToComponent(AllIn1MaterialAnimation animationTarget)
        {
            // Check if target material exists, if not create one
            if (animationTarget.targetMaterial == null)
            {
                Material newMat = new Material(Shader.Find("AllIn1SpriteShader/AllIn1SpriteShader"));
                newMat.name = "New AllIn1SpriteShader Material";
                animationTarget.targetMaterial = newMat;
            }

            // Try to get Renderer component first
            Renderer renderer = animationTarget.GetComponent<Renderer>();
            if (renderer != null)
            {
                if (renderer.material == null || renderer.sharedMaterial == null)
                {
                    renderer.material = animationTarget.targetMaterial;
                    Debug.Log("Material assigned to Renderer component");
                    EditorUtility.SetDirty(renderer);
                    return;
                }
                else
                {
                    Debug.Log("Renderer already has a material. Use 'Create New Material' if you want to replace it.");
                }
            }

            // Try to get Image component if Renderer not found
            Image image = animationTarget.GetComponent<Image>();
            if (image != null)
            {
                // For UI Image, check if it's using default material or a custom one
                bool isUsingDefaultMaterial = (image.material == null ||
                                             image.material.name == "Default UI Material" ||
                                             image.material.name == "UI/Default" ||
                                             image.material == image.defaultMaterial);

                if (isUsingDefaultMaterial)
                {
                    image.material = animationTarget.targetMaterial;
                    Debug.Log("Material assigned to Image component (was using default UI material)");
                    EditorUtility.SetDirty(image);
                    return;
                }
                else
                {
                    Debug.Log("Image already has a custom material. Use 'Create New Material' if you want to replace it.");
                }
            }

            // If neither component found
            if (renderer == null && image == null)
            {
                Debug.LogWarning("No Renderer or Image component found on this GameObject. Please add one of these components first.");
            }
        }

        private void AssignMaterialToComponent(AllIn1MaterialAnimation animationTarget, Material material)
        {
            // Try to get Renderer component first
            Renderer renderer = animationTarget.GetComponent<Renderer>();
            if (renderer != null)
            {
                if (renderer.material == null || renderer.sharedMaterial == null)
                {
                    renderer.material = material;
                    Debug.Log("New material auto-assigned to Renderer component");
                    EditorUtility.SetDirty(renderer);
                    return;
                }
            }

            // Try to get Image component if Renderer not found or already has material
            Image image = animationTarget.GetComponent<Image>();
            if (image != null)
            {
                // For UI Image, check if it's using default material or a custom one
                bool isUsingDefaultMaterial = (image.material == null ||
                                             image.material.name == "Default UI Material" ||
                                             image.material.name == "UI/Default" ||
                                             image.material == image.defaultMaterial);

                if (isUsingDefaultMaterial)
                {
                    image.material = material;
                    Debug.Log("New material auto-assigned to Image component");
                    EditorUtility.SetDirty(image);
                    return;
                }
            }

            // If both components have materials or don't exist, just log
            bool rendererHasMaterial = (renderer != null && renderer.material != null);
            bool imageHasCustomMaterial = false;

            if (image != null)
            {
                imageHasCustomMaterial = !(image.material == null ||
                                         image.material.name == "Default UI Material" ||
                                         image.material.name == "UI/Default" ||
                                         image.material == image.defaultMaterial);
            }

            if (rendererHasMaterial || imageHasCustomMaterial)
            {
                Debug.Log("New material created. Components already have materials assigned.");
            }
            else if (renderer == null && image == null)
            {
                Debug.Log("New material created. No Renderer or Image component found to auto-assign.");
            }
        }

        private void ShowComponentStatus(AllIn1MaterialAnimation animationTarget)
        {
            EditorGUILayout.BeginVertical(EditorStyles.helpBox);

            Renderer renderer = animationTarget.GetComponent<Renderer>();
            Image image = animationTarget.GetComponent<Image>();

            EditorGUILayout.LabelField("Component Status:", EditorStyles.miniLabel);

            if (renderer != null)
            {
                string rendererStatus = renderer.material != null ? "Has Material" : "Material is NULL";
                EditorGUILayout.LabelField($"• Renderer: {rendererStatus}", EditorStyles.miniLabel);
            }

            if (image != null)
            {
                bool isUsingDefaultMaterial = (image.material == null ||
                                             image.material.name == "Default UI Material" ||
                                             image.material.name == "UI/Default" ||
                                             image.material == image.defaultMaterial);

                string imageStatus = isUsingDefaultMaterial ?
                    "Using Default UI Material (None)" :
                    $"Has Custom Material ({image.material.name})";

                EditorGUILayout.LabelField($"• Image: {imageStatus}", EditorStyles.miniLabel);
            }

            if (renderer == null && image == null)
            {
                EditorGUILayout.LabelField("• No Renderer or Image component found", EditorStyles.miniLabel);
            }

            EditorGUILayout.EndVertical();
        }
    }
}