using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
namespace Bonbongame.TextAnimation
{
    public class TextAnimation : MonoBehaviour
    {
        public enum CharacterPosition
        {
            Up,
            Down,
            Left,
            Right,
            UpLeft,
            UpRight,
            DownLeft,
            DownRight
        }
        [Header("----------Animation----------")]
        public TextMeshProUGUI textMeshPro;
        public float fadeDuration = 1f;
        public float moveDistance = 100f;
        public float delayBetweenChars = 0.1f;
        public CharacterPosition initialPosition;
        public bool allowRotateIn = false; // Toggle for allowing rotation
        public float initialRotation = 180f; // Initial rotation angle
        public float rotationDuration = 10f; // Rotation duration
        [Space(10)]
        [Header("----------ColorAnimation----------")]
        // Fields for color change
        public Color32 startColor = new Color32(255, 255, 255, 255);
        public Color32 endColor = new Color32(255, 0, 0, 255);
        public float colorChangeDuration = 0.1f;
        public float delayBetweenColorChanges = 0.25f; // Delay between changing colors of characters

        public bool playCharactersAtStart = false;
        public bool playColorAtStart = false;
        public bool loop = false; // Toggle for looping the animation

        public float delayTime = 5;
        public string textToRun = "";
        public bool paused = false;
        void PlayAnimateCharactersWrapper()
        {
            PlayAnimateCharacters(textToRun);
        }

        void PlayAnimateCharacterColorsWrapper()
        {
            PlayAnimateCharacterColors(textToRun);
        }
        // Start is called before the first frame update
        void Awake()
        {
            if (textMeshPro == null)
                textMeshPro = GetComponent<TextMeshProUGUI>();

            // Start the animation with custom text
            //PlayAnimateCharacters();
            //PlayAnimateCharacterColors();
            // Start the color change

        }
        void Start()
        {
            if (playCharactersAtStart)
            {
                if (loop)
                    InvokeRepeating(nameof(PlayAnimateCharactersWrapper), 0, delayTime);
                else
                    PlayAnimateCharacters(textToRun);
            }
            if (playColorAtStart)
            {
                if (loop)
                    InvokeRepeating(nameof(PlayAnimateCharacterColorsWrapper), 0, delayTime);
                else
                    PlayAnimateCharacterColors(textToRun);
            }
        }

        public void PlayAnimateCharacters(string newText = "")
        {
            StartCoroutine(AnimateCharacters(newText));
        }

        public void PlayAnimateCharacterColors(string newText = "")
        {
            StartCoroutine(ChangeCharacterColorsSequentially(startColor, endColor, colorChangeDuration, newText));
        }

