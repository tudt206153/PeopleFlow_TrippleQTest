using System.Collections;
using System.Collections.Generic;
using UnityEditor;
using UnityEngine;

namespace Bonbongame.Ultils
{
    [CustomEditor(typeof(BBGridControl))]
    public class BBGridControlEditor : Editor
    {
        private BBGridControl gridSetUp;
        private bool isDragging = false;

        private void OnEnable()
        {
            gridSetUp = (BBGridControl)target;
        }

        private void OnSceneGUI()
        {
            Event e = Event.current;

            // Check for mouse down to start tracking drag
            if (e.type == EventType.MouseDown && e.button == 0)
            {
                isDragging = true;
            }

            // Check for mouse up to snap to grid
            if (e.type == EventType.MouseUp && e.button == 0 && isDragging)
            {
                isDragging = false;

                // Only execute if we have a grid reference
                if (gridSetUp.grid != null)
                {
                    // Snap to grid
                    Undo.RecordObject(gridSetUp.transform, "Snap to Grid");
                    gridSetUp.SnapToGrid();
                    EditorUtility.SetDirty(gridSetUp);
                }
            }
        }
    }
}
