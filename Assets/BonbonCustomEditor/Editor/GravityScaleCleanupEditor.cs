using UnityEngine;
using UnityEditor;
using Bonbongame.Extensions;
namespace Bonbongame.EditorConfig
{
    [InitializeOnLoad]
    public static class GravityScaleCleanupEditor
    {
        static GravityScaleCleanupEditor()
        {
            // Subscribe to hierarchy changes and undo/redo
            EditorApplication.hierarchyChanged += CleanupAllGravityScales;
            Undo.undoRedoPerformed += CleanupAllGravityScales;
        }

        static void CleanupAllGravityScales()
        {
            // Find all GravityScale components in the scene
            var allGravityScales = Object.FindObjectsOfType<GravityScale>(true);
            foreach (var gs in allGravityScales)
            {
                if (gs != null && gs.gameObject.GetComponent<Rigidbody>() == null)
                {
                    Object.DestroyImmediate(gs, true);
                }
            }
        }
    }
}
