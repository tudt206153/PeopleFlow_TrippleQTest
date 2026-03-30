using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
namespace Bonbongame.Extensions
{
    public enum TextureChangeType
    {
        Instant,
        Smooth
    }

    public enum AnimationCurveType
    {
        EaseInOut,
        Linear,
        Custom
    }

    public enum TextureComponentStyle
    {
        Image,
        SpriteRenderer
    }
    public class SpriteTextureChange : MonoBehaviour
    {
        public TextureComponentStyle textureComponentStyle = TextureComponentStyle.SpriteRenderer;
        public AnimationCurveType animationCurveType = AnimationCurveType.EaseInOut;
        public TextureChangeType changeType = TextureChangeType.Smooth;
        [Range(0f, 1f)]
        public float value = 0.5f;

        public Sprite[] sprites;

        [Header("Animation Settings")]
        public float animationSpeed = 2f;
        public AnimationCurve smoothCurve = AnimationCurve.EaseInOut(0, 0, 1, 1);

        private SpriteRenderer spriteRenderer;
        private Image imageComponent;
        private SpriteRenderer blendSpriteRenderer;
        private Image blendImageComponent;
        private float currentValue;
        private float targetValue;
        private bool isAnimating = false;
        // Start is called before the first frame update
        void Start()
        {
            InitializeComponents();
            SetupAnimationCurve();
            SetupBlendComponent();
            currentValue = value;
            targetValue = value;
            UpdateSpriteByValue();
        }

        private void InitializeComponents()
        {
            if (textureComponentStyle == TextureComponentStyle.SpriteRenderer)
            {
                spriteRenderer = GetComponent<SpriteRenderer>();
                if (spriteRenderer == null)
                {
                    Debug.LogError("SpriteRenderer component not found! Please add SpriteRenderer or change TextureComponentStyle to Image.");
                }
            }
            else if (textureComponentStyle == TextureComponentStyle.Image)
            {
                imageComponent = GetComponent<Image>();
                if (imageComponent == null)
                {
                    Debug.LogError("Image component not found! Please add Image or change TextureComponentStyle to SpriteRenderer.");
                }
            }
        }

        private void SetupAnimationCurve()
        {
            switch (animationCurveType)
            {
                case AnimationCurveType.EaseInOut:
                    smoothCurve = AnimationCurve.EaseInOut(0, 0, 1, 1);
                    break;
                case AnimationCurveType.Linear:
                    smoothCurve = AnimationCurve.Linear(0, 0, 1, 1);
                    break;
                case AnimationCurveType.Custom:
                    // Keep the existing curve
                    break;
            }
        }

        private void SetupBlendSpriteRenderer()
        {
            // Create a child GameObject for the blend sprite renderer
            GameObject blendObj = new GameObject("BlendSprite");
            blendObj.transform.SetParent(transform);
            blendObj.transform.localPosition = Vector3.zero;
            blendObj.transform.localRotation = Quaternion.identity;
            blendObj.transform.localScale = Vector3.one;

            // Add SpriteRenderer component
            blendSpriteRenderer = blendObj.AddComponent<SpriteRenderer>();

            // Copy settings from main sprite renderer
            if (spriteRenderer != null)
            {
                blendSpriteRenderer.material = spriteRenderer.material;
                blendSpriteRenderer.sortingLayerName = spriteRenderer.sortingLayerName;
                blendSpriteRenderer.sortingOrder = spriteRenderer.sortingOrder + 1; // Render on top
            }

            // Start with transparent
            Color blendColor = blendSpriteRenderer.color;
            blendColor.a = 0f;
            blendSpriteRenderer.color = blendColor;
        }

        private void SetupBlendComponent()
        {
            if (changeType == TextureChangeType.Smooth)
            {
                if (textureComponentStyle == TextureComponentStyle.SpriteRenderer)
                {
                    SetupBlendSpriteRenderer();
                }
                else if (textureComponentStyle == TextureComponentStyle.Image)
                {
                    SetupBlendImage();
                }
            }
        }

