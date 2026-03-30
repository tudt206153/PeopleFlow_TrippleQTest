using UnityEngine;
using UnityEditor;

namespace Bonbongame.Ultils
{
    [CustomEditor(typeof(GizmosDrawing))]
    public class GizmosDrawingEditor : Editor
    {

        public override void OnInspectorGUI()
        {
            GizmosDrawing gizmosDrawing = (GizmosDrawing)target;
            SerializedObject so = new SerializedObject(target);

            gizmosDrawing.gizmosType = (GizmosType)EditorGUILayout.EnumPopup("Gizmos Type", gizmosDrawing.gizmosType);
            gizmosDrawing.gizmosColor = EditorGUILayout.ColorField("Gizmos Color", gizmosDrawing.gizmosColor);

            EditorGUILayout.Space();

            switch (gizmosDrawing.gizmosType)
            {
                case GizmosType.Circle:
                    gizmosDrawing.useCircleCollider = EditorGUILayout.Toggle("Use Circle Collider", gizmosDrawing.useCircleCollider);
                    if (gizmosDrawing.useCircleCollider)
                    {
                        gizmosDrawing.circleCollider2D = (CircleCollider2D)EditorGUILayout.ObjectField("Circle Collider", gizmosDrawing.circleCollider2D, typeof(CircleCollider2D), true);
                    }
                    else
                    {
                        gizmosDrawing.circleRadius = EditorGUILayout.FloatField("Circle Radius", gizmosDrawing.circleRadius);
                        gizmosDrawing.circleOffset = EditorGUILayout.Vector2Field("Circle Offset", gizmosDrawing.circleOffset);
                    }

                    break;
                case GizmosType.Rectangle:
                    gizmosDrawing.useBoxCollider = EditorGUILayout.Toggle("Use Box Collider", gizmosDrawing.useBoxCollider);
                    if (gizmosDrawing.useBoxCollider)
                    {
                        gizmosDrawing.boxOffset = EditorGUILayout.Vector2Field("Box Offset", gizmosDrawing.boxOffset);
                        gizmosDrawing.boxCollider2D = (BoxCollider2D)EditorGUILayout.ObjectField("Box Collider", gizmosDrawing.boxCollider2D, typeof(BoxCollider2D), true);
                    }
                    else
                    {
                        gizmosDrawing.boxSize = EditorGUILayout.Vector2Field("Box Size", gizmosDrawing.boxSize);
                        gizmosDrawing.boxOffset = EditorGUILayout.Vector2Field("Box Offset", gizmosDrawing.boxOffset);
                    }
                    break;
                case GizmosType.Polygon:
                    gizmosDrawing.usePolygonCollider = EditorGUILayout.Toggle("Use Polygon Collider", gizmosDrawing.usePolygonCollider);
                    if (gizmosDrawing.usePolygonCollider)
                    {
                        gizmosDrawing.polygonCollider2D = (PolygonCollider2D)EditorGUILayout.ObjectField("Polygon Collider", gizmosDrawing.polygonCollider2D, typeof(PolygonCollider2D), true);
                    }
                    else
                    {
                        EditorGUILayout.HelpBox("Polygon Gizmos requires a Polygon Collider 2D component to be set.", MessageType.Warning);
                    }
                    break;
                case GizmosType.None:
                    EditorGUILayout.HelpBox("No gizmos selected", MessageType.Info);
                    break;
            }

            so.ApplyModifiedProperties();
            if (GUI.changed)
            {
                EditorUtility.SetDirty(gizmosDrawing);
            }
        }
    }
}