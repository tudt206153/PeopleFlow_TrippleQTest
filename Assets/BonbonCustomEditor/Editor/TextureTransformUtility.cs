using UnityEngine;
using UnityEditor;
using System.IO;
namespace Bonbongame.EditorConfig
{
    public class TextureTransformUtility : Editor
    {
        [MenuItem("Assets/BonBonGame/Rotate Texture/Rotate 90° Left", false, 2)]
        private static void RotateTextureLeft()
        {
            TransformSelectedTexture((texture) => RotateTexture(texture, false));
        }

        [MenuItem("Assets/BonBonGame/Rotate Texture/Rotate 90° Right", false, 2)]
        private static void RotateTextureRight()
        {
            TransformSelectedTexture((texture) => RotateTexture(texture, true));
        }

        [MenuItem("Assets/BonBonGame/Rotate Texture/Flip Horizontal", false, 2)]
        private static void FlipTextureHorizontal()
        {
            TransformSelectedTexture(FlipTextureHorizontal);
        }

        [MenuItem("Assets/BonBonGame/Rotate Texture/Flip Vertical", false, 2)]
        private static void FlipTextureVertical()
        {
            TransformSelectedTexture(FlipTextureVertical);
        }

        private static void TransformSelectedTexture(System.Func<Texture2D, Texture2D> transformation)
        {
            var selected = Selection.activeObject;
            if (selected is Texture2D selectedTexture)
            {
                string path = AssetDatabase.GetAssetPath(selectedTexture);
                string fullPath = Path.Combine(Application.dataPath, path.Substring("Assets/".Length));
                byte[] textureBytes = File.ReadAllBytes(fullPath);

                Texture2D texture = new Texture2D(2, 2);
                texture.LoadImage(textureBytes);
                texture = transformation(texture);

                byte[] transformedBytes = texture.EncodeToPNG();
                File.WriteAllBytes(fullPath, transformedBytes);

                AssetDatabase.ImportAsset(path);
                Debug.Log($"Texture at {path} has been transformed.");
            }
            else
            {
                Debug.LogError("Please select a Texture2D asset.");
            }
        }

        private static Texture2D RotateTexture(Texture2D original, bool clockwise)
        {
            int width = original.width;
            int height = original.height;
            Texture2D rotated = new Texture2D(height, width);

            for (int x = 0; x < width; x++)
            {
                for (int y = 0; y < height; y++)
                {
                    if (clockwise)
                    {
                        rotated.SetPixel(height - y - 1, x, original.GetPixel(x, y));
                    }
                    else
                    {
                        rotated.SetPixel(y, width - x - 1, original.GetPixel(x, y));
                    }
                }
            }

            rotated.Apply();
            return rotated;
        }

        private static Texture2D FlipTextureHorizontal(Texture2D original)
        {
            int width = original.width;
            int height = original.height;
            Texture2D flipped = new Texture2D(width, height);

            for (int x = 0; x < width; x++)
            {
                for (int y = 0; y < height; y++)
                {
                    flipped.SetPixel(width - x - 1, y, original.GetPixel(x, y));
                }
            }

            flipped.Apply();
            return flipped;
        }

        private static Texture2D FlipTextureVertical(Texture2D original)
        {
            int width = original.width;
            int height = original.height;
            Texture2D flipped = new Texture2D(width, height);

            for (int x = 0; x < width; x++)
            {
                for (int y = 0; y < height; y++)
                {
                    flipped.SetPixel(x, height - y - 1, original.GetPixel(x, y));
                }
            }

            flipped.Apply();
            return flipped;
        }
    }
}