        public IEnumerator AnimateCharacters(string newText = "")
        {
            // Set the new text
            if (!string.IsNullOrEmpty(newText))
                textMeshPro.text = newText;
            else
                textMeshPro.text += ".";
            textMeshPro.ForceMeshUpdate();
            TMP_TextInfo textInfo = textMeshPro.textInfo;
            int characterCount = textInfo.characterCount;

            // Determine the initial offset based on the selected initial position
            Vector3 initialOffset = Vector3.zero;
            switch (initialPosition)
            {
                case CharacterPosition.Up:
                    initialOffset = new Vector3(0, moveDistance, 0);
                    break;
                case CharacterPosition.Down:
                    initialOffset = new Vector3(0, -moveDistance, 0);
                    break;
                case CharacterPosition.Left:
                    initialOffset = new Vector3(-moveDistance, 0, 0);
                    break;
                case CharacterPosition.Right:
                    initialOffset = new Vector3(moveDistance, 0, 0);
                    break;
                case CharacterPosition.UpLeft:
                    initialOffset = new Vector3(-moveDistance, moveDistance, 0);
                    break;
                case CharacterPosition.UpRight:
                    initialOffset = new Vector3(moveDistance, moveDistance, 0);
                    break;
                case CharacterPosition.DownLeft:
                    initialOffset = new Vector3(-moveDistance, -moveDistance, 0);
                    break;
                case CharacterPosition.DownRight:
                    initialOffset = new Vector3(moveDistance, -moveDistance, 0);
                    break;
            }

            // Clear the text initially
            for (int i = 0; i < characterCount; i++)
            {
                TMP_CharacterInfo charInfo = textInfo.characterInfo[i];

                if (!charInfo.isVisible)
                    continue;

                Color32 initialColor = new Color32(255, 255, 255, 0);
                textMeshPro.textInfo.meshInfo[charInfo.materialReferenceIndex].colors32[charInfo.vertexIndex + 0] = initialColor;
                textMeshPro.textInfo.meshInfo[charInfo.materialReferenceIndex].colors32[charInfo.vertexIndex + 1] = initialColor;
                textMeshPro.textInfo.meshInfo[charInfo.materialReferenceIndex].colors32[charInfo.vertexIndex + 2] = initialColor;
                textMeshPro.textInfo.meshInfo[charInfo.materialReferenceIndex].colors32[charInfo.vertexIndex + 3] = initialColor;

                textMeshPro.UpdateVertexData(TMP_VertexDataUpdateFlags.Colors32);
            }

            // Animate each character
            for (int i = 0; i < characterCount; i++)
            {
                if (i == characterCount - 1 && !allowRotateIn)
                {
                    textMeshPro.text = textMeshPro.text.Remove(textMeshPro.text.Length - 1);
                    textMeshPro.ForceMeshUpdate();
                    break;
                }
                TMP_CharacterInfo charInfo = textInfo.characterInfo[i];

                if (!charInfo.isVisible)
                    continue;

                Vector3 initialPosition = charInfo.bottomLeft + initialOffset;
                Quaternion initialRotationQuat = Quaternion.Euler(0, 0, initialRotation);

                StartCoroutine(FadeAndMoveCharacter(charInfo, initialPosition, initialRotationQuat));
                yield return new WaitForSeconds(delayBetweenChars);
            }
            if (allowRotateIn)
            {
                textMeshPro.text = textMeshPro.text.Remove(textMeshPro.text.Length - 1);
            }

        }

        IEnumerator FadeAndMoveCharacter(TMP_CharacterInfo charInfo, Vector3 startPosition, Quaternion startRotation)
        {
            float elapsedTime = 0f;
            TMP_MeshInfo meshInfo = textMeshPro.textInfo.meshInfo[charInfo.materialReferenceIndex];
            Vector3[] vertices = meshInfo.vertices;
            Color32[] colors = meshInfo.colors32;

            Vector3 charCenter = (charInfo.bottomLeft + charInfo.topRight) / 2;
            Matrix4x4 matrix;

            while (elapsedTime < fadeDuration)
            {
                while (paused)
                    yield return null;

                float t = elapsedTime / fadeDuration;
                Vector3 currentPos = Vector3.Lerp(startPosition, charInfo.bottomLeft, t);
                Color32 currentColor = new Color32(255, 255, 255, (byte)(255 * t));

                // Calculate the rotation based on rotation duration
                float rotationT = Mathf.Min(elapsedTime / rotationDuration, 1f);
                Quaternion currentRotation = Quaternion.Lerp(startRotation, Quaternion.identity, rotationT);

                if (allowRotateIn)
                {
                    // Apply rotation around the character's center
                    matrix = Matrix4x4.TRS(Vector3.zero, currentRotation, Vector3.one);
                    Vector3 offset = currentPos - charCenter;

                    vertices[charInfo.vertexIndex + 0] = matrix.MultiplyPoint3x4(vertices[charInfo.vertexIndex + 0] - charCenter) + offset;
                    vertices[charInfo.vertexIndex + 1] = matrix.MultiplyPoint3x4(vertices[charInfo.vertexIndex + 1] - charCenter) + offset;
                    vertices[charInfo.vertexIndex + 2] = matrix.MultiplyPoint3x4(vertices[charInfo.vertexIndex + 2] - charCenter) + offset;
                    vertices[charInfo.vertexIndex + 3] = matrix.MultiplyPoint3x4(vertices[charInfo.vertexIndex + 3] - charCenter) + offset;
                }
                else
                {
                    vertices[charInfo.vertexIndex + 0] = currentPos;
                    vertices[charInfo.vertexIndex + 1] = currentPos + new Vector3(0, charInfo.topRight.y - charInfo.bottomLeft.y, 0);
                    vertices[charInfo.vertexIndex + 2] = charInfo.topRight;
                    vertices[charInfo.vertexIndex + 3] = currentPos + new Vector3(charInfo.topRight.x - charInfo.bottomLeft.x, 0, 0);
                }

                colors[charInfo.vertexIndex + 0] = currentColor;
                colors[charInfo.vertexIndex + 1] = currentColor;
                colors[charInfo.vertexIndex + 2] = currentColor;
                colors[charInfo.vertexIndex + 3] = currentColor;

                textMeshPro.UpdateVertexData(TMP_VertexDataUpdateFlags.Colors32);
                textMeshPro.UpdateVertexData(TMP_VertexDataUpdateFlags.Vertices);

                elapsedTime += Time.deltaTime;
                yield return null;
            }

            vertices[charInfo.vertexIndex + 0] = charInfo.bottomLeft;
            vertices[charInfo.vertexIndex + 1] = new Vector3(charInfo.bottomLeft.x, charInfo.topRight.y, 0);
            vertices[charInfo.vertexIndex + 2] = charInfo.topRight;
            vertices[charInfo.vertexIndex + 3] = new Vector3(charInfo.topRight.x, charInfo.bottomLeft.y, 0);

            Color32 finalColor = new Color32(255, 255, 255, 255);
            colors[charInfo.vertexIndex + 0] = finalColor;
            colors[charInfo.vertexIndex + 1] = finalColor;
            colors[charInfo.vertexIndex + 2] = finalColor;
            colors[charInfo.vertexIndex + 3] = finalColor;

            textMeshPro.UpdateVertexData(TMP_VertexDataUpdateFlags.Colors32);
        }

