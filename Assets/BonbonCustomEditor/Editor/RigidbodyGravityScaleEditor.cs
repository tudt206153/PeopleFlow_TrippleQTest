using UnityEngine;
using UnityEditor;
using UnityEditorInternal;
using Bonbongame.Extensions;

namespace Bonbongame.EditorConfig
{
    [CustomEditor(typeof(Rigidbody))]
    public class RigidbodyGravityScaleEditor : Editor
    {
        private bool showLayerOverrides = false;
        private bool showConstraints = false;
        public override void OnInspectorGUI()
        {
            serializedObject.Update();

            // Manually draw all Rigidbody properties to ensure nothing is missing
            DrawPropertyIfExists("m_Mass");
            DrawPropertyIfExists("m_Drag");
            DrawPropertyIfExists("m_AngularDrag");
            DrawCenterOfMass();
            DrawInertiaTensor();
            DrawPropertyIfExists("m_UseGravity");
            DrawPropertyIfExists("m_IsKinematic");
            DrawPropertyIfExists("m_Interpolate");
            DrawPropertyIfExists("m_CollisionDetection");
            DrawConstraints();
            showLayerOverrides = EditorGUILayout.Foldout(showLayerOverrides, "Layer Overrides", true);
            if (showLayerOverrides)
            {
                EditorGUI.indentLevel++;
                DrawPropertyIfExists("m_IncludeLayers");
                DrawPropertyIfExists("m_ExcludeLayers");
                EditorGUI.indentLevel--;
            }
            // Additional custom properties
            Rigidbody rb = (Rigidbody)target;
            GravityScale gravityScale = rb.GetComponent<GravityScale>();

            EditorGUILayout.Space();
            EditorGUILayout.LabelField("Custom Gravity Scale", EditorStyles.boldLabel);

            if (gravityScale == null)
            {
                if (GUILayout.Button("Add Gravity Scale"))
                {
                    rb.gameObject.AddComponent<GravityScale>();
                    rb.useGravity = false; // Ensure Unity's gravity is off
                }
            }
            else
            {
                EditorGUI.BeginChangeCheck();
                float newScale = EditorGUILayout.FloatField("Gravity Scale", gravityScale.gravityScale);

                if (EditorGUI.EndChangeCheck())
                {
                    Undo.RecordObject(gravityScale, "Change Gravity Scale");
                    gravityScale.gravityScale = newScale;
                    EditorUtility.SetDirty(gravityScale);
                }
                if (GUILayout.Button("Remove Gravity Scale"))
                {
                    if (EditorUtility.DisplayDialog("Remove Gravity Scale", "Are you sure you want to remove the GravityScale component?", "Yes", "No"))
                    {
                        rb.useGravity = true; // Restore Unity's gravity
                        Undo.DestroyObjectImmediate(gravityScale);
                    }
                }
            }

            serializedObject.ApplyModifiedProperties();
        }

