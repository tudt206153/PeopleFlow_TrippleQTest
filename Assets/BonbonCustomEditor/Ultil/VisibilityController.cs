using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Bonbongame.Ultils
{
    public class VisibilityController : MonoBehaviour
    {
        [Header("Components")]
        public SpriteRenderer targetSprite;
        public MeshRenderer targetMesh;
        public Image targetImage;
        public TextMeshProUGUI targetText;
        public Camera mainCamera;

        [Header("Visibility Settings")]
        public bool imageVisible = false;
        public bool spriteVisible = false;
        public bool meshVisible = false;
        public bool textVisible = false;
        public bool useCanvasOverlay = false;

        [Header("Performance Settings")]
        [Range(0.05f, 1f)]
        public float updateInterval = 0.25f;

        // Cache variables for performance
        private WaitForSeconds delayTime;
        private Plane[] cameraPlanes;
        private Canvas imageCanvas;
        private bool isOverlayCanvas;
        private Rect screenRect;
        private Vector3[] worldCorners = new Vector3[4];
        private float updateTimer;

        // Component initialization methods
        private IEnumerator InitializeComponent<T>(System.Action<T> setter) where T : Component
        {
            yield return delayTime;
            T component = GetComponent<T>();
            setter?.Invoke(component);

            // Special handling for Image component to cache canvas info
            if (component is Image && targetImage != null)
            {
                imageCanvas = targetImage.GetComponentInParent<Canvas>();
                isOverlayCanvas = imageCanvas != null && imageCanvas.renderMode == RenderMode.ScreenSpaceOverlay;
            }
        }
        private void Start()
        {
            // Initialize cache variables
            delayTime = new WaitForSeconds(0.1f);
            screenRect = new Rect(0, 0, Screen.width, Screen.height);

            // Initialize components if not assigned
            if (targetImage == null && imageVisible)
            {
                StartCoroutine(InitializeComponent<Image>(img => targetImage = img));
            }
            if (targetSprite == null && spriteVisible)
            {
                StartCoroutine(InitializeComponent<SpriteRenderer>(sprite => targetSprite = sprite));
            }
            if (targetMesh == null && meshVisible)
            {
                StartCoroutine(InitializeComponent<MeshRenderer>(mesh => targetMesh = mesh));
            }
            if (targetText == null && textVisible)
            {
                StartCoroutine(InitializeComponent<TextMeshProUGUI>(text => targetText = text));
            }
            if (mainCamera == null)
            {
                mainCamera = Camera.main;
            }

            // Cache canvas information for image visibility
            if (targetImage != null)
            {
                imageCanvas = targetImage.GetComponentInParent<Canvas>();
                isOverlayCanvas = imageCanvas != null && imageCanvas.renderMode == RenderMode.ScreenSpaceOverlay;
            }
        }
        private void Update()
        {
            updateTimer += Time.deltaTime;
            if (updateTimer >= updateInterval)
            {
                updateTimer = 0;

                // Update camera frustum planes only once per frame
                if (mainCamera != null)
                {
                    cameraPlanes = GeometryUtility.CalculateFrustumPlanes(mainCamera);
                }

                // Check visibility for each component type
                if (imageVisible && targetImage != null)
                {
                    if (useCanvasOverlay && isOverlayCanvas)
                    {
                        SetVisibleImageCanvasOverlay();
                    }
                    else
                    {
                        SetVisibleImage();
                    }
                }

                if (spriteVisible && targetSprite != null)
                {
                    SetVisibleSpriteRenderer();
                }

                if (meshVisible && targetMesh != null)
                {
                    SetVisibleMeshRenderer();
                }

                if (textVisible && targetText != null)
                {
                    SetVisibleText();
                }
            }
        }
        private void SetVisibleText()
        {
            if (targetText != null && mainCamera != null)
            {
                bool isVisible = IsUIElementVisible(targetText.rectTransform);
                targetText.enabled = isVisible;
            }
        }

        private void SetVisibleImage()
        {
            if (targetImage != null && mainCamera != null)
            {
                bool isVisible = IsUIElementVisible(targetImage.rectTransform);
                targetImage.enabled = isVisible;
            }
        }

        private void SetVisibleSpriteRenderer()
        {
            if (targetSprite != null && mainCamera != null)
            {
                bool isVisible = IsRendererVisible(targetSprite.bounds);
                targetSprite.enabled = isVisible;
            }
        }

        private void SetVisibleMeshRenderer()
        {
            if (targetMesh != null && mainCamera != null)
            {
                bool isVisible = IsRendererVisible(targetMesh.bounds);
                targetMesh.enabled = isVisible;
            }
        }

        private void SetVisibleImageCanvasOverlay()
        {
            if (targetImage != null)
            {
                // Update canvas cache if not set or if image changed
                if (imageCanvas == null)
                {
                    imageCanvas = targetImage.GetComponentInParent<Canvas>();
                    isOverlayCanvas = imageCanvas != null && imageCanvas.renderMode == RenderMode.ScreenSpaceOverlay;
                }

                if (imageCanvas != null && isOverlayCanvas)
                {
                    targetImage.rectTransform.GetWorldCorners(worldCorners);

                    bool isVisible = false;
                    for (int i = 0; i < worldCorners.Length; i++)
                    {
                        if (screenRect.Contains(worldCorners[i]))
                        {
                            isVisible = true;
                            break;
                        }
                    }

                    targetImage.enabled = isVisible;
                }
                else
                {
                    // Fall back to regular method for non-overlay canvases
                    SetVisibleImage();
                }
            }
        }

        private bool IsUIElementVisible(RectTransform rectTransform)
        {
            rectTransform.GetWorldCorners(worldCorners);

            for (int i = 0; i < worldCorners.Length; i++)
            {
                Vector3 viewportPoint = mainCamera.WorldToViewportPoint(worldCorners[i]);

                if (viewportPoint.x >= 0 && viewportPoint.x <= 1 &&
                    viewportPoint.y >= 0 && viewportPoint.y <= 1 &&
                    viewportPoint.z > 0)
                {
                    return true;
                }
            }
            return false;
        }

        private bool IsRendererVisible(Bounds bounds)
        {
            return GeometryUtility.TestPlanesAABB(cameraPlanes, bounds);
        }

        /// <summary>
        /// Call this method if you change the canvas or screen resolution at runtime
        /// </summary>
        public void RefreshCanvasCache()
        {
            if (targetImage != null)
            {
                imageCanvas = targetImage.GetComponentInParent<Canvas>();
                isOverlayCanvas = imageCanvas != null && imageCanvas.renderMode == RenderMode.ScreenSpaceOverlay;
            }
            screenRect = new Rect(0, 0, Screen.width, Screen.height);
        }

    }
}