        // Method to change color of each character over time sequentially
        public IEnumerator ChangeCharacterColorsSequentially(Color32 startColor, Color32 endColor, float duration, string newText = "")
        {
            if (!string.IsNullOrEmpty(newText))
                textMeshPro.text = newText;
            textMeshPro.ForceMeshUpdate();
            TMP_TextInfo textInfo = textMeshPro.textInfo;
            int characterCount = textInfo.characterCount;

            for (int i = 0; i < characterCount; i++)
            {
                TMP_CharacterInfo charInfo = textInfo.characterInfo[i];

                if (!charInfo.isVisible)
                    continue;

                StartCoroutine(ChangeCharacterColor(charInfo, startColor, endColor, duration));
                yield return new WaitForSeconds(delayBetweenColorChanges);
            }
        }

        IEnumerator ChangeCharacterColor(TMP_CharacterInfo charInfo, Color32 startColor, Color32 endColor, float duration)
        {
            float elapsedTime = 0f;
            TMP_MeshInfo meshInfo = textMeshPro.textInfo.meshInfo[charInfo.materialReferenceIndex];
            Color32[] colors = meshInfo.colors32;

            while (elapsedTime < duration)
            {
                while (paused)
                    yield return null;


                float t = elapsedTime / duration;
                Color32 currentColor = Color32.Lerp(startColor, endColor, t);

                colors[charInfo.vertexIndex + 0] = currentColor;
                colors[charInfo.vertexIndex + 1] = currentColor;
                colors[charInfo.vertexIndex + 2] = currentColor;
                colors[charInfo.vertexIndex + 3] = currentColor;

                textMeshPro.UpdateVertexData(TMP_VertexDataUpdateFlags.Colors32);

                elapsedTime += Time.deltaTime;
                yield return null;
            }

            // Ensure the final color is set
            colors[charInfo.vertexIndex + 0] = endColor;
            colors[charInfo.vertexIndex + 1] = endColor;
            colors[charInfo.vertexIndex + 2] = endColor;
            colors[charInfo.vertexIndex + 3] = endColor;

            textMeshPro.UpdateVertexData(TMP_VertexDataUpdateFlags.Colors32);
        }

        // Method to pause the animation
        public void PauseAnimation()
        {
            paused = true;
        }

        // Method to resume the animation
        public void ResumeAnimation()
        {
            paused = false;
        }
    }
}