        private void DrawPropertyIfExists(string propertyName)
        {
            var property = serializedObject.FindProperty(propertyName);
            if (property != null)
            {
                EditorGUILayout.PropertyField(property);
            }
        }
        private void DrawCenterOfMass()
        {
            var autoCenterOfMass = serializedObject.FindProperty("m_AutomaticCenterOfMass");
            if (autoCenterOfMass != null)
            {
                EditorGUILayout.PropertyField(autoCenterOfMass);
                if (!autoCenterOfMass.boolValue)
                {
                    DrawPropertyIfExists("m_CenterOfMass");
                }
            }
            else
            {
                // Fallback when property is not found - access directly
                Rigidbody rb = (Rigidbody)target;
                EditorGUI.BeginChangeCheck();
                bool automaticCenterOfMass = EditorGUILayout.Toggle("Automatic Center Of Mass", rb.automaticCenterOfMass);
                if (EditorGUI.EndChangeCheck())
                {
                    Undo.RecordObject(rb, "Change Automatic Center Of Mass");
                    rb.automaticCenterOfMass = automaticCenterOfMass;
                    EditorUtility.SetDirty(rb);
                }

                if (!rb.automaticCenterOfMass)
                {
                    EditorGUI.BeginChangeCheck();
                    Vector3 centerOfMass = EditorGUILayout.Vector3Field("Center Of Mass", rb.centerOfMass);
                    if (EditorGUI.EndChangeCheck())
                    {
                        Undo.RecordObject(rb, "Change Center Of Mass");
                        rb.centerOfMass = centerOfMass;
                        EditorUtility.SetDirty(rb);
                    }
                }
            }
        }
        private void DrawInertiaTensor()
        {
            var autoInertiaTensor = serializedObject.FindProperty("m_AutomaticInertiaTensor");
            if (autoInertiaTensor != null)
            {
                EditorGUILayout.PropertyField(autoInertiaTensor);
                if (!autoInertiaTensor.boolValue)
                {
                    DrawPropertyIfExists("m_InertiaTensor");
                    DrawPropertyIfExists("m_InertiaRotation");
                }
            }
            else
            {
                // Fallback when property is not found - access directly
                Rigidbody rb = (Rigidbody)target;
                EditorGUI.BeginChangeCheck();
                bool automaticInertiaTensor = EditorGUILayout.Toggle("Automatic Inertia Tensor", rb.automaticInertiaTensor);
                if (EditorGUI.EndChangeCheck())
                {
                    Undo.RecordObject(rb, "Change Automatic Inertia Tensor");
                    rb.automaticInertiaTensor = automaticInertiaTensor;
                    EditorUtility.SetDirty(rb);
                }

                if (!rb.automaticInertiaTensor)
                {
                    EditorGUI.BeginChangeCheck();
                    Vector3 inertiaTensor = EditorGUILayout.Vector3Field("Inertia Tensor", rb.inertiaTensor);
                    Quaternion inertiaRotation = Quaternion.Euler(EditorGUILayout.Vector3Field("Inertia Rotation", rb.inertiaTensorRotation.eulerAngles));
                    if (EditorGUI.EndChangeCheck())
                    {
                        Undo.RecordObject(rb, "Change Inertia Tensor");
                        rb.inertiaTensor = inertiaTensor;
                        rb.inertiaTensorRotation = inertiaRotation;
                        EditorUtility.SetDirty(rb);
                    }
                }
            }
        }
        private void DrawConstraints()
        {
            var constraintsProperty = serializedObject.FindProperty("m_Constraints");
            if (constraintsProperty != null)
            {
                //EditorGUILayout.LabelField("Constraints", EditorStyles.boldLabel);
                showConstraints = EditorGUILayout.Foldout(showConstraints, "Constraints", true);
                if (showConstraints)
                {
                    EditorGUI.indentLevel++;
                    Rigidbody rb = (Rigidbody)target;
                    RigidbodyConstraints constraints = rb.constraints;

                    EditorGUI.BeginChangeCheck();

                    // Freeze Position in one row
                    EditorGUILayout.BeginHorizontal();
                    EditorGUILayout.LabelField("Freeze Position", GUILayout.Width(165));
                    bool freezeX = (constraints & RigidbodyConstraints.FreezePositionX) != 0;
                    bool freezeY = (constraints & RigidbodyConstraints.FreezePositionY) != 0;
                    bool freezeZ = (constraints & RigidbodyConstraints.FreezePositionZ) != 0;
                    EditorGUILayout.LabelField("X", GUILayout.Width(25));
                    freezeX = EditorGUILayout.Toggle(freezeX, GUILayout.Width(30));
                    EditorGUILayout.LabelField("Y", GUILayout.Width(25));
                    freezeY = EditorGUILayout.Toggle(freezeY, GUILayout.Width(30));
                    EditorGUILayout.LabelField("Z", GUILayout.Width(25));
                    freezeZ = EditorGUILayout.Toggle(freezeZ, GUILayout.Width(30));

                    EditorGUILayout.EndHorizontal();

                    // Freeze Rotation in one row
                    EditorGUILayout.BeginHorizontal();
                    EditorGUILayout.LabelField("Freeze Rotation", GUILayout.Width(165));
                    bool freezeRotX = (constraints & RigidbodyConstraints.FreezeRotationX) != 0;
                    bool freezeRotY = (constraints & RigidbodyConstraints.FreezeRotationY) != 0;
                    bool freezeRotZ = (constraints & RigidbodyConstraints.FreezeRotationZ) != 0;
                    EditorGUILayout.LabelField("X", GUILayout.Width(25));
                    freezeRotX = EditorGUILayout.Toggle(freezeRotX, GUILayout.Width(30));
                    EditorGUILayout.LabelField("Y", GUILayout.Width(25));
                    freezeRotY = EditorGUILayout.Toggle(freezeRotY, GUILayout.Width(30));
                    EditorGUILayout.LabelField("Z", GUILayout.Width(25));
                    freezeRotZ = EditorGUILayout.Toggle(freezeRotZ, GUILayout.Width(30));

                    EditorGUILayout.EndHorizontal();

                    if (EditorGUI.EndChangeCheck())
                    {
                        Undo.RecordObject(rb, "Change Rigidbody Constraints");

                        constraints = RigidbodyConstraints.None;
                        if (freezeX) constraints |= RigidbodyConstraints.FreezePositionX;
                        if (freezeY) constraints |= RigidbodyConstraints.FreezePositionY;
                        if (freezeZ) constraints |= RigidbodyConstraints.FreezePositionZ;
                        if (freezeRotX) constraints |= RigidbodyConstraints.FreezeRotationX;
                        if (freezeRotY) constraints |= RigidbodyConstraints.FreezeRotationY;
                        if (freezeRotZ) constraints |= RigidbodyConstraints.FreezeRotationZ;

                        rb.constraints = constraints;
                        EditorUtility.SetDirty(rb);
                    }
                    EditorGUI.indentLevel--;
                }

            }
        }
    }
}