        private void SetupBlendImage()
        {
            // Create a child GameObject for the blend image
            GameObject blendObj = new GameObject("BlendImage");
            blendObj.transform.SetParent(transform);
            blendObj.transform.localPosition = Vector3.zero;
            blendObj.transform.localRotation = Quaternion.identity;
            blendObj.transform.localScale = Vector3.one;

            // Add Image component
            blendImageComponent = blendObj.AddComponent<Image>();

            // Copy settings from main image
            if (imageComponent != null)
            {
                blendImageComponent.material = imageComponent.material;
                blendImageComponent.raycastTarget = false; // Don't interfere with UI interactions
            }

            // Start with transparent
            Color blendColor = blendImageComponent.color;
            blendColor.a = 0f;
            blendImageComponent.color = blendColor;
            if (imageComponent.type == Image.Type.Sliced)
            {
                blendImageComponent.GetComponent<RectTransform>().sizeDelta = imageComponent.GetComponent<RectTransform>().sizeDelta; // Example size
            }
        }
        // Update is called once per frame
        void Update()
        {
            if (changeType == TextureChangeType.Instant)
            {
                UpdateInstantTexture();
                return;
            }

            // Check if we need to start animating to a new target
            if (Mathf.Abs(value - targetValue) > 0.001f)
            {
                targetValue = value;
                isAnimating = true;
            }

            // Smoothly animate to target value
            if (isAnimating)
            {
                currentValue = Mathf.MoveTowards(currentValue, targetValue, animationSpeed * Time.deltaTime);

                // Check if we've reached the target
                if (Mathf.Abs(currentValue - targetValue) < 0.001f)
                {
                    currentValue = targetValue;
                    isAnimating = false;
                }
            }

            UpdateSpriteByValue();
        }

        private void UpdateInstantTexture()
        {
            if (sprites == null || sprites.Length == 0)
                return;

            // Simple instant texture change
            float exactIndex = value * (sprites.Length - 1);
            int spriteIndex = Mathf.RoundToInt(exactIndex);
            spriteIndex = Mathf.Clamp(spriteIndex, 0, sprites.Length - 1);

            if (textureComponentStyle == TextureComponentStyle.SpriteRenderer && spriteRenderer != null)
            {
                spriteRenderer.sprite = sprites[spriteIndex];
            }
            else if (textureComponentStyle == TextureComponentStyle.Image && imageComponent != null)
            {
                imageComponent.sprite = sprites[spriteIndex];
            }
        }

        private void UpdateSpriteByValue()
        {
            if (sprites == null || sprites.Length == 0)
                return;

            if (textureComponentStyle == TextureComponentStyle.SpriteRenderer)
            {
                UpdateSpriteRendererBlend();
            }
            else if (textureComponentStyle == TextureComponentStyle.Image)
            {
                UpdateImageBlend();
            }
        }

        private void UpdateSpriteRendererBlend()
        {
            if (spriteRenderer == null)
                return;

            // If there's only one sprite, just use it
            if (sprites.Length == 1)
            {
                spriteRenderer.sprite = sprites[0];
                if (blendSpriteRenderer != null)
                {
                    Color blendColor = blendSpriteRenderer.color;
                    blendColor.a = 0f;
                    blendSpriteRenderer.color = blendColor;
                }
                return;
            }

            // Use currentValue for smooth animation instead of direct value
            float smoothValue = smoothCurve.Evaluate(currentValue);

            // Calculate exact position in sprite array
            float exactIndex = smoothValue * (sprites.Length - 1);
            int currentSpriteIndex = Mathf.FloorToInt(exactIndex);
            int nextSpriteIndex = Mathf.CeilToInt(exactIndex);

            // Clamp to valid array bounds
            currentSpriteIndex = Mathf.Clamp(currentSpriteIndex, 0, sprites.Length - 1);
            nextSpriteIndex = Mathf.Clamp(nextSpriteIndex, 0, sprites.Length - 1);

            // Calculate blend factor between current and next sprite
            float blendFactor = exactIndex - currentSpriteIndex;

            // Set sprites
            spriteRenderer.sprite = sprites[currentSpriteIndex];

            if (blendSpriteRenderer != null && currentSpriteIndex != nextSpriteIndex)
            {
                // We're between two sprites, blend them
                blendSpriteRenderer.sprite = sprites[nextSpriteIndex];
                Color blendColor = blendSpriteRenderer.color;
                blendColor.a = blendFactor;
                blendSpriteRenderer.color = blendColor;

                // Fade out the main sprite slightly for better blending
                Color mainColor = spriteRenderer.color;
                mainColor.a = 1f - (blendFactor * 0.3f); // Subtle fade
                spriteRenderer.color = mainColor;
            }
            else if (blendSpriteRenderer != null)
            {
                // No blending needed, hide blend sprite
                Color blendColor = blendSpriteRenderer.color;
                blendColor.a = 0f;
                blendSpriteRenderer.color = blendColor;

                // Restore main sprite opacity
                Color mainColor = spriteRenderer.color;
                mainColor.a = 1f;
                spriteRenderer.color = mainColor;
            }
        }

        private void UpdateImageBlend()
        {
            if (imageComponent == null)
                return;

            // If there's only one sprite, just use it
            if (sprites.Length == 1)
            {
                imageComponent.sprite = sprites[0];
                if (blendImageComponent != null)
                {
                    Color blendColor = blendImageComponent.color;
                    blendColor.a = 0f;
                    blendImageComponent.color = blendColor;
                }
                return;
            }

            // Use currentValue for smooth animation instead of direct value
            float smoothValue = smoothCurve.Evaluate(currentValue);

            // Calculate exact position in sprite array
            float exactIndex = smoothValue * (sprites.Length - 1);
            int currentSpriteIndex = Mathf.FloorToInt(exactIndex);
            int nextSpriteIndex = Mathf.CeilToInt(exactIndex);

            // Clamp to valid array bounds
            currentSpriteIndex = Mathf.Clamp(currentSpriteIndex, 0, sprites.Length - 1);
            nextSpriteIndex = Mathf.Clamp(nextSpriteIndex, 0, sprites.Length - 1);

            // Calculate blend factor between current and next sprite
            float blendFactor = exactIndex - currentSpriteIndex;

            // Set sprites
            imageComponent.sprite = sprites[currentSpriteIndex];

            if (blendImageComponent != null && currentSpriteIndex != nextSpriteIndex)
            {
                // We're between two sprites, blend them
                blendImageComponent.sprite = sprites[nextSpriteIndex];
                Color blendColor = blendImageComponent.color;
                blendColor.a = blendFactor;
                blendImageComponent.color = blendColor;
                blendImageComponent.SetNativeSize();

                // Fade out the main image slightly for better blending
                Color mainColor = imageComponent.color;
                mainColor.a = 1f - (blendFactor * 0.3f); // Subtle fade
                imageComponent.color = mainColor;
            }
            else if (blendImageComponent != null)
            {
                // No blending needed, hide blend image
                Color blendColor = blendImageComponent.color;
                blendColor.a = 0f;
                blendImageComponent.color = blendColor;

                // Restore main image opacity
                Color mainColor = imageComponent.color;
                mainColor.a = 1f;
                imageComponent.color = mainColor;
            }
            if (imageComponent.type == Image.Type.Sliced)
            {
                blendImageComponent.GetComponent<RectTransform>().sizeDelta = imageComponent.GetComponent<RectTransform>().sizeDelta; // Example size
            }
        }

        // Optional: Call this method manually to update sprite without waiting for Update()
        public void SetSpriteByValue(float newValue)
        {
            value = Mathf.Clamp01(newValue);
            targetValue = value;
            isAnimating = true;
        }

        // For instant change without animation
        public void SetSpriteByValueInstant(float newValue)
        {
            value = Mathf.Clamp01(newValue);
            currentValue = value;
            targetValue = value;
            isAnimating = false;
            UpdateSpriteByValue();
        }
    }
}